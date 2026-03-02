using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMarkEntryModel.Model
{
    public class BatchAllocateModel
    {
        public int BATCH_ALLOCATE_ID { get; set; }
        public int BATCH_ID { get; set; }
        public int TECHNOLOGY_ID { get; set; }
        public int EMP_ID { get; set; }
    }
}
