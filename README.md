What distinguishes OnInitializedAsync from OnParametersSetAsync?
Answer: OnInitializedAsync runs only a single time at the beginning of a component's life.
In contrast, OnParametersSetAsync is invoked whenever the component's route parameters or the variables passed down from a parent change.

What is the reason for placing DOM-interacting code inside OnAfterRenderAsync?
Answer: During the early stages of the component lifecycle, the HTML elements have not been generated yet.
They are only physically present and available for manipulation in the Document Object Model after the initial rendering phase is complete.

What are the risks of using a Singleton state in a Blazor Server app?
Answer: Because Singleton services live for the lifetime of the host application, their memory is shared globally.
This can accidentally expose one user's private session state or data to all other concurrently connected users.

What are the benefits of using a Typed Client over injecting HttpClient directly into components?
Answer: It encapsulates API logic such as endpoint URLs, request headers, and data serialization into a single, easily testable class.
This prevents scattered, duplicated code across your UI components.

How does a NavLink component differ from a standard HTML anchor tag?
Answer: NavLink monitors the application's current URL and automatically adds an active CSS class to itself when its destination matches the user's current route,
making it easier to style active menu items.

What is the purpose of a RenderFragment?
Answer: It allows you to inject custom chunks of HTML or UI logic into child components, which is essential for creating flexible,
reusable wrapper components or templates.

In what scenarios should you use JavaScript Interop versus native Blazor C#?
Answer: JS Interop is necessary for calling native browser APIs like local storage, geolocation, or the clipboard that Blazor does not natively support.
However, standard DOM updates and UI interactions should be handled purely through Blazor's C# binding system.

What is the function of an ErrorBoundary, and what is its limitation?
Answer: An ErrorBoundary catches unhandled exceptions in its child components, preventing a single UI crash from taking down the whole application page.
However, it is meant for unexpected rendering crashes, not as a substitute for proper data validation and standard error handling in your business logic.
