using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private TianDiJourneyMilestoneType _0024zuA;

	[CompilerGenerated]
	private DateTime _0024ZuA;

	[CompilerGenerated]
	private int _0024aUA;

	[CompilerGenerated]
	private int _0024AUA;

	public TianDiJourneyMilestoneType MilestoneItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024zuA;
		}
		[CompilerGenerated]
		set
		{
			_0024zuA = value;
		}
	}

	public DateTime ReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZuA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZuA = value;
		}
	}

	public int KeyId
	{
		[CompilerGenerated]
		get
		{
			return _0024aUA;
		}
		[CompilerGenerated]
		set
		{
			_0024aUA = value;
		}
	}

	public int Value
	{
		[CompilerGenerated]
		get
		{
			return _0024AUA;
		}
		[CompilerGenerated]
		set
		{
			_0024AUA = value;
		}
	}

	public virtual void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		if (p1 != null)
		{
			MilestoneItemType = p1.MilestoneItemType;
			ReachTime = p1.ReachTime;
			KeyId = p1.KeyId;
			Value = p1.Value;
		}
	}

	public virtual bool _0024Tjd(TianDiJourneyMilestoneItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (MilestoneItemType != p1.MilestoneItemType)
		{
			return false;
		}
		if (KeyId != p1.KeyId)
		{
			return false;
		}
		if (Value != p1.Value)
		{
			return false;
		}
		return true;
	}

	public virtual int _0024ujd(TianDiJourneyMilestoneItem p1)
	{
		if (ReachTime != p1.ReachTime)
		{
			return ReachTime.CompareTo(p1.ReachTime);
		}
		if (MilestoneItemType != p1.MilestoneItemType)
		{
			return MilestoneItemType.CompareTo(p1.MilestoneItemType);
		}
		if (KeyId != p1.KeyId)
		{
			return KeyId.CompareTo(p1.KeyId);
		}
		return 0;
	}
}
