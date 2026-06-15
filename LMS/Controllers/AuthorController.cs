using LMS.Common;
using LMS.Models;
using LMS.Services.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [Route("api/authors")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _service;

        public AuthorController(IAuthorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
             return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
              var result = await _service.GetByIdAsync(id);

                if (!result.Success)
                    return NotFound(result);

                return Ok(result);
         }
           
   
        [HttpPost]
        public async Task<IActionResult> Create(Author author)
        {
              var result = await _service.CreateAsync(author);

              if (!result.Success)
                   return BadRequest(result);

               return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Author author)
        {
             var result = await _service.UpdateAsync(id, author);

                if (!result.Success)
                    return NotFound(result);

                return Ok(result);
           
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
              var result = await _service.DeleteAsync(id);

                if (!result.Success)
                    return NotFound(result);

                return Ok(result);
        }

    }
}
