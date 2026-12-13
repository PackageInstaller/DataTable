using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GameSessionInitInfo
{
	[CompilerGenerated]
	private BattleType _0024ahA;

	public Dictionary<GameInitParamType, int> BattleParamExts = new Dictionary<GameInitParamType, int>();

	public List<int> BattleParams = new List<int>();

	[CompilerGenerated]
	private int _0024AhA;

	[CompilerGenerated]
	private int _0024bhA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo> _0024BhA;

	[CompilerGenerated]
	private List<GameSessionControllerInfo> _0024chA;

	[CompilerGenerated]
	private List<PlayerEnvironmentInfo> _0024ChA;

	[CompilerGenerated]
	private List<int> _0024dhA;

	[CompilerGenerated]
	private List<int> _0024DhA;

	[CompilerGenerated]
	private TeamType _0024ehA;

	[CompilerGenerated]
	private int _0024EhA;

	[CompilerGenerated]
	private int _0024fhA;

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024ahA;
		}
		[CompilerGenerated]
		set
		{
			_0024ahA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024AhA;
		}
		[CompilerGenerated]
		set
		{
			_0024AhA = value;
		}
	}

	public int BattleRandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024bhA;
		}
		[CompilerGenerated]
		set
		{
			_0024bhA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo> Formations
	{
		[CompilerGenerated]
		get
		{
			return _0024BhA;
		}
		[CompilerGenerated]
		set
		{
			_0024BhA = value;
		}
	}

	public List<GameSessionControllerInfo> ControllerInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024chA;
		}
		[CompilerGenerated]
		set
		{
			_0024chA = value;
		}
	}

	public List<PlayerEnvironmentInfo> PlayerEnvInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ChA;
		}
		[CompilerGenerated]
		set
		{
			_0024ChA = value;
		}
	}

	public List<int> AttackBattleAssistIds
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

	public List<int> DefendBattleAssistIds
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

	public TeamType TeamType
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

	public int TeamId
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

	public int PublicBoxPlayerCount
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

	public int _0024bIb(GameInitParamType _1)
	{
		int value = 0;
		BattleParamExts.TryGetValue(_1, out value);
		return value;
	}
}
