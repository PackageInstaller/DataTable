using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateGameInfo
{
	[CompilerGenerated]
	private int _0024ttA;

	[CompilerGenerated]
	private int _0024TtA;

	[CompilerGenerated]
	private int _0024utA;

	public List<TearlessGateLevelInfo> LevelInfos = new List<TearlessGateLevelInfo>();

	[CompilerGenerated]
	private int _0024UtA;

	[CompilerGenerated]
	private int _0024vtA;

	public Dictionary<int, TearlessGateLevelExtraInfo> Level2ExtraInfo = new Dictionary<int, TearlessGateLevelExtraInfo>();

	[CompilerGenerated]
	private int _0024VtA;

	[CompilerGenerated]
	private int _0024wtA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public List<int> UsedBattleActiveItems = new List<int>();

	public TearlessGateStatInfo StatInfo = new TearlessGateStatInfo();

	public Dictionary<int, TearlessGateStatInfo> LevelStatInfo = new Dictionary<int, TearlessGateStatInfo>();

	[CompilerGenerated]
	private TearlessGateResidentShopInfo _0024WtA;

	public List<int> UsedFaBaoList = new List<int>();

	[CompilerGenerated]
	private int _0024xtA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024ttA;
		}
		[CompilerGenerated]
		set
		{
			_0024ttA = value;
		}
	}

	public int LevelGroupConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024TtA;
		}
		[CompilerGenerated]
		set
		{
			_0024TtA = value;
		}
	}

	public int CurLevelIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024utA;
		}
		[CompilerGenerated]
		set
		{
			_0024utA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024UtA;
		}
		[CompilerGenerated]
		set
		{
			_0024UtA = value;
		}
	}

	public int TotalLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024vtA;
		}
		[CompilerGenerated]
		set
		{
			_0024vtA = value;
		}
	}

	public int FatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024VtA;
		}
		[CompilerGenerated]
		set
		{
			_0024VtA = value;
		}
	}

	public int MaxFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024wtA;
		}
		[CompilerGenerated]
		set
		{
			_0024wtA = value;
		}
	}

	public TearlessGateResidentShopInfo ResidentShopInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024WtA;
		}
		[CompilerGenerated]
		set
		{
			_0024WtA = value;
		}
	}

	public int FabaoEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024xtA;
		}
		[CompilerGenerated]
		set
		{
			_0024xtA = value;
		}
	}
}
