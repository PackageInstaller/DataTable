public static class TCPConfig
{
	public static string NET_SERVER_IP_ADDR { get; private set; } = "192.168.18.203";

	public static ushort NET_SERVER_PORT { get; private set; } = 22;

	public static void SetIPPort(string ip, ushort port)
	{
		NET_SERVER_IP_ADDR = ip;
		NET_SERVER_PORT = port;
	}

	public static void SetIPPort(string ip, string port)
	{
		NET_SERVER_IP_ADDR = ip;
		NET_SERVER_PORT = ushort.Parse(port);
	}
}
