using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupBattleResult
{
	[CompilerGenerated]
	private int _0024LwA;

	[CompilerGenerated]
	private List<BagItem> _0024mwA;

	[CompilerGenerated]
	private List<BagItem> _0024MwA;

	[CompilerGenerated]
	private List<RewardSlotKey> _0024nwA;

	[CompilerGenerated]
	private int _0024NwA;

	[CompilerGenerated]
	private bool _0024owA;

	[CompilerGenerated]
	private List<int> _0024OwA;

	[CompilerGenerated]
	private List<int> _0024pwA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024LwA;
		}
		[CompilerGenerated]
		set
		{
			_0024LwA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024mwA;
		}
		[CompilerGenerated]
		set
		{
			_0024mwA = value;
		}
	}

	public List<BagItem> AchievementRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024MwA;
		}
		[CompilerGenerated]
		set
		{
			_0024MwA = value;
		}
	}

	public List<RewardSlotKey> RewardSlots
	{
		[CompilerGenerated]
		get
		{
			return _0024nwA;
		}
		[CompilerGenerated]
		set
		{
			_0024nwA = value;
		}
	}

	public int NewProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024NwA;
		}
		[CompilerGenerated]
		set
		{
			_0024NwA = value;
		}
	}

	public bool ChallengeUnlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024owA;
		}
		[CompilerGenerated]
		set
		{
			_0024owA = value;
		}
	}

	public List<int> FinishedLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024OwA;
		}
		[CompilerGenerated]
		set
		{
			_0024OwA = value;
		}
	}

	public List<int> CompletedAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024pwA;
		}
		[CompilerGenerated]
		set
		{
			_0024pwA = value;
		}
	}
}
