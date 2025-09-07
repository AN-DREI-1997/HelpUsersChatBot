using HelpUserChatBot.Models;
using LastProjectChatBot.Service;
using LastProjectChatBot.Telegram;
using Npgsql;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace LastProjectChatBot
{
    public class UpdateHandler : IUpdateHandler
    {
        private readonly ITelegramBotClient _botClient;
        private readonly IUserService _userService;
        private readonly NpgsqlConnection _connection;
        private readonly CancellationTokenSource _cts;
        public UpdateHandler(NpgsqlConnection connection, ITelegramBotClient botClient,IUserService userService, CancellationTokenSource cts)
        {
            _botClient = botClient;
            _connection = connection;
            _userService = userService;
            _cts = cts;
        }

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            try
            {
                switch (update.Type)
                    {
                        case UpdateType.Message:
                        {
                            if (update.Message.Type == MessageType.Text)
                            {
                                //лог на вход в метод
                                await ProcessCommand(botClient, update, cancellationToken);
                                //лог на выход из метода
                            }
                            return;
                        }
                        case UpdateType.CallbackQuery:
                        {
                            // Обработка CallbackQuery - здесь update.Message может быть null!
                            if (update.CallbackQuery == null)
                            {
                                Console.WriteLine("CallbackQuery равно нулю");
                                return;
                            }

                            var callbackQuery = update.CallbackQuery;
                            var user = callbackQuery.From;

                            // Для CallbackQuery получаем chatId из callbackQuery.Message
                            if (callbackQuery.Message == null)
                            {
                                Console.WriteLine("CallbackQuery.Message равно нулю");
                                return;
                            }

                            var chatIdCallB = callbackQuery.Message.Chat.Id;

                            Console.WriteLine($"{user.FirstName} ({user.Id}) нажал на кнопку: {callbackQuery.Data}");

                            if (string.IsNullOrEmpty(callbackQuery.Data))
                            {
                                Console.WriteLine("CallbackQuery.Data пусто");
                                return;
                            }
                            // Сначала проверяем пагинацию для PDM, потом общие кнопки
                            if (callbackQuery.Data.StartsWith("ips_page:"))
                            {
                                // Обработка пагинации IPS
                                await KeyBoardHelper.HandleIpsPagination(_connection,botClient, callbackQuery, cancellationToken);
                                return;
                            }
                            if (callbackQuery.Data.StartsWith("cad_page:"))
                            {
                                // Обработка пагинации IPS
                                await KeyBoardHelper.HandleCADPagination(_connection,botClient, callbackQuery, cancellationToken);
                                return;
                            }
                            // Затем проверяем выбор категории
                            if (callbackQuery.Data.StartsWith("category_"))
                            {
                                // Получаем последнюю часть строки после подчеркивания
                                string[] parts = callbackQuery.Data.Split('_');
                                if (parts.Length >= 2 && int.TryParse(parts[^1], out int lastChar))
                                {
                                    var answer = await KeyBoardHelper.HandleCategorySelection(lastChar, _connection, botClient, callbackQuery, cancellationToken);
                                    await botClient.SendMessage(
                                        chatId: chatIdCallB,
                                        text: "💬" + answer.Answer,
                                        cancellationToken: cancellationToken
                                    );
                                }
                                else
                                {
                                    // Обработка ошибки формата
                                    await botClient.SendMessage(
                                        chatId: chatIdCallB,
                                        text: "💬 Ошибка формата запроса",
                                        cancellationToken: cancellationToken
                                    );
                                }
                                return;
                            }
                            switch (callbackQuery.Data)
                            {
                                case "button_IPS":
                                    await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);

                                    try
                                    {
                                        var keyboard = await KeyBoardHelper.CreateKeyboardFromIPS(_connection);
                                        await botClient.SendMessage(
                                            chatId: chatIdCallB,
                                            text: "🔍 Выберите категорию IPS:",
                                            replyMarkup: keyboard,
                                            cancellationToken: cancellationToken
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Ошибка при создании клавиатуры: {ex.Message}");
                                        await botClient.SendMessage(
                                            chatId: chatIdCallB,
                                            text: "Произошла ошибка при загрузке категорий",
                                            cancellationToken: cancellationToken
                                        );
                                    }
                                    return;

                                case "button_CAD":
                                    await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);

                                    try
                                    {
                                        var keyboardCAD = await KeyBoardHelper.CreateKeyboardFromCAD(_connection);
                                        await botClient.SendMessage(
                                            chatId: chatIdCallB,
                                            text: "🔍 Выберите категорию CAD:",
                                            replyMarkup: keyboardCAD,
                                            cancellationToken: cancellationToken
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Ошибка при создании клавиатуры: {ex.Message}");
                                        await botClient.SendMessage(
                                            chatId: chatIdCallB,
                                            text: "Произошла ошибка при загрузке категорий",
                                            cancellationToken: cancellationToken
                                        );
                                    }
                                    return;

                                case "button_HELP":
                                    await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);
                                    await _botClient.SendMessage(chatId: chatIdCallB, 
                                                                 text:  @"Доступные команды:
                                                                  /start - регистрация;
                                                                  /help - Показать доступные команды;
                                                                  /info - Информация о приложении;", 
                                                                    cancellationToken: cancellationToken, replyMarkup: KeyBoardHelper.GetDefaultStart());
                                    return;
                                case "button_INFO":
                                    await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);
                                    string info = "📝 Technical support bot\nВерсия: 1.0\nАвтор: Gubkin A\n\"" + "Бот помогает:\n" +
                                     "- Создавать запросы по улучшению PDM/CAD - систем -\n" +
                                     "- Получать краткую информацию по своему вопросу -\n" +
                                     "⚠️- Это trial-версия -⚠️";
                                    await _botClient.SendMessage(chatId: chatIdCallB,
                                                                text: info,
                                                                   cancellationToken: cancellationToken, replyMarkup: KeyBoardHelper.GetDefaultStart());
                                    return;

                                default:
                                    Console.WriteLine($"Unknown callback data: {callbackQuery.Data}");
                                    return;
                            }
                            return;
                        }
                    }


               
            }
            catch (Exception ex)
            {
                await HandleErrorAsync(botClient, ex, HandleErrorSource.HandleUpdateError, cancellationToken);
            }
        }


        private async Task ProcessCommand(ITelegramBotClient botClient,Update update, CancellationToken cancellationToken)
        {
            var userTG = update?.Message?.From;
            long? chatId = update?.Message?.Chat.Id;
            string? cmd = update?.Message?.Text;
            ReplyKeyboardMarkup replyMarkup;
            UserBD userBD = await _userService.GetUserAsync(_connection, userTG.Id, cancellationToken);

            // Регистрация пользователя при команде /start
            if (cmd == "/start")
            {
                if (userBD == null)
                {
                    userBD = await _userService.RegisterUserAsync(_connection, userTG.Id, userTG.Username ?? "", cancellationToken);
                    if (userBD != null)
                    {
                        await botClient.SendMessage(chatId, $"Привет, {userBD.Username}! Ты успешно зарегистрирован.",
                            cancellationToken: cancellationToken);
                    }
                    else
                    {
                        await botClient.SendMessage(chatId, "Ошибка регистрации. Попробуйте позже.",
                            cancellationToken: cancellationToken);
                    }
                }
                else
                {
                    await botClient.SendMessage(chatId, $"Привет, {userBD.Username}! Тебе доступны следующие разделы",
                        replyMarkup: KeyBoardHelper.GetKeyboardDef(),
                        cancellationToken: cancellationToken);
                }
                return;
            }

            //Незарегистрированным пользователям доступно только /help и /info
            if (userBD == null || cmd != "/start")
            {
                await botClient.SendMessage(
                    chatId,
                    "Зарегистрируйтесь, выполнив команду start! \nВ данный момент Вам доступно:",
                    cancellationToken: cancellationToken,
                    replyMarkup: KeyBoardHelper.GetKeyboardDefFromNotUser());
                return;
            }
            if(userBD == null || cmd == "/info")
            {
                string info = "📝 Technical support bot\nВерсия: 1.0\nАвтор: Gubkin A\n\"" +
            "- Создавать запросы по улучшению PDM/CAD - систем -\n" +
            "- Получать краткую информацию по своему вопросу -\n" +
            "⚠️- Это trial-версия -⚠️";
                await botClient.SendMessage(chatId, info, cancellationToken: cancellationToken);
            }

        }

        // Реализация метода HandleErrorAsync
        public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource errorSource,CancellationToken cancellationToken)
        {
            Console.WriteLine($"Ошибка при обработке обновления: {exception.Message}");

            //if (exception is Telegram.Bot.Exceptions.ApiRequestException apiEx && !string.IsNullOrEmpty(apiEx.Message))
            //{
            //    await botClient.SendMessage(-1 /* Здесь укажите реальный Chat ID */, "Возникла внутренняя ошибка. Попробуйте позже.", cancellationToken: cancellationToken);
            //}
            //else
            //{
            //    Console.WriteLine("Сообщение об ошибке невозможно передать пользователю.");
            //}
        }
        
        //public async Task<InlineKeyboardMarkup> CreateKeyboardFromIPS(int page = 1, int pageSize = 6)
        //{
        //    var keyboardButtons = new List<List<InlineKeyboardButton>>();

        //    if (_connection.State != System.Data.ConnectionState.Open)
        //        await _connection.OpenAsync();

        //    // Получаем общее количество категорий
        //    int totalCount;
        //    using (var countCommand = new NpgsqlCommand(
        //        "SELECT COUNT(*) FROM subcategories WHERE main_category_id = 1", _connection))
        //    {
        //        totalCount = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
        //    }

        //    // Вычисляем общее количество страниц
        //    int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        //    // Получаем категории для текущей страницы
        //    using (var command = new NpgsqlCommand(
        //        "SELECT Name, Id FROM subcategories WHERE main_category_id = 1 " +
        //        "ORDER BY Name LIMIT @limit OFFSET @offset", _connection))
        //    {
        //        command.Parameters.AddWithValue("limit", pageSize);
        //        command.Parameters.AddWithValue("offset", (page - 1) * pageSize);

        //        using (var reader = await command.ExecuteReaderAsync())
        //        {
        //            int counter = 0;
        //            var currentRow = new List<InlineKeyboardButton>();

        //            while (await reader.ReadAsync())
        //            {
        //                var name = reader.GetString(0);
        //                var id = reader.GetInt32(1);

        //                currentRow.Add(InlineKeyboardButton.WithCallbackData(name, $"category_{id}"));
        //                counter++;

        //                // Добавляем новую строку каждые 2 кнопки
        //                if (counter % 2 == 0)
        //                {
        //                    keyboardButtons.Add(currentRow);
        //                    currentRow = new List<InlineKeyboardButton>();
        //                }
        //            }

        //            // Добавляем оставшиеся кнопки, если они есть
        //            if (currentRow.Any())
        //            {
        //                keyboardButtons.Add(currentRow);
        //            }
        //        }
        //    }

        //    // Добавляем кнопки пагинации
        //    if (totalPages > 1)
        //    {
        //        var paginationRow = new List<InlineKeyboardButton>();

        //        // Кнопка "Назад"
        //        if (page > 1)
        //        {
        //            paginationRow.Add(InlineKeyboardButton.WithCallbackData(
        //                "⬅️ Назад",
        //                $"ips_page:{page - 1}"));
        //        }

        //        // Информация о странице
        //        paginationRow.Add(InlineKeyboardButton.WithCallbackData(
        //            $"{page}/{totalPages}",
        //            $"ips_info:{page}"));

        //        // Кнопка "Вперед"
        //        if (page < totalPages)
        //        {
        //            paginationRow.Add(InlineKeyboardButton.WithCallbackData(
        //                "Вперед ➡️",
        //                $"ips_page:{page + 1}"));
        //        }

        //        keyboardButtons.Add(paginationRow);
        //    }

        //    return new InlineKeyboardMarkup(keyboardButtons);
        //}

        //public async Task HandleIpsPagination(ITelegramBotClient botClient, CallbackQuery callbackQuery, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        // Извлекаем номер страницы из callback данных
        //        var pageNumber = int.Parse(callbackQuery.Data.Split(':')[1]);

        //        // Создаем новую клавиатуру с нужной страницей
        //        var keyboard = await CreateKeyboardFromIPS(pageNumber);

        //        // Обновляем существующее сообщение
        //        await botClient.EditMessageReplyMarkup(
        //            chatId: callbackQuery.Message.Chat.Id,
        //            messageId: callbackQuery.Message.MessageId,
        //            replyMarkup: keyboard,
        //            cancellationToken: cancellationToken);

        //        // Подтверждаем callback
        //        await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при пагинации IPS: {ex.Message}");
        //        await botClient.AnswerCallbackQuery(
        //            callbackQuery.Id,
        //            "Ошибка при загрузке страницы",
        //            cancellationToken: cancellationToken);
        //    }
        //}

    }
}
