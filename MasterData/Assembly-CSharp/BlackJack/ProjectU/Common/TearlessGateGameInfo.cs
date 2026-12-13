using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateGameInfo
{
	[CompilerGenerated]
	private int _0024ISA;

	[CompilerGenerated]
	private int _0024jSA;

	[CompilerGenerated]
	private int _0024JSA;

	public List<TearlessGateLevelInfo> LevelInfos = new List<TearlessGateLevelInfo>();

	[CompilerGenerated]
	private int _0024kSA;

	[CompilerGenerated]
	private int _0024KSA;

	public Dictionary<int, TearlessGateLevelExtraInfo> Level2ExtraInfo = new Dictionary<int, TearlessGateLevelExtraInfo>();

	[CompilerGenerated]
	private int _0024lSA;

	[CompilerGenerated]
	private int _0024LSA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public List<int> UsedBattleActiveItems = new List<int>();

	public TearlessGateStatInfo StatInfo = new TearlessGateStatInfo();

	public Dictionary<int, TearlessGateStatInfo> LevelStatInfo = new Dictionary<int, TearlessGateStatInfo>();

	[CompilerGenerated]
	private TearlessGateResidentShopInfo _0024mSA;

	public List<int> UsedFaBaoList = new List<int>();

	[CompilerGenerated]
	private int _0024MSA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024ISA;
		}
		[CompilerGenerated]
		set
		{
			_0024ISA = value;
		}
	}

	public int LevelGroupConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024jSA;
		}
		[CompilerGenerated]
		set
		{
			_0024jSA = value;
		}
	}

	public int CurLevelIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024JSA;
		}
		[CompilerGenerated]
		set
		{
			_0024JSA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024kSA;
		}
		[CompilerGenerated]
		set
		{
			_0024kSA = value;
		}
	}

	public int TotalLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024KSA;
		}
		[CompilerGenerated]
		set
		{
			_0024KSA = value;
		}
	}

	public int FatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024lSA;
		}
		[CompilerGenerated]
		set
		{
			_0024lSA = value;
		}
	}

	public int MaxFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024LSA;
		}
		[CompilerGenerated]
		set
		{
			_0024LSA = value;
		}
	}

	public TearlessGateResidentShopInfo ResidentShopInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024mSA;
		}
		[CompilerGenerated]
		set
		{
			_0024mSA = value;
		}
	}

	public int FabaoEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024MSA;
		}
		[CompilerGenerated]
		set
		{
			_0024MSA = value;
		}
	}
}
