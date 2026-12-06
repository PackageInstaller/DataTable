using System;
using System.Diagnostics;

namespace StringToLambda;

[Serializable]
[DebuggerStepThrough]
public class ParseUnfindTypeException : Exception
{
	public ParseUnfindTypeException(string GIDBNECCLLE, int EGCCJBLELJD)
		: base($"{EGCCJBLELJD} in the vicinity of the type \"{GIDBNECCLLE}\" not found")
	{
	}
}
