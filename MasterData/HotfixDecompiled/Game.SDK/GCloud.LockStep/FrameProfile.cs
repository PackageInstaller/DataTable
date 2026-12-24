namespace GCloud.LockStep
{
	public class FrameProfile : ApolloBufferBase
	{
		public uint frameID;

		public bool alreadyPeeked;

		public byte inputCount;

		public uint minInputSeqID;

		public uint maxInputSeqID;

		public uint lostInputCount;

		public uint lostFrameCount;

		public int inputIntervalMS;

		public int recvIntervalMS;

		public int peekIntervalMS;

		public ushort recvTimeMS;

		public ushort peekTimeMS;

		public ushort inputQueueLen;

		public ushort inputQueueValidLen;

		public ushort recvQueueLen;

		public ushort recvQueueValidLen;

		public ushort peekQueueLen;

		public ushort peekQueueValidLen;

		public ushort inputSpeedMS;

		public ushort recvSpeedMS;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(frameID);
			writer.Write(alreadyPeeked);
			writer.Write(inputCount);
			writer.Write(minInputSeqID);
			writer.Write(maxInputSeqID);
			writer.Write(lostInputCount);
			writer.Write(lostFrameCount);
			writer.Write(inputIntervalMS);
			writer.Write(recvIntervalMS);
			writer.Write(peekIntervalMS);
			writer.Write(recvTimeMS);
			writer.Write(peekTimeMS);
			writer.Write(inputQueueLen);
			writer.Write(inputQueueValidLen);
			writer.Write(recvQueueLen);
			writer.Write(recvQueueValidLen);
			writer.Write(peekQueueLen);
			writer.Write(peekQueueValidLen);
			writer.Write(inputSpeedMS);
			writer.Write(recvSpeedMS);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref frameID);
			reader.Read(ref alreadyPeeked);
			reader.Read(ref inputCount);
			reader.Read(ref minInputSeqID);
			reader.Read(ref maxInputSeqID);
			reader.Read(ref lostInputCount);
			reader.Read(ref lostFrameCount);
			reader.Read(ref inputIntervalMS);
			reader.Read(ref recvIntervalMS);
			reader.Read(ref peekIntervalMS);
			reader.Read(ref recvTimeMS);
			reader.Read(ref peekTimeMS);
			reader.Read(ref inputQueueLen);
			reader.Read(ref inputQueueValidLen);
			reader.Read(ref recvQueueLen);
			reader.Read(ref recvQueueValidLen);
			reader.Read(ref peekQueueLen);
			reader.Read(ref peekQueueValidLen);
			reader.Read(ref inputSpeedMS);
			reader.Read(ref recvSpeedMS);
		}
	}
}
