using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardMilestoneInfo
{
	[CompilerGenerated]
	private int _0024zlA;

	[CompilerGenerated]
	private int _0024ZlA;

	[CompilerGenerated]
	private bool _0024aLA;

	private ConfigDataAccumulateSelectCardMilestoneInfo _0024ALA;

	public int MilestoneId
	{
		[CompilerGenerated]
		get
		{
			return _0024zlA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zlA = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ZlA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZlA = value;
		}
	}

	public bool HasClaimedMilestoneReward
	{
		[CompilerGenerated]
		get
		{
			return _0024aLA;
		}
		[CompilerGenerated]
		set
		{
			_0024aLA = value;
		}
	}

	public ConfigDataAccumulateSelectCardMilestoneInfo ConfigData
	{
		get
		{
			if (_0024ALA == null)
			{
				_0024ALA = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardMilestoneInfo(MilestoneId);
			}
			return _0024ALA;
		}
		private set
		{
			_0024ALA = value;
		}
	}

	public AccumulateSelectCardMilestoneInfo(int _1)
	{
		MilestoneId = _1;
		ClaimedTopRewardIndex = -1;
	}
}
