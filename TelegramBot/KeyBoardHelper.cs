using HelpUserChatBot.Models;
using LastProjectChatBot.Models;
using Npgsql;
using System.Data.Common;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace LastProjectChatBot.Telegram
{
    public class KeyBoardHelper
    {
        public static ReplyKeyboardMarkup GetDefaultStart()
        {
            return new ReplyKeyboardMarkup(
            [
                new KeyboardButton[] { "/start"}
            ])
            {
                ResizeKeyboard = true
            };
        }
        public static ReplyKeyboardMarkup GetDefaultKeyboard()
        {
            return new ReplyKeyboardMarkup(
            [
                new KeyboardButton[] { "/IPS", "/CAD"/*, "/Инструкции", "/ГОСТЫ" */}
            ])
            {
                ResizeKeyboard = true
            };
        }
        public static InlineKeyboardMarkup GetKeyboardDef()
        {
            return new InlineKeyboardMarkup(new[]
            {
            new[]
            {
                 InlineKeyboardButton.WithCallbackData("🗄️ IPS", "button_IPS"),
                 InlineKeyboardButton.WithCallbackData("🏗️ CAD", "button_CAD"),
                 InlineKeyboardButton.WithCallbackData("📋 Создать запрос", "button_ticket")
            }
            });
        }
        public static InlineKeyboardMarkup GetKeyboardDefFromNotUser()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                      InlineKeyboardButton.WithCallbackData("❓ HELP", "button_HELP"),
                      InlineKeyboardButton.WithCallbackData("ℹ️ INFO", "button_INFO")
                 } 
            });
        }

        public static InlineKeyboardMarkup ShowTicketsMenu()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("📝 Создать тикет", "ticket_create"),
                    InlineKeyboardButton.WithCallbackData("📋 Мои тикеты", "ticket_list")
                }
            });
        }
        public static async Task<InlineKeyboardMarkup> CreateKeyboardFromCAD(NpgsqlConnection _connection, int page = 1, int pageSize = 6)
        {
            var keyboardButtons = new List<List<InlineKeyboardButton>>();

            if (_connection.State != System.Data.ConnectionState.Open)
                await _connection.OpenAsync();

            // Получаем общее количество категорий
            int totalCount;
            using (var countCommand = new NpgsqlCommand(
                "SELECT COUNT(*) FROM subcategories WHERE main_category_id = 2", _connection))
            {
                totalCount = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
            }

            // Вычисляем общее количество страниц
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Получаем категории для текущей страницы
            using (var command = new NpgsqlCommand(
                "SELECT Name, Id FROM subcategories WHERE main_category_id = 1 " +
                "ORDER BY Name LIMIT @limit OFFSET @offset", _connection))
            {
                command.Parameters.AddWithValue("limit", pageSize);
                command.Parameters.AddWithValue("offset", (page - 1) * pageSize);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    int counter = 0;
                    var currentRow = new List<InlineKeyboardButton>();

                    while (await reader.ReadAsync())
                    {
                        var name = reader.GetString(0);
                        var id = reader.GetInt32(1);

                        currentRow.Add(InlineKeyboardButton.WithCallbackData(name, $"category_{id}"));
                        counter++;

                        // Добавляем новую строку каждые 2 кнопки
                        if (counter % 2 == 0)
                        {
                            keyboardButtons.Add(currentRow);
                            currentRow = new List<InlineKeyboardButton>();
                        }
                    }

                    // Добавляем оставшиеся кнопки, если они есть
                    if (currentRow.Any())
                    {
                        keyboardButtons.Add(currentRow);
                    }
                }
            }

            // Добавляем кнопки пагинации
            if (totalPages > 1)
            {
                var paginationRow = new List<InlineKeyboardButton>();

                // Кнопка "Назад"
                if (page > 1)
                {
                    paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                        "⬅️ Назад",
                        $"cad_page:{page - 1}"));
                }

                // Информация о странице
                paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                    $"{page}/{totalPages}",
                    $"cad_info:{page}"));

                // Кнопка "Вперед"
                if (page < totalPages)
                {
                    paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                        "Вперед ➡️",
                        $"cad_page:{page + 1}"));
                }

                keyboardButtons.Add(paginationRow);
            }

            return new InlineKeyboardMarkup(keyboardButtons);
        }

        public static async Task<InlineKeyboardMarkup> CreateKeyboardFromIPS(NpgsqlConnection _connection,int page = 1, int pageSize = 6)
        {
            var keyboardButtons = new List<List<InlineKeyboardButton>>();

            if (_connection.State != System.Data.ConnectionState.Open)
                await _connection.OpenAsync();

            // Получаем общее количество категорий
            int totalCount;
            using (var countCommand = new NpgsqlCommand(
                "SELECT COUNT(*) FROM subcategories WHERE main_category_id = 1", _connection))
            {
                totalCount = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
            }

            // Вычисляем общее количество страниц
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Получаем категории для текущей страницы
            using (var command = new NpgsqlCommand(
                "SELECT Name, Id FROM subcategories WHERE main_category_id = 1 " +
                "ORDER BY Name LIMIT @limit OFFSET @offset", _connection))
            {
                command.Parameters.AddWithValue("limit", pageSize);
                command.Parameters.AddWithValue("offset", (page - 1) * pageSize);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    int counter = 0;
                    var currentRow = new List<InlineKeyboardButton>();

                    while (await reader.ReadAsync())
                    {
                        var name = reader.GetString(0);
                        var id = reader.GetInt32(1);

                        currentRow.Add(InlineKeyboardButton.WithCallbackData(name, $"category_{id}"));
                        counter++;

                        // Добавляем новую строку каждые 2 кнопки
                        if (counter % 2 == 0)
                        {
                            keyboardButtons.Add(currentRow);
                            currentRow = new List<InlineKeyboardButton>();
                        }
                    }

                    // Добавляем оставшиеся кнопки, если они есть
                    if (currentRow.Any())
                    {
                        keyboardButtons.Add(currentRow);
                    }
                }
            }

            // Добавляем кнопки пагинации
            if (totalPages > 1)
            {
                var paginationRow = new List<InlineKeyboardButton>();

                // Кнопка "Назад"
                if (page > 1)
                {
                    paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                        "⬅️ Назад",
                        $"ips_page:{page - 1}"));
                }

                // Информация о странице
                paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                    $"{page}/{totalPages}",
                    $"ips_info:{page}"));

                // Кнопка "Вперед"
                if (page < totalPages)
                {
                    paginationRow.Add(InlineKeyboardButton.WithCallbackData(
                        "Вперед ➡️",
                        $"ips_page:{page + 1}"));
                }

                keyboardButtons.Add(paginationRow);
            }

            return new InlineKeyboardMarkup(keyboardButtons);
        }

        public static async Task HandleIpsPagination(NpgsqlConnection connection,ITelegramBotClient botClient, CallbackQuery callbackQuery, CancellationToken cancellationToken)
        {
            try
            {
                // Извлекаем номер страницы из callback данных
                var pageNumber = int.Parse(callbackQuery.Data.Split(':')[1]);

                // Создаем новую клавиатуру с нужной страницей
                InlineKeyboardMarkup keyboard = await CreateKeyboardFromIPS(connection,pageNumber);

                // Обновляем существующее сообщение
                await botClient.EditMessageReplyMarkup(
                    chatId: callbackQuery.Message.Chat.Id,
                    messageId: callbackQuery.Message.MessageId,
                    replyMarkup: keyboard,
                    cancellationToken: cancellationToken);

                // Подтверждаем callback
                await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при пагинации IPS: {ex.Message}");
                await botClient.AnswerCallbackQuery(
                    callbackQuery.Id,
                    "Ошибка при загрузке страницы",
                    cancellationToken: cancellationToken);
            }
        }
        public static async Task HandleCADPagination(NpgsqlConnection connection, ITelegramBotClient botClient, CallbackQuery callbackQuery, CancellationToken cancellationToken)
        {
            try
            {
                // Извлекаем номер страницы из callback данных
                var pageNumber = int.Parse(callbackQuery.Data.Split(':')[1]);

                // Создаем новую клавиатуру с нужной страницей
                InlineKeyboardMarkup keyboardCAD = await CreateKeyboardFromCAD(connection, pageNumber);

                // Обновляем существующее сообщение
                await botClient.EditMessageReplyMarkup(
                    chatId: callbackQuery.Message.Chat.Id,
                    messageId: callbackQuery.Message.MessageId,
                    replyMarkup: keyboardCAD,
                    cancellationToken: cancellationToken);

                // Подтверждаем callback
                await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при пагинации CAD: {ex.Message}");
                await botClient.AnswerCallbackQuery(
                    callbackQuery.Id,
                    "Ошибка при загрузке страницы",
                    cancellationToken: cancellationToken);
            }
        }

        public static async Task<SubCategories> HandleCategorySelection(int lastChar, NpgsqlConnection connection,ITelegramBotClient botClient, CallbackQuery callbackQuery, CancellationToken cancellationToken)
        {
            string insertSql = @"SELECT id, answer FROM subcategories WHERE id = @categoryId";

            using (var insertCommand = new NpgsqlCommand(insertSql, connection))
            {
                insertCommand.Parameters.AddWithValue("@categoryId", lastChar);
                

                using (var reader = await insertCommand.ExecuteReaderAsync(cancellationToken))
                {
                    if (await reader.ReadAsync(cancellationToken))
                    {
                        return new SubCategories
                        {
                            Id = reader.GetInt64(0),
                            Answer = reader.GetString(1),
                        };
                    }
                   
                }
            }
            return null;
        }
    }
}
