using HelpUserChatBot.Models;
using Npgsql;

namespace LastProjectChatBot.Service
{
    /// <summary>
    /// Интерфейс для работы с пользователями 
    /// </summary>
    public interface IUserService
    {
        Task<UserBD?> RegisterUserAsync(NpgsqlConnection connection, long telegramUserId, string telegramUserName, CancellationToken cancellationToken);
        Task<UserBD?> GetUserAsync(NpgsqlConnection connection, long telegramUserId, CancellationToken cancellationToken); 
    }
}