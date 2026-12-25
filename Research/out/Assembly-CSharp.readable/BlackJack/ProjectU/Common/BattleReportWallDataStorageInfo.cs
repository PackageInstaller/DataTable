using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDataStorageInfo : CacheObject
{
	public BattleReportWallBattleReportInfo BattleReportInfo = new BattleReportWallBattleReportInfo();

	public Dictionary<string, int> UserIdToLikeNum = new Dictionary<string, int>();

	[CompilerGenerated]
	private long _0024GAA;

	public LevelDanmaku LevelDanmaku = new LevelDanmaku();

	[CompilerGenerated]
	private long _0024hAA;

	public ulong Id => BattleReportInfo.PeakArenaReport.ReportInfo.InstanceId;

	public long WatchCount
	{
		[CompilerGenerated]
		get
		{
			return _0024GAA;
		}
		[CompilerGenerated]
		set
		{
			_0024GAA = value;
		}
	}

	public long LikeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024hAA;
		}
		[CompilerGenerated]
		set
		{
			_0024hAA = value;
		}
	}

	public long _0024pFb(int p1, int p2, int p3)
	{
		return (LikeCount * p1 + WatchCount * p2) * p3;
	}
}
