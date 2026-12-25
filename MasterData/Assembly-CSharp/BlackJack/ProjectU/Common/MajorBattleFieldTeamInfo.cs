using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldTeamInfo
{
	[CompilerGenerated]
	private int _0024SkA;

	[CompilerGenerated]
	private List<int> _0024tkA = new List<int>();

	[CompilerGenerated]
	private bool _0024TkA;

	[CompilerGenerated]
	private int _0024ukA;

	[CompilerGenerated]
	private int _0024UkA;

	[CompilerGenerated]
	private int _0024vkA;

	[CompilerGenerated]
	private MajorBattleFieldTeamBattleInfo _0024VkA;

	[CompilerGenerated]
	private int _0024wkA;

	[CompilerGenerated]
	private int _0024WkA;

	[CompilerGenerated]
	private int _0024xkA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024Mnb = new Dictionary<int, int>();

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024SkA;
		}
		[CompilerGenerated]
		set
		{
			_0024SkA = value;
		}
	}

	public List<int> DeputyCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024tkA;
		}
		[CompilerGenerated]
		set
		{
			_0024tkA = value;
		}
	}

	public bool IsDeployed
	{
		[CompilerGenerated]
		get
		{
			return _0024TkA;
		}
		[CompilerGenerated]
		set
		{
			_0024TkA = value;
		}
	}

	public int GridId
	{
		[CompilerGenerated]
		get
		{
			return _0024ukA;
		}
		[CompilerGenerated]
		set
		{
			_0024ukA = value;
		}
	}

	public int ActionCountUsed
	{
		[CompilerGenerated]
		get
		{
			return _0024UkA;
		}
		[CompilerGenerated]
		set
		{
			_0024UkA = value;
		}
	}

	public int BattleWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024vkA;
		}
		[CompilerGenerated]
		set
		{
			_0024vkA = value;
		}
	}

	public MajorBattleFieldTeamBattleInfo BattleInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VkA;
		}
		[CompilerGenerated]
		set
		{
			_0024VkA = value;
		}
	}

	public int CommanderCharId => TeamId;

	public int ExtraMoveCost
	{
		[CompilerGenerated]
		get
		{
			return _0024wkA;
		}
		[CompilerGenerated]
		set
		{
			_0024wkA = value;
		}
	}

	public int ExtraDailyActionCount
	{
		[CompilerGenerated]
		get
		{
			return _0024WkA;
		}
		[CompilerGenerated]
		set
		{
			_0024WkA = value;
		}
	}

	public int LastReturnDay
	{
		[CompilerGenerated]
		get
		{
			return _0024xkA;
		}
		[CompilerGenerated]
		set
		{
			_0024xkA = value;
		}
	}

	public Dictionary<int, int> CharHpRemainPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024Mnb;
		}
		[CompilerGenerated]
		set
		{
			_0024Mnb = value;
		}
	}
}
