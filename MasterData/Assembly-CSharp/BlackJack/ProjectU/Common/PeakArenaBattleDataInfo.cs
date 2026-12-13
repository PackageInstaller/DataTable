using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleDataInfo
{
	[CompilerGenerated]
	private ulong _0024NmA;

	[CompilerGenerated]
	private int _0024omA;

	[CompilerGenerated]
	private bool _0024OmA;

	[CompilerGenerated]
	private bool _0024pmA;

	[CompilerGenerated]
	private int _0024PmA;

	[CompilerGenerated]
	private int _0024qmA;

	public List<Dictionary<PeakArenaBattleCharStatisticType, int>> CharDatas = new List<Dictionary<PeakArenaBattleCharStatisticType, int>>();

	[CompilerGenerated]
	private int _0024QmA;

	[CompilerGenerated]
	private int _0024rmA;

	[CompilerGenerated]
	private PeakArenaMvpInfo _0024RmA;

	public List<PeakArenaTeamCharInfo> TeamCharInfos = new List<PeakArenaTeamCharInfo>();

	public List<PeakArenaSideDetailInfo> SideDetailInfos = new List<PeakArenaSideDetailInfo>();

	[CompilerGenerated]
	private PeakArenaInfo _0024smA;

	public ulong ReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024NmA;
		}
		[CompilerGenerated]
		set
		{
			_0024NmA = value;
		}
	}

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024omA;
		}
		[CompilerGenerated]
		set
		{
			_0024omA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024OmA;
		}
		[CompilerGenerated]
		set
		{
			_0024OmA = value;
		}
	}

	public bool IsPlayOff
	{
		[CompilerGenerated]
		get
		{
			return _0024pmA;
		}
		[CompilerGenerated]
		set
		{
			_0024pmA = value;
		}
	}

	public int MapId
	{
		[CompilerGenerated]
		get
		{
			return _0024PmA;
		}
		[CompilerGenerated]
		set
		{
			_0024PmA = value;
		}
	}

	public int OldGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024qmA;
		}
		[CompilerGenerated]
		set
		{
			_0024qmA = value;
		}
	}

	public int TurnRound
	{
		[CompilerGenerated]
		get
		{
			return _0024QmA;
		}
		[CompilerGenerated]
		set
		{
			_0024QmA = value;
		}
	}

	public int AliveChars
	{
		[CompilerGenerated]
		get
		{
			return _0024rmA;
		}
		[CompilerGenerated]
		set
		{
			_0024rmA = value;
		}
	}

	public PeakArenaMvpInfo MvpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024RmA;
		}
		[CompilerGenerated]
		set
		{
			_0024RmA = value;
		}
	}

	public PeakArenaInfo ArenaInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024smA;
		}
		[CompilerGenerated]
		set
		{
			_0024smA = value;
		}
	}

	public int _0024uJb(PeakArenaBattleCharStatisticType _1)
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

	public int _0024UJb(PeakArenaBattleCharStatisticType _1)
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

	public int _0024vJb(PeakArenaBattleCharStatisticType _1)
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
