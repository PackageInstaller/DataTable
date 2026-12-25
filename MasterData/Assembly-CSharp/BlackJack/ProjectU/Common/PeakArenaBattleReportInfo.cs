using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024HMA;

	[CompilerGenerated]
	private int _0024iMA;

	[CompilerGenerated]
	private int _0024IMA;

	[CompilerGenerated]
	private string _0024jMA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024JMA;

	[CompilerGenerated]
	private PeakArenaPlayerSimpleInfo _0024kMA;

	[CompilerGenerated]
	private int _0024KMA;

	[CompilerGenerated]
	private bool _0024lMA;

	[CompilerGenerated]
	private string _0024LMA;

	public int BattleMode
	{
		[CompilerGenerated]
		get
		{
			return _0024HMA;
		}
		[CompilerGenerated]
		set
		{
			_0024HMA = value;
		}
	}

	public int BattleIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024iMA;
		}
		[CompilerGenerated]
		set
		{
			_0024iMA = value;
		}
	}

	public int BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024IMA;
		}
		[CompilerGenerated]
		set
		{
			_0024IMA = value;
		}
	}

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return _0024jMA;
		}
		[CompilerGenerated]
		set
		{
			_0024jMA = value;
		}
	}

	public PeakArenaPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024JMA;
		}
		[CompilerGenerated]
		set
		{
			_0024JMA = value;
		}
	}

	public PeakArenaPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024kMA;
		}
		[CompilerGenerated]
		set
		{
			_0024kMA = value;
		}
	}

	public int BattleLastMillisecond
	{
		[CompilerGenerated]
		get
		{
			return _0024KMA;
		}
		[CompilerGenerated]
		set
		{
			_0024KMA = value;
		}
	}

	public bool HandledResult
	{
		[CompilerGenerated]
		get
		{
			return _0024lMA;
		}
		[CompilerGenerated]
		set
		{
			_0024lMA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024LMA;
		}
		[CompilerGenerated]
		set
		{
			_0024LMA = value;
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

	public override string _0024Eid(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PeakArenaPlayerSimpleInfo _0024gkb(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
