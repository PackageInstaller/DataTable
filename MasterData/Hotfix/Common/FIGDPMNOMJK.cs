using System;
using System.Diagnostics;

[DebuggerStepThrough]
public class FIGDPMNOMJK : Exception
{
	public FIGDPMNOMJK()
		: base("syntax error!")
	{
	}
}
