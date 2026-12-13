using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024OmA;

	[CompilerGenerated]
	private int _0024pmA;

	[CompilerGenerated]
	private int _0024PmA;

	[CompilerGenerated]
	private string _0024qmA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024QmA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024rmA;

	[CompilerGenerated]
	private int _0024RmA;

	[CompilerGenerated]
	private bool _0024smA;

	[CompilerGenerated]
	private string _0024SmA;

	public int BattleMode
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

	public int BattleIndex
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

	public int BattleType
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

	public string ReportName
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

	public PeakArenaPlayerSimpleInfo AttackerInfo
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

	public PeakArenaPlayerSimpleInfo DefenderInfo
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

	public int BattleLastMillisecond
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

	public bool HandledResult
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

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SmA;
		}
		[CompilerGenerated]
		set
		{
			_0024SmA = value;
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

	public override string _0024Chd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PeakArenaPlayerSimpleInfo _0024aJb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
