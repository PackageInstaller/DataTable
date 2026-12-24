namespace cfg.animation
{
	public class AnimMetaExtra
	{
		[fsSerializeAs("StartFrame")]
		[MemoryPackOrder(-4)]
		public int StartFrame;

		[fsSerializeAs("EndFrame")]
		[MemoryPackOrder(-3)]
		public int EndFrame;

		[fsSerializeAs("StartTime")]
		[MemoryPackOrder(-2)]
		public FP StartTime;

		[fsSerializeAs("EndTime")]
		[MemoryPackOrder(-1)]
		public FP EndTime;

		private void UpdateTimes()
		{
			StartTime = ((FP)(StartFrame)) * (EngineTime.fixedDeltaTime_Orignal);
			EndTime = ((FP)(EndFrame)) * (EngineTime.fixedDeltaTime_Orignal);
		}
	}
}
