namespace GCloud
{
	public class StringList : ApolloBufferBase
	{
		public List<string> Slist;

		public StringList(List<string> slist)
		{
			Slist = slist;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Slist);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Slist);
		}
	}
}
