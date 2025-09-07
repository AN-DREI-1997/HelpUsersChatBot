using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpUserChatBot.Models
{
    //класс для работы с пользователями БД
    public class UserBD
    {
        public long TelegramId { get; set; }
        public string? Username { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime LastActivity { get; set; }

        public string Role {  get; set; }

        public bool isActivity { get; set; }

    }
}
