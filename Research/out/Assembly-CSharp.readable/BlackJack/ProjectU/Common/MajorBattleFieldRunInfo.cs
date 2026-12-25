using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldRunInfo
{
	[CompilerGenerated]
	private int _0024mkA;

	[CompilerGenerated]
	private bool _0024MkA;

	[CompilerGenerated]
	private int _0024nkA = 1;

	[CompilerGenerated]
	private int _0024NkA;

	[CompilerGenerated]
	private int _0024okA;

	[CompilerGenerated]
	private int _0024OkA;

	[CompilerGenerated]
	private List<int> _0024pkA = new List<int>();

	[CompilerGenerated]
	private List<int> _0024PkA = new List<int>();

	[CompilerGenerated]
	private Dictionary<int, MajorBattleFieldTeamInfo> _0024qkA = new Dictionary<int, MajorBattleFieldTeamInfo>();

	[CompilerGenerated]
	private Dictionary<int, MajorBattleFieldGridInfo> _0024QkA = new Dictionary<int, MajorBattleFieldGridInfo>();

	[CompilerGenerated]
	private Dictionary<int, MajorBattleFieldRouteConnectivityConfig> _0024rkA = new Dictionary<int, MajorBattleFieldRouteConnectivityConfig>();

	[CompilerGenerated]
	private Dictionary<int, MajorBattleFieldEnemyInfo> _0024RkA = new Dictionary<int, MajorBattleFieldEnemyInfo>();

	[CompilerGenerated]
	private List<int> _0024skA = new List<int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024mkA;
		}
		[CompilerGenerated]
		set
		{
			_0024mkA = value;
		}
	}

	public bool IsFinish
	{
		[CompilerGenerated]
		get
		{
			return _0024MkA;
		}
		[CompilerGenerated]
		set
		{
			_0024MkA = value;
		}
	}

	public int Day
	{
		[CompilerGenerated]
		get
		{
			return _0024nkA;
		}
		[CompilerGenerated]
		set
		{
			_0024nkA = value;
		}
	}

	public int Supply
	{
		[CompilerGenerated]
		get
		{
			return _0024NkA;
		}
		[CompilerGenerated]
		set
		{
			_0024NkA = value;
		}
	}

	public int MaxSupply
	{
		[CompilerGenerated]
		get
		{
			return _0024okA;
		}
		[CompilerGenerated]
		set
		{
			_0024okA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024OkA;
		}
		[CompilerGenerated]
		set
		{
			_0024OkA = value;
		}
	}

	public List<int> CommanderCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024pkA;
		}
		[CompilerGenerated]
		set
		{
			_0024pkA = value;
		}
	}

	public List<int> DeputyCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024PkA;
		}
		[CompilerGenerated]
		set
		{
			_0024PkA = value;
		}
	}

	public Dictionary<int, MajorBattleFieldTeamInfo> Teams
	{
		[CompilerGenerated]
		get
		{
			return _0024qkA;
		}
		[CompilerGenerated]
		set
		{
			_0024qkA = value;
		}
	}

	public Dictionary<int, MajorBattleFieldGridInfo> Grids
	{
		[CompilerGenerated]
		get
		{
			return _0024QkA;
		}
		[CompilerGenerated]
		set
		{
			_0024QkA = value;
		}
	}

	public Dictionary<int, MajorBattleFieldRouteConnectivityConfig> Routes
	{
		[CompilerGenerated]
		get
		{
			return _0024rkA;
		}
		[CompilerGenerated]
		set
		{
			_0024rkA = value;
		}
	}

	public Dictionary<int, MajorBattleFieldEnemyInfo> Enemies
	{
		[CompilerGenerated]
		get
		{
			return _0024RkA;
		}
		[CompilerGenerated]
		set
		{
			_0024RkA = value;
		}
	}

	public List<int> CompletedEventIds
	{
		[CompilerGenerated]
		get
		{
			return _0024skA;
		}
		[CompilerGenerated]
		set
		{
			_0024skA = value;
		}
	}
}
