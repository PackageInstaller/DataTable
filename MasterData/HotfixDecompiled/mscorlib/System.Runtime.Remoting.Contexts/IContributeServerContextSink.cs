namespace System.Runtime.Remoting.Contexts
{
	[ComVisible(true)]
	public interface IContributeServerContextSink
	{
		IMessageSink GetServerContextSink(IMessageSink nextSink);
	}
}
