var builder = WebApplication.CreateBuilder(args);                // "var" tells C# to automatically figure out the type of "builder" 
                                                                 // builder is a variable name 
                                                                 // WebApplication.CreateBuilder(args) is a method that creates a new instance of WebApplication Builder class   // This prepares everything needed to build the web application 


// Allow CORS for React
builder.Services.AddCors(options =>                             // "Services" - the place where you register features the app needs   |Example features are CORS, Authentication, Database, Logging
                                                                // AddCors - method to add CORS services to the application . CORS is a security feature that allows or restricts resources on a web page to be requested from another domain outside the domain from which the resource originated.



{
    options.AddPolicy("AllowAll",                 // "AllowAll" is just a name for the CORS policy 
        policy => policy.AllowAnyOrigin()         //policy is a function that means "for this policy, do the following"    // AlloAny Origin means allow requests from any domain/websites  ex: localhost:3000, localhost:4200, mywebsite.com etc
                        .AllowAnyMethod()        // Allow any HTTP methods (ET, POST, DELETE, PUT)
                        .AllowAnyHeader());       //Allow any headers in the request , Needeed for real API calls
});

var app = builder.Build();   //Build the web app using the configuration set in the builder. Finish setting up the app and make it ready to run 

app.UseCors("AllowAll");     //enable CORS using the "AllowAll" policy defined earlier "AllowAll is trhe name of the policy we defined above. UseCors() must come before endpoint mappings to ensure CORS headers are included in



// Simple API endpoint
app.MapGet("/api/hello", () =>                                   // MapGet - method to define a GET endpoint at the specified route "/api/hello"         // () =>A function that runs when this API is called () = no input parameters

    Results.Ok(new { message = "Hello from .NET API!" })         // Results.Ok() - creates a successful HTTP response (status code 200) with the provided data (in this case, a JSON object with a message property)
);                                                               // Simply when someone calls /api/hello, they get back a message "Hello from .NET API!"



app.MapGet("/api/users", () =>                  // Define another GET endpoint at "/api/users"
    Results.Ok(new[]                            // new[] - create an array of objects to return as the response 
    {                                           // new{ id = 1, name = "Alice" }, - create an object with id and name propertiesto represent a user
        new { id = 1, name = "Alice" },
        new { id = 2, name = "Bob" }
    })
);


app.Run();           // Start the web appliaction and listen for incoming HTTP requests the responses sent back to clients 
