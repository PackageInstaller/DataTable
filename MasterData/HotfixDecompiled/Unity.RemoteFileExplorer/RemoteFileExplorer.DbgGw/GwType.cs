namespace RemoteFileExplorer.DbgGw
{
	public static class GwType
	{
		public const ushort HELLO = 1;

		public const ushort AUTH = 2;

		public const ushort AUTH_OK = 3;

		public const ushort CLOSE = 4;

		public const ushort PING = 5;

		public const ushort PONG = 6;

		public const ushort LIST_DEVICES = 16;

		public const ushort DEVICE_LIST = 17;

		public const ushort BIND = 18;

		public const ushort BIND_RESULT = 19;

		public const ushort UNBIND = 20;

		public const ushort DEVICE_EVENT = 21;

		public const ushort XFER_BEGIN = 32;

		public const ushort FILE_BEGIN = 33;

		public const ushort FILE_CHUNK = 34;

		public const ushort FILE_END = 35;

		public const ushort XFER_END = 36;

		public const ushort FILE_ACK = 37;

		public const ushort XFER_ACK = 38;

		public const ushort XFER_PROGRESS = 39;

		public const ushort XFER_ABORT = 40;

		public const ushort CMD_REQ = 48;

		public const ushort CMD_RESP = 49;

		public const ushort DEV_PUSH = 50;

		public const ushort TOKEN_RENEW = 68;

		public const ushort TOKEN_EXPIRING = 69;

		public const ushort BRIDGE_STATE = 83;
	}
}
