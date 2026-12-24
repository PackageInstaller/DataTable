namespace GCloud
{
	public class TdirInitInfo : ApolloBufferBase
	{
		public string OpenID;

		public string Url;

		public bool EnableManualUpdate;

		public int MaxIdleTime = 3;

		public string IPs;

		public int TDirType;

		public override void WriteTo(ApolloBufferWriter write)
		{
			write.Write(OpenID);
			write.Write(Url);
			write.Write(EnableManualUpdate);
			write.Write(MaxIdleTime);
			write.Write(IPs);
			write.Write(TDirType);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref OpenID);
			reader.Read(ref Url);
			reader.Read(ref EnableManualUpdate);
			reader.Read(ref MaxIdleTime);
			reader.Read(ref IPs);
			reader.Read(ref TDirType);
		}
	}
}
