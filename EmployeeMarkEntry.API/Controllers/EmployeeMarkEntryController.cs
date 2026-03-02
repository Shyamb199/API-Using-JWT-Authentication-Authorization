using EmployeeMarkEntry.Model.DTO;
using EmployeeMarkEntry.Model.Model;
using EmployeeMarkEntry.Model.Responses;
using EmployeeMarkEntry.Repository.Repository;
using EmployeeMarkEntryModel.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMarkEntry.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMarkEntryController : ControllerBase
    {
        private readonly IEmployeeMarkEntryRepository _EmpMarkEntity;
        public EmployeeMarkEntryController(IEmployeeMarkEntryRepository EmpMarkEntity)
        {
            _EmpMarkEntity = EmpMarkEntity;
        }

        [Authorize]
        [HttpGet("GetAllBatchList")]
        public async Task<ActionResult<ApiResponse<List<BatchMasterModel>>>> GetAllBatchList()
        {
            try
            {
                List<BatchMasterModel> batchList = new List<BatchMasterModel>();
                batchList = await _EmpMarkEntity.FillBatchList();

                return Ok(new ApiResponse<List<BatchMasterModel>>
                {
                    Status = 200,
                    Message = "Batch list fetched successfully",
                    Data = batchList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<BatchMasterModel>>
                {
                    Status = 202,
                    Message = ex.ToString(),
                    Data = null
                });
            }
        }

        [Authorize]
        [HttpGet("GetAllTechnologyList")]
        public async Task<ActionResult<ApiResponse<List<TechnologyMasterModel>>>> GetAllTechnologyList()
        {
            try
            {
                List<TechnologyMasterModel> technologyList = new List<TechnologyMasterModel>();
                technologyList = await _EmpMarkEntity.FillTechnologyList();

                return Ok(new ApiResponse<List<TechnologyMasterModel>>
                {
                    Status = 200,
                    Message = "Technology list fetched successfully",
                    Data = technologyList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<TechnologyMasterModel>>
                {
                    Status = 202,
                    Message = ex.ToString(),
                    Data = null
                });
            }
        }

        [Authorize]
        [HttpPost("GetAllEmployeeList")]
        public async Task<ActionResult<ApiResponse<List<EmployeeMasterModel>>>> GetAllEmployeeList(BatchAllocateDTOModel obj)
        {
            try
            {
                List<EmployeeMasterDTO> empList = new List<EmployeeMasterDTO>();
                empList = await _EmpMarkEntity.FillEmployeeList(obj);

                return Ok(new ApiResponse<List<EmployeeMasterDTO>>
                {
                    Status = 200,
                    Message = "Employee list fetched successfully",
                    Data = empList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<EmployeeMasterDTO>>
                {
                    Status = 202,
                    Message = ex.ToString(),
                    Data = null
                });
            }
        }

        [Authorize]
        [HttpPost("InsertMarkEntryForEmployee")]
        public async Task<ActionResult<ApiResponse<int>>> InsertMarkEntryForEmployee(AssementMarkModelDTO objmark)
        {
            int retVal = 0;
            try
            {
                retVal = await _EmpMarkEntity.InsertMarkAssesment(objmark);

                return Ok(new ApiResponse<int>
                {
                    Status = 200,
                    Message = "Data Save Sucessfully.",
                    Data = retVal
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<int>
                {
                    Status = 202,
                    Message = ex.ToString(),
                    Data = retVal
                });
            }
        }

        [Authorize]
        [HttpPost("GetAllEmployeeAssesmentMarkDeatils")]
        public async Task<ActionResult<ApiResponse<List<AssesmentMarkDetails>>>> GetAllEmployeeAssesmentMarkDeatils(BatchMasterModel obj)
        {
            try
            {
                List<AssesmentMarkDetails> empList = new List<AssesmentMarkDetails>();
                empList = await _EmpMarkEntity.EmployeeAssesmentMarkDetails(obj);

                return Ok(new ApiResponse<List<AssesmentMarkDetails>>
                {
                    Status = 200,
                    Message = "Employee mark list fetched successfully",
                    Data = empList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<AssesmentMarkDetails>>
                {
                    Status = 202,
                    Message = ex.ToString(),
                    Data = null
                });
            }
        }
    }
}
