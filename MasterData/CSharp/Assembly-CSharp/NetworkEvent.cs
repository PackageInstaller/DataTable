using System;

public struct NetworkEvent(object sender, int result, string msg, Action<object, int, string> handler)
{
	public object sender = sender;

	public int result = result;

	public string msg = msg;

	public Action<object, int, string> handler = handler;
}
