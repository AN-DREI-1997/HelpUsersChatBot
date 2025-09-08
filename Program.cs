using HelpUserChatBot;
using LastProjectChatBot.Service;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace LastProjectChatBot
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string connectionString = Environment.GetEnvironmentVariable("ConnectDB_HelpUserChatBot");
            // Проверяем наличие токена
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("Строка подлючения БД не найдена."); 
                return;
            }
            var conn = UtilsPostgres.Connect(connectionString);

            string tokenTG = Environment.GetEnvironmentVariable("TG_token_HelpUserChatBot");
            // Проверяем наличие токена
            if (string.IsNullOrEmpty(tokenTG))
            {
                Console.WriteLine("Токен бота не найден.");
                return;
            }

            // Создаем экземпляр клиента Telegram с указанным токеном
            var botClient = new TelegramBotClient(tokenTG);

            // Настраиваем опции приемника обновлений
            var receiverOptions = new ReceiverOptions
            {
                // Уточняем, что принимаем обновления типа "сообщение" и inline-кнопок
                AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery },
                // Пропускаем ожидающие обновления, чтобы начать работу с чистого листа
                DropPendingUpdates = true
            };

            // Создаем CancellationTokenSource для управления остановкой
            using CancellationTokenSource cts = new CancellationTokenSource();
            IUserService userService = new UserService();
            var handler = new UpdateHandler(conn, botClient, userService,cts);

            // Начинаем получать обновления от Telegram сервера
            botClient.StartReceiving(handler.HandleUpdateAsync, handler.HandleErrorAsync, receiverOptions, cts.Token);

            // Запрашиваем информацию о нашем боте
            var me = await botClient.GetMe();
            Console.WriteLine($"{me.Username} запущен"); // Сообщаем, что бот успешно запустился
            
            try { await Task.Delay(Timeout.Infinite, cts.Token); } catch { }
        }
    }
}
