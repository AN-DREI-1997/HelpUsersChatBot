using HelpUserChatBot.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LastProjectChatBot.Service
{
    public class UserService : IUserService
    {
        public async Task<UserBD?> GetUserAsync(NpgsqlConnection connection, long telegramUserId, CancellationToken cancellationToken)
        {
            string sql = "SELECT telegram_user_id, name FROM users WHERE telegram_user_id = @telegramUserId";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@telegramUserId", telegramUserId);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    if (await reader.ReadAsync(cancellationToken))
                    {
                        return new UserBD
                        {
                            TelegramId = reader.GetInt64(0),
                            Username = reader.IsDBNull(1) ? null : reader.GetString(1)
                        };
                    }
                }
            }

            return null; // Пользователь не найден
        }

        public async Task<UserBD?> RegisterUserAsync(NpgsqlConnection connection, long telegramUserId, string telegramUserName, CancellationToken cancellationToken)
        {
            // Регистрируем нового пользователя
            string insertSql = @"INSERT INTO users (telegram_user_id, name, registred_dat, last_activity, role, is_activity) 
                VALUES (@telegramUserId, @telegramUserName, @registred_dat, @last_activity, @role, @is_activity)
                RETURNING telegram_user_id, name";

            using (var insertCommand = new NpgsqlCommand(insertSql, connection))
            {
                insertCommand.Parameters.AddWithValue("@telegramUserId", telegramUserId);
                insertCommand.Parameters.AddWithValue("@telegramUserName",
                    string.IsNullOrEmpty(telegramUserName) ? DBNull.Value : telegramUserName);
                insertCommand.Parameters.AddWithValue("@registred_dat", DateTime.UtcNow);
                insertCommand.Parameters.AddWithValue("@last_activity", DateTime.UtcNow);
                insertCommand.Parameters.AddWithValue("@role", "user");
                insertCommand.Parameters.AddWithValue("@is_activity", true);

                using (var reader = await insertCommand.ExecuteReaderAsync(cancellationToken))
                {
                    if (await reader.ReadAsync(cancellationToken))
                    {
                        return new UserBD
                        {
                            TelegramId = reader.GetInt64(0),
                            Username = reader.IsDBNull(1) ? null : reader.GetString(1)
                        };
                    }
                }
            }

            return null;
        }
    }
}
