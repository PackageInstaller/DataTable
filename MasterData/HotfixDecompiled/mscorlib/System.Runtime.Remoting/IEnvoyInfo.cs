namespace System.Runtime.Remoting
{
	[ComVisible(true)]
	public interface IEnvoyInfo
	{
		IMessageSink EnvoySinks { get; }
	}
}
