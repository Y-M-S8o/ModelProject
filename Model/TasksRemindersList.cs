using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TasksRemindersList : List<Tasks>
    {
        public TasksRemindersList() { }
        public TasksRemindersList(IEnumerable<Tasks> list) : base(list) { }
        public TasksRemindersList(IEnumerable<BaseEntity> list) : base(list.Cast<Tasks>().ToList()) { }
    }
}
