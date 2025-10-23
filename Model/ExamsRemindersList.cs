using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   
   
        public class ExamRemaindersList : List<ExamsRemainders>
        {
            public ExamRemaindersList() { }
            public ExamRemaindersList(IEnumerable<ExamsRemainders> list) : base(list) { }
            public ExamRemaindersList(IEnumerable<BaseEntity> list) : base(list.Cast<ExamsRemainders>().ToList()) { }
        }
    
}
