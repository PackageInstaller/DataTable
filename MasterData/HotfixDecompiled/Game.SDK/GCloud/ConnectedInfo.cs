namespace GCloud
{
	public class ConnectedInfo : ApolloBufferBase
	{
		public string currentIP;

		public ulong currentServerID;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(currentIP);
			writer.Write(currentServerID);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref currentIP);
			reader.Read(ref currentServerID);
		}
	}
}
