using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.DataBind;
using WebApplication3.Model;

namespace WebApplication3.Controllers
{
    //[Route("api/{Controllers}")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly binddata _context;

        public ProductController(binddata context)
        {
            _context = context;

        }

        [HttpGet]
        [Route("api/getempdatashow")]
        public async Task<ActionResult<IEnumerable<employeedata>>> getempdatashow()
        {
            var empdata = await _context.employeedata.ToListAsync();

            if (empdata == null || !empdata.Any())
            {
                return Ok(new reposeapi<List<employeedata>>
                {
                    success = false,
                    Data = empdata,
                    Message = "No Data found"


                });

            }
            else
            {
                return Ok(new reposeapi<List<employeedata>>
                {
                    success = true,
                    Data = empdata,
                    Message = "data fetched successfully"


                });

            }



        }

        [HttpGet("{Name}/{Dept}")]
        [Route("api/showdata_emp/{Name}/{Dept}")]
        public async Task<IActionResult> showdata_emp(string Name, string Dept)
        {
            string strname = "", strdept ="";
            if (Name=="-")
            {
                strname = "";

            }
            else
            {
                strname = Name;

            }
            if (Dept=="-")
            {
                strdept = "";

            }
            else
            {
                strdept = Dept;
            }
            var result = await _context.bindempdatasp.FromSqlRaw("EXEC  sp_empdata @empname='"+ strname + "', @dpt='"+ strdept + "'").ToListAsync();
            if (result == null || !result.Any())
            {
                return Ok(new reposeapi<List<bindempdatasp>>
                {
                    success = false,
                    Data = result,
                    Message = "No Data found"

                });

            }
            else
            {
                return Ok(new reposeapi<List<bindempdatasp>>
                {
                    success = true,
                    Data = result,
                    Message = "data fetched successfully"

                });
            }

        }
    }

    
}
