using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateGameInfo
{
	[CompilerGenerated]
	private int _0024mTA;

	[CompilerGenerated]
	private int _0024MTA;

	[CompilerGenerated]
	private int _0024nTA;

	public List<TearlessGateLevelInfo> LevelInfos = new List<TearlessGateLevelInfo>();

	[CompilerGenerated]
	private int _0024NTA;

	[CompilerGenerated]
	private int _0024oTA;

	public Dictionary<int, TearlessGateLevelExtraInfo> Level2ExtraInfo = new Dictionary<int, TearlessGateLevelExtraInfo>();

	[CompilerGenerated]
	private int _0024OTA;

	[CompilerGenerated]
	private int _0024pTA;

	public HashSet<int> DeadCharIds = new HashSet<int>();

	public List<int> UsedBattleActiveItems = new List<int>();

	public TearlessGateStatInfo StatInfo = new TearlessGateStatInfo();

	public Dictionary<int, TearlessGateStatInfo> LevelStatInfo = new Dictionary<int, TearlessGateStatInfo>();

	[CompilerGenerated]
	private TearlessGateResidentShopInfo _0024PTA;

	public List<int> UsedFaBaoList = new List<int>();

	[CompilerGenerated]
	private int _0024qTA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024mTA;
		}
		[CompilerGenerated]
		set
		{
			_0024mTA = value;
		}
	}

	public int LevelGroupConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024MTA;
		}
		[CompilerGenerated]
		set
		{
			_0024MTA = value;
		}
	}

	public int CurLevelIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024nTA;
		}
		[CompilerGenerated]
		set
		{
			_0024nTA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024NTA;
		}
		[CompilerGenerated]
		set
		{
			_0024NTA = value;
		}
	}

	public int TotalLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024oTA;
		}
		[CompilerGenerated]
		set
		{
			_0024oTA = value;
		}
	}

	public int FatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024OTA;
		}
		[CompilerGenerated]
		set
		{
			_0024OTA = value;
		}
	}

	public int MaxFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024pTA;
		}
		[CompilerGenerated]
		set
		{
			_0024pTA = value;
		}
	}

	public TearlessGateResidentShopInfo ResidentShopInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PTA;
		}
		[CompilerGenerated]
		set
		{
			_0024PTA = value;
		}
	}

	public int FabaoEnergy
	{
		[CompilerGenerated]
		get
		{
			return _0024qTA;
		}
		[CompilerGenerated]
		set
		{
			_0024qTA = value;
		}
	}
}
