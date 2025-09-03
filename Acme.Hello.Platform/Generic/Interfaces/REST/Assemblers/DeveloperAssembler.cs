using Acme.Hello.Platform.Generic.Domain.Model.Entities;
using Acme.Hello.Platform.Generic.Interfaces.REST.Resources;

namespace Acme.Hello.Platform.Generic.Interfaces.REST.Assemblers;

/// <summary>
/// Assembler to convert a GreetDeveloperRequest to a Developer entity
/// </summary>
/// <remarks>
/// This assembler provides a method to transform a GreetDeveloperRequest object into a Developer entity.
/// It handles null or invalid requests by returning null.
/// </remarks>
public static class DeveloperAssembler
{
    /// <summary>
    /// Converts a GreetDeveloperRequest to a Developer entity.
    /// </summary>
    /// <remarks>
    /// If the request is null or both names are null or whitespace, the method returns null.
    /// Otherwise, it creates a new Developer entity with the provided names.
    /// </remarks>
    /// <param name="request">The GreetDeveloperRequest to convert</param>
    /// <returns>A Developer entity or null if the request is invalid</returns>
    public static Developer? ToEntityFromRequest(GreetDeveloperRequest? request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.FirstName)
            || string.IsNullOrWhiteSpace(request.LastName))
        {
            return null;
        }
        return new Developer(request.FirstName, request.LastName);
    }
}