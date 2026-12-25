using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaBattleResult : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024hoA;

	[CompilerGenerated]
	private int _0024HoA;

	[CompilerGenerated]
	private bool _0024ioA;

	[CompilerGenerated]
	private int _0024IoA;

	[CompilerGenerated]
	private int _0024joA;

	[CompilerGenerated]
	private int _0024JoA;

	[CompilerGenerated]
	private BattleRecord _0024koA;

	[CompilerGenerated]
	private PeakArenaBattleReportInfo _0024KoA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024loA;

	public List<BanPickInfo> BanPickInfos = new List<BanPickInfo>();

	[CompilerGenerated]
	private PeakArenaPlayerPlayOffInfo _0024LoA;

	public int BattleTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hoA;
		}
		[CompilerGenerated]
		set
		{
			_0024hoA = value;
		}
	}

	public int MatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HoA;
		}
		[CompilerGenerated]
		set
		{
			_0024HoA = value;
		}
	}

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024ioA;
		}
		[CompilerGenerated]
		set
		{
			_0024ioA = value;
		}
	}

	public int PrepareTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IoA;
		}
		[CompilerGenerated]
		set
		{
			_0024IoA = value;
		}
	}

	public int BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024joA;
		}
		[CompilerGenerated]
		set
		{
			_0024joA = value;
		}
	}

	public int ActiveAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024JoA;
		}
		[CompilerGenerated]
		set
		{
			_0024JoA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024koA;
		}
		[CompilerGenerated]
		set
		{
			_0024koA = value;
		}
	}

	public PeakArenaBattleReportInfo BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024KoA;
		}
		[CompilerGenerated]
		set
		{
			_0024KoA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024loA;
		}
		[CompilerGenerated]
		set
		{
			_0024loA = value;
		}
	}

	public PeakArenaPlayerPlayOffInfo PlayerPlayOffInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LoA;
		}
		[CompilerGenerated]
		set
		{
			_0024LoA = value;
		}
	}

	public PersistentMsgPeakArenaBattleResult()
	{
		m_type = PersistentMsgType.PeakArenaBattleResult;
	}
}
