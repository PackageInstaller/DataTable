using System;

public class JsonException : ApplicationException
{
	public JsonException()
	{
	}

	internal JsonException(ParserToken _1)
		: base($"Invalid token '{_1}' in input string")
	{
	}

	internal JsonException(ParserToken _1, Exception _1)
		: base($"Invalid token '{_1}' in input string", _1)
	{
	}

	internal JsonException(int _1)
		: base($"Invalid character '{(char)_1}' in input string")
	{
	}

	internal JsonException(int _1, Exception _1)
		: base($"Invalid character '{(char)_1}' in input string", _1)
	{
	}

	public JsonException(string _1)
		: base(_1)
	{
	}

	public JsonException(string _1, Exception _1)
		: base(_1, _1)
	{
	}
}
