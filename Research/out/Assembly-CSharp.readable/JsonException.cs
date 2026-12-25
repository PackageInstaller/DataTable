using System;

public class JsonException : ApplicationException
{
	public JsonException()
	{
	}

	internal JsonException(ParserToken p1)
		: base($"Invalid token '{p1}' in input string")
	{
	}

	internal JsonException(ParserToken p1, Exception p2)
		: base($"Invalid token '{p1}' in input string", p2)
	{
	}

	internal JsonException(int p1)
		: base($"Invalid character '{(char)p1}' in input string")
	{
	}

	internal JsonException(int p1, Exception p2)
		: base($"Invalid character '{(char)p1}' in input string", p2)
	{
	}

	public JsonException(string p1)
		: base(p1)
	{
	}

	public JsonException(string p1, Exception p2)
		: base(p1, p2)
	{
	}
}
