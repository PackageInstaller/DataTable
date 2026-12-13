using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaBattleResult : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024DnA;

	[CompilerGenerated]
	private int _0024enA;

	[CompilerGenerated]
	private bool _0024EnA;

	[CompilerGenerated]
	private int _0024fnA;

	[CompilerGenerated]
	private int _0024FnA;

	[CompilerGenerated]
	private int _0024gnA;

	[CompilerGenerated]
	private BattleRecord _0024GnA;

	[CompilerGenerated]
	private PeakArenaBattleReportInfo _0024hnA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024HnA;

	public List<BanPickInfo> BanPickInfos = new List<BanPickInfo>();

	[CompilerGenerated]
	private PeakArenaPlayerPlayOffInfo _0024inA;

	public int BattleTime
	{
		[CompilerGenerated]
		get
		{
			return _0024DnA;
		}
		[CompilerGenerated]
		set
		{
			_0024DnA = value;
		}
	}

	public int MatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024enA;
		}
		[CompilerGenerated]
		set
		{
			_0024enA = value;
		}
	}

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024EnA;
		}
		[CompilerGenerated]
		set
		{
			_0024EnA = value;
		}
	}

	public int PrepareTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fnA;
		}
		[CompilerGenerated]
		set
		{
			_0024fnA = value;
		}
	}

	public int BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024FnA;
		}
		[CompilerGenerated]
		set
		{
			_0024FnA = value;
		}
	}

	public int ActiveAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024gnA;
		}
		[CompilerGenerated]
		set
		{
			_0024gnA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024GnA;
		}
		[CompilerGenerated]
		set
		{
			_0024GnA = value;
		}
	}

	public PeakArenaBattleReportInfo BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024hnA;
		}
		[CompilerGenerated]
		set
		{
			_0024hnA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HnA;
		}
		[CompilerGenerated]
		set
		{
			_0024HnA = value;
		}
	}

	public PeakArenaPlayerPlayOffInfo PlayerPlayOffInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024inA;
		}
		[CompilerGenerated]
		set
		{
			_0024inA = value;
		}
	}

	public PersistentMsgPeakArenaBattleResult()
	{
		m_type = PersistentMsgType.PeakArenaBattleResult;
	}
}
