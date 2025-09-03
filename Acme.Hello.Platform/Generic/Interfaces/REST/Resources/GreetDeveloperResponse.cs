namespace Acme.Hello.Platform.Generic.Interfaces.REST.Resources;

/// <summary>
/// Represents a response from greeting a developer, including their ID, full name, and a greeting message.
/// </summary>
/// <remarks>
/// This response is returned after processing a greeting request. It includes the developer's ID and full name if available,
/// along with a personalized greeting message. If the developer's information is not provided, the ID and full name will be null.
/// </remarks>
/// <param name="Id">The unique identifier of the developer (optional)</param>
/// <param name="FullName">The full name of the developer (optional)</param>
/// <param name="Message">The greeting message</param>
public record GreetDeveloperResponse(Guid? Id, string? FullName, string Message)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GreetDeveloperResponse"/> class with only a message.
    /// The Id and FullName properties are set to null.
    /// </summary>
    /// <remarks>
    /// This constructor is useful when the developer's information is not available or not needed.
    /// </remarks>
    /// <param name="message">The greeting message</param>
    public GreetDeveloperResponse(string message) : this(null, null, message){}
}