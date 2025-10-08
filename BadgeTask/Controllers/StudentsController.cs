using BadgeTask.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BadgeTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var param = new SqlParameter("@Action", "GETALL_STUDENTS");
            var result = _context.Students.FromSqlRaw("EXEC StudentsCrud @Action", param).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@Action","GETBYID_STUDENTS"),
                new SqlParameter("@Id",id)
            };
            var result=_context.Students.FromSqlRaw("EXEC StudentsCrud @Action, @Id", parameters).ToList();
            return Ok(result.FirstOrDefault());
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            var parameters = new[]
            {
                new SqlParameter("@Action", "INSERT"),
                new SqlParameter("@Name", student.Name),
                new SqlParameter("@Age", student.Age),
                new SqlParameter("@City", student.City),
                new SqlParameter("@Email", student.Email),
                new SqlParameter("@Course", student.Course)
            };

            _context.Database.ExecuteSqlRaw("EXEC StudentsCrud @Action, NULL, @Name, @Age, @City, @Email, @Course", parameters);
            return Ok("Added Student");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var parameters = new[]
            {
                new SqlParameter("@Action", "UPDATE"),
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", student.Name),
                new SqlParameter("@Age", student.Age),
                new SqlParameter("@City", student.City),
                new SqlParameter("@Email", student.Email),
                new SqlParameter("@Course", student.Course)
            };

            _context.Database.ExecuteSqlRaw("EXEC StudentsCrud @Action, @Id, @Name, @Age, @City, @Email, @Course", parameters);
            return Ok(" Updated student");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@Id", id)
            };

            _context.Database.ExecuteSqlRaw("EXEC StudentsCrud @Action, @Id", parameters);
            return Ok("Deleted student");
        }
    }
}
