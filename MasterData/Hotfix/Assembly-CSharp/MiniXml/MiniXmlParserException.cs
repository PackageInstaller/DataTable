using System;

namespace MiniXml;

internal class MiniXmlParserException : SystemException
{
	private int line;

	private int column;

	public int Line => line;

	public int Column => column;

	public MiniXmlParserException(string msg, int line, int column)
		: base($"{msg}. At ({line},{column})")
	{
		this.line = line;
		this.column = column;
	}
}
