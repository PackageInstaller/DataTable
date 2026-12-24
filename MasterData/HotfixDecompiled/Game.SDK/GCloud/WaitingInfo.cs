namespace GCloud
{
	public class WaitingInfo : ApolloBufferBase
	{
		public uint Position;

		public uint QueueLen;

		public uint EstimateTime;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Position);
			writer.Write(QueueLen);
			writer.Write(EstimateTime);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Position);
			reader.Read(ref QueueLen);
			reader.Read(ref EstimateTime);
		}
	}
}
