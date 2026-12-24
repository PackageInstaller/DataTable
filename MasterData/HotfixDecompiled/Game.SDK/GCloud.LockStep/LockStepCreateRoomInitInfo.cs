namespace GCloud.LockStep
{
	public class LockStepCreateRoomInitInfo : ApolloBufferBase
	{
		public int UserCount;

		public int FrameIntervalTimeMs = 66;

		public int WaitTimeMs;

		public bool AutoStartFrame;

		public string BusinessId;

		public string BusinessKey;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(UserCount);
			writer.Write(FrameIntervalTimeMs);
			writer.Write(WaitTimeMs);
			writer.Write(AutoStartFrame);
			writer.Write(BusinessId);
			writer.Write(BusinessKey);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref UserCount);
			reader.Read(ref FrameIntervalTimeMs);
			reader.Read(ref WaitTimeMs);
			reader.Read(ref AutoStartFrame);
			reader.Read(ref BusinessId);
			reader.Read(ref BusinessKey);
		}
	}
}
