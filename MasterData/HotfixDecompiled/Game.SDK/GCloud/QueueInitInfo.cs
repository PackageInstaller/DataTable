namespace GCloud
{
	public class QueueInitInfo : ApolloBufferBase
	{
		public string Url;

		public string AppId;

		public string OpenId;

		public string Token;

		public AuthType AuthType;

		public ChannelType Channel;

		public bool EnableManualUpdate;

		public QueueInitInfo()
		{
			Url = "";
			AppId = "";
			OpenId = "";
			Token = "";
			AuthType = AuthType.None;
			Channel = ChannelType.None;
			EnableManualUpdate = false;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Url);
			writer.Write(AppId);
			writer.Write(OpenId);
			writer.Write(Token);
			writer.Write(AuthType);
			writer.Write(Channel);
			writer.Write(EnableManualUpdate);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Url);
			reader.Read(ref AppId);
			reader.Read(ref OpenId);
			reader.Read(ref Token);
			reader.Read(ref AuthType);
			reader.Read(ref Channel);
			reader.Read(ref EnableManualUpdate);
		}
	}
}
