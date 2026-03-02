using EmployeeMarkEntry.Model.DTO;
using EmployeeMarkEntry.Model.Model;
using EmployeeMarkEntryModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMarkEntry.Repository.Repository
{
    public interface IEmployeeMarkEntryRepository
    {
        Task<List<BatchMasterModel>> FillBatchList();
        Task<List<TechnologyMasterModel>> FillTechnologyList();
        Task<List<EmployeeMasterDTO>> FillEmployeeList(BatchAllocateDTOModel obj);
        Task<int> InsertMarkAssesment(AssementMarkModelDTO objglobal);
        Task<List<AssesmentMarkDetails>> EmployeeAssesmentMarkDetails(BatchMasterModel objBatch);
    }
}
