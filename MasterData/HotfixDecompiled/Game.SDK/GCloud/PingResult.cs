namespace GCloud
{
	public class PingResult : ApolloBufferBase
	{
		public uint Sequence;

		public ulong RTT;

		public PingResult()
		{
			Sequence = 0u;
			RTT = 0uL;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Sequence);
			writer.Write(RTT);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Sequence);
			reader.Read(ref RTT);
		}
	}
}
