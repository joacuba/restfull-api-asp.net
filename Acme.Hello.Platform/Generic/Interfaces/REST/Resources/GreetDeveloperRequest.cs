namespace Acme.Hello.Platform.Generic.Interfaces.REST.Resources;

/// <summary>
/// Represents a request to greet a developer with optional first and last name
/// </summary>
/// <remarks>
/// This request is used to greet a developer. If both names are provided, the greeting will include the full name.
/// The names are optional and can be null
/// </remarks>
/// <param name="FirstName">The first name of the developer (optional)</param>
/// <param name="LastName">The last name of the developer (optional)</param>
public record GreetDeveloperRequest(string? FirstName, string? LastName);