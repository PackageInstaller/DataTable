namespace VGame.Model.Network
{
	public class DirSession : Entity, IAwake
	{
		public Action<GCloudConnection> DirDisConnectHandler;

		public GCloudConnection _dirconn;

		public bool IsConnOK
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((GCloudConnection)(_dirconn)).IsConnected;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((_dirconn == null) ? 0 : 2);
				}
			}
		}

		public bool IsConnecting
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((GCloudConnection)(_dirconn)).IsConnecting;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((_dirconn != null) ? 2 : 0);
				}
			}
		}
	}
}
