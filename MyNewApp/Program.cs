var builder = WebApplication.CreateBuilder(args); // Provides APIs for configuring the application host

// Once the host is configured, code here can build our web application

var app = builder.Build();
/*
* Configures the request response pipeline behind the scene
* Allows users to configure route handlers in their application, and 
* Exposes a run method that can be called in the HTTP server and initiate our HTTP request processing pipeline.
*/

app.MapGet("/", () => "Hello World!");
/*
* MapGet: GET is an HTTP Method or verb that indicates the client is requesting or wanting to get infromation from a server
* "/": route pattern executes the logic implemented in the handler
* () => "Hello World!": handler
*/


app.Run();
