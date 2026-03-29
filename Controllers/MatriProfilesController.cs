using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MatriProfileService.Data;
using MatriProfileService.Entities;
using MatriProfileService.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace MatriProfileService.Controllers
    {
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MatriProfilesController : ControllerBase
        {
        private readonly MatriProfileDbContext dbContext;
        public MatriProfilesController(MatriProfileDbContext dbContext)
            {
            this.dbContext = dbContext;
            }
   
        [HttpPost]
        [Consumes("application/json")]
        public async Task<ActionResult<MatriProfileResponse>> CreateProfile(CreateMatriProfileRequest request)
            {
            var profile = new MatriProfile
                {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Age = request.Age,
                Gender= request.Gender,
                Location = request.Location,
                };

            dbContext.Profiles.Add(profile);
            await dbContext.SaveChangesAsync();
            var response = MatriProfileResponse.FromEntity(profile);
            return Ok(response);
            // return CreatedAtAction(nameof(GetProfileById), new { id = response.Id }, response);
            }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MatriProfileResponse>> GetProfileById(Guid id)
            {
            var profile = await dbContext.Profiles.FindAsync(id);
            if (profile == null)
                {
                return NotFound();
                }
            var response = MatriProfileResponse.FromEntity(profile);
            return Ok(response);
            }
        }
    
    
    }
