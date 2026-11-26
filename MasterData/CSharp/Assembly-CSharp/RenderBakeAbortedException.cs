using System;

public sealed class RenderBakeAbortedException : Exception
{
	public RenderBakeAbortedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public RenderBakeAbortedException(string message)
		: base(message)
	{
	}
}
