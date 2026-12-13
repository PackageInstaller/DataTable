using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardMilestoneInfo
{
	[CompilerGenerated]
	private int _0024OKA;

	[CompilerGenerated]
	private int _0024pKA;

	[CompilerGenerated]
	private bool _0024PKA;

	private ConfigDataAccumulateSelectCardMilestoneInfo _0024qKA;

	public int MilestoneId
	{
		[CompilerGenerated]
		get
		{
			return _0024OKA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OKA = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024pKA;
		}
		[CompilerGenerated]
		set
		{
			_0024pKA = value;
		}
	}

	public bool HasClaimedMilestoneReward
	{
		[CompilerGenerated]
		get
		{
			return _0024PKA;
		}
		[CompilerGenerated]
		set
		{
			_0024PKA = value;
		}
	}

	public ConfigDataAccumulateSelectCardMilestoneInfo ConfigData
	{
		get
		{
			if (_0024qKA == null)
			{
				_0024qKA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardMilestoneInfo(MilestoneId);
			}
			return _0024qKA;
		}
		private set
		{
			_0024qKA = value;
		}
	}

	public AccumulateSelectCardMilestoneInfo(int _1)
	{
		MilestoneId = _1;
		ClaimedTopRewardIndex = -1;
	}
}
