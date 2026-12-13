using System;

namespace MiniXml;

internal class MiniXmlParserException : SystemException
{
	private int line;

	private int column;

	public int Line => line;

	public int Column => column;

	public MiniXmlParserException(string _1, int _1, int _1)
		: base($"{_1}. At ({_1},{_1})")
	{
		line = _1;
		column = _1;
	}
}
