namespace GCloud
{
	public class OpenIdList : ApolloBufferBase
	{
		public List<string> openIds;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(openIds);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref openIds);
		}
	}
}
