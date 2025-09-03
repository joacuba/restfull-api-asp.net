namespace Acme.Hello.Platform.Generic.Domain.Model.Entities;

/// <summary>
/// Represent a developer with first and last name
/// </summary>
/// <remarks>
/// This 
/// </remarks>
public class Developer
{
    public Guid Id { get; } = Guid.NewGuid();
    public string FirstName { get; }
    
    public string LastName { get; }

    /// <summary>
    ///  Initializes a new isntance of the <see cref="Developer"/> classs.
    ///  In case of null or whitespace, the names are set to empty strings
    /// </summary>
    /// <param name="firstName">The first name of the developer.</param>
    /// <param name="lastName">The last name of the developer</param>
    public Developer(string firstName, string lastName)
    {
        FirstName = string.IsNullOrWhiteSpace(firstName) ? "" : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? "" : firstName.Trim();
    }
    
    /// <summary>
    /// Gets the full name of the developer by concatenaiting the first and last name
    /// </summary>
    /// <returns>A string with the format "FisrtName LastName"</returns>
    public string GetFullName() => $"{FirstName} {LastName}".Trim();
    
    /// <summary>
    /// Checks if the FirstName or LastName are empty
    /// </summary>
    /// <returns>A bool</returns>
    public bool IsAnyNameEmpty() => string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName);
}