using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiCaptureSessionInfo
{
	public long SessionId;

	public int EntryId;

	public int MapId;

	public int CatchNodeId;

	public int StartTime;

	public int EndTime;

	public TaiWuXiShuaiCaptureSessionState State;

	public List<TaiWuXiShuaiCaptureGridInfo> GridInfos;

	public Dictionary<int, int> UsedToolCounts;

	public int SettledGridIndex;

	public TaiWuXiShuaiCaptureSessionInfo()
	{
		GridInfos = new List<TaiWuXiShuaiCaptureGridInfo>();
		UsedToolCounts = new Dictionary<int, int>();
	}
}
