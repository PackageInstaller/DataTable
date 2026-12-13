using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_CliqueChallenge : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024dTA;

	[CompilerGenerated]
	private int _0024DTA;

	public int CliqueType
	{
		[CompilerGenerated]
		get
		{
			return _0024dTA;
		}
		[CompilerGenerated]
		set
		{
			_0024dTA = value;
		}
	}

	public int Mode
	{
		[CompilerGenerated]
		get
		{
			return _0024DTA;
		}
		[CompilerGenerated]
		set
		{
			_0024DTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge)
		{
			CliqueType = tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType;
			Mode = tianDiJourneyMilestoneItem_CliqueChallenge.Mode;
		}
	}

	public override bool _0024PDd(TianDiJourneyMilestoneItem _1)
	{
		if (!base._0024PDd(_1))
		{
			return false;
		}
		TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = (TianDiJourneyMilestoneItem_CliqueChallenge)_1;
		if (CliqueType != tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType)
		{
			return false;
		}
		if (Mode != tianDiJourneyMilestoneItem_CliqueChallenge.Mode)
		{
			return false;
		}
		return true;
	}

	public override int _0024qDd(TianDiJourneyMilestoneItem _1)
	{
		int num = base._0024qDd(_1);
		if (num != 0)
		{
			return num;
		}
		if (!(_1 is TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge))
		{
			return -1;
		}
		if (CliqueType != tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType)
		{
			return CliqueType.CompareTo(tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType);
		}
		if (Mode != tianDiJourneyMilestoneItem_CliqueChallenge.Mode)
		{
			return Mode.CompareTo(tianDiJourneyMilestoneItem_CliqueChallenge.Mode);
		}
		return 0;
	}
}
