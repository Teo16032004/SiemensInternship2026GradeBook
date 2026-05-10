# Code Review: SOLID Principles & Fixes

Hey there! 👋 While reviewing the codebase, I noticed a few areas where the initial design drifted away from SOLID principles, as well as an issue that would actually cause the app to crash at runtime. Here’s a breakdown of what I found, why it was problematic, and how I fixed it.

---

### 1. Dependency Inversion Principle (DIP) & Missing DI Registration
**Where it happened:** `Program.cs` and `ItemController.cs` (now `GradesController.cs`)
**The issue:** The controller correctly requested an `IItemReader` through its constructor (which is the right way to do Dependency Injection!). However, `ItemRepository` was never actually registered in the DI container in `Program.cs`. Because of this, the app would throw a runtime exception whenever you tried to hit an endpoint, as it didn't know how to resolve the dependency.
**The fix:** I added `builder.Services.AddScoped<IGradeRepository, GradeRepository>();` in `Program.cs` so the framework knows exactly what to inject when a class asks for the interface.

---

### 2. Single Responsibility Principle (SRP)
**Where it happened:** `ItemController.cs` (now `GradesController.cs`), specifically inside the `GetAll` method.
**The issue:** The controller was doing way too much heavy lifting. Instead of just handling the HTTP request and returning a response, it was calculating the total count and the average value of the grades. Controllers should be lean and delegate business logic to other layers. If we ever wanted to reuse that calculation logic elsewhere, or change how the average is calculated, we’d have to modify the controller directly.
**The fix:** I introduced a dedicated Service Layer (`IGradeService` and `GradeService`). I moved all the statistics calculations out of the controller and into the `GradeService`. Now, the controller just asks the service for the data and returns it, keeping its single responsibility intact.

---

### 3. Open/Closed Principle (OCP) & Dependency Inversion Principle (DIP)
**Where it happened:** `ItemController.cs` (now `GradesController.cs`), around lines 20, 28, 45, 49, and 56.
**The issue:** The controller was using `Console.WriteLine()` directly to log messages. This tightly coupled the code to the console output. If we decided later that we wanted to log to a file, a database, or Application Insights, we would have had to crack open the controller and modify the code in multiple places—violating the Open/Closed Principle.
**The fix:** I replaced the hardcoded `Console.WriteLine()` calls with Microsoft's built-in `ILogger<GradesController>`. By injecting the logger through the constructor, the controller no longer cares *how* or *where* the logs are written. It just logs the message, and the logging provider handles the rest!

---

### 4. Meaningful Naming (Bonus Clean Code Fix)
**Where it happened:** Across the entire project.
**The issue:** The domain entities were named very generically: `Item`, `ItemController`, `IItemReader`, and `ItemRepository`. Since this is a "GradeBook" application, using the word "Item" doesn't clearly communicate the intent or the domain of the code. 
**The fix:** I renamed the classes and files to accurately reflect the business domain. `Item` became `Grade`, `ItemController` became `GradesController`, and the repository became `GradeRepository`. This makes the code much more intuitive to read and maintain!
