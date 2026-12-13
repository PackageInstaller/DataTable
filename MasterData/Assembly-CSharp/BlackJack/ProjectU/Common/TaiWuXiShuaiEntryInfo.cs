using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiEntryInfo
{
	public int EntryId;

	public int CricketLuck;

	public long CricketUidSeed;

	public Dictionary<int, TaiWuXiShuaiCatchNodeState> CatchNodeStates;

	public Dictionary<long, TaiWuXiShuaiCricketInfo> CricketInfos;

	public List<long> CommonCricketUids;

	public List<TaiWuXiShuaiHandbookInfo> HandbookInfos;

	public Dictionary<int, int> ToolInfos;

	public int HandbookRewardOfNum;

	public Dictionary<int, bool> PassedMasterNodeIds;

	public HashSet<int> ReceivedTreasureNodeIds;

	[CompilerGenerated]
	private TaiWuXiShuaiCaptureSessionInfo _0024nsA;

	public TaiWuXiShuaiCaptureSessionInfo CurCaptureSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024nsA;
		}
		[CompilerGenerated]
		set
		{
			_0024nsA = value;
		}
	}

	public TaiWuXiShuaiEntryInfo()
	{
		CatchNodeStates = new Dictionary<int, TaiWuXiShuaiCatchNodeState>();
		CricketInfos = new Dictionary<long, TaiWuXiShuaiCricketInfo>();
		CommonCricketUids = new List<long> { 0L, 0L, 0L };
		HandbookInfos = new List<TaiWuXiShuaiHandbookInfo>();
		ToolInfos = new Dictionary<int, int>();
		PassedMasterNodeIds = new Dictionary<int, bool>();
		ReceivedTreasureNodeIds = new HashSet<int>();
	}
}
