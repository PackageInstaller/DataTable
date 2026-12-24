public class UnityAnrException : Exception
{
	internal UnityAnrException()
	{
	}

	internal UnityAnrException(string message)
		: base(message)
	{
	}

	internal UnityAnrException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
