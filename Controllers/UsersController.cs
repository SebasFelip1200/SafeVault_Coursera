using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Text.Encodings.Web;
using System.Collections.Generic;

namespace SafeVault.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // ✅ Simulación de datos
        private static List<string> users = new List<string>();

        // ✅ Conexión (ejemplo)
        private string connectionString = "Data Source=.;Initial Catalog=TestDB;Integrated Security=True";

        [HttpPost]
        public IActionResult CreateUser(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest("Datos inválidos");
            }

            // ✅ Prevención XSS
            var safeName = HtmlEncoder.Default.Encode(userName);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var command = new SqlCommand(
                    "INSERT INTO Users (Name) VALUES (@Name)", connection);

                command.Parameters.AddWithValue("@Name", safeName);
                command.ExecuteNonQuery();
            }

            users.Add(safeName);

            return Ok("Usuario creado");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(users);
        }
    }
}