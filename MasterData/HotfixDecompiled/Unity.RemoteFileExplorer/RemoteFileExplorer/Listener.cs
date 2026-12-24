namespace RemoteFileExplorer
{
	public class Listener : TcpListener
	{
		public bool IsListening => Active;

		public Listener(IPAddress localaddr, int port)
			: base(localaddr, port)
		{
		}
	}
}
