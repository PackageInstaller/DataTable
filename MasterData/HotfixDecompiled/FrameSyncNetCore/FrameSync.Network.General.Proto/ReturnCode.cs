namespace FrameSync.Network.General.Proto
{
	[ProtoContract]
	public class ReturnCode
	{
		public static ReturnCode Success = new ReturnCode();

		public static ReturnCode UnkownError = new ReturnCode(1, "UnkownError");

		[ProtoMember(1)]
		public int code = 0;

		[ProtoMember(2)]
		public string info = "";

		public ReturnCode(int code, string info)
		{
			this.code = code;
			this.info = info;
		}

		public ReturnCode()
		{
			code = 0;
			info = "";
		}

		public override string ToString()
		{
			return $"ErrCode:{code}, Info:{info}";
		}
	}
}
