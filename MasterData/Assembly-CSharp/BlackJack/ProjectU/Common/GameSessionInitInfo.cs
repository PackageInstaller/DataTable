using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GameSessionInitInfo
{
	[CompilerGenerated]
	private BattleType _0024dhA;

	public Dictionary<GameInitParamType, int> BattleParamExts = new Dictionary<GameInitParamType, int>();

	public List<int> BattleParams = new List<int>();

	[CompilerGenerated]
	private int _0024DhA;

	[CompilerGenerated]
	private int _0024ehA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo> _0024EhA;

	[CompilerGenerated]
	private List<GameSessionControllerInfo> _0024fhA;

	[CompilerGenerated]
	private List<PlayerEnvironmentInfo> _0024FhA;

	[CompilerGenerated]
	private List<int> _0024ghA;

	[CompilerGenerated]
	private List<int> _0024GhA;

	[CompilerGenerated]
	private TeamType _0024hhA;

	[CompilerGenerated]
	private int _0024HhA;

	[CompilerGenerated]
	private int _0024ihA;

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024dhA;
		}
		[CompilerGenerated]
		set
		{
			_0024dhA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024DhA;
		}
		[CompilerGenerated]
		set
		{
			_0024DhA = value;
		}
	}

	public int BattleRandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024ehA;
		}
		[CompilerGenerated]
		set
		{
			_0024ehA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo> Formations
	{
		[CompilerGenerated]
		get
		{
			return _0024EhA;
		}
		[CompilerGenerated]
		set
		{
			_0024EhA = value;
		}
	}

	public List<GameSessionControllerInfo> ControllerInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024fhA;
		}
		[CompilerGenerated]
		set
		{
			_0024fhA = value;
		}
	}

	public List<PlayerEnvironmentInfo> PlayerEnvInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024FhA;
		}
		[CompilerGenerated]
		set
		{
			_0024FhA = value;
		}
	}

	public List<int> AttackBattleAssistIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ghA;
		}
		[CompilerGenerated]
		set
		{
			_0024ghA = value;
		}
	}

	public List<int> DefendBattleAssistIds
	{
		[CompilerGenerated]
		get
		{
			return _0024GhA;
		}
		[CompilerGenerated]
		set
		{
			_0024GhA = value;
		}
	}

	public TeamType TeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024hhA;
		}
		[CompilerGenerated]
		set
		{
			_0024hhA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024HhA;
		}
		[CompilerGenerated]
		set
		{
			_0024HhA = value;
		}
	}

	public int PublicBoxPlayerCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ihA;
		}
		[CompilerGenerated]
		set
		{
			_0024ihA = value;
		}
	}

	public int _0024DIb(GameInitParamType _1)
	{
		int value = 0;
		BattleParamExts.TryGetValue(_1, out value);
		return value;
	}
}
