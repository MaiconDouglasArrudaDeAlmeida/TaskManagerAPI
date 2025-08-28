using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Models; // Não se esqueça de importar nosso modelo!

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Configurar ambiente", Description = "Instalar .NET SDK, VS 2022, etc.", IsCompleted = true },
            new TaskItem { Id = 2, Title = "Criar projeto Web API", Description = "Gerar o template inicial do projeto.", IsCompleted = false },
            new TaskItem { Id = 3, Title = "Implementar o primeiro endpoint", Description = "Criar o método GET para listar todas as tarefas.", IsCompleted = false }
        };

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasks()
        {
            return Ok(_tasks);
        }
    }
}
    
