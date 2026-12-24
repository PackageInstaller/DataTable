namespace RemoteFileExplorer.DbgGw
{
	public static class GwClose
	{
		public const int NETWORK = -1;

		public const int STOPPED = -2;

		public const int NORMAL = 1;

		public const int AUTH_TIMEOUT = 10;

		public const int AUTH_FAILED = 11;

		public const int TOKEN_EXPIRED = 12;

		public const int TOKEN_REVOKED = 13;

		public const int REPLACED = 14;

		public const int BLACKLIST_UNKNOWN = 15;

		public const int PROTOCOL_ERROR = 20;

		public const int FRAME_TOO_LARGE = 21;

		public const int BAD_MAC = 22;

		public const int BAD_SEQ = 23;

		public const int FORBIDDEN_TYPE = 24;

		public const int RATE_LIMITED = 30;

		public const int SERVER_FULL = 32;

		public const int HEARTBEAT_TIMEOUT = 40;

		public const int SLOW_CONSUMER = 41;

		public const int SHUTDOWN = 50;

		public static string Name(int code)
		{
			return code switch
			{
				-1 => "NETWORK", 
				-2 => "STOPPED", 
				1 => "NORMAL", 
				10 => "AUTH_TIMEOUT", 
				11 => "AUTH_FAILED", 
				12 => "TOKEN_EXPIRED", 
				13 => "TOKEN_REVOKED", 
				14 => "REPLACED", 
				15 => "BLACKLIST_UNKNOWN", 
				20 => "PROTOCOL_ERROR", 
				21 => "FRAME_TOO_LARGE", 
				22 => "BAD_MAC", 
				23 => "BAD_SEQ", 
				24 => "FORBIDDEN_TYPE", 
				30 => "RATE_LIMITED", 
				32 => "SERVER_FULL", 
				40 => "HEARTBEAT_TIMEOUT", 
				41 => "SLOW_CONSUMER", 
				50 => "SHUTDOWN", 
				_ => code.ToString(), 
			};
		}
	}
}
