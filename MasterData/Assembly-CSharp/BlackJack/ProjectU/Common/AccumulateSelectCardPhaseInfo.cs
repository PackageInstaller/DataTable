using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardPhaseInfo
{
	[CompilerGenerated]
	private int _0024pLA;

	[CompilerGenerated]
	private DateTime _0024PLA;

	[CompilerGenerated]
	private List<AccumulateSelectCardMilestoneInfo> _0024qLA;

	[CompilerGenerated]
	private int _0024QLA;

	[CompilerGenerated]
	private bool _0024rLA;

	private ConfigDataAccumulateSelectCardPhaseInfo _0024RLA;

	public int PhaseId
	{
		[CompilerGenerated]
		get
		{
			return _0024pLA;
		}
		[CompilerGenerated]
		private set
		{
			_0024pLA = value;
		}
	}

	public DateTime PhaseLastSelectCardTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PLA;
		}
		[CompilerGenerated]
		set
		{
			_0024PLA = value;
		}
	}

	public List<AccumulateSelectCardMilestoneInfo> MilestoneInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024qLA;
		}
		[CompilerGenerated]
		private set
		{
			_0024qLA = value;
		}
	}

	public int PhaseSelectCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024QLA;
		}
		[CompilerGenerated]
		set
		{
			_0024QLA = value;
		}
	}

	public bool HasClaimedPhaseReward
	{
		[CompilerGenerated]
		get
		{
			return _0024rLA;
		}
		[CompilerGenerated]
		set
		{
			_0024rLA = value;
		}
	}

	public ConfigDataAccumulateSelectCardPhaseInfo ConfigData
	{
		get
		{
			if (_0024RLA == null)
			{
				_0024RLA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardPhaseInfo(PhaseId);
			}
			return _0024RLA;
		}
		private set
		{
			_0024RLA = value;
		}
	}

	public AccumulateSelectCardPhaseInfo(int p1)
	{
		PhaseId = p1;
		MilestoneInfos = new List<AccumulateSelectCardMilestoneInfo>();
	}
}
