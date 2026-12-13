using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleTeamBase : IBattleFaBaoContainer
{
	private List<BattleActorBase> _0024lP = new List<BattleActorBase>();

	private List<BattleActorChar> _0024LP = new List<BattleActorChar>();

	protected readonly IBattleTeamEnv m_env;

	protected int m_id;

	protected BattleTeamType m_teamType;

	protected TeamAIType m_teamAIType;

	protected List<BattleActorBase> m_teamMembers;

	protected List<BattleActorBase> m_teamMembersExcludeFabaoCache = new List<BattleActorBase>();

	protected int m_followActorId;

	protected List<BattleGrid> m_moveDestZoneGrids = new List<BattleGrid>();

	private int _0024mP;

	private int _0024MP;

	private BattleTeamType _0024nP;

	private int _0024NP;

	private BattleTeamType _0024oP;

	private int _0024OP = -1;

	protected IBattleActorEventListener m_eventListener;

	private ControllerId _0024pP;

	private ControllerId _0024PP;

	private readonly HashSet<BattleTeamType> _0024qP = new HashSet<BattleTeamType>();

	private bool _0024QP;

	private List<int> _0024rP = new List<int>();

	protected int m_currentFaBaoSkillEnergy;

	protected int m_faBaoEnergyRecoverCount;

	protected int m_fabaoEnergyMax;

	private int _0024RP;

	protected bool m_isImmuneRemovePublicCoolDown;

	protected List<int> m_faBaoIds = new List<int>();

	protected bool m_hasFabao;

	protected bool m_useFabaoEnergyRecoverRule;

	[CompilerGenerated]
	private ConfigDataFaBaoAttachEnergyInfo _0024sP;

	private ConfigDataBattleSceneInfo _0024SP;

	private Dictionary<int, int> _0024tP = new Dictionary<int, int>();

	protected List<BattleActorBase> m_retreatTeamMembers;

	protected static BattleEventType[] m_actorCareAboutBattleEventTypes = new BattleEventType[6]
	{
		BattleEventType.BattleEventType_OnActorActionEnd,
		BattleEventType.BattleEventType_TeamActive,
		BattleEventType.BattleEventType_OnActorDie,
		BattleEventType.BattleEventType_OnActorOnLeaveBattle,
		BattleEventType.BattleEventType_ActorShareHp,
		BattleEventType.BattleEventType_OnActorActionExec
	};

	protected static BattleEventType[] m_retreatActorCareAboutBattleEventTypes = new BattleEventType[1] { BattleEventType.BattleEventType_OnActorOnLeaveBattle };

	protected readonly List<ActorSkillBase> m_reinforceSkills = new List<ActorSkillBase>();

	private int _0024TP;

	private readonly List<int> _0024uP = new List<int>();

	protected bool m_isEnterBattle;

	public ConfigDataFaBaoAttachEnergyInfo FabaoAttachEnergeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024sP;
		}
		[CompilerGenerated]
		set
		{
			_0024sP = value;
		}
	}

	protected BattleTeamBase(int _1, BattleTeamType _1, IBattleTeamEnv _1)
	{
		m_id = _1;
		m_teamType = _1;
		m_env = _1;
		m_teamMembers = new List<BattleActorBase>();
		m_retreatTeamMembers = new List<BattleActorBase>();
		_0024gHA();
	}

	private void _0024gHA()
	{
		int num = m_env._0024NuC(_0024oHA());
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(num);
		if (configDataFaBaoCarry != null)
		{
			m_faBaoIds.AddRange(Enumerable.Repeat(0, configDataFaBaoCarry.CarrySlots.Count));
		}
	}

	public int _0024GHA()
	{
		return m_id;
	}

	public BattleTeamType _0024hHA()
	{
		return m_teamType;
	}

	public virtual void _0024PuC(BattleActorBase _1)
	{
		m_teamMembers.Add(_1);
		_1._0024fFC(this);
		m_teamMembersExcludeFabaoCache.Clear();
		_0024OiA(_1);
		m_retreatTeamMembers.Remove(_1);
	}

	public void _0024HHA(BattleActorBase _1)
	{
		m_teamMembers.Remove(_1);
		m_teamMembersExcludeFabaoCache.Remove(_1);
	}

	public void _0024iHA(BattleActorBase _1)
	{
		if (!_1._0024MFC())
		{
			m_retreatTeamMembers.Add(_1);
		}
	}

	public int _0024IHA(bool _1 = false)
	{
		return _0024JHA(_1).Count;
	}

	public BattleActorBase _0024jHA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024AFC() == _1)
			{
				return teamMember;
			}
		}
		return null;
	}

	public List<BattleActorBase> _0024JHA(bool _1 = false)
	{
		if (!_1 && m_hasFabao)
		{
			if (m_teamMembersExcludeFabaoCache.Count == 0)
			{
				foreach (BattleActorBase teamMember in m_teamMembers)
				{
					if (teamMember._0024aFC() != BattleActorType.FaBao)
					{
						m_teamMembersExcludeFabaoCache.Add(teamMember);
					}
				}
			}
			return m_teamMembersExcludeFabaoCache;
		}
		return m_teamMembers;
	}

	public BattleActorBase _0024kHA()
	{
		BattleActorChar battleActorChar = _0024KHA();
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		List<BattleActorBase> list = _0024LHA();
		if (list.Count == 0)
		{
			list = _0024JHA();
		}
		long num = 0L;
		BattleActorBase battleActorBase = null;
		foreach (BattleActorBase item in list)
		{
			if (item is BattleActorChar battleActorChar2 && !battleActorChar2._0024kIC() && item._0024zGC() && item._0024HFC() && item._0024hFC() >= num)
			{
				num = item._0024hFC();
				battleActorBase = item;
			}
		}
		if (battleActorBase == null)
		{
			foreach (BattleActorBase item2 in list)
			{
				if (item2 is BattleActorChar battleActorChar3 && !battleActorChar3._0024kIC() && item2._0024HFC() && item2._0024hFC() >= num)
				{
					num = item2._0024hFC();
					battleActorBase = item2;
				}
			}
		}
		return battleActorBase;
	}

	public BattleActorChar _0024KHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar && ((BattleActorChar)teamMember)._0024KjC())
			{
				return teamMember as BattleActorChar;
			}
		}
		return null;
	}

	public bool _0024lHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024MjC() && battleActorChar._0024HFC())
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleActorBase> _0024LHA()
	{
		_0024lP.Clear();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024MjC() && battleActorChar._0024HFC())
			{
				_0024lP.Add(battleActorChar);
			}
		}
		return _0024lP;
	}

	public bool _0024mHA()
	{
		if (m_teamType != BattleTeamType.TeamA)
		{
			return m_teamType == BattleTeamType.TeamB;
		}
		return true;
	}

	public bool _0024MHA()
	{
		return _0024QP;
	}

	public void _0024nHA(bool _1)
	{
		if (m_teamType == BattleTeamType.TeamBNpc)
		{
			_0024QP = _1;
		}
	}

	public BattleCamp _0024NHA()
	{
		return BattleCampHelper._0024Aeb(_0024hHA());
	}

	public ControllerId _0024oHA()
	{
		return _0024pP;
	}

	public void _0024OHA(ControllerId _1)
	{
		_0024PP = _1;
		_0024pHA(_1);
	}

	public void _0024pHA(ControllerId _1)
	{
		_0024pP = _1;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024vJC(_1);
			}
		}
	}

	public void _0024PHA()
	{
		_0024pP = _0024PP;
	}

	public virtual bool _0024quC()
	{
		return _0024pP == ControllerId.ControllerId_AI;
	}

	public TeamAIType _0024qHA()
	{
		return m_teamAIType;
	}

	public void _0024QHA(TeamAIType _1)
	{
		TeamAIType teamAIType = m_teamAIType;
		m_teamAIType = _1;
		_0024GiA(teamAIType, _1);
	}

	public void _0024rHA(int _1)
	{
		_0024mP = _1;
	}

	public void _0024RHA(int _1)
	{
		_0024MP = _1;
	}

	private void _0024sHA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024MP == 1)
		{
			_0024QHA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024SHA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024MP == 0 && _0024liA())
		{
			_0024QHA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024tHA(int _1)
	{
		m_followActorId = _1;
	}

	public BattleTeamType _0024THA()
	{
		return _0024nP;
	}

	public int _0024uHA()
	{
		return _0024NP;
	}

	public BattleTeamType _0024UHA()
	{
		return _0024oP;
	}

	public int _0024vHA()
	{
		return _0024OP;
	}

	public bool _0024VHA()
	{
		if (m_teamType != BattleTeamType.TeamA && m_teamType != BattleTeamType.TeamB)
		{
			return m_teamType == BattleTeamType.TeamC;
		}
		return true;
	}

	public virtual void _0024QuC(IBattleActorEventListener _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			teamMember._0024eIC();
			teamMember._0024HiC(_1);
		}
	}

	public void _0024wHA()
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024eEC();
		});
		m_isEnterBattle = true;
	}

	public void _0024WHA()
	{
		m_isEnterBattle = true;
	}

	public void _0024xHA()
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024hEC();
		});
		_0024NiA();
	}

	public void _0024XHA()
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024HEC();
		});
	}

	public void _0024yHA()
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024IEC();
		});
		_0024oiA();
		_0024XiA();
	}

	public virtual void _0024ruC(int _1 = -1)
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024jEC();
		});
	}

	public virtual void _0024RuC()
	{
		_0024yiA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024JEC();
		});
	}

	public void _0024YHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024rJC();
			}
		}
	}

	public bool _0024zHA()
	{
		bool result = false;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024HFC())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int _0024ZHA()
	{
		return m_followActorId;
	}

	public List<BattleGrid> _0024aiA()
	{
		return m_moveDestZoneGrids;
	}

	public void _0024AiA(IEnumerable<BattleGrid> _1)
	{
		m_moveDestZoneGrids.Clear();
		m_moveDestZoneGrids.AddRange(_1);
	}

	public void _0024biA(int _1, int _1)
	{
		_0024nP = (BattleTeamType)_1;
		_0024NP = _1;
	}

	public void _0024BiA(int _1, int _1)
	{
		_0024oP = (BattleTeamType)_1;
		_0024OP = _1;
	}

	public void _0024ciA(IEnumerable<int> _1)
	{
		_0024qP.Clear();
		if (_1.Count() == 1 && _1.First() == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			if (item <= 0 && item > 7)
			{
				DebugUtility._0024rdb("SetFirstAttackBattleTeamInfo Invalid BattleTeamType :{0}", item);
			}
			else
			{
				_0024qP.Add((BattleTeamType)item);
			}
		}
	}

	public HashSet<BattleTeamType> _0024CiA()
	{
		return _0024qP;
	}

	public void _0024diA(BattleEvent _1)
	{
		_0024eiA(_1);
		_0024jiA(_1);
		BattleEventType battleEventType = _1._0024GYA();
		BattleEventType[] actorCareAboutBattleEventTypes = m_actorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024YiA((BattleActorBase battleActorBase, BattleEvent battleEvent) =>
				{
					battleActorBase._0024lEC(battleEvent);
				}, _1);
				break;
			}
		}
		actorCareAboutBattleEventTypes = m_retreatActorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024ziA((BattleActorBase battleActorBase, BattleEvent battleEvent) =>
				{
					battleActorBase._0024lEC(battleEvent);
				}, _1);
				break;
			}
		}
		if (_1 is BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle)
		{
			_0024PIA(battleEventOnActorLeaveBattle.Actor);
		}
	}

	private void _0024PIA(BattleActorChar _1)
	{
		if ((_1 is BattleActorGroundBuf || _1 is BattleActorFacilitie) && _1._0024ojC() && !_1._0024di() && !_1._0024PgC().Any((ActorBufBase actorBufBase) => actorBufBase is ActorBufDivideMapAura))
		{
			m_retreatTeamMembers.Remove(_1);
		}
	}

	private void _0024DiA(BattleActorBase _1, BattleEvent _1)
	{
		_1._0024lEC(_1);
	}

	private void _0024eiA(BattleEvent _1)
	{
		if (m_teamAIType == TeamAIType.TeamAIType_Default)
		{
			return;
		}
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorOnHit)
		{
			if (m_teamAIType == TeamAIType.TeamAIType_Sleep)
			{
				BattleActorChar actor = (_1 as BattleEventOnActorOnHit).Actor;
				if (m_teamMembers.Contains(actor))
				{
					_0024QHA(TeamAIType.TeamAIType_Default);
				}
			}
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart && _0024mP != -1 && (m_teamAIType == TeamAIType.TeamAIType_Sleep || m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && (_1 as BattleEventOnBattleTurnStart).Turn >= _0024mP)
		{
			_0024QHA(TeamAIType.TeamAIType_Default);
		}
	}

	private bool _0024EiA(BattleActorBase _1)
	{
		return m_teamMembers.Contains(_1);
	}

	public List<BattleActorChar> _0024fiA()
	{
		return _0024LP;
	}

	private void _0024FiA(BattleActorChar _1)
	{
		if (!BattleTeamTypeRelationship._0024GyA(_1) && !BattleTeamTypeRelationship._0024HyA(_1._0024GFC()._0024hHA(), _0024hHA()) && !_0024rP.Contains(_1._0024FFC()) && !_0024LP.Contains(_1))
		{
			_0024LP.Add(_1);
		}
	}

	private void _0024giA(BattleActorChar _1)
	{
		_0024LP.Remove(_1);
		if (!_0024LP.Any())
		{
			_0024sHA();
		}
	}

	private void _0024GiA(TeamAIType _1, TeamAIType _1)
	{
		if ((_1 == TeamAIType.TeamAIType_Alert && _1 != TeamAIType.TeamAIType_Alert) || (_1 == TeamAIType.TeamAIType_Turret && _1 != TeamAIType.TeamAIType_Turret))
		{
			_0024LP.Clear();
		}
	}

	public void _0024hiA()
	{
		if (!_0024JiA())
		{
			return;
		}
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024gjC())
			{
				if (item.m_selectable)
				{
					BattleActorChar battleActorChar2 = item.m_battleGrid._0024JH();
					if (battleActorChar2 != null)
					{
						_0024FiA(battleActorChar2);
					}
				}
			}
		}
	}

	public bool _0024HiA(int _1)
	{
		return !_0024rP.Contains(_1);
	}

	public void _0024iiA(bool _1, int _1)
	{
		if (_1)
		{
			if (!_0024rP.Contains(_1))
			{
				_0024rP.Add(_1);
			}
		}
		else
		{
			_0024rP.Remove(_1);
		}
	}

	public List<int> _0024IiA(CharInstanceSourceFrom _1, BattleActorSourceType _1 = BattleActorSourceType.Formation)
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024ZfC() == _1)
			{
				CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
				if (charInstanceInfo != null && charInstanceInfo.SourceFrom._0024mFb(_1))
				{
					list.Add(battleActorChar._0024MIC());
				}
			}
		}
		return list;
	}

	private void _0024jiA(BattleEvent _1)
	{
		if (_0024JiA())
		{
			switch (_1._0024GYA())
			{
			case BattleEventType.BattleEventType_OnActorOnHit:
				_0024kiA(_1 as BattleEventOnActorOnHit);
				break;
			case BattleEventType.BattleEventType_OnActorDie:
				_0024KiA(_1 as BattleEventOnActorDie);
				break;
			}
		}
	}

	private bool _0024JiA()
	{
		if (m_teamAIType != TeamAIType.TeamAIType_Alert)
		{
			return m_teamAIType == TeamAIType.TeamAIType_Turret;
		}
		return true;
	}

	private void _0024kiA(BattleEventOnActorOnHit _1)
	{
		BattleActorChar actor = _1.Actor;
		if (actor != null && _0024EiA(actor))
		{
			DamageInfo damageInfo = _1.DamageInfo;
			if (damageInfo != null && (damageInfo.m_damageFlag & 0x10) != 1 && damageInfo.m_srcActor is BattleActorChar battleActorChar)
			{
				_0024FiA(battleActorChar);
			}
		}
	}

	private void _0024KiA(BattleEventOnActorDie _1)
	{
		BattleActorChar deadActor = _1.DeadActor;
		if (deadActor != null)
		{
			_0024giA(deadActor);
		}
	}

	private bool _0024liA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024gjC())
			{
				if (item.m_selectable)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<string> _0024LiA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("队伍Id@" + _0024GHA());
		list.Add("队伍类型@" + _0024hHA());
		list.Add("队伍AI模式@" + m_teamAIType);
		list.Add(" 1默认(Default)");
		list.Add(" 2警戒(Alert)");
		_0024hiA();
		_0024LP.ForEach((BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != null)
			{
				value = $"{ConfigDataUtils._0024MGb(battleActorChar._0024EI().NameStrKey)}:{battleActorChar._0024MIC()}:{battleActorChar._0024AFC()}/";
			}
		});
		list.Add("  仇恨列表角色@" + value);
		list.Add("  警戒的回合数@" + _0024mP);
		list.Add(" 3睡眠(Sleep)");
		list.Add("  沉默的回合数@" + _0024mP);
		list.Add(" 4跟随(Follow)");
		list.Add("  跟随的角色@" + m_followActorId);
		list.Add(" 5移动(Transfer)");
		value = "#";
		m_moveDestZoneGrids.ForEach((BattleGrid battleGrid) =>
		{
			value += battleGrid._0024DH().ToString();
		});
		list.Add("  移动目标区域@" + value);
		list.Add(" 6炮台(Turret)");
		list.Add("  炮台的回合数@" + _0024mP);
		list.Add(" 7依赖(Dependent)");
		list.Add("  依赖小队@" + _0024nP);
		list.Add("  获取依赖血量@" + _0024NP);
		list.Add(" 8依赖buf(DependentBuf)");
		list.Add("  依赖小队@" + _0024oP);
		list.Add("  获取Buf id@" + _0024OP);
		return list;
	}

	public int _0024suC()
	{
		return _0024RP;
	}

	public void _0024miA(int _1)
	{
		if (_1 > 0)
		{
			_0024RP = _1;
		}
		else
		{
			_0024RP = 0;
		}
	}

	public void _0024MiA()
	{
		int num = m_env._0024ouC(_0024oHA(), FaBaoCustomizeType.TurnRecover);
		_0024vuC(num);
	}

	public void _0024SuC(int _1)
	{
		int num = _0024tuC(_1);
		_0024uuC(num);
		_0024niA();
	}

	private void _0024niA()
	{
		int num = m_env._0024ouC(_0024oHA(), FaBaoCustomizeType.CoolDown);
		if (num == 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataConfigableConst(579).Value;
		}
		if (num > 0)
		{
			_0024RP = num;
			m_isImmuneRemovePublicCoolDown = true;
		}
	}

	public int _0024tuC(int _1)
	{
		ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(_1);
		if (configDataFaBaoSkillInfo == null)
		{
			return 0;
		}
		int num = m_env._0024ouC(_0024oHA(), FaBaoCustomizeType.SkillConsume);
		if (num == 0)
		{
			num = configDataFaBaoSkillInfo.SkillEnergyCost;
		}
		return num;
	}

	public int _0024TuC()
	{
		return m_currentFaBaoSkillEnergy;
	}

	public void _0024uuC(int _1)
	{
		m_currentFaBaoSkillEnergy -= _1;
		m_currentFaBaoSkillEnergy = Math.Max(m_currentFaBaoSkillEnergy, 0);
	}

	public int _0024UuC()
	{
		return m_fabaoEnergyMax;
	}

	public void _0024vuC(int _1)
	{
		m_currentFaBaoSkillEnergy += _1;
		m_currentFaBaoSkillEnergy = Math.Min(m_currentFaBaoSkillEnergy, _0024UuC());
	}

	public virtual IEnumerable<ActorSkillBase> _0024VuC()
	{
		return EnumerableEmptyRefs.EmptySkills;
	}

	private void _0024NiA()
	{
		if (m_hasFabao && !m_useFabaoEnergyRecoverRule)
		{
			_0024vuC(m_faBaoEnergyRecoverCount);
		}
	}

	private void _0024oiA()
	{
		if (m_hasFabao)
		{
			if (m_isImmuneRemovePublicCoolDown)
			{
				m_isImmuneRemovePublicCoolDown = false;
			}
			else if (_0024RP > 0)
			{
				_0024RP--;
			}
		}
	}

	private void _0024OiA(BattleActorBase _1)
	{
		if (_0024SP == null)
		{
			BattleBase battleBase = ((IBattleActorCompOwner)_1)._0024qsC() as BattleBase;
			_0024SP = battleBase._0024pCd()._0024dDC();
			if (_0024SP.FaBaoEnergyRecoverCount > 0)
			{
				m_faBaoEnergyRecoverCount = _0024SP.FaBaoEnergyRecoverCount;
			}
			else
			{
				m_faBaoEnergyRecoverCount = ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolRestoreBase();
			}
		}
	}

	public void _0024piA(int _1, int _1)
	{
		_1--;
		if (_1 >= 0)
		{
			while (m_faBaoIds.Count <= _1)
			{
				m_faBaoIds.Add(0);
			}
			m_faBaoIds.set_Item(_1, _1);
			if (_1 > 0)
			{
				m_hasFabao = true;
			}
			else
			{
				m_hasFabao = m_faBaoIds.Sum() > 0;
			}
		}
	}

	public int _0024PiA(int _1)
	{
		for (int i = 0; i < m_faBaoIds.Count; i++)
		{
			if (m_faBaoIds.get_Item(i) == _1)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public int _0024qiA(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= m_faBaoIds.Count)
		{
			return -1;
		}
		return m_faBaoIds.get_Item(_1);
	}

	public int _0024QiA(int _1, out int _1)
	{
		int count = m_faBaoIds.Count;
		int num = _1;
		for (int i = 0; i < count; i++)
		{
			if (num < 0 || num >= m_faBaoIds.Count)
			{
				num = 0;
			}
			int num2 = m_faBaoIds.get_Item(num);
			if (num2 != 0)
			{
				_1 = num + 1;
				return num2;
			}
			num++;
		}
		_1 = _1;
		return 0;
	}

	public bool _0024riA()
	{
		return m_hasFabao;
	}

	public void _0024RiA(int _1)
	{
		m_currentFaBaoSkillEnergy = _1;
	}

	public void _0024siA(int _1)
	{
		m_fabaoEnergyMax = _1;
	}

	public void _0024SiA(bool _1)
	{
		m_useFabaoEnergyRecoverRule = _1;
	}

	public Dictionary<int, int> _0024tiA()
	{
		return _0024tP;
	}

	public int _0024TiA(int _1)
	{
		int value = 0;
		if (_0024tP.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public void _0024uiA(int _1, int _1)
	{
		if (_1 != 0)
		{
			int num = _0024TiA(_1);
			_0024tP.set_Item(_1, num + _1);
		}
	}

	public void _0024UiA(int _1, int _1)
	{
		if (_1 != 0 && _0024TiA(_1) < _1)
		{
			_0024tP.set_Item(_1, _1);
		}
	}

	public ActorSkillBase _0024viA(int _1)
	{
		foreach (ActorSkillBase reinforceSkill in m_reinforceSkills)
		{
			if (reinforceSkill != null && reinforceSkill._0024XsC() == _1)
			{
				return reinforceSkill;
			}
		}
		return null;
	}

	public List<ActorSkillBase> _0024ViA()
	{
		return m_reinforceSkills;
	}

	public bool _0024wiA(int _1)
	{
		return _0024uP.Contains(_1);
	}

	public int _0024WiA()
	{
		return _0024TP;
	}

	public void _0024xiA(ActorSkillBase _1)
	{
		int num = _1._0024ECA();
		if (num > 0)
		{
			_0024TP = num;
		}
		_0024uP.Add(_1._0024XsC());
	}

	private void _0024XiA()
	{
		if (m_reinforceSkills.Count != 0 && _0024TP > 0)
		{
			_0024TP--;
		}
	}

	public override string ToString()
	{
		return $"id:{m_id},type:{m_teamType},ctrl:{_0024pP}";
	}

	protected void _0024yiA(Action<BattleActorBase> _1)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024nuC()._0024Jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024if();
	}

	protected void _0024YiA<T>(Action<BattleActorBase, T> _1, T _1)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024nuC()._0024Jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item, _1);
		}
		listUsePool._0024if();
	}

	protected void _0024ziA<T>(Action<BattleActorBase, T> _1, T _1)
	{
		if (m_retreatTeamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024nuC()._0024Jf(m_retreatTeamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_retreatTeamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item, _1);
		}
		listUsePool._0024if();
	}

	public bool _0024ZiA()
	{
		return m_isEnterBattle;
	}
}
