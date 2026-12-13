using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleResultInfo
{
	public const int BattleGuildHall_Boss = 1;

	public const int BattleGuildHall_MonsterRefiner = 2;

	public const int BattleGuildHall_MonsterRefiner_GMTEST = 3;

	[CompilerGenerated]
	private int _0024vrA;

	[CompilerGenerated]
	private bool _0024VrA;

	[CompilerGenerated]
	private int _0024wrA;

	[CompilerGenerated]
	private int _0024WrA;

	[CompilerGenerated]
	private bool _0024xrA;

	[CompilerGenerated]
	private int _0024XrA;

	[CompilerGenerated]
	private List<int> _0024yrA;

	[CompilerGenerated]
	private List<BagItem> _0024YrA;

	[CompilerGenerated]
	private List<int> _0024zrA;

	[CompilerGenerated]
	private List<int> _0024ZrA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024vrA;
		}
		[CompilerGenerated]
		set
		{
			_0024vrA = value;
		}
	}

	public bool FromGuildHall
	{
		[CompilerGenerated]
		get
		{
			return _0024VrA;
		}
		[CompilerGenerated]
		set
		{
			_0024VrA = value;
		}
	}

	public int Param1
	{
		[CompilerGenerated]
		get
		{
			return _0024wrA;
		}
		[CompilerGenerated]
		set
		{
			_0024wrA = value;
		}
	}

	public int Param2
	{
		[CompilerGenerated]
		get
		{
			return _0024WrA;
		}
		[CompilerGenerated]
		set
		{
			_0024WrA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024xrA;
		}
		[CompilerGenerated]
		set
		{
			_0024xrA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024XrA;
		}
		[CompilerGenerated]
		set
		{
			_0024XrA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024yrA;
		}
		[CompilerGenerated]
		set
		{
			_0024yrA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024YrA;
		}
		[CompilerGenerated]
		set
		{
			_0024YrA = value;
		}
	}

	public List<int> RollCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zrA;
		}
		[CompilerGenerated]
		set
		{
			_0024zrA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ZrA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZrA = value;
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
