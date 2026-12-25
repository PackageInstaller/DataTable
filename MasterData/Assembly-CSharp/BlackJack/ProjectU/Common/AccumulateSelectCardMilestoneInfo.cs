using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardMilestoneInfo
{
	[CompilerGenerated]
	private int _0024sLA;

	[CompilerGenerated]
	private int _0024SLA;

	[CompilerGenerated]
	private bool _0024tLA;

	private ConfigDataAccumulateSelectCardMilestoneInfo _0024TLA;

	public int MilestoneId
	{
		[CompilerGenerated]
		get
		{
			return _0024sLA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sLA = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024SLA;
		}
		[CompilerGenerated]
		set
		{
			_0024SLA = value;
		}
	}

	public bool HasClaimedMilestoneReward
	{
		[CompilerGenerated]
		get
		{
			return _0024tLA;
		}
		[CompilerGenerated]
		set
		{
			_0024tLA = value;
		}
	}

	public ConfigDataAccumulateSelectCardMilestoneInfo ConfigData
	{
		get
		{
			if (_0024TLA == null)
			{
				_0024TLA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardMilestoneInfo(MilestoneId);
			}
			return _0024TLA;
		}
		private set
		{
			_0024TLA = value;
		}
	}

	public AccumulateSelectCardMilestoneInfo(int p1)
	{
		MilestoneId = p1;
		ClaimedTopRewardIndex = -1;
	}
}
