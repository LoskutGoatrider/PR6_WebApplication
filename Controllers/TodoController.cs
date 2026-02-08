using Microsoft.AspNetCore.Mvc;
using PR6_WebApplication.Dto;
using PR6_WebApplication.Util;
using static System.Net.Mime.MediaTypeNames;

namespace PR6_WebApplication.Controllers
{
        [ApiController]
        [Route("[controller]")]
        public class TodoController : Controller
        {
                [HttpGet]
                public List<TodoItem> GetAllTasks()
                {
                        return TodoList.tasks;
                }

                [HttpGet("{id:long}")]
                public ActionResult<TodoItem> GetTaskById(long id)
                {
                        var task = TodoList.tasks.FirstOrDefault(i => i.Id == id);

                        if (task == null)
                        {
                                return NotFound($"Task with ID = {id} not found");
                        }

                        return task;
                }

                [HttpPost("add")]
                public TodoItem CreateNewTask([FromQuery] string text, [FromQuery] string status)
                {
                        TodoItem item = new TodoItem();

                        item.Id = TodoList.idForNewItem;
                        item.Text = text;
                        item.Status = status;

                        TodoList.tasks.Add(item);
                        TodoList.idForNewItem++;

                        return item;
                }

                [HttpPut("update/{id:long}")]
                public ActionResult<TodoItem> UpdateNewTask(long id, [FromQuery] string status)
                {
                        var task = TodoList.tasks.FirstOrDefault(i => i.Id == id);

                        if (task == null)
                        {
                                TodoItem itemToCreate = new TodoItem();
                                itemToCreate.Id = TodoList.idForNewItem;
                                itemToCreate.Text = "";
                                itemToCreate.Status = status;

                                TodoList.tasks.Add(itemToCreate);
                                TodoList.idForNewItem++;

                                return itemToCreate;
                        }
                        else
                        {
                                task.Status = status;
                                return task;
                        }
                }

                [HttpDelete("delete/{id:long}")]
                public ActionResult<bool> DeleteTask(long id)
                {
                        var taskToDelete = TodoList.tasks.Find(task => task.Id == id);

                        if (taskToDelete == null)
                        {
                                return NotFound($"Task with ID = {id} not found");
                        }
                        else
                        {
                                bool isRemoved = TodoList.tasks.Remove(taskToDelete);

                                if (isRemoved)
                                {
                                        return Ok(true);
                                }
                                else
                                {
                                        return StatusCode(500, "Failed to delete task");
                                }
                        }
                }
        }
}