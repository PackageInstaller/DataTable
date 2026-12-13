using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SecretsBattleFinishResult
{
	[CompilerGenerated]
	private int _0024koA;

	[CompilerGenerated]
	private bool _0024KoA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024loA;

	public List<int> GainBoxes = new List<int>();

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> DailyRewards = new List<BagItem>();

	[CompilerGenerated]
	private List<BagItem> _0024LoA;

	[CompilerGenerated]
	private FriendAidRewardInfo _0024moA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024koA;
		}
		[CompilerGenerated]
		set
		{
			_0024koA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024KoA;
		}
		[CompilerGenerated]
		set
		{
			_0024KoA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024loA;
		}
		[CompilerGenerated]
		set
		{
			_0024loA = value;
		}
	}

	public List<BagItem> NoviceSpeedRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024LoA;
		}
		[CompilerGenerated]
		set
		{
			_0024LoA = value;
		}
	}

	public FriendAidRewardInfo FriendAidReward
	{
		[CompilerGenerated]
		get
		{
			return _0024moA;
		}
		[CompilerGenerated]
		set
		{
			_0024moA = value;
		}
	}
}
