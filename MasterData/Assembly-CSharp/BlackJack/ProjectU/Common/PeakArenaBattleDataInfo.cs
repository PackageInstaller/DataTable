using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleDataInfo
{
	[CompilerGenerated]
	private ulong _0024yMA;

	[CompilerGenerated]
	private int _0024YMA;

	[CompilerGenerated]
	private bool _0024zMA;

	[CompilerGenerated]
	private bool _0024ZMA;

	[CompilerGenerated]
	private int _0024anA;

	[CompilerGenerated]
	private int _0024AnA;

	public List<Dictionary<PeakArenaBattleCharStatisticType, int>> CharDatas = new List<Dictionary<PeakArenaBattleCharStatisticType, int>>();

	[CompilerGenerated]
	private int _0024bnA;

	[CompilerGenerated]
	private int _0024BnA;

	[CompilerGenerated]
	private PeakArenaMvpInfo _0024cnA;

	public List<PeakArenaTeamCharInfo> TeamCharInfos = new List<PeakArenaTeamCharInfo>();

	public List<PeakArenaSideDetailInfo> SideDetailInfos = new List<PeakArenaSideDetailInfo>();

	[CompilerGenerated]
	private PeakArenaInfo _0024CnA;

	public ulong ReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024yMA;
		}
		[CompilerGenerated]
		set
		{
			_0024yMA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024YMA;
		}
		[CompilerGenerated]
		set
		{
			_0024YMA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024zMA;
		}
		[CompilerGenerated]
		set
		{
			_0024zMA = value;
		}
	}

	public bool IsPlayOff
	{
		[CompilerGenerated]
		get
		{
			return _0024ZMA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZMA = value;
		}
	}

	public int MapId
	{
		[CompilerGenerated]
		get
		{
			return _0024anA;
		}
		[CompilerGenerated]
		set
		{
			_0024anA = value;
		}
	}

	public int OldGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024AnA;
		}
		[CompilerGenerated]
		set
		{
			_0024AnA = value;
		}
	}

	public int TurnRound
	{
		[CompilerGenerated]
		get
		{
			return _0024bnA;
		}
		[CompilerGenerated]
		set
		{
			_0024bnA = value;
		}
	}

	public int AliveChars
	{
		[CompilerGenerated]
		get
		{
			return _0024BnA;
		}
		[CompilerGenerated]
		set
		{
			_0024BnA = value;
		}
	}

	public PeakArenaMvpInfo MvpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cnA;
		}
		[CompilerGenerated]
		set
		{
			_0024cnA = value;
		}
	}

	public PeakArenaInfo ArenaInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CnA;
		}
		[CompilerGenerated]
		set
		{
			_0024CnA = value;
		}
	}

	public int _0024XJb(PeakArenaBattleCharStatisticType _1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(_1, out var value))
			{
				value = 0;
			}
			num += value;
		}
		return num;
	}

	public int _0024yJb(PeakArenaBattleCharStatisticType _1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(_1, out var value))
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

	public int _0024YJb(PeakArenaBattleCharStatisticType _1)
	{
		int num = 0;
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in CharDatas)
		{
			if (!charData.TryGetValue(_1, out var value))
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
