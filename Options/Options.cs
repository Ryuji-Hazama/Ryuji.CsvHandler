namespace Ryuji.CsvHandler.Options;

/// <summary>
/// Represents a delimiter used in CSV files.
/// </summary>
public class Delimiter
{
    private Delimiter(string value) { Value = value; }
    /// <summary>
    /// Gets the string representation of the delimiter.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Gets the delimiter as a comma.
    /// </summary>
    public static Delimiter Comma { get { return new Delimiter(","); } }
    /// <summary>
    /// Gets the delimiter as a tab.
    /// </summary>
    public static Delimiter Tab { get { return new Delimiter("\t"); } }
    /// <summary>
    /// Gets the delimiter as a semicolon.
    /// </summary>
    public static Delimiter Semicolon { get { return new Delimiter(";"); } }
    /// <summary>
    /// Gets the delimiter as a pipe.
    /// </summary>
    public static Delimiter Pipe { get { return new Delimiter("|"); } }
}

/// <summary>
/// Represents a newline character sequence used in CSV files.
/// </summary>
public class NewLine
{
    private NewLine(string value) { Value = value; }
    /// <summary>
    /// Gets the string representation of the newline character sequence.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Gets the newline character as "CRLF".
    /// </summary>
    public static NewLine CRLF { get { return new NewLine("\r\n"); } }
    /// <summary>
    /// Gets the newline character as "LF".
    /// </summary>
    public static NewLine LF { get { return new NewLine("\n"); } }
    /// <summary>
    /// Gets the newline character as "CR".
    /// </summary>
    public static NewLine CR { get { return new NewLine("\r"); } }
}

/// <summary>
/// Represents the mode in which data is written to a CSV file.
/// </summary>
public enum WriteMode
{
    /// <summary>
    /// Overwrites the existing content of the CSV file.
    /// </summary>
    Overwrite,
    /// <summary>
    /// Appends data to the existing content of the CSV file.
    /// </summary>
    Append
}