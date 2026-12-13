using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgPeakArenaBattleResult : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024oNA;

	[CompilerGenerated]
	private int _0024ONA;

	[CompilerGenerated]
	private bool _0024pNA;

	[CompilerGenerated]
	private int _0024PNA;

	[CompilerGenerated]
	private int _0024qNA;

	[CompilerGenerated]
	private int _0024QNA;

	[CompilerGenerated]
	private BattleRecord _0024rNA;

	[CompilerGenerated]
	private PeakArenaBattleReportInfo _0024RNA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024sNA;

	public List<BanPickInfo> BanPickInfos = new List<BanPickInfo>();

	[CompilerGenerated]
	private PeakArenaPlayerPlayOffInfo _0024SNA;

	public int BattleTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oNA;
		}
		[CompilerGenerated]
		set
		{
			_0024oNA = value;
		}
	}

	public int MatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ONA;
		}
		[CompilerGenerated]
		set
		{
			_0024ONA = value;
		}
	}

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024pNA;
		}
		[CompilerGenerated]
		set
		{
			_0024pNA = value;
		}
	}

	public int PrepareTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PNA;
		}
		[CompilerGenerated]
		set
		{
			_0024PNA = value;
		}
	}

	public int BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024qNA;
		}
		[CompilerGenerated]
		set
		{
			_0024qNA = value;
		}
	}

	public int ActiveAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024QNA;
		}
		[CompilerGenerated]
		set
		{
			_0024QNA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024rNA;
		}
		[CompilerGenerated]
		set
		{
			_0024rNA = value;
		}
	}

	public PeakArenaBattleReportInfo BattleReport
	{
		[CompilerGenerated]
		get
		{
			return _0024RNA;
		}
		[CompilerGenerated]
		set
		{
			_0024RNA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024sNA;
		}
		[CompilerGenerated]
		set
		{
			_0024sNA = value;
		}
	}

	public PeakArenaPlayerPlayOffInfo PlayerPlayOffInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024SNA;
		}
		[CompilerGenerated]
		set
		{
			_0024SNA = value;
		}
	}

	public PersistentMsgPeakArenaBattleResult()
	{
		m_type = PersistentMsgType.PeakArenaBattleResult;
	}
}
