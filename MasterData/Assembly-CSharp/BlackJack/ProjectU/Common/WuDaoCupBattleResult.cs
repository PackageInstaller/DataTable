using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupBattleResult
{
	[CompilerGenerated]
	private int _0024hWA;

	[CompilerGenerated]
	private List<BagItem> _0024HWA;

	[CompilerGenerated]
	private List<BagItem> _0024iWA;

	[CompilerGenerated]
	private List<RewardSlotKey> _0024IWA;

	[CompilerGenerated]
	private int _0024jWA;

	[CompilerGenerated]
	private bool _0024JWA;

	[CompilerGenerated]
	private List<int> _0024kWA;

	[CompilerGenerated]
	private List<int> _0024KWA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024hWA;
		}
		[CompilerGenerated]
		set
		{
			_0024hWA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024HWA;
		}
		[CompilerGenerated]
		set
		{
			_0024HWA = value;
		}
	}

	public List<BagItem> AchievementRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024iWA;
		}
		[CompilerGenerated]
		set
		{
			_0024iWA = value;
		}
	}

	public List<RewardSlotKey> RewardSlots
	{
		[CompilerGenerated]
		get
		{
			return _0024IWA;
		}
		[CompilerGenerated]
		set
		{
			_0024IWA = value;
		}
	}

	public int NewProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024jWA;
		}
		[CompilerGenerated]
		set
		{
			_0024jWA = value;
		}
	}

	public bool ChallengeUnlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024JWA;
		}
		[CompilerGenerated]
		set
		{
			_0024JWA = value;
		}
	}

	public List<int> FinishedLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024kWA;
		}
		[CompilerGenerated]
		set
		{
			_0024kWA = value;
		}
	}

	public List<int> CompletedAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024KWA;
		}
		[CompilerGenerated]
		set
		{
			_0024KWA = value;
		}
	}
}
