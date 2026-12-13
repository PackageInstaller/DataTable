using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SecretsBattleFinishResult
{
	[CompilerGenerated]
	private int _0024UOA;

	[CompilerGenerated]
	private bool _0024vOA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024VOA;

	public List<int> GainBoxes = new List<int>();

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> DailyRewards = new List<BagItem>();

	[CompilerGenerated]
	private List<BagItem> _0024wOA;

	[CompilerGenerated]
	private FriendAidRewardInfo _0024WOA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024UOA;
		}
		[CompilerGenerated]
		set
		{
			_0024UOA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024vOA;
		}
		[CompilerGenerated]
		set
		{
			_0024vOA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VOA;
		}
		[CompilerGenerated]
		set
		{
			_0024VOA = value;
		}
	}

	public List<BagItem> NoviceSpeedRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024wOA;
		}
		[CompilerGenerated]
		set
		{
			_0024wOA = value;
		}
	}

	public FriendAidRewardInfo FriendAidReward
	{
		[CompilerGenerated]
		get
		{
			return _0024WOA;
		}
		[CompilerGenerated]
		set
		{
			_0024WOA = value;
		}
	}
}
