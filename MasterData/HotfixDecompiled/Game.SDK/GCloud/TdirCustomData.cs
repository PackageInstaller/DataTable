namespace GCloud
{
	public class TdirCustomData : ApolloBufferBase
	{
		public int Attr1;

		public int Attr2;

		public string UserData;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Attr1);
			writer.Write(Attr2);
			writer.Write(UserData);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Attr1);
			reader.Read(ref Attr2);
			reader.Read(ref UserData);
		}
	}
}
