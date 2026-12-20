using System.Text.RegularExpressions;

namespace Usenet.Extensions;

/// <summary>
/// String extension methods.
/// </summary>
internal static partial class StringExtensions
{
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    /// <summary>
    /// Converts a string safely to an integer. If the string does not represent a valid integer the result is null.
    /// </summary>
    /// <param name="str">The string to convert.</param>
    /// <returns>The integer value obtained from the string or null if the string does not represent a valid integer.</returns>
    public static int? ToIntSafe(this string? str) =>
        str != null && int.TryParse(str, out var value) ? value : null;

    /// <summary>
    /// Removes all whitespace from a string.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string Pack(this string source) =>
        WhitespaceRegex().Replace(source, string.Empty);

#if !NET11_0_OR_GREATER
    /// <summary>
    /// Determines whether this string instance starts with the specified character when compared
    /// using the specified comparison option.
    /// Polyfill for the .NET 11 overload; delete once net8.0 and net10.0 are no longer targeted.
    /// </summary>
    /// <param name="source">The string to check.</param>
    /// <param name="value">The character to compare.</param>
    /// <param name="comparisonType">One of the enumeration values that determines how this string and <paramref name="value"/> are compared.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> matches the beginning of this string; otherwise, <see langword="false"/>.</returns>
    public static bool StartsWith(
        this string source,
        char value,
        StringComparison comparisonType
    ) => source.AsSpan().StartsWith(new ReadOnlySpan<char>(in value), comparisonType);
#endif
}
