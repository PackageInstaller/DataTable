namespace GCloud.LockStep
{
	public class LockStepInitializeInfo : ApolloBufferBase
	{
		public int MaxBufferSize;

		public int StartFrameId;

		public LockStepManualUpdateOption ManualUpdateOption;

		public bool IsTcpCritical;

		public int MaxHistorySize;

		public bool EnableMesh;

		public bool FastThreadMode;

		public int HeartBeatInterval;

		public int HeartBeatIntervalMS;

		public LockStepInitializeInfo()
		{
			MaxBufferSize = 102400;
			MaxHistorySize = 0;
			EnableMesh = false;
			FastThreadMode = true;
			HeartBeatInterval = 0;
			HeartBeatIntervalMS = 0;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(MaxBufferSize);
			writer.Write(StartFrameId);
			writer.Write((int)ManualUpdateOption);
			writer.Write(IsTcpCritical);
			writer.Write(MaxHistorySize);
			writer.Write(EnableMesh);
			writer.Write(FastThreadMode);
			writer.Write(HeartBeatInterval);
			writer.Write(HeartBeatIntervalMS);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref MaxBufferSize);
			reader.Read(ref StartFrameId);
			int v = 0;
			reader.Read(ref v);
			ManualUpdateOption = (LockStepManualUpdateOption)v;
			reader.Read(ref IsTcpCritical);
			reader.Read(ref MaxHistorySize);
			reader.Read(ref EnableMesh);
			reader.Read(ref FastThreadMode);
			reader.Read(ref HeartBeatInterval);
			reader.Read(ref HeartBeatIntervalMS);
		}
	}
}
