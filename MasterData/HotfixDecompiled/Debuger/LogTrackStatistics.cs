public static class LogTrackStatistics
{
	public static int TotalFrameCnt;

	public static long TotalLogCnt;

	public static long TotalArgCnt;

	public static long TotalMemAlloc;

	public static long TotalMemAllocCnt;

	public static uint MaxMemLogCnt;

	public static uint MaxMemArgCnt;

	public static long MaxMemAlloc;

	public static long MaxMemAllocCnt;

	public static int MaxMemFrameIndex;

	public static uint CurrentFrameLogCnt;

	public static uint CurrentFrameArgCnt;

	public static long CurrentFrameMemAlloc;

	public static long CurrentFrameMemAllocCnt;

	public static List<ulong> ListTrackFrame;

	[Conditional("ENABLE_LOGTRACK_STATISTICS")]
	public static void BeginTrack()
	{
		TotalLogCnt = 0L;
		TotalArgCnt = 0L;
		TotalMemAlloc = 0L;
		TotalMemAllocCnt = 0L;
		TotalFrameCnt = 0;
		CurrentFrameLogCnt = 0u;
		CurrentFrameArgCnt = 0u;
		CurrentFrameMemAlloc = 0L;
		CurrentFrameMemAllocCnt = 0L;
		MaxMemLogCnt = 0u;
		MaxMemArgCnt = 0u;
		MaxMemAlloc = 0L;
		MaxMemAllocCnt = 0L;
		MaxMemFrameIndex = 0;
		if (ListTrackFrame == null)
		{
			ListTrackFrame = new List<ulong>(4096);
		}
		ListTrackFrame.Clear();
	}

	[Conditional("ENABLE_LOGTRACK_STATISTICS")]
	public static void EndTrack()
	{
		Debuger.LogWarning("Statistics:\n{0}", ToDumpString());
	}

	public static string ToDumpString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("TotalFrameCnt:{0}\n", TotalFrameCnt);
		stringBuilder.AppendFormat("  TotalLogCnt:{0}\n", TotalLogCnt);
		stringBuilder.AppendFormat("  TotalArgCnt:{0}\n", TotalArgCnt);
		stringBuilder.AppendFormat("  TotalMemAlloc:{0}Bytes\n", TotalMemAlloc);
		stringBuilder.AppendFormat("  TotalMemAllocCnt:{0}\n", TotalMemAllocCnt);
		if (TotalFrameCnt > 0)
		{
			stringBuilder.AppendFormat("AvgLogCnt/Frame:{0}\n", TotalLogCnt / (uint)TotalFrameCnt);
			stringBuilder.AppendFormat("AvgArgCnt/Frame:{0}\n", TotalArgCnt / (uint)TotalFrameCnt);
		}
		stringBuilder.AppendFormat("MaxMemFrameIndex:{0}\n", MaxMemFrameIndex);
		stringBuilder.AppendFormat("  MaxMemLogCnt/Frame:{0}\n", MaxMemLogCnt);
		stringBuilder.AppendFormat("  MaxMemArgCnt/Frame:{0}\n", MaxMemArgCnt);
		stringBuilder.AppendFormat("  MaxMemAlloc/Frame:{0}Bytes\n", MaxMemAlloc);
		stringBuilder.AppendFormat("  MaxMemAllocCnt/Frame:{0}\n", MaxMemAllocCnt);
		stringBuilder.AppendFormat("CurentFrameIndex:{0}\n", TotalFrameCnt);
		stringBuilder.AppendFormat("  CurrentFrameLogCnt:{0}\n", CurrentFrameLogCnt);
		stringBuilder.AppendFormat("  CurrentFrameArgCnt:{0}\n", CurrentFrameArgCnt);
		stringBuilder.AppendFormat("  CurrentFrameMemAlloc:{0}Bytes\n", CurrentFrameMemAlloc);
		stringBuilder.AppendFormat("  CurrentFrameMemAllocCnt:{0}\n", CurrentFrameMemAllocCnt);
		stringBuilder.AppendFormat("RealUsedMemory:{0}\n", FSPDebuger.GetRealUsedMemorySize());
		return stringBuilder.ToString();
	}

	[Conditional("ENABLE_LOGTRACK_STATISTICS")]
	public static void EnterTrackFrame(int frameIndex)
	{
		TotalFrameCnt++;
		TotalLogCnt += CurrentFrameLogCnt;
		TotalArgCnt += CurrentFrameArgCnt;
		TotalMemAlloc += CurrentFrameMemAlloc;
		TotalMemAllocCnt += CurrentFrameMemAllocCnt;
		ListTrackFrame.Add(((ulong)CurrentFrameLogCnt << 32) | CurrentFrameArgCnt);
		MaxMemAlloc = Math.Max(MaxMemAlloc, CurrentFrameMemAlloc);
		uint num = CurrentFrameLogCnt * 2 + CurrentFrameArgCnt * 4;
		if (MaxMemLogCnt * 2 + MaxMemArgCnt * 4 < num)
		{
			MaxMemLogCnt = CurrentFrameLogCnt;
			MaxMemArgCnt = CurrentFrameArgCnt;
			MaxMemAllocCnt = CurrentFrameMemAllocCnt;
			MaxMemFrameIndex = frameIndex;
		}
		CurrentFrameLogCnt = 0u;
		CurrentFrameArgCnt = 0u;
		CurrentFrameMemAlloc = 0L;
		CurrentFrameMemAllocCnt = 0L;
	}

	[Conditional("ENABLE_LOGTRACK_STATISTICS")]
	public static void LogTrack(uint argCnt)
	{
		CurrentFrameLogCnt++;
		CurrentFrameArgCnt += argCnt;
	}

	[Conditional("ENABLE_LOGTRACK_STATISTICS")]
	public static void AddMemAlloc(int byteCnt)
	{
		CurrentFrameMemAlloc += byteCnt;
		CurrentFrameMemAllocCnt++;
	}
}
