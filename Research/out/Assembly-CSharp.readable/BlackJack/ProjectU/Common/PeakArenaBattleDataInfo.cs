using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleDataInfo
{
	[CompilerGenerated]
	private ulong _0024rnA;

	[CompilerGenerated]
	private int _0024RnA;

	[CompilerGenerated]
	private bool _0024snA;

	[CompilerGenerated]
	private bool _0024SnA;

	[CompilerGenerated]
	private int _0024tnA;

	[CompilerGenerated]
	private int _0024TnA;

	public List<Dictionary<PeakArenaBattleCharStatisticType, int>> CharDatas = new List<Dictionary<PeakArenaBattleCharStatisticType, int>>();

	[CompilerGenerated]
	private int _0024unA;

	[CompilerGenerated]
	private int _0024UnA;

	[CompilerGenerated]
	private PeakArenaMvpInfo _0024vnA;

	public List<PeakArenaTeamCharInfo> TeamCharInfos = new List<PeakArenaTeamCharInfo>();

	public List<PeakArenaSideDetailInfo> SideDetailInfos = new List<PeakArenaSideDetailInfo>();

	[CompilerGenerated]
	private PeakArenaInfo _0024VnA;

	public ulong ReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024rnA;
		}
		[CompilerGenerated]
		set
		{
			_0024rnA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024RnA;
		}
		[CompilerGenerated]
		set
		{
			_0024RnA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024snA;
		}
		[CompilerGenerated]
		set
		{
			_0024snA = value;
		}
	}

	public bool IsPlayOff
	{
		[CompilerGenerated]
		get
		{
			return _0024SnA;
		}
		[CompilerGenerated]
		set
		{
			_0024SnA = value;
		}
	}

	public int MapId
	{
		[CompilerGenerated]
		get
		{
			return _0024tnA;
		}
		[CompilerGenerated]
		set
		{
			_0024tnA = value;
		}
	}

	public int OldGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024TnA;
		}
		[CompilerGenerated]
		set
		{
			_0024TnA = value;
		}
	}

	public int TurnRound
	{
		[CompilerGenerated]
		get
		{
			return _0024unA;
		}
		[CompilerGenerated]
		set
		{
			_0024unA = value;
		}
	}

	public int AliveChars
	{
		[CompilerGenerated]
		get
		{
			return _0024UnA;
		}
		[CompilerGenerated]
		set
		{
			_0024UnA = value;
		}
	}

	public PeakArenaMvpInfo MvpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024vnA;
		}
		[CompilerGenerated]
		set
		{
			_0024vnA = value;
		}
	}

	public PeakArenaInfo ArenaInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VnA;
		}
		[CompilerGenerated]
		set
		{
			_0024VnA = value;
		}
	}

	public int _0024DKb(PeakArenaBattleCharStatisticType p1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(p1, out var value))
			{
				value = 0;
			}
			num += value;
		}
		return num;
	}

	public int _0024eKb(PeakArenaBattleCharStatisticType p1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(p1, out var value))
			{
				value = 0;
			}
			if (value > num)
			{
				num = value;
			}
		}
		return num;
	}

	public int _0024EKb(PeakArenaBattleCharStatisticType p1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(p1, out var value))
			{
				value = 0;
			}
			if (value < num)
			{
				num = value;
			}
		}
		return num;
	}
}
