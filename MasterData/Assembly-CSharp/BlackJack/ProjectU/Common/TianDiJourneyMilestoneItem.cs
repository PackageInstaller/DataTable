using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private TianDiJourneyMilestoneType _0024guA;

	[CompilerGenerated]
	private DateTime _0024GuA;

	[CompilerGenerated]
	private int _0024huA;

	[CompilerGenerated]
	private int _0024HuA;

	public TianDiJourneyMilestoneType MilestoneItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024guA;
		}
		[CompilerGenerated]
		set
		{
			_0024guA = value;
		}
	}

	public DateTime ReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024GuA;
		}
		[CompilerGenerated]
		set
		{
			_0024GuA = value;
		}
	}

	public int KeyId
	{
		[CompilerGenerated]
		get
		{
			return _0024huA;
		}
		[CompilerGenerated]
		set
		{
			_0024huA = value;
		}
	}

	public int Value
	{
		[CompilerGenerated]
		get
		{
			return _0024HuA;
		}
		[CompilerGenerated]
		set
		{
			_0024HuA = value;
		}
	}

	public virtual void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		if (_1 != null)
		{
			MilestoneItemType = _1.MilestoneItemType;
			ReachTime = _1.ReachTime;
			KeyId = _1.KeyId;
			Value = _1.Value;
		}
	}

	public virtual bool _0024Rid(TianDiJourneyMilestoneItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (MilestoneItemType != _1.MilestoneItemType)
		{
			return false;
		}
		if (KeyId != _1.KeyId)
		{
			return false;
		}
		if (Value != _1.Value)
		{
			return false;
		}
		return true;
	}

	public virtual int _0024sid(TianDiJourneyMilestoneItem _1)
	{
		if (ReachTime != _1.ReachTime)
		{
			return ReachTime.CompareTo(_1.ReachTime);
		}
		if (MilestoneItemType != _1.MilestoneItemType)
		{
			return MilestoneItemType.CompareTo(_1.MilestoneItemType);
		}
		if (KeyId != _1.KeyId)
		{
			return KeyId.CompareTo(_1.KeyId);
		}
		return 0;
	}
}
