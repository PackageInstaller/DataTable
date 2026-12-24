namespace GCloud
{
	public class UserInfo : ApolloBufferBase
	{
		private int ChannelID;

		private string OpenID;

		public UserInfo(int channelID, string openID)
		{
			OpenID = openID;
			ChannelID = channelID;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(ChannelID);
			writer.Write(OpenID);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref ChannelID);
			reader.Read(ref OpenID);
		}
	}
}
