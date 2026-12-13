using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDataStorageInfo : CacheObject
{
	public BattleReportWallBattleReportInfo BattleReportInfo = new BattleReportWallBattleReportInfo();

	public Dictionary<string, int> UserIdToLikeNum = new Dictionary<string, int>();

	[CompilerGenerated]
	private long _0024LaA;

	public LevelDanmaku LevelDanmaku = new LevelDanmaku();

	[CompilerGenerated]
	private long _0024maA;

	public ulong Id => BattleReportInfo.PeakArenaReport.ReportInfo.InstanceId;

	public long WatchCount
	{
		[CompilerGenerated]
		get
		{
			return _0024LaA;
		}
		[CompilerGenerated]
		set
		{
			_0024LaA = value;
		}
	}

	public long LikeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024maA;
		}
		[CompilerGenerated]
		set
		{
			_0024maA = value;
		}
	}

	public long _0024Hfb(int _1, int _1, int _1)
	{
		return (LikeCount * _1 + WatchCount * _1) * _1;
	}
}
