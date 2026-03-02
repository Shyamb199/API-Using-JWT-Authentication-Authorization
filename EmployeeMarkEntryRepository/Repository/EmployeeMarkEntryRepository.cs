using Dapper;
using EmployeeMarkEntry.Model.DTO;
using EmployeeMarkEntry.Model.Model;
using EmployeeMarkEntry.Repository.BaseRepository;
using EmployeeMarkEntry.Repository.Factory;
using EmployeeMarkEntryModel.Model;
using System.Data;

namespace EmployeeMarkEntry.Repository.Repository
{
    public class EmployeeMarkEntryRepository : UMRepositoryBase, IEmployeeMarkEntryRepository
    {
        public EmployeeMarkEntryRepository(IUMConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
        public async Task<List<BatchMasterModel>> FillBatchList()
        {
            try
            {
                var ProcedureName = "USP_EMP_MARK_ENTRY_PROC";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ACTION", "A");
                param.Add("@PMSG_OUT", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);
                var res = await Connection.QueryAsync<BatchMasterModel>(ProcedureName, param, commandType: CommandType.StoredProcedure);
                return res.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<List<TechnologyMasterModel>> FillTechnologyList()
        {
            try
            {
                var ProcedureName = "USP_EMP_MARK_ENTRY_PROC";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ACTION", "B");
                param.Add("@PMSG_OUT", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);
                var res = await Connection.QueryAsync<TechnologyMasterModel>(ProcedureName, param, commandType: CommandType.StoredProcedure);
                return res.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<List<EmployeeMasterDTO>> FillEmployeeList(BatchAllocateDTOModel obj)
        {
            try
            {
                var ProcedureName = "USP_EMP_MARK_ENTRY_PROC";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ACTION", "C");
                param.Add("@BATCH_ID", obj.BATCH_ID);
                param.Add("@TECHNOLOGY_ID", obj.TECHNOLOGY_ID);
                param.Add("@PMSG_OUT", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);
                var res = await Connection.QueryAsync<EmployeeMasterDTO>(ProcedureName, param, commandType: CommandType.StoredProcedure);
                return res.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> InsertMarkAssesment(AssementMarkModelDTO objglobal)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@ACTION", "D");
                param.Add("@EMPLOYEE_ID", objglobal.EMP_ID);
                param.Add("@MARK", objglobal.EMP_MARK);
                param.Add("@PMSG_OUT", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);
                await  Connection.ExecuteAsync("USP_EMP_MARK_ENTRY_PROC", param, commandType: CommandType.StoredProcedure);
                int result = Convert.ToInt32(param.Get<string>("@PMSG_OUT"));
                return  result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<AssesmentMarkDetails>> EmployeeAssesmentMarkDetails(BatchMasterModel objBatch)
        {
            try
            {
                var ProcedureName = "USP_EMP_MARK_ENTRY_PROC";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ACTION", "E");
                param.Add("@BATCH_ID", objBatch.BATCH_ID);
                param.Add("@PMSG_OUT", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);
                var res = await Connection.QueryAsync<AssesmentMarkDetails>(ProcedureName, param, commandType: CommandType.StoredProcedure);
                return res.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
