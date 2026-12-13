using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleTeamBase : IBattleFaBaoContainer
{
	private List<BattleActorBase> _0024QP = new List<BattleActorBase>();

	private List<BattleActorChar> _0024rP = new List<BattleActorChar>();

	protected readonly IBattleTeamEnv m_env;

	protected int m_id;

	protected BattleTeamType m_teamType;

	protected TeamAIType m_teamAIType;

	protected List<BattleActorBase> m_teamMembers;

	protected List<BattleActorBase> m_teamMembersExcludeFabaoCache = new List<BattleActorBase>();

	protected int m_followActorId;

	protected List<BattleGrid> m_moveDestZoneGrids = new List<BattleGrid>();

	private int _0024RP;

	private int _0024sP;

	private BattleTeamType _0024SP;

	private int _0024tP;

	private BattleTeamType _0024TP;

	private int _0024uP = -1;

	protected IBattleActorEventListener m_eventListener;

	private ControllerId _0024UP;

	private ControllerId _0024vP;

	private readonly HashSet<BattleTeamType> _0024VP = new HashSet<BattleTeamType>();

	private bool _0024wP;

	private List<int> _0024WP = new List<int>();

	protected int m_currentFaBaoSkillEnergy;

	protected int m_faBaoEnergyRecoverCount;

	protected int m_fabaoEnergyMax;

	private int _0024xP;

	protected bool m_isImmuneRemovePublicCoolDown;

	protected List<int> m_faBaoIds = new List<int>();

	protected bool m_hasFabao;

	protected bool m_useFabaoEnergyRecoverRule;

	[CompilerGenerated]
	private ConfigDataFaBaoAttachEnergyInfo _0024XP;

	private ConfigDataBattleSceneInfo _0024yP;

	private Dictionary<int, int> _0024YP = new Dictionary<int, int>();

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

	private int _0024zP;

	private readonly List<int> _0024ZP = new List<int>();

	protected bool m_isEnterBattle;

	public ConfigDataFaBaoAttachEnergyInfo FabaoAttachEnergeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024XP;
		}
		[CompilerGenerated]
		set
		{
			_0024XP = value;
		}
	}

	protected BattleTeamBase(int _1, BattleTeamType _1, IBattleTeamEnv _1)
	{
		m_id = _1;
		m_teamType = _1;
		m_env = _1;
		m_teamMembers = new List<BattleActorBase>();
		m_retreatTeamMembers = new List<BattleActorBase>();
		_0024jHA();
	}

	private void _0024jHA()
	{
		int num = m_env._0024qPC(_0024rHA());
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(num);
		if (configDataFaBaoCarry != null)
		{
			m_faBaoIds.AddRange(Enumerable.Repeat(0, configDataFaBaoCarry.CarrySlots.Count));
		}
	}

	public int _0024JHA()
	{
		return m_id;
	}

	public BattleTeamType _0024kHA()
	{
		return m_teamType;
	}

	public virtual void _0024sPC(BattleActorBase _1)
	{
		m_teamMembers.Add(_1);
		_1._0024jbC(this);
		m_teamMembersExcludeFabaoCache.Clear();
		_0024siA(_1);
		m_retreatTeamMembers.Remove(_1);
	}

	public void _0024KHA(BattleActorBase _1)
	{
		m_teamMembers.Remove(_1);
		m_teamMembersExcludeFabaoCache.Remove(_1);
	}

	public void _0024lHA(BattleActorBase _1)
	{
		if (!_1._0024QbC())
		{
			m_retreatTeamMembers.Add(_1);
		}
	}

	public int _0024LHA(bool _1 = false)
	{
		return _0024MHA(_1).Count;
	}

	public BattleActorBase _0024mHA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024EbC() == _1)
			{
				return teamMember;
			}
		}
		return null;
	}

	public List<BattleActorBase> _0024MHA(bool _1 = false)
	{
		if (!_1 && m_hasFabao)
		{
			if (m_teamMembersExcludeFabaoCache.Count == 0)
			{
				foreach (BattleActorBase teamMember in m_teamMembers)
				{
					if (teamMember._0024ebC() != BattleActorType.FaBao)
					{
						m_teamMembersExcludeFabaoCache.Add(teamMember);
					}
				}
			}
			return m_teamMembersExcludeFabaoCache;
		}
		return m_teamMembers;
	}

	public BattleActorBase _0024nHA()
	{
		BattleActorChar battleActorChar = _0024NHA();
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		List<BattleActorBase> list = _0024OHA();
		if (list.Count == 0)
		{
			list = _0024MHA();
		}
		long num = 0L;
		BattleActorBase battleActorBase = null;
		foreach (BattleActorBase item in list)
		{
			if (item is BattleActorChar battleActorChar2 && !battleActorChar2._0024OeC() && item._0024DCC() && item._0024LbC() && item._0024lbC() >= num)
			{
				num = item._0024lbC();
				battleActorBase = item;
			}
		}
		if (battleActorBase == null)
		{
			foreach (BattleActorBase item2 in list)
			{
				if (item2 is BattleActorChar battleActorChar3 && !battleActorChar3._0024OeC() && item2._0024LbC() && item2._0024lbC() >= num)
				{
					num = item2._0024lbC();
					battleActorBase = item2;
				}
			}
		}
		return battleActorBase;
	}

	public BattleActorChar _0024NHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar && ((BattleActorChar)teamMember)._0024OEC())
			{
				return teamMember as BattleActorChar;
			}
		}
		return null;
	}

	public bool _0024oHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024QEC() && battleActorChar._0024LbC())
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleActorBase> _0024OHA()
	{
		_0024QP.Clear();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024QEC() && battleActorChar._0024LbC())
			{
				_0024QP.Add(battleActorChar);
			}
		}
		return _0024QP;
	}

	public bool _0024pHA()
	{
		if (m_teamType != BattleTeamType.TeamA)
		{
			return m_teamType == BattleTeamType.TeamB;
		}
		return true;
	}

	public bool _0024PHA()
	{
		return _0024wP;
	}

	public void _0024qHA(bool _1)
	{
		if (m_teamType == BattleTeamType.TeamBNpc)
		{
			_0024wP = _1;
		}
	}

	public BattleCamp _0024QHA()
	{
		return BattleCampHelper._0024zDb(_0024kHA());
	}

	public ControllerId _0024rHA()
	{
		return _0024UP;
	}

	public void _0024RHA(ControllerId _1)
	{
		_0024vP = _1;
		_0024sHA(_1);
	}

	public void _0024sHA(ControllerId _1)
	{
		_0024UP = _1;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024YfC(_1);
			}
		}
	}

	public void _0024SHA()
	{
		_0024UP = _0024vP;
	}

	public virtual bool _0024SPC()
	{
		return _0024UP == ControllerId.ControllerId_AI;
	}

	public TeamAIType _0024tHA()
	{
		return m_teamAIType;
	}

	public void _0024THA(TeamAIType _1)
	{
		TeamAIType teamAIType = m_teamAIType;
		m_teamAIType = _1;
		_0024kiA(teamAIType, _1);
	}

	public void _0024uHA(int _1)
	{
		_0024RP = _1;
	}

	public void _0024UHA(int _1)
	{
		_0024sP = _1;
	}

	private void _0024vHA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024sP == 1)
		{
			_0024THA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024VHA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024sP == 0 && _0024OiA())
		{
			_0024THA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024wHA(int _1)
	{
		m_followActorId = _1;
	}

	public BattleTeamType _0024WHA()
	{
		return _0024SP;
	}

	public int _0024xHA()
	{
		return _0024tP;
	}

	public BattleTeamType _0024XHA()
	{
		return _0024TP;
	}

	public int _0024yHA()
	{
		return _0024uP;
	}

	public bool _0024YHA()
	{
		if (m_teamType != BattleTeamType.TeamA && m_teamType != BattleTeamType.TeamB)
		{
			return m_teamType == BattleTeamType.TeamC;
		}
		return true;
	}

	public virtual void _0024tPC(IBattleActorEventListener _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			teamMember._0024IeC();
			teamMember._0024mDC(_1);
		}
	}

	public void _0024zHA()
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024IaC();
		});
		m_isEnterBattle = true;
	}

	public void _0024ZHA()
	{
		m_isEnterBattle = true;
	}

	public void _0024aiA()
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024LaC();
		});
		_0024riA();
	}

	public void _0024AiA()
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024maC();
		});
	}

	public void _0024biA()
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024naC();
		});
		_0024RiA();
		_0024bIA();
	}

	public virtual void _0024TPC(int _1 = -1)
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024NaC();
		});
	}

	public virtual void _0024uPC()
	{
		_0024BIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024oaC();
		});
	}

	public void _0024BiA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024UfC();
			}
		}
	}

	public bool _0024ciA()
	{
		bool result = false;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024LbC())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int _0024CiA()
	{
		return m_followActorId;
	}

	public List<BattleGrid> _0024diA()
	{
		return m_moveDestZoneGrids;
	}

	public void _0024DiA(IEnumerable<BattleGrid> _1)
	{
		m_moveDestZoneGrids.Clear();
		m_moveDestZoneGrids.AddRange(_1);
	}

	public void _0024eiA(int _1, int _1)
	{
		_0024SP = (BattleTeamType)_1;
		_0024tP = _1;
	}

	public void _0024EiA(int _1, int _1)
	{
		_0024TP = (BattleTeamType)_1;
		_0024uP = _1;
	}

	public void _0024fiA(IEnumerable<int> _1)
	{
		_0024VP.Clear();
		if (_1.Count() == 1 && _1.First() == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			if (item <= 0 && item > 7)
			{
				DebugUtility._0024Pdb("SetFirstAttackBattleTeamInfo Invalid BattleTeamType :{0}", item);
			}
			else
			{
				_0024VP.Add((BattleTeamType)item);
			}
		}
	}

	public HashSet<BattleTeamType> _0024FiA()
	{
		return _0024VP;
	}

	public void _0024giA(BattleEvent _1)
	{
		_0024HiA(_1);
		_0024MiA(_1);
		BattleEventType battleEventType = _1._0024FYA();
		BattleEventType[] actorCareAboutBattleEventTypes = m_actorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024cIA((BattleActorBase battleActorBase, BattleEvent battleEvent) =>
				{
					battleActorBase._0024PaC(battleEvent);
				}, _1);
				break;
			}
		}
		actorCareAboutBattleEventTypes = m_retreatActorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024CIA((BattleActorBase battleActorBase, BattleEvent battleEvent) =>
				{
					battleActorBase._0024PaC(battleEvent);
				}, _1);
				break;
			}
		}
		if (_1 is BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle)
		{
			_0024GiA(battleEventOnActorLeaveBattle.Actor);
		}
	}

	private void _0024GiA(BattleActorChar _1)
	{
		if ((_1 is BattleActorGroundBuf || _1 is BattleActorFacilitie) && _1._0024sEC() && !_1._0024Ci() && !_1._0024uBC().Any((ActorBufBase actorBufBase) => actorBufBase is ActorBufDivideMapAura))
		{
			m_retreatTeamMembers.Remove(_1);
		}
	}

	private void _0024hiA(BattleActorBase _1, BattleEvent _1)
	{
		_1._0024PaC(_1);
	}

	private void _0024HiA(BattleEvent _1)
	{
		if (m_teamAIType == TeamAIType.TeamAIType_Default)
		{
			return;
		}
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorOnHit)
		{
			if (m_teamAIType == TeamAIType.TeamAIType_Sleep)
			{
				BattleActorChar actor = (_1 as BattleEventOnActorOnHit).Actor;
				if (m_teamMembers.Contains(actor))
				{
					_0024THA(TeamAIType.TeamAIType_Default);
				}
			}
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart && _0024RP != -1 && (m_teamAIType == TeamAIType.TeamAIType_Sleep || m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && (_1 as BattleEventOnBattleTurnStart).Turn >= _0024RP)
		{
			_0024THA(TeamAIType.TeamAIType_Default);
		}
	}

	private bool _0024iiA(BattleActorBase _1)
	{
		return m_teamMembers.Contains(_1);
	}

	public List<BattleActorChar> _0024IiA()
	{
		return _0024rP;
	}

	private void _0024jiA(BattleActorChar _1)
	{
		if (!BattleTeamTypeRelationship._0024fyA(_1) && !BattleTeamTypeRelationship._0024gyA(_1._0024KbC()._0024kHA(), _0024kHA()) && !_0024WP.Contains(_1._0024JbC()) && !_0024rP.Contains(_1))
		{
			_0024rP.Add(_1);
		}
	}

	private void _0024JiA(BattleActorChar _1)
	{
		_0024rP.Remove(_1);
		if (!_0024rP.Any())
		{
			_0024vHA();
		}
	}

	private void _0024kiA(TeamAIType _1, TeamAIType _1)
	{
		if ((_1 == TeamAIType.TeamAIType_Alert && _1 != TeamAIType.TeamAIType_Alert) || (_1 == TeamAIType.TeamAIType_Turret && _1 != TeamAIType.TeamAIType_Turret))
		{
			_0024rP.Clear();
		}
	}

	public void _0024KiA()
	{
		if (!_0024niA())
		{
			return;
		}
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024kEC())
			{
				if (item.m_selectable)
				{
					BattleActorChar battleActorChar2 = item.m_battleGrid._0024jH();
					if (battleActorChar2 != null)
					{
						_0024jiA(battleActorChar2);
					}
				}
			}
		}
	}

	public bool _0024liA(int _1)
	{
		return !_0024WP.Contains(_1);
	}

	public void _0024LiA(bool _1, int _1)
	{
		if (_1)
		{
			if (!_0024WP.Contains(_1))
			{
				_0024WP.Add(_1);
			}
		}
		else
		{
			_0024WP.Remove(_1);
		}
	}

	public List<int> _0024miA(CharInstanceSourceFrom _1, BattleActorSourceType _1 = BattleActorSourceType.Formation)
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024DbC() == _1)
			{
				CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
				if (charInstanceInfo != null && charInstanceInfo.SourceFrom._0024KFb(_1))
				{
					list.Add(battleActorChar._0024QeC());
				}
			}
		}
		return list;
	}

	private void _0024MiA(BattleEvent _1)
	{
		if (_0024niA())
		{
			switch (_1._0024FYA())
			{
			case BattleEventType.BattleEventType_OnActorOnHit:
				_0024NiA(_1 as BattleEventOnActorOnHit);
				break;
			case BattleEventType.BattleEventType_OnActorDie:
				_0024oiA(_1 as BattleEventOnActorDie);
				break;
			}
		}
	}

	private bool _0024niA()
	{
		if (m_teamAIType != TeamAIType.TeamAIType_Alert)
		{
			return m_teamAIType == TeamAIType.TeamAIType_Turret;
		}
		return true;
	}

	private void _0024NiA(BattleEventOnActorOnHit _1)
	{
		BattleActorChar actor = _1.Actor;
		if (actor != null && _0024iiA(actor))
		{
			DamageInfo damageInfo = _1.DamageInfo;
			if (damageInfo != null && (damageInfo.m_damageFlag & 0x10) != 1 && damageInfo.m_srcActor is BattleActorChar battleActorChar)
			{
				_0024jiA(battleActorChar);
			}
		}
	}

	private void _0024oiA(BattleEventOnActorDie _1)
	{
		BattleActorChar deadActor = _1.DeadActor;
		if (deadActor != null)
		{
			_0024JiA(deadActor);
		}
	}

	private bool _0024OiA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024kEC())
			{
				if (item.m_selectable)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<string> _0024piA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("队伍Id@" + _0024JHA());
		list.Add("队伍类型@" + _0024kHA());
		list.Add("队伍AI模式@" + m_teamAIType);
		list.Add(" 1默认(Default)");
		list.Add(" 2警戒(Alert)");
		_0024KiA();
		_0024rP.ForEach((BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != null)
			{
				value = $"{ConfigDataUtils._0024kGb(battleActorChar._0024EI().NameStrKey)}:{battleActorChar._0024QeC()}:{battleActorChar._0024EbC()}/";
			}
		});
		list.Add("  仇恨列表角色@" + value);
		list.Add("  警戒的回合数@" + _0024RP);
		list.Add(" 3睡眠(Sleep)");
		list.Add("  沉默的回合数@" + _0024RP);
		list.Add(" 4跟随(Follow)");
		list.Add("  跟随的角色@" + m_followActorId);
		list.Add(" 5移动(Transfer)");
		value = "#";
		m_moveDestZoneGrids.ForEach((BattleGrid battleGrid) =>
		{
			value += battleGrid._0024dH().ToString();
		});
		list.Add("  移动目标区域@" + value);
		list.Add(" 6炮台(Turret)");
		list.Add("  炮台的回合数@" + _0024RP);
		list.Add(" 7依赖(Dependent)");
		list.Add("  依赖小队@" + _0024SP);
		list.Add("  获取依赖血量@" + _0024tP);
		list.Add(" 8依赖buf(DependentBuf)");
		list.Add("  依赖小队@" + _0024TP);
		list.Add("  获取Buf id@" + _0024uP);
		return list;
	}

	public int _0024UPC()
	{
		return _0024xP;
	}

	public void _0024PiA(int _1)
	{
		if (_1 > 0)
		{
			_0024xP = _1;
		}
		else
		{
			_0024xP = 0;
		}
	}

	public void _0024qiA()
	{
		int num = m_env._0024QPC(_0024rHA(), FaBaoCustomizeType.TurnRecover);
		_0024XPC(num);
	}

	public void _0024vPC(int _1)
	{
		int num = _0024VPC(_1);
		_0024WPC(num);
		_0024QiA();
	}

	private void _0024QiA()
	{
		int num = m_env._0024QPC(_0024rHA(), FaBaoCustomizeType.CoolDown);
		if (num == 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataConfigableConst(579).Value;
		}
		if (num > 0)
		{
			_0024xP = num;
			m_isImmuneRemovePublicCoolDown = true;
		}
	}

	public int _0024VPC(int _1)
	{
		ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(_1);
		if (configDataFaBaoSkillInfo == null)
		{
			return 0;
		}
		int num = m_env._0024QPC(_0024rHA(), FaBaoCustomizeType.SkillConsume);
		if (num == 0)
		{
			num = configDataFaBaoSkillInfo.SkillEnergyCost;
		}
		return num;
	}

	public int _0024wPC()
	{
		return m_currentFaBaoSkillEnergy;
	}

	public void _0024WPC(int _1)
	{
		m_currentFaBaoSkillEnergy -= _1;
		m_currentFaBaoSkillEnergy = Math.Max(m_currentFaBaoSkillEnergy, 0);
	}

	public int _0024xPC()
	{
		return m_fabaoEnergyMax;
	}

	public void _0024XPC(int _1)
	{
		m_currentFaBaoSkillEnergy += _1;
		m_currentFaBaoSkillEnergy = Math.Min(m_currentFaBaoSkillEnergy, _0024xPC());
	}

	public virtual IEnumerable<ActorSkillBase> _0024yPC()
	{
		return EnumerableEmptyRefs.EmptySkills;
	}

	private void _0024riA()
	{
		if (m_hasFabao && !m_useFabaoEnergyRecoverRule)
		{
			_0024XPC(m_faBaoEnergyRecoverCount);
		}
	}

	private void _0024RiA()
	{
		if (m_hasFabao)
		{
			if (m_isImmuneRemovePublicCoolDown)
			{
				m_isImmuneRemovePublicCoolDown = false;
			}
			else if (_0024xP > 0)
			{
				_0024xP--;
			}
		}
	}

	private void _0024siA(BattleActorBase _1)
	{
		if (_0024yP == null)
		{
			BattleBase battleBase = ((IBattleActorCompOwner)_1)._0024tNC() as BattleBase;
			_0024yP = battleBase._0024nyC()._0024hzc();
			if (_0024yP.FaBaoEnergyRecoverCount > 0)
			{
				m_faBaoEnergyRecoverCount = _0024yP.FaBaoEnergyRecoverCount;
			}
			else
			{
				m_faBaoEnergyRecoverCount = ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolRestoreBase();
			}
		}
	}

	public void _0024SiA(int _1, int _1)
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

	public int _0024tiA(int _1)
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

	public int _0024TiA(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= m_faBaoIds.Count)
		{
			return -1;
		}
		return m_faBaoIds.get_Item(_1);
	}

	public int _0024uiA(int _1, out int _1)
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

	public bool _0024UiA()
	{
		return m_hasFabao;
	}

	public void _0024viA(int _1)
	{
		m_currentFaBaoSkillEnergy = _1;
	}

	public void _0024ViA(int _1)
	{
		m_fabaoEnergyMax = _1;
	}

	public void _0024wiA(bool _1)
	{
		m_useFabaoEnergyRecoverRule = _1;
	}

	public Dictionary<int, int> _0024WiA()
	{
		return _0024YP;
	}

	public int _0024xiA(int _1)
	{
		int value = 0;
		if (_0024YP.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public void _0024XiA(int _1, int _1)
	{
		if (_1 != 0)
		{
			int num = _0024xiA(_1);
			_0024YP.set_Item(_1, num + _1);
		}
	}

	public void _0024yiA(int _1, int _1)
	{
		if (_1 != 0 && _0024xiA(_1) < _1)
		{
			_0024YP.set_Item(_1, _1);
		}
	}

	public ActorSkillBase _0024YiA(int _1)
	{
		foreach (ActorSkillBase reinforceSkill in m_reinforceSkills)
		{
			if (reinforceSkill != null && reinforceSkill._0024AoC() == _1)
			{
				return reinforceSkill;
			}
		}
		return null;
	}

	public List<ActorSkillBase> _0024ziA()
	{
		return m_reinforceSkills;
	}

	public bool _0024ZiA(int _1)
	{
		return _0024ZP.Contains(_1);
	}

	public int _0024aIA()
	{
		return _0024zP;
	}

	public void _0024AIA(ActorSkillBase _1)
	{
		int num = _1._0024hCA();
		if (num > 0)
		{
			_0024zP = num;
		}
		_0024ZP.Add(_1._0024AoC());
	}

	private void _0024bIA()
	{
		if (m_reinforceSkills.Count != 0 && _0024zP > 0)
		{
			_0024zP--;
		}
	}

	public override string ToString()
	{
		return $"id:{m_id},type:{m_teamType},ctrl:{_0024UP}";
	}

	protected void _0024BIA(Action<BattleActorBase> _1)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024PPC()._0024jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024Hf();
	}

	protected void _0024cIA<T>(Action<BattleActorBase, T> _1, T _1)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024PPC()._0024jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item, _1);
		}
		listUsePool._0024Hf();
	}

	protected void _0024CIA<T>(Action<BattleActorBase, T> _1, T _1)
	{
		if (m_retreatTeamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024PPC()._0024jf(m_retreatTeamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_retreatTeamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			_1(item, _1);
		}
		listUsePool._0024Hf();
	}

	public bool _0024dIA()
	{
		return m_isEnterBattle;
	}
}
