using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SecretsBattleFinishResult
{
	[CompilerGenerated]
	private int _0024NpA;

	[CompilerGenerated]
	private bool _0024opA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024OpA;

	public List<int> GainBoxes = new List<int>();

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> DailyRewards = new List<BagItem>();

	[CompilerGenerated]
	private List<BagItem> _0024ppA;

	[CompilerGenerated]
	private FriendAidRewardInfo _0024PpA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024NpA;
		}
		[CompilerGenerated]
		set
		{
			_0024NpA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024opA;
		}
		[CompilerGenerated]
		set
		{
			_0024opA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OpA;
		}
		[CompilerGenerated]
		set
		{
			_0024OpA = value;
		}
	}

	public List<BagItem> NoviceSpeedRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024ppA;
		}
		[CompilerGenerated]
		set
		{
			_0024ppA = value;
		}
	}

	public FriendAidRewardInfo FriendAidReward
	{
		[CompilerGenerated]
		get
		{
			return _0024PpA;
		}
		[CompilerGenerated]
		set
		{
			_0024PpA = value;
		}
	}
}
