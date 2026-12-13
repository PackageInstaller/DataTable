using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024eLA;

	[CompilerGenerated]
	private int _0024ELA;

	[CompilerGenerated]
	private int _0024fLA;

	[CompilerGenerated]
	private string _0024FLA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024gLA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024GLA;

	[CompilerGenerated]
	private int _0024hLA;

	[CompilerGenerated]
	private bool _0024HLA;

	[CompilerGenerated]
	private string _0024iLA;

	public int BattleMode
	{
		[CompilerGenerated]
		get
		{
			return _0024eLA;
		}
		[CompilerGenerated]
		set
		{
			_0024eLA = value;
		}
	}

	public int BattleIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ELA;
		}
		[CompilerGenerated]
		set
		{
			_0024ELA = value;
		}
	}

	public int BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024fLA;
		}
		[CompilerGenerated]
		set
		{
			_0024fLA = value;
		}
	}

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return _0024FLA;
		}
		[CompilerGenerated]
		set
		{
			_0024FLA = value;
		}
	}

	public PeakArenaPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024gLA;
		}
		[CompilerGenerated]
		set
		{
			_0024gLA = value;
		}
	}

	public PeakArenaPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GLA;
		}
		[CompilerGenerated]
		set
		{
			_0024GLA = value;
		}
	}

	public int BattleLastMillisecond
	{
		[CompilerGenerated]
		get
		{
			return _0024hLA;
		}
		[CompilerGenerated]
		set
		{
			_0024hLA = value;
		}
	}

	public bool HandledResult
	{
		[CompilerGenerated]
		get
		{
			return _0024HLA;
		}
		[CompilerGenerated]
		set
		{
			_0024HLA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iLA;
		}
		[CompilerGenerated]
		set
		{
			_0024iLA = value;
		}
	}

	public override BattleRecordType BattleRecordType
	{
		get
		{
			if (BattleType == 22)
			{
				return BattleRecordType.PeakArena;
			}
			if (BattleType == 75)
			{
				return BattleRecordType.PeakArenaOldWorld;
			}
			return BattleRecordType.PeakArenaPlus;
		}
	}

	public override string _0024ACd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PeakArenaPlayerSimpleInfo _0024Wjb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
