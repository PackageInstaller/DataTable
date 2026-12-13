using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardPhaseInfo
{
	[CompilerGenerated]
	private int _0024wlA;

	[CompilerGenerated]
	private DateTime _0024WlA;

	[CompilerGenerated]
	private List<AccumulateSelectCardMilestoneInfo> _0024xlA;

	[CompilerGenerated]
	private int _0024XlA;

	[CompilerGenerated]
	private bool _0024ylA;

	private ConfigDataAccumulateSelectCardPhaseInfo _0024YlA;

	public int PhaseId
	{
		[CompilerGenerated]
		get
		{
			return _0024wlA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wlA = value;
		}
	}

	public DateTime PhaseLastSelectCardTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WlA;
		}
		[CompilerGenerated]
		set
		{
			_0024WlA = value;
		}
	}

	public List<AccumulateSelectCardMilestoneInfo> MilestoneInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024xlA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xlA = value;
		}
	}

	public int PhaseSelectCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024XlA;
		}
		[CompilerGenerated]
		set
		{
			_0024XlA = value;
		}
	}

	public bool HasClaimedPhaseReward
	{
		[CompilerGenerated]
		get
		{
			return _0024ylA;
		}
		[CompilerGenerated]
		set
		{
			_0024ylA = value;
		}
	}

	public ConfigDataAccumulateSelectCardPhaseInfo ConfigData
	{
		get
		{
			if (_0024YlA == null)
			{
				_0024YlA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardPhaseInfo(PhaseId);
			}
			return _0024YlA;
		}
		private set
		{
			_0024YlA = value;
		}
	}

	public AccumulateSelectCardPhaseInfo(int _1)
	{
		PhaseId = _1;
		MilestoneInfos = new List<AccumulateSelectCardMilestoneInfo>();
	}
}
