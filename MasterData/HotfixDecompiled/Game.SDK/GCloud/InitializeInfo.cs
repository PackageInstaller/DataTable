namespace GCloud
{
	public class InitializeInfo : ApolloBufferBase
	{
		public string PluginName;

		public long GameId;

		public string GameKey;

		public InitializeInfo(long gameId, string gameKey)
		{
			GameId = gameId;
			GameKey = gameKey;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(PluginName);
			writer.Write(GameId);
			writer.Write(GameKey);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref PluginName);
			reader.Read(ref GameId);
			reader.Read(ref GameKey);
		}
	}
}
