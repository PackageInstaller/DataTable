namespace GCloud
{
	public class GCloudDNSResult : ApolloBufferBase
	{
		public int Sequence;

		public int Retcode;

		public int IPNum;

		public string Domain;

		public string IPList;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Sequence);
			writer.Write(Retcode);
			writer.Write(IPNum);
			writer.Write(Domain);
			writer.Write(IPList);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Sequence);
			reader.Read(ref Retcode);
			reader.Read(ref IPNum);
			reader.Read(ref Domain);
			reader.Read(ref IPList);
		}
	}
}
