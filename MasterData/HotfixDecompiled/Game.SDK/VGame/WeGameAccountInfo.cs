namespace VGame
{
	public sealed class WeGameAccountInfo
	{
		public const uint kErrNotInitialized = 1099001u;

		public const uint kErrHelperNull = 1099002u;

		public const uint kErrOverridden = 1099003u;

		public const uint kErrInvalidEvent = 1099004u;

		public const uint kErrEmptyToken = 1099005u;

		public uint ErrorCode;

		public string ErrorMsg;

		public string OpenId;

		public string Token;

		public uint TokenExpireTime;

		public string Channel;

		public uint ChannelId;

		public string Pf;

		public string PfKey;

		public string UserName;

		public string PictureUrl;

		public bool RealNameAuth;

		public string RegisterChannelId;

		public string ExtStr;

		public bool IsSuccess => ErrorCode == 0;

		public static WeGameAccountInfo Fail(uint code, string msg)
		{
			return new WeGameAccountInfo
			{
				ErrorCode = code,
				ErrorMsg = msg
			};
		}
	}
}
