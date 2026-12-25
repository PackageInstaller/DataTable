using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GameSessionInitInfo
{
	[CompilerGenerated]
	private BattleType _0024vhA;

	public Dictionary<GameInitParamType, int> BattleParamExts = new Dictionary<GameInitParamType, int>();

	public List<int> BattleParams = new List<int>();

	[CompilerGenerated]
	private int _0024VhA;

	[CompilerGenerated]
	private int _0024whA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo> _0024WhA;

	[CompilerGenerated]
	private List<GameSessionControllerInfo> _0024xhA;

	[CompilerGenerated]
	private List<PlayerEnvironmentInfo> _0024XhA;

	[CompilerGenerated]
	private List<int> _0024yhA;

	[CompilerGenerated]
	private List<int> _0024YhA;

	[CompilerGenerated]
	private TeamType _0024zhA;

	[CompilerGenerated]
	private int _0024ZhA;

	[CompilerGenerated]
	private int _0024aHA;

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024vhA;
		}
		[CompilerGenerated]
		set
		{
			_0024vhA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024VhA;
		}
		[CompilerGenerated]
		set
		{
			_0024VhA = value;
		}
	}

	public int BattleRandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024whA;
		}
		[CompilerGenerated]
		set
		{
			_0024whA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo> Formations
	{
		[CompilerGenerated]
		get
		{
			return _0024WhA;
		}
		[CompilerGenerated]
		set
		{
			_0024WhA = value;
		}
	}

	public List<GameSessionControllerInfo> ControllerInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024xhA;
		}
		[CompilerGenerated]
		set
		{
			_0024xhA = value;
		}
	}

	public List<PlayerEnvironmentInfo> PlayerEnvInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024XhA;
		}
		[CompilerGenerated]
		set
		{
			_0024XhA = value;
		}
	}

	public List<int> AttackBattleAssistIds
	{
		[CompilerGenerated]
		get
		{
			return _0024yhA;
		}
		[CompilerGenerated]
		set
		{
			_0024yhA = value;
		}
	}

	public List<int> DefendBattleAssistIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YhA;
		}
		[CompilerGenerated]
		set
		{
			_0024YhA = value;
		}
	}

	public TeamType TeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024zhA;
		}
		[CompilerGenerated]
		set
		{
			_0024zhA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZhA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZhA = value;
		}
	}

	public int PublicBoxPlayerCount
	{
		[CompilerGenerated]
		get
		{
			return _0024aHA;
		}
		[CompilerGenerated]
		set
		{
			_0024aHA = value;
		}
	}

	public int _0024Jjb(GameInitParamType p1)
	{
		int value = 0;
		BattleParamExts.TryGetValue(p1, out value);
		return value;
	}
}
