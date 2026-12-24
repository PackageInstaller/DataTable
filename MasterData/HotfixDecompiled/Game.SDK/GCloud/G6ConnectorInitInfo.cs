namespace GCloud
{
	public class G6ConnectorInitInfo : ApolloBufferBase
	{
		public ulong GameID;

		public string OpenID;

		public string RealmURL;

		public G6AuthType AuthType;

		public G6Channel Channel;

		public G6PlatformType PlatformType;

		public string Token;

		public ulong TokenExpire;

		public string LoginService;

		public Dictionary<string, string> ClientMD;

		public uint MaxMessageSize;

		public G6EncryptMethod EncMethod;

		public G6CompressionType CompType;

		public G6ConnectorInitInfo()
		{
			GameID = 0uL;
			MaxMessageSize = 524288u;
			EncMethod = G6EncryptMethod.Default;
			CompType = G6CompressionType.Default;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(GameID);
			writer.Write(OpenID);
			writer.Write(RealmURL);
			writer.Write(AuthType);
			writer.Write(Channel);
			writer.Write(PlatformType);
			writer.Write(Token);
			writer.Write(TokenExpire);
			writer.Write(LoginService);
			writer.Write(ClientMD);
			writer.Write(MaxMessageSize);
			writer.Write(EncMethod);
			writer.Write(CompType);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref GameID);
			reader.Read(ref OpenID);
			reader.Read(ref RealmURL);
			reader.Read(ref AuthType);
			reader.Read(ref Channel);
			reader.Read(ref PlatformType);
			reader.Read(ref Token);
			reader.Read(ref TokenExpire);
			reader.Read(ref LoginService);
			reader.Read(ref ClientMD);
			reader.Read(ref MaxMessageSize);
			reader.Read(ref EncMethod);
			reader.Read(ref CompType);
		}
	}
}
