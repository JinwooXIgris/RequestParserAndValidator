using System.Text;

namespace RequestParserAndValidator.Services;

public static class ErrorLogger
{
	private const string LogFile = "errors.log";

	public static void LogError(string rawInput, Exception ex)
	{
		var sb = new StringBuilder();
		sb.Append('[')
		  .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
		  .Append("] Input: \"")
		  .Append(rawInput)
		  .Append("\" | ")
		  .Append(ex.GetType().Name)
		  .Append(": ")
		  .Append(ex.Message);

		try
		{
			using var writer = new StreamWriter(LogFile, append: true);
			writer.WriteLine(sb.ToString());
		}
		catch (Exception ioEx) when (ioEx is IOException or UnauthorizedAccessException)
		{
			// Logging must never crash request processing.
			Console.Error.WriteLine($"Failed to write log: {ioEx.Message}");
		}
	}
}
