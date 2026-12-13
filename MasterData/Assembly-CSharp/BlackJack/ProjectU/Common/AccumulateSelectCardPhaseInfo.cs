using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardPhaseInfo
{
	[CompilerGenerated]
	private int _0024LKA;

	[CompilerGenerated]
	private DateTime _0024mKA;

	[CompilerGenerated]
	private List<AccumulateSelectCardMilestoneInfo> _0024MKA;

	[CompilerGenerated]
	private int _0024nKA;

	[CompilerGenerated]
	private bool _0024NKA;

	private ConfigDataAccumulateSelectCardPhaseInfo _0024oKA;

	public int PhaseId
	{
		[CompilerGenerated]
		get
		{
			return _0024LKA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LKA = value;
		}
	}

	public DateTime PhaseLastSelectCardTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mKA;
		}
		[CompilerGenerated]
		set
		{
			_0024mKA = value;
		}
	}

	public List<AccumulateSelectCardMilestoneInfo> MilestoneInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024MKA;
		}
		[CompilerGenerated]
		private set
		{
			_0024MKA = value;
		}
	}

	public int PhaseSelectCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024nKA;
		}
		[CompilerGenerated]
		set
		{
			_0024nKA = value;
		}
	}

	public bool HasClaimedPhaseReward
	{
		[CompilerGenerated]
		get
		{
			return _0024NKA;
		}
		[CompilerGenerated]
		set
		{
			_0024NKA = value;
		}
	}

	public ConfigDataAccumulateSelectCardPhaseInfo ConfigData
	{
		get
		{
			if (_0024oKA == null)
			{
				_0024oKA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardPhaseInfo(PhaseId);
			}
			return _0024oKA;
		}
		private set
		{
			_0024oKA = value;
		}
	}

	public AccumulateSelectCardPhaseInfo(int _1)
	{
		PhaseId = _1;
		MilestoneInfos = new List<AccumulateSelectCardMilestoneInfo>();
	}
}
