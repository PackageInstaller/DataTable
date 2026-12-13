using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private TianDiJourneyMilestoneType _0024VtA;

	[CompilerGenerated]
	private DateTime _0024wtA;

	[CompilerGenerated]
	private int _0024WtA;

	[CompilerGenerated]
	private int _0024xtA;

	public TianDiJourneyMilestoneType MilestoneItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024VtA;
		}
		[CompilerGenerated]
		set
		{
			_0024VtA = value;
		}
	}

	public DateTime ReachTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wtA;
		}
		[CompilerGenerated]
		set
		{
			_0024wtA = value;
		}
	}

	public int KeyId
	{
		[CompilerGenerated]
		get
		{
			return _0024WtA;
		}
		[CompilerGenerated]
		set
		{
			_0024WtA = value;
		}
	}

	public int Value
	{
		[CompilerGenerated]
		get
		{
			return _0024xtA;
		}
		[CompilerGenerated]
		set
		{
			_0024xtA = value;
		}
	}

	public virtual void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		if (_1 != null)
		{
			MilestoneItemType = _1.MilestoneItemType;
			ReachTime = _1.ReachTime;
			KeyId = _1.KeyId;
			Value = _1.Value;
		}
	}

	public virtual bool _0024PDd(TianDiJourneyMilestoneItem _1)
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

	public virtual int _0024qDd(TianDiJourneyMilestoneItem _1)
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
