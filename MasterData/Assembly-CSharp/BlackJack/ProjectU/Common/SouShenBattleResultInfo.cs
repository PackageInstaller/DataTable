using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleResultInfo
{
	public const int BattleGuildHall_Boss = 1;

	public const int BattleGuildHall_MonsterRefiner = 2;

	public const int BattleGuildHall_MonsterRefiner_GMTEST = 3;

	[CompilerGenerated]
	private int _0024FsA;

	[CompilerGenerated]
	private bool _0024gsA;

	[CompilerGenerated]
	private int _0024GsA;

	[CompilerGenerated]
	private int _0024hsA;

	[CompilerGenerated]
	private bool _0024HsA;

	[CompilerGenerated]
	private int _0024isA;

	[CompilerGenerated]
	private List<int> _0024IsA;

	[CompilerGenerated]
	private List<BagItem> _0024jsA;

	[CompilerGenerated]
	private List<int> _0024JsA;

	[CompilerGenerated]
	private List<int> _0024ksA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024FsA;
		}
		[CompilerGenerated]
		set
		{
			_0024FsA = value;
		}
	}

	public bool FromGuildHall
	{
		[CompilerGenerated]
		get
		{
			return _0024gsA;
		}
		[CompilerGenerated]
		set
		{
			_0024gsA = value;
		}
	}

	public int Param1
	{
		[CompilerGenerated]
		get
		{
			return _0024GsA;
		}
		[CompilerGenerated]
		set
		{
			_0024GsA = value;
		}
	}

	public int Param2
	{
		[CompilerGenerated]
		get
		{
			return _0024hsA;
		}
		[CompilerGenerated]
		set
		{
			_0024hsA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024HsA;
		}
		[CompilerGenerated]
		set
		{
			_0024HsA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024isA;
		}
		[CompilerGenerated]
		set
		{
			_0024isA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024IsA;
		}
		[CompilerGenerated]
		set
		{
			_0024IsA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024jsA;
		}
		[CompilerGenerated]
		set
		{
			_0024jsA = value;
		}
	}

	public List<int> RollCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024JsA;
		}
		[CompilerGenerated]
		set
		{
			_0024JsA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ksA;
		}
		[CompilerGenerated]
		set
		{
			_0024ksA = value;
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
