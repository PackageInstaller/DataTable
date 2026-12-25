using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleTeamBase : IBattleFaBaoContainer
{
	private List<BattleActorBase> _0024vP = new List<BattleActorBase>();

	private List<BattleActorChar> _0024VP = new List<BattleActorChar>();

	protected readonly IBattleTeamEnv m_env;

	protected int m_id;

	protected BattleTeamType m_teamType;

	protected TeamAIType m_teamAIType;

	protected List<BattleActorBase> m_teamMembers;

	protected List<BattleActorBase> m_teamMembersExcludeFabaoCache = new List<BattleActorBase>();

	protected int m_followActorId;

	protected List<BattleGrid> m_moveDestZoneGrids = new List<BattleGrid>();

	private int _0024wP;

	private int _0024WP;

	private BattleTeamType _0024xP;

	private int _0024XP;

	private BattleTeamType _0024yP;

	private int _0024YP = -1;

	protected IBattleActorEventListener m_eventListener;

	private ControllerId _0024zP;

	private ControllerId _0024ZP;

	private readonly HashSet<BattleTeamType> _0024aq = new HashSet<BattleTeamType>();

	private bool _0024Aq;

	private List<int> _0024bq = new List<int>();

	protected int m_currentFaBaoSkillEnergy;

	protected int m_faBaoEnergyRecoverCount;

	protected int m_fabaoEnergyMax;

	private int _0024Bq;

	protected bool m_isImmuneRemovePublicCoolDown;

	protected List<int> m_faBaoIds = new List<int>();

	protected bool m_hasFabao;

	protected bool m_useFabaoEnergyRecoverRule;

	[CompilerGenerated]
	private ConfigDataFaBaoAttachEnergyInfo _0024cq;

	private ConfigDataBattleSceneInfo _0024Cq;

	private Dictionary<int, int> _0024dq = new Dictionary<int, int>();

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

	private int _0024Dq;

	private readonly List<int> _0024eq = new List<int>();

	protected bool m_isEnterBattle;

	public ConfigDataFaBaoAttachEnergyInfo FabaoAttachEnergeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024cq;
		}
		[CompilerGenerated]
		set
		{
			_0024cq = value;
		}
	}

	protected BattleTeamBase(int p1, BattleTeamType p2, IBattleTeamEnv p3)
	{
		m_id = p1;
		m_teamType = p2;
		m_env = p3;
		m_teamMembers = new List<BattleActorBase>();
		m_retreatTeamMembers = new List<BattleActorBase>();
		_0024UHA();
	}

	private void _0024UHA()
	{
		int p = m_env._0024ovC(_0024CiA());
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(p);
		if (configDataFaBaoCarry != null)
		{
			m_faBaoIds.AddRange(Enumerable.Repeat(0, configDataFaBaoCarry.CarrySlots.Count));
		}
	}

	public int _0024vHA()
	{
		return m_id;
	}

	public BattleTeamType _0024VHA()
	{
		return m_teamType;
	}

	public virtual void _0024qvC(BattleActorBase p1)
	{
		m_teamMembers.Add(p1);
		p1._0024AGC(this);
		m_teamMembersExcludeFabaoCache.Clear();
		_0024DIA(p1);
		m_retreatTeamMembers.Remove(p1);
	}

	public void _0024wHA(BattleActorBase p1)
	{
		m_teamMembers.Remove(p1);
		m_teamMembersExcludeFabaoCache.Remove(p1);
	}

	public void _0024WHA(BattleActorBase p1)
	{
		if (!p1._0024iGC())
		{
			m_retreatTeamMembers.Add(p1);
		}
	}

	public int _0024xHA(bool p1 = false)
	{
		return _0024yHA(p1).Count;
	}

	public BattleActorBase _0024XHA(int p1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024wgC() == p1)
			{
				return teamMember;
			}
		}
		return null;
	}

	public List<BattleActorBase> _0024yHA(bool p1 = false)
	{
		if (!p1 && m_hasFabao)
		{
			if (m_teamMembersExcludeFabaoCache.Count == 0)
			{
				foreach (BattleActorBase teamMember in m_teamMembers)
				{
					if (teamMember._0024VgC() != BattleActorType.FaBao)
					{
						m_teamMembersExcludeFabaoCache.Add(teamMember);
					}
				}
			}
			return m_teamMembersExcludeFabaoCache;
		}
		return m_teamMembers;
	}

	public BattleActorBase _0024YHA()
	{
		BattleActorChar battleActorChar = _0024zHA();
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		List<BattleActorBase> list = _0024aiA();
		if (list.Count == 0)
		{
			list = _0024yHA();
		}
		long num = 0L;
		BattleActorBase battleActorBase = null;
		foreach (BattleActorBase item in list)
		{
			if (item is BattleActorChar battleActorChar2 && !battleActorChar2._0024gJC() && item._0024vHC() && item._0024dGC() && item._0024CGC() >= num)
			{
				num = item._0024CGC();
				battleActorBase = item;
			}
		}
		if (battleActorBase == null)
		{
			foreach (BattleActorBase item2 in list)
			{
				if (item2 is BattleActorChar battleActorChar3 && !battleActorChar3._0024gJC() && item2._0024dGC() && item2._0024CGC() >= num)
				{
					num = item2._0024CGC();
					battleActorBase = item2;
				}
			}
		}
		return battleActorBase;
	}

	public BattleActorChar _0024zHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar && ((BattleActorChar)teamMember)._0024GkC())
			{
				return teamMember as BattleActorChar;
			}
		}
		return null;
	}

	public bool _0024ZHA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024IkC() && battleActorChar._0024dGC())
			{
				return true;
			}
		}
		return false;
	}

	public List<BattleActorBase> _0024aiA()
	{
		_0024vP.Clear();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024IkC() && battleActorChar._0024dGC())
			{
				_0024vP.Add(battleActorChar);
			}
		}
		return _0024vP;
	}

	public bool _0024AiA()
	{
		if (m_teamType != BattleTeamType.TeamA)
		{
			return m_teamType == BattleTeamType.TeamB;
		}
		return true;
	}

	public bool _0024biA()
	{
		return _0024Aq;
	}

	public void _0024BiA(bool p1)
	{
		if (m_teamType == BattleTeamType.TeamBNpc)
		{
			_0024Aq = p1;
		}
	}

	public BattleCamp _0024ciA()
	{
		return BattleCampHelper._0024gEb(_0024VHA());
	}

	public ControllerId _0024CiA()
	{
		return _0024zP;
	}

	public void _0024diA(ControllerId p1)
	{
		_0024ZP = p1;
		_0024DiA(p1);
	}

	public void _0024DiA(ControllerId p1)
	{
		_0024zP = p1;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024SKC(p1);
			}
		}
	}

	public void _0024eiA()
	{
		_0024zP = _0024ZP;
	}

	public virtual bool _0024QvC()
	{
		return _0024zP == ControllerId.ControllerId_AI;
	}

	public TeamAIType _0024EiA()
	{
		return m_teamAIType;
	}

	public void _0024fiA(TeamAIType p1)
	{
		TeamAIType teamAIType = m_teamAIType;
		m_teamAIType = p1;
		_0024ViA(teamAIType, p1);
	}

	public void _0024FiA(int p1)
	{
		_0024wP = p1;
	}

	public void _0024giA(int p1)
	{
		_0024WP = p1;
	}

	private void _0024GiA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024WP == 1)
		{
			_0024fiA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024hiA()
	{
		if ((m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && _0024WP == 0 && _0024aIA())
		{
			_0024fiA(TeamAIType.TeamAIType_Default);
		}
	}

	public void _0024HiA(int p1)
	{
		m_followActorId = p1;
	}

	public BattleTeamType _0024iiA()
	{
		return _0024xP;
	}

	public int _0024IiA()
	{
		return _0024XP;
	}

	public BattleTeamType _0024jiA()
	{
		return _0024yP;
	}

	public int _0024JiA()
	{
		return _0024YP;
	}

	public bool _0024kiA()
	{
		if (m_teamType != BattleTeamType.TeamA && m_teamType != BattleTeamType.TeamB)
		{
			return m_teamType == BattleTeamType.TeamC;
		}
		return true;
	}

	public virtual void _0024rvC(IBattleActorEventListener p1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			teamMember._0024aJC();
			teamMember._0024DjC(p1);
		}
	}

	public void _0024KiA()
	{
		_0024nIA((BattleActorBase p1) =>
		{
			p1._0024ZfC();
		});
		m_isEnterBattle = true;
	}

	public void _0024liA()
	{
		m_isEnterBattle = true;
	}

	public void _0024LiA()
	{
		_0024nIA((BattleActorBase p1) =>
		{
			p1._0024CFC();
		});
		_0024CIA();
	}

	public void _0024miA()
	{
		_0024nIA((BattleActorBase p1) =>
		{
			p1._0024dFC();
		});
	}

	public void _0024MiA()
	{
		_0024nIA((BattleActorBase p1) =>
		{
			p1._0024eFC();
		});
		_0024dIA();
		_0024MIA();
	}

	public virtual void _0024RvC(int p1 = -1)
	{
		_0024nIA((BattleActorBase battleActorBase) =>
		{
			battleActorBase._0024EFC();
		});
	}

	public virtual void _0024svC()
	{
		_0024nIA((BattleActorBase p1) =>
		{
			p1._0024fFC();
		});
	}

	public void _0024niA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar)
			{
				battleActorChar._0024OKC();
			}
		}
	}

	public bool _0024NiA()
	{
		bool result = false;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024dGC())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int _0024oiA()
	{
		return m_followActorId;
	}

	public List<BattleGrid> _0024OiA()
	{
		return m_moveDestZoneGrids;
	}

	public void _0024piA(IEnumerable<BattleGrid> p1)
	{
		m_moveDestZoneGrids.Clear();
		m_moveDestZoneGrids.AddRange(p1);
	}

	public void _0024PiA(int p1, int p2)
	{
		_0024xP = (BattleTeamType)p1;
		_0024XP = p2;
	}

	public void _0024qiA(int p1, int p2)
	{
		_0024yP = (BattleTeamType)p1;
		_0024YP = p2;
	}

	public void _0024QiA(IEnumerable<int> p1)
	{
		_0024aq.Clear();
		if (p1.Count() == 1 && p1.First() == 0)
		{
			return;
		}
		foreach (int item in p1)
		{
			if (item <= 0 && item > 7)
			{
				DebugUtility._0024WDb("SetFirstAttackBattleTeamInfo Invalid BattleTeamType :{0}", item);
			}
			else
			{
				_0024aq.Add((BattleTeamType)item);
			}
		}
	}

	public HashSet<BattleTeamType> _0024riA()
	{
		return _0024aq;
	}

	public void _0024RiA(BattleEvent p1)
	{
		_0024tiA(p1);
		_0024yiA(p1);
		BattleEventType battleEventType = p1._0024bzA();
		BattleEventType[] actorCareAboutBattleEventTypes = m_actorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024NIA((BattleActorBase battleActorBase, BattleEvent p2) =>
				{
					battleActorBase._0024GFC(p2);
				}, p1);
				break;
			}
		}
		actorCareAboutBattleEventTypes = m_retreatActorCareAboutBattleEventTypes;
		for (int i = 0; i < actorCareAboutBattleEventTypes.Length; i++)
		{
			if (actorCareAboutBattleEventTypes[i] == battleEventType)
			{
				_0024oIA((BattleActorBase battleActorBase, BattleEvent p2) =>
				{
					battleActorBase._0024GFC(p2);
				}, p1);
				break;
			}
		}
		if (p1 is BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle)
		{
			_0024siA(battleEventOnActorLeaveBattle.Actor);
		}
	}

	private void _0024siA(BattleActorChar p1)
	{
		if ((p1 is BattleActorGroundBuf || p1 is BattleActorFacilitie) && p1._0024kkC() && !p1._0024di() && !p1._0024LhC().Any((ActorBufBase actorBufBase) => actorBufBase is ActorBufDivideMapAura))
		{
			m_retreatTeamMembers.Remove(p1);
		}
	}

	private void _0024SiA(BattleActorBase p1, BattleEvent p2)
	{
		p1._0024GFC(p2);
	}

	private void _0024tiA(BattleEvent p1)
	{
		if (m_teamAIType == TeamAIType.TeamAIType_Default)
		{
			return;
		}
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorOnHit)
		{
			if (m_teamAIType == TeamAIType.TeamAIType_Sleep)
			{
				BattleActorChar actor = (p1 as BattleEventOnActorOnHit).Actor;
				if (m_teamMembers.Contains(actor))
				{
					_0024fiA(TeamAIType.TeamAIType_Default);
				}
			}
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart && _0024wP != -1 && (m_teamAIType == TeamAIType.TeamAIType_Sleep || m_teamAIType == TeamAIType.TeamAIType_Alert || m_teamAIType == TeamAIType.TeamAIType_Turret) && (p1 as BattleEventOnBattleTurnStart).Turn >= _0024wP)
		{
			_0024fiA(TeamAIType.TeamAIType_Default);
		}
	}

	private bool _0024TiA(BattleActorBase p1)
	{
		return m_teamMembers.Contains(p1);
	}

	public List<BattleActorChar> _0024uiA()
	{
		return _0024VP;
	}

	private void _0024UiA(BattleActorChar p1)
	{
		if (!BattleTeamTypeRelationship._0024AYA(p1) && !BattleTeamTypeRelationship._0024BYA(p1._0024cGC()._0024VHA(), _0024VHA()) && !_0024bq.Contains(p1._0024bGC()) && !_0024VP.Contains(p1))
		{
			_0024VP.Add(p1);
		}
	}

	private void _0024viA(BattleActorChar p1)
	{
		_0024VP.Remove(p1);
		if (!_0024VP.Any())
		{
			_0024GiA();
		}
	}

	private void _0024ViA(TeamAIType p1, TeamAIType p2)
	{
		if ((p1 == TeamAIType.TeamAIType_Alert && p2 != TeamAIType.TeamAIType_Alert) || (p1 == TeamAIType.TeamAIType_Turret && p2 != TeamAIType.TeamAIType_Turret))
		{
			_0024VP.Clear();
		}
	}

	public void _0024wiA()
	{
		if (!_0024YiA())
		{
			return;
		}
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024ckC())
			{
				if (item.m_selectable)
				{
					BattleActorChar battleActorChar2 = item.m_battleGrid._0024JH();
					if (battleActorChar2 != null)
					{
						_0024UiA(battleActorChar2);
					}
				}
			}
		}
	}

	public bool _0024WiA(int p1)
	{
		return !_0024bq.Contains(p1);
	}

	public void _0024xiA(bool p1, int p2)
	{
		if (p1)
		{
			if (!_0024bq.Contains(p2))
			{
				_0024bq.Add(p2);
			}
		}
		else
		{
			_0024bq.Remove(p2);
		}
	}

	public List<int> _0024XiA(CharInstanceSourceFrom p1, BattleActorSourceType p2 = BattleActorSourceType.Formation)
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024vgC() == p2)
			{
				CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
				if (charInstanceInfo != null && charInstanceInfo.SourceFrom._0024sgb(p1))
				{
					list.Add(battleActorChar._0024IJC());
				}
			}
		}
		return list;
	}

	private void _0024yiA(BattleEvent p1)
	{
		if (_0024YiA())
		{
			switch (p1._0024bzA())
			{
			case BattleEventType.BattleEventType_OnActorOnHit:
				_0024ziA(p1 as BattleEventOnActorOnHit);
				break;
			case BattleEventType.BattleEventType_OnActorDie:
				_0024ZiA(p1 as BattleEventOnActorDie);
				break;
			}
		}
	}

	private bool _0024YiA()
	{
		if (m_teamAIType != TeamAIType.TeamAIType_Alert)
		{
			return m_teamAIType == TeamAIType.TeamAIType_Turret;
		}
		return true;
	}

	private void _0024ziA(BattleEventOnActorOnHit p1)
	{
		BattleActorChar actor = p1.Actor;
		if (actor != null && _0024TiA(actor))
		{
			DamageInfo damageInfo = p1.DamageInfo;
			if (damageInfo != null && (damageInfo.m_damageFlag & 0x10) != 1 && damageInfo.m_srcActor is BattleActorChar p2)
			{
				_0024UiA(p2);
			}
		}
	}

	private void _0024ZiA(BattleEventOnActorDie p1)
	{
		BattleActorChar deadActor = p1.DeadActor;
		if (deadActor != null)
		{
			_0024viA(deadActor);
		}
	}

	private bool _0024aIA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (!(teamMember is BattleActorChar battleActorChar))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item in battleActorChar._0024ckC())
			{
				if (item.m_selectable)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<string> _0024AIA()
	{
		List<string> list = new List<string>();
		string value = "#";
		list.Add("队伍Id@" + _0024vHA());
		list.Add("队伍类型@" + _0024VHA());
		list.Add("队伍AI模式@" + m_teamAIType);
		list.Add(" 1默认(Default)");
		list.Add(" 2警戒(Alert)");
		_0024wiA();
		_0024VP.ForEach((BattleActorChar p1) =>
		{
			if (p1 != null)
			{
				value = $"{ConfigDataUtils._0024Shb(p1._0024EI().NameStrKey)}:{p1._0024IJC()}:{p1._0024wgC()}/";
			}
		});
		list.Add("  仇恨列表角色@" + value);
		list.Add("  警戒的回合数@" + _0024wP);
		list.Add(" 3睡眠(Sleep)");
		list.Add("  沉默的回合数@" + _0024wP);
		list.Add(" 4跟随(Follow)");
		list.Add("  跟随的角色@" + m_followActorId);
		list.Add(" 5移动(Transfer)");
		value = "#";
		m_moveDestZoneGrids.ForEach((BattleGrid p1) =>
		{
			value += p1._0024DH().ToString();
		});
		list.Add("  移动目标区域@" + value);
		list.Add(" 6炮台(Turret)");
		list.Add("  炮台的回合数@" + _0024wP);
		list.Add(" 7依赖(Dependent)");
		list.Add("  依赖小队@" + _0024xP);
		list.Add("  获取依赖血量@" + _0024XP);
		list.Add(" 8依赖buf(DependentBuf)");
		list.Add("  依赖小队@" + _0024yP);
		list.Add("  获取Buf id@" + _0024YP);
		return list;
	}

	public int _0024SvC()
	{
		return _0024Bq;
	}

	public void _0024bIA(int p1)
	{
		if (p1 > 0)
		{
			_0024Bq = p1;
		}
		else
		{
			_0024Bq = 0;
		}
	}

	public void _0024BIA()
	{
		int p = m_env._0024OvC(_0024CiA(), FaBaoCustomizeType.TurnRecover);
		_0024VvC(p);
	}

	public void _0024tvC(int p1)
	{
		int p2 = _0024TvC(p1);
		_0024UvC(p2);
		_0024cIA();
	}

	private void _0024cIA()
	{
		int num = m_env._0024OvC(_0024CiA(), FaBaoCustomizeType.CoolDown);
		if (num == 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataConfigableConst(579).Value;
		}
		if (num > 0)
		{
			_0024Bq = num;
			m_isImmuneRemovePublicCoolDown = true;
		}
	}

	public int _0024TvC(int p1)
	{
		ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(p1);
		if (configDataFaBaoSkillInfo == null)
		{
			return 0;
		}
		int num = m_env._0024OvC(_0024CiA(), FaBaoCustomizeType.SkillConsume);
		if (num == 0)
		{
			num = configDataFaBaoSkillInfo.SkillEnergyCost;
		}
		return num;
	}

	public int _0024uvC()
	{
		return m_currentFaBaoSkillEnergy;
	}

	public void _0024UvC(int p1)
	{
		m_currentFaBaoSkillEnergy -= p1;
		m_currentFaBaoSkillEnergy = Math.Max(m_currentFaBaoSkillEnergy, 0);
	}

	public int _0024vvC()
	{
		return m_fabaoEnergyMax;
	}

	public void _0024VvC(int p1)
	{
		m_currentFaBaoSkillEnergy += p1;
		m_currentFaBaoSkillEnergy = Math.Min(m_currentFaBaoSkillEnergy, _0024vvC());
	}

	public virtual IEnumerable<ActorSkillBase> _0024wvC()
	{
		return EnumerableEmptyRefs.EmptySkills;
	}

	private void _0024CIA()
	{
		if (m_hasFabao && !m_useFabaoEnergyRecoverRule)
		{
			_0024VvC(m_faBaoEnergyRecoverCount);
		}
	}

	private void _0024dIA()
	{
		if (m_hasFabao)
		{
			if (m_isImmuneRemovePublicCoolDown)
			{
				m_isImmuneRemovePublicCoolDown = false;
			}
			else if (_0024Bq > 0)
			{
				_0024Bq--;
			}
		}
	}

	private void _0024DIA(BattleActorBase p1)
	{
		if (_0024Cq == null)
		{
			BattleBase battleBase = ((IBattleActorCompOwner)p1)._0024OtC() as BattleBase;
			_0024Cq = battleBase._0024rDd()._0024yeC();
			if (_0024Cq.FaBaoEnergyRecoverCount > 0)
			{
				m_faBaoEnergyRecoverCount = _0024Cq.FaBaoEnergyRecoverCount;
			}
			else
			{
				m_faBaoEnergyRecoverCount = ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolRestoreBase();
			}
		}
	}

	public void _0024eIA(int p1, int p2)
	{
		p2--;
		if (p2 >= 0)
		{
			while (m_faBaoIds.Count <= p2)
			{
				m_faBaoIds.Add(0);
			}
			m_faBaoIds.set_Item(p2, p1);
			if (p1 > 0)
			{
				m_hasFabao = true;
			}
			else
			{
				m_hasFabao = m_faBaoIds.Sum() > 0;
			}
		}
	}

	public int _0024EIA(int p1)
	{
		for (int i = 0; i < m_faBaoIds.Count; i++)
		{
			if (m_faBaoIds.get_Item(i) == p1)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public int _0024fIA(int p1)
	{
		p1--;
		if (p1 < 0 || p1 >= m_faBaoIds.Count)
		{
			return -1;
		}
		return m_faBaoIds.get_Item(p1);
	}

	public int _0024FIA(int p1, out int p2)
	{
		int count = m_faBaoIds.Count;
		int num = p1;
		for (int i = 0; i < count; i++)
		{
			if (num < 0 || num >= m_faBaoIds.Count)
			{
				num = 0;
			}
			int num2 = m_faBaoIds.get_Item(num);
			if (num2 != 0)
			{
				p2 = num + 1;
				return num2;
			}
			num++;
		}
		p2 = p1;
		return 0;
	}

	public bool _0024gIA()
	{
		return m_hasFabao;
	}

	public void _0024GIA(int p1)
	{
		m_currentFaBaoSkillEnergy = p1;
	}

	public void _0024hIA(int p1)
	{
		m_fabaoEnergyMax = p1;
	}

	public void _0024HIA(bool p1)
	{
		m_useFabaoEnergyRecoverRule = p1;
	}

	public Dictionary<int, int> _0024iIA()
	{
		return _0024dq;
	}

	public int _0024IIA(int p1)
	{
		int value = 0;
		if (_0024dq.TryGetValue(p1, out value))
		{
			return value;
		}
		return 0;
	}

	public void _0024jIA(int p1, int p2)
	{
		if (p2 != 0)
		{
			int num = _0024IIA(p1);
			_0024dq.set_Item(p1, num + p2);
		}
	}

	public void _0024JIA(int p1, int p2)
	{
		if (p2 != 0 && _0024IIA(p1) < p2)
		{
			_0024dq.set_Item(p1, p2);
		}
	}

	public ActorSkillBase _0024kIA(int p1)
	{
		foreach (ActorSkillBase reinforceSkill in m_reinforceSkills)
		{
			if (reinforceSkill != null && reinforceSkill._0024wtC() == p1)
			{
				return reinforceSkill;
			}
		}
		return null;
	}

	public List<ActorSkillBase> _0024KIA()
	{
		return m_reinforceSkills;
	}

	public bool _0024lIA(int p1)
	{
		return _0024eq.Contains(p1);
	}

	public int _0024LIA()
	{
		return _0024Dq;
	}

	public void _0024mIA(ActorSkillBase p1)
	{
		int num = p1._0024JCA();
		if (num > 0)
		{
			_0024Dq = num;
		}
		_0024eq.Add(p1._0024wtC());
	}

	private void _0024MIA()
	{
		if (m_reinforceSkills.Count != 0 && _0024Dq > 0)
		{
			_0024Dq--;
		}
	}

	public override string ToString()
	{
		return $"id:{m_id},type:{m_teamType},ctrl:{_0024zP}";
	}

	protected void _0024nIA(Action<BattleActorBase> p1)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024NvC()._0024Jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			p1(item);
		}
		listUsePool._0024if();
	}

	protected void _0024NIA<T>(Action<BattleActorBase, T> p1, T p2)
	{
		if (m_teamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024NvC()._0024Jf(m_teamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_teamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			p1(item, p2);
		}
		listUsePool._0024if();
	}

	protected void _0024oIA<T>(Action<BattleActorBase, T> p1, T p2)
	{
		if (m_retreatTeamMembers.Count == 0)
		{
			return;
		}
		ListUsePool<BattleActorBase> listUsePool = m_env._0024NvC()._0024Jf(m_retreatTeamMembers.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(m_retreatTeamMembers);
		foreach (BattleActorBase item in listUsePool)
		{
			p1(item, p2);
		}
		listUsePool._0024if();
	}

	public bool _0024OIA()
	{
		return m_isEnterBattle;
	}
}
