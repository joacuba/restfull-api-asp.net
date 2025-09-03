using Acme.Hello.Platform.Generic.Domain.Model.Entities;
using Acme.Hello.Platform.Generic.Interfaces.REST.Resources;

namespace Acme.Hello.Platform.Generic.Interfaces.REST.Assemblers;

/// <summary>
/// Assembler to convert a Developer entity to a GreetDeveloperResponse
/// </summary>
/// <remarks>
/// This assembler provides a method to transform a Developer entity into a GreetDeveloperResponse object.
/// It handles null or invalid entities by returning a default greeting message.
/// </remarks>
public static class GreetDeveloperResponseAssembler
{
    /// <summary>
    /// Converts a Developer entity to a GreetDeveloperResponse.
    /// </summary>
    /// <remarks>
    /// If the entity is null or has any empty names, the method returns a response with a default greeting message.
    /// Otherwise, it creates a response with the developer's ID, full name, and a personalized greeting message.
    /// </remarks>
    /// <param name="entity">The Developer entity to convert</param>
    /// <returns>A GreetDeveloperResponse object</returns>
    public static GreetDeveloperResponse ToResponseFromEntity(Developer? entity)
    {
        if (entity == null || entity.IsAnyNameEmpty())
            return new GreetDeveloperResponse("Welcome Anonymous APS.NET Developer!");
        return new GreetDeveloperResponse(entity.Id, entity.GetFullName(), $"Congrats {entity.GetFullName()}! You are an ASP.NET Developer!");
    }
}