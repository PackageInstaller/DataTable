using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleResultInfo
{
	public const int BattleGuildHall_Boss = 1;

	public const int BattleGuildHall_MonsterRefiner = 2;

	public const int BattleGuildHall_MonsterRefiner_GMTEST = 3;

	[CompilerGenerated]
	private int _0024YsA;

	[CompilerGenerated]
	private bool _0024zsA;

	[CompilerGenerated]
	private int _0024ZsA;

	[CompilerGenerated]
	private int _0024aSA;

	[CompilerGenerated]
	private bool _0024ASA;

	[CompilerGenerated]
	private int _0024bSA;

	[CompilerGenerated]
	private List<int> _0024BSA;

	[CompilerGenerated]
	private List<BagItem> _0024cSA;

	[CompilerGenerated]
	private List<int> _0024CSA;

	[CompilerGenerated]
	private List<int> _0024dSA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024YsA;
		}
		[CompilerGenerated]
		set
		{
			_0024YsA = value;
		}
	}

	public bool FromGuildHall
	{
		[CompilerGenerated]
		get
		{
			return _0024zsA;
		}
		[CompilerGenerated]
		set
		{
			_0024zsA = value;
		}
	}

	public int Param1
	{
		[CompilerGenerated]
		get
		{
			return _0024ZsA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZsA = value;
		}
	}

	public int Param2
	{
		[CompilerGenerated]
		get
		{
			return _0024aSA;
		}
		[CompilerGenerated]
		set
		{
			_0024aSA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024ASA;
		}
		[CompilerGenerated]
		set
		{
			_0024ASA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024bSA;
		}
		[CompilerGenerated]
		set
		{
			_0024bSA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024BSA;
		}
		[CompilerGenerated]
		set
		{
			_0024BSA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024cSA;
		}
		[CompilerGenerated]
		set
		{
			_0024cSA = value;
		}
	}

	public List<int> RollCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024CSA;
		}
		[CompilerGenerated]
		set
		{
			_0024CSA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024dSA;
		}
		[CompilerGenerated]
		set
		{
			_0024dSA = value;
		}
	}

	public SouShenBattleResultInfo()
	{
		ErrCode = 0;
		FromGuildHall = true;
		Param1 = 0;
		Param2 = 0;
		Rewards = new List<BagItem>();
		RollCardIds = new List<int>();
		BattleDamage = 0;
		DamageRewards = new List<int>();
		GainAchievementIds = new List<int>();
	}
}
