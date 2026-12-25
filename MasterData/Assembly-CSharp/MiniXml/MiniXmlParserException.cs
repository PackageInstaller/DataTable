using System;

namespace MiniXml;

internal class MiniXmlParserException : SystemException
{
	private int line;

	private int column;

	public int Line => line;

	public int Column => column;

	public MiniXmlParserException(string p1, int p2, int p3)
		: base($"{p1}. At ({p2},{p3})")
	{
		line = p2;
		column = p3;
	}
}
