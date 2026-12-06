namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(/*Could not decode attribute arguments.*/)]
internal sealed class RequiresUnreferencedCodeAttribute : Attribute
{
	public string Message { get; }

	public string Url { get; set; }

	public RequiresUnreferencedCodeAttribute(string message)
	{
		Message = message;
	}
}
