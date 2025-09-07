using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LastProjectChatBot.Models
{
    //класс для работы с подкатегориями
    public class SubCategories
    {
        public long Id {  get; set; }
        public string Main_category_id { get; set; }
        public string Name { get; set; }

        public string[] KeyWords { get; set; }

        public string Answer {  get; set; }
    }
}
