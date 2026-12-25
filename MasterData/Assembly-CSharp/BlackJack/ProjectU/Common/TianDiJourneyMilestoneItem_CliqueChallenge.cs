using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_CliqueChallenge : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024GUA;

	[CompilerGenerated]
	private int _0024hUA;

	public int CliqueType
	{
		[CompilerGenerated]
		get
		{
			return _0024GUA;
		}
		[CompilerGenerated]
		set
		{
			_0024GUA = value;
		}
	}

	public int Mode
	{
		[CompilerGenerated]
		get
		{
			return _0024hUA;
		}
		[CompilerGenerated]
		set
		{
			_0024hUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge)
		{
			CliqueType = tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType;
			Mode = tianDiJourneyMilestoneItem_CliqueChallenge.Mode;
		}
	}

	public override bool _0024Tjd(TianDiJourneyMilestoneItem p1)
	{
		if (!base._0024Tjd(p1))
		{
			return false;
		}
		TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = (TianDiJourneyMilestoneItem_CliqueChallenge)p1;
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

	public override int _0024ujd(TianDiJourneyMilestoneItem p1)
	{
		int num = base._0024ujd(p1);
		if (num != 0)
		{
			return num;
		}
		if (!(p1 is TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge))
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
