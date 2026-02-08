namespace PR6_WebApplication
{
        public class Program
        {
                public static void Main(string[] args)
                {
                        var builder = WebApplication.CreateBuilder(args);

                        builder.Services.AddControllers();
                        builder.Services.AddSwaggerGen();

                        var app = builder.Build();
                        app.MapControllers();
                        app.UseSwagger();
                        app.UseSwaggerUI();
                        app.MapGet("/", () => "Hello World!");
                        app.MapGet("/get", () => "I am GET EndPoint!");
                        app.MapPost("/post", (string name) => $"I am POST EndPoint! Hello {name}!");
                        app.MapPut("/put", (string subject) => $"I am PUT EndPoint! I will update or create {subject} subject!");
                        app.MapDelete("/delete", (int id) => $"I am DELETE EndPoint! Delete entity with ID = {id}");
                        app.Run();
                }
        }
}