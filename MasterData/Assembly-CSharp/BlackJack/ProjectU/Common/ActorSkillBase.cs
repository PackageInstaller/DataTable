using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillBase : ISkill, IBufProvider, IPropertiesProvider
{
	[Flags]
	protected enum SpecialSkillFlag
	{
		TempSkill = 1,
		ExtraSkill = 2,
		ReinforceSkill = 4
	}

	[CompilerGenerated]
	private Action _0024HO;

	protected ConfigDataSkillInfo m_conf;

	protected ActorSign? m_changeedSkillSign;

	protected SkillDamageType? m_changeedDamageType;

	protected SkillDamageType? m_damageType;

	protected ActorSign? m_skillSign;

	protected int? m_baseDamage;

	protected int? m_bloodCost;

	protected const int DamageAddParamsCount = 8;

	protected int?[] m_damageAddParams = new int?[8];

	protected int? m_defendSubSrc;

	protected int? m_defendSubCovertRatio;

	protected bool? m_healIgnorePropertiesAdd;

	protected ISkillEnv m_env;

	protected BattleActorBase m_owner;

	protected BattleActorChar m_charOwner;

	protected BattleActorBase m_currentCalcAttackTarget;

	protected int m_cd;

	protected int m_deltaCd4Config;

	protected bool m_isImmuneRemoveCDOnActionExec;

	protected int? m_srcBufId;

	protected Dictionary<int, bool> m_skillAttackCountImmuneResults;

	protected bool m_isCooperateSkillAttack;

	protected BattleActorBase m_srcBufSrcActor;

	protected ActorBufBase m_directSrcBuf;

	private bool _0024iO;

	private readonly IEnumerable<int> _0024IO;

	private readonly IEnumerable<int> _0024jO;

	private readonly IEnumerable<int> _0024JO;

	private readonly IEnumerable<int> _0024kO;

	private readonly IEnumerable<int> _0024KO;

	private readonly IEnumerable<int> _0024lO;

	private readonly IEnumerable<int> _0024LO;

	protected Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_lookAtTargetGrid = Grid2D.Null;

	protected bool m_overrideDamageShareFlag;

	protected IActorSkillProxy m_skillProxy;

	protected SpecialSkillFlag m_specialSkillFlag;

	protected int m_remainUseCount = -1;

	protected List<int> m_skillGroupList;

	protected BattleGrid m_skillPipeSelectGrid;

	protected BattleGrid m_skillPipeSelectGrid2;

	protected BattleActorChar m_actorCharInSelectGrid;

	protected BattleActorChar m_actorCharInSelectGrid2;

	protected List<BattleGrid> m_skillPipeGridList = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeTargetList = new List<BattleActorBase>();

	protected List<BattleActorBase> m_skillPipeAffectTargetList = new List<BattleActorBase>();

	protected List<BattleGrid> m_skillPipeExtraLogicGridList = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeExtraLogicTargetList = new List<BattleActorBase>();

	protected List<BattleActorBase> m_skillPipePosChangeList = new List<BattleActorBase>();

	protected bool m_skillPipeCanHandlePosChange;

	protected HashSet<int> m_actorIdsDodgeOnActiveSkill = new HashSet<int>();

	protected List<BattleActorBase> m_skillPipeReviveList = new List<BattleActorBase>();

	protected BattleActorChar m_cooperateDefenderTarget;

	protected BattleActorChar m_cooperateAttacker;

	protected ActorBufCooperateAttack m_cooperateBufAttack;

	protected ActorSkillBase m_damageByTargetSkill;

	protected bool m_isCooperateAttackBefore;

	protected bool m_isCooperateAttackAfter;

	protected BattleActorChar m_cooperateDefender;

	protected ActionProcessSkillHead m_processSkillHead;

	protected ActionProcessSkillPipeLineBegin m_processSkillPipeLineBegin;

	protected List<ActorBufBase> m_triggeredBufs = new List<ActorBufBase>();

	private List<AttackInfo> _0024MO = new List<AttackInfo>();

	private AttackInfo _0024nO;

	private List<int> _0024NO = new List<int>();

	private Grid2D? _0024oO;

	protected List<BattleGrid> m_skillPipeTargetGridList = new List<BattleGrid>();

	public static List<BufFuncType> CooperateAttackBufFuncTypes = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CooperateAttack,
		BufFuncType.BufFuncType_CooperateAttackHitAndAttachBuf
	};

	private static readonly List<BufFuncType> _0024OO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private static readonly List<BufFuncType> _0024pO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private IPropertiesGet _0024PO;

	protected IBattleActorCompPropertiesCalc m_battleActorCompPropertiesCalc;

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	protected readonly Dictionary<PropertiesId, int> m_overridePropertyDictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	private readonly List<SkillTargetGridSelectCondType> _0024qO = new List<SkillTargetGridSelectCondType>
	{
		SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir,
		SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere,
		SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ExceptSky
	};

	public BattleActorBase SrcBufActor
	{
		get
		{
			return m_srcBufSrcActor;
		}
		set
		{
			m_srcBufSrcActor = value;
		}
	}

	public ActorBufBase DirectSrcBuf
	{
		get
		{
			return m_directSrcBuf;
		}
		set
		{
			m_directSrcBuf = value;
		}
	}

	public event Action EventOnCastSkillEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024HO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HO, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024HO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HO, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected ActorSkillBase()
	{
	}

	protected ActorSkillBase(ConfigDataSkillInfo p1, ISkillEnv p2)
	{
		m_conf = p1;
		m_env = p2;
		if (m_env != null)
		{
			m_owner = m_env._0024bvC();
			m_charOwner = m_env._0024AvC();
		}
		m_cd = 0;
		_0024IO = p1.BufIds4SelfBeforeCastSkillAndBuffTrigger;
		_0024jO = p1.BufIds4TargetBeforeCastSkillAndBuffTrigger;
		_0024JO = p1.BufIds4SelfBeforeCastSkill;
		_0024kO = p1.BufIds4TargetBeforeCastSkill;
		_0024KO = p1.BufIds4SelfAfterCastSkill;
		_0024lO = p1.BufIds4TargetAfterCastSkill;
		_0024LO = p1.BufIds4SelfAfterCastSkillAfterMove;
		if (m_env != null)
		{
			_0024VeA();
		}
	}

	public bool _0024BCA(BattleGrid p1, BattleGrid p2, out int p3, bool p4 = false)
	{
		return _0024cCA(p1, p2, out p3, p4);
	}

	private bool _0024cCA(BattleGrid p1, BattleGrid p2, out int p3, bool p4 = false)
	{
		if (!_0024OCA())
		{
			if (!p4)
			{
				if (p1 != null && !_0024fTC(p1))
				{
					p3 = 1031;
					return false;
				}
			}
			else if (p1 != null && !_0024OuC(p1))
			{
				p3 = 1031;
				return false;
			}
		}
		m_skillPipeSelectGrid = p1;
		if (m_skillPipeSelectGrid != null)
		{
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024JH();
		}
		if (!_0024jTC(p2))
		{
			m_skillPipeSelectGrid = null;
			m_actorCharInSelectGrid = null;
			p3 = 1032;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected virtual bool _0024jTC(BattleGrid p1)
	{
		if (p1 != null)
		{
			return _0024hTC(p1);
		}
		return true;
	}

	public virtual bool _0024JTC(BattleGrid p1, BattleGrid p2, out int p3, Action<bool> p4 = null, bool p5 = false, List<int> p6 = null)
	{
		if (_0024xtC() > 0)
		{
			p3 = 1027;
			return false;
		}
		_0024cCA(p1, p2, out p3);
		if (p3 != 0)
		{
			_0024iO = true;
		}
		m_env._0024ERC()._0024Wed()._0024jYA(null);
		_0024fDA(p1, p2, null, p4, p5, p6);
		if (m_conf.SkillDamageType == SkillDamageType.SkillDamageType_Heal && m_skillPipeTargetList.Count > 0)
		{
			LogicEventCastHeal p7 = new LogicEventCastHeal
			{
				m_isFromActiveSkill = _0024ICA()
			};
			m_owner._0024NGC(p7);
		}
		m_env._0024ERC()._0024Wed()._0024JYA(null);
		p3 = 0;
		return true;
	}

	public BattleActorBase _0024WtC()
	{
		return m_owner;
	}

	public BattleActorBase _0024CCA()
	{
		return m_currentCalcAttackTarget;
	}

	public int _0024xtC()
	{
		return m_cd;
	}

	public void _0024XtC(int p1)
	{
		m_cd = p1;
	}

	public void _0024dCA(int p1)
	{
		if (!_0024CDA())
		{
			m_deltaCd4Config += p1;
		}
	}

	public void _0024DCA(bool p1)
	{
		m_isImmuneRemoveCDOnActionExec = p1;
	}

	public bool _0024eCA()
	{
		return _0024xtC() > 0;
	}

	public void _0024ytC(int p1, bool p2 = true, bool p3 = false)
	{
		if (_0024ECA())
		{
			if (m_isImmuneRemoveCDOnActionExec && !p2)
			{
				m_isImmuneRemoveCDOnActionExec = false;
			}
			else if (!p3 || p2)
			{
				m_cd -= p1;
				m_cd = Math.Max(0, m_cd);
			}
		}
	}

	public bool _0024ECA()
	{
		if (_0024CDA())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_0024wtC()))
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024wtC());
			if (homologySkillParentIdByChildId != 0)
			{
				List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
				IEnumerable<ActorSkillBase> source = m_owner._0024biC();
				foreach (int skillId in homologySkillChildIdsByParentId)
				{
					if (source.FirstOrDefault((ActorSkillBase p1) => p1._0024wtC() == skillId) == null)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool _0024bTC(out int p1, List<int> p2 = null)
	{
		p1 = 0;
		if (ConfigDataLoader.Instance.IsHomologySkillParentId(_0024wtC()))
		{
			p1 = 1073;
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024ohC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkill))
		{
			if (item is ActorBufBanSpecificActiveSkill actorBufBanSpecificActiveSkill && actorBufBanSpecificActiveSkill._0024WlC() && actorBufBanSpecificActiveSkill._0024QK(_0024wtC()))
			{
				p1 = 1023;
				return false;
			}
		}
		foreach (ActorBufBase item2 in m_owner._0024ohC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkillBySkillGroup))
		{
			if (item2 is ActorBufBanSpecificActiveSkillBySkillGroup actorBufBanSpecificActiveSkillBySkillGroup && actorBufBanSpecificActiveSkillBySkillGroup._0024WlC() && actorBufBanSpecificActiveSkillBySkillGroup._0024rK(this))
			{
				p1 = 1023;
				return false;
			}
		}
		if (_0024fCA())
		{
			p1 = 1023;
			return false;
		}
		if (!_0024CDA() && _0024eCA())
		{
			p1 = 1027;
			return false;
		}
		if (m_conf.BloodCostByHpMax > 0 && m_conf.BloodCostByHpMax > m_owner.GetHpPercent())
		{
			p1 = 1049;
			return false;
		}
		if (_0024aTC() && this._0024lhA() > this._0024khA())
		{
			p1 = 1060;
			return false;
		}
		if (_0024ADA() && m_remainUseCount == 0)
		{
			p1 = 1115;
			return false;
		}
		if (_0024CDA())
		{
			if (!m_owner._0024AJC())
			{
				p1 = 1131;
				return false;
			}
			if (m_owner.Master != null)
			{
				p1 = 1131;
				return false;
			}
			BattleTeamBase battleTeamBase = m_owner._0024cGC();
			if (battleTeamBase._0024lIA(_0024wtC()))
			{
				p1 = 1128;
				return false;
			}
			if (battleTeamBase._0024LIA() > 0)
			{
				p1 = 1127;
				return false;
			}
		}
		return true;
	}

	private bool _0024fCA()
	{
		if (_0024jCA())
		{
			return false;
		}
		if (!_0024ICA())
		{
			return false;
		}
		if (!_0024CDA())
		{
			if (_0024kTC())
			{
				if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanCommonSkill))
				{
					return true;
				}
			}
			else if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanActiveSkill))
			{
				return true;
			}
			if (m_owner._0024yhC(FightLogicFlag.FightLogicFlag_BanSkillWithParam, _0024VCA()))
			{
				return true;
			}
		}
		if (m_owner._0024yhC(FightLogicFlag.FightLogicFlag_BanSkillAndReinforceWithParam, _0024VCA()))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024BTC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in m_env._0024YUC())
		{
			if (item.SrcType == BufSrcType.SkillSelf && item._0024Bl() == this)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item._0024WK());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return list;
	}

	public IEnumerable<int> _0024cTC()
	{
		return m_conf.BufIds;
	}

	public void _0024CTC(ISkill p1)
	{
		if (p1 is ActorSkillBase actorSkillBase)
		{
			m_isImmuneRemoveCDOnActionExec = actorSkillBase._0024GCA();
			if (p1._0024aTC())
			{
				_0024XtC(p1._0024xtC());
			}
		}
	}

	public bool _0024dTC()
	{
		return ConfigDataLoader.Instance.IsHomologySkillChildId(_0024wtC());
	}

	public bool _0024FCA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ExtraSkill) > (SpecialSkillFlag)0;
	}

	public void _0024gCA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ExtraSkill;
	}

	public bool _0024GCA()
	{
		return m_isImmuneRemoveCDOnActionExec;
	}

	public void _0024hCA(int p1 = 0)
	{
		int num = _0024JCA();
		if (p1 <= 0 && num > 0)
		{
			p1 = num;
		}
		if (p1 > 0)
		{
			m_cd = p1;
		}
		m_isImmuneRemoveCDOnActionExec = true;
	}

	public void _0024HCA(int p1 = 0, bool p2 = false)
	{
		m_cd = p1;
		if (!p2 || !_0024dTC())
		{
			return;
		}
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024wtC());
		if (homologySkillParentIdByChildId == 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId))
		{
			if (item != _0024wtC())
			{
				m_owner._0024piC(item)?._0024XtC(p1);
			}
		}
	}

	public bool _0024iCA()
	{
		if (m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All && m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly)
		{
			return m_conf.CastTargetFilterType == SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf;
		}
		return true;
	}

	protected internal bool _0024ICA()
	{
		return m_conf.CanBeATrigerSrc;
	}

	protected bool _0024jCA()
	{
		return m_conf.IgnoreBan;
	}

	public int _0024JCA()
	{
		return m_conf.SkillCD + m_deltaCd4Config;
	}

	public bool _0024kCA(SkillFlag p1)
	{
		return ((uint)m_conf.SkillFlag & (uint)p1) != 0;
	}

	protected bool _0024KCA()
	{
		return m_owner.GetCurrHp() <= 0;
	}

	public virtual bool _0024kTC()
	{
		return false;
	}

	public SkillTypeEnum _0024UtC()
	{
		return SkillTypeEnum.PositiveSkill;
	}

	public SkillFuncType _0024lCA()
	{
		return m_conf.SkillFuncType;
	}

	public bool _0024vtC()
	{
		return true;
	}

	public bool _0024VtC()
	{
		return false;
	}

	public int _0024wtC()
	{
		return m_conf.ID;
	}

	public PassiveMoveType _0024LCA()
	{
		return m_conf.PassiveMove;
	}

	public int _0024mCA()
	{
		return m_conf.PositiveMoveValue;
	}

	public ActorSign _0024MCA()
	{
		if (m_skillSign.HasValue)
		{
			return m_skillSign.Value;
		}
		if (m_changeedSkillSign.HasValue)
		{
			return m_changeedSkillSign.Value;
		}
		return m_conf.ActorSign;
	}

	public bool _0024YtC()
	{
		if (m_conf.SkillSwap <= 0)
		{
			return m_conf.SkillSwapList.Count > 0;
		}
		return true;
	}

	public int _0024ztC()
	{
		return m_conf.SkillSwap;
	}

	public List<int> _0024ZtC()
	{
		return m_conf.SkillSwapList;
	}

	public bool _0024aTC()
	{
		return m_conf.AngerSlot > 0;
	}

	public int _0024ATC()
	{
		return m_conf.AngerSlot;
	}

	public void _0024nCA(int? p1)
	{
		m_srcBufId = p1;
	}

	public DeadType _0024NCA()
	{
		return m_conf.DeadType;
	}

	public int _0024oCA()
	{
		return m_conf.CastWeight;
	}

	public bool _0024OCA()
	{
		return m_conf.AISkillCastType == AISkillCastType.AISkillCastType_Predict;
	}

	public bool _0024pCA()
	{
		return m_conf.PredictTargetLockType == 0;
	}

	public bool _0024PCA()
	{
		return m_conf.PredictTargetLockType == 1;
	}

	public bool _0024qCA()
	{
		return m_conf.PredictTargetLockType == 2;
	}

	public int _0024QCA()
	{
		return m_conf.PredictTurnCount;
	}

	public bool _0024rCA()
	{
		return m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024RCA()
	{
		return _0024vCA(SkillGroup.SkillGroup_Battle);
	}

	public bool _0024sCA()
	{
		return _0024vCA(SkillGroup.SkillGroup_Single);
	}

	public bool _0024SCA()
	{
		return _0024vCA(SkillGroup.SkillGroup_Limits);
	}

	public bool _0024tCA()
	{
		return m_conf.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024TCA()
	{
		if (!m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3))
		{
			return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly);
		}
		return true;
	}

	public virtual BattleGrid _0024KTC()
	{
		return m_owner._0024oGC();
	}

	public bool _0024uCA()
	{
		return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir);
	}

	public List<SkillGroup> _0024UCA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(m_conf.SkillGroupSet).SkillGroupList;
	}

	public bool _0024vCA(SkillGroup p1)
	{
		return _0024UCA().ContainsForSkillGroup(p1);
	}

	protected List<int> _0024VCA()
	{
		if (m_skillGroupList == null)
		{
			m_skillGroupList = new List<int>();
			foreach (SkillGroup item in _0024UCA())
			{
				m_skillGroupList.Add((int)item);
			}
		}
		return m_skillGroupList;
	}

	public bool _0024wCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsRange(_0024wtC());
	}

	public bool _0024WCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsMelee(_0024wtC());
	}

	public AISkillCastType _0024xCA()
	{
		return m_conf.AISkillCastType;
	}

	public AITargetFlag _0024XCA()
	{
		return m_conf.AITargetFlag;
	}

	public PropertiesCache _0024yCA()
	{
		PropertiesCache propertiesCache = null;
		if (m_conf.IsUseMasterPropertyCache && m_owner.Master != null)
		{
			return new PropertiesCache(((IBattleActorCompOwner)m_owner.Master)._0024qtC());
		}
		return new PropertiesCache(_0024PO);
	}

	public bool _0024YCA()
	{
		if (m_conf.ID != 8051)
		{
			return m_conf.ID == 8053;
		}
		return true;
	}

	public virtual Dictionary<BattleActorChar, BattleGrid> _0024lTC(BattleGrid p1, BattleGrid p2)
	{
		return _0024LTC(p1);
	}

	public virtual Dictionary<BattleActorChar, BattleGrid> _0024LTC(BattleGrid p1)
	{
		return EnumerableEmptyRefs.EmptyActorLandingDestinations;
	}

	protected virtual bool _0024mTC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024MTC(int p1, BattleActorBase p2)
	{
		int result = 0;
		if (p2 is BattleActorChar)
		{
			Fix64 p3 = _0024PO._0024LGC(PropertiesId.PropertiesId_Vampire_F);
			Fix64 p4 = _0024PO._0024LGC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024VF(new Fix64(p1), p3, p4);
		}
		return result;
	}

	protected virtual bool _0024nTC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024NTC(int p1, BattleActorBase p2)
	{
		int result = 0;
		if (p2 is BattleActorChar)
		{
			Fix64 p3 = _0024PO._0024LGC(PropertiesId.PropertiesId_HealByVampire_F);
			Fix64 p4 = _0024PO._0024LGC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024wF(new Fix64(p1), p3, p4);
		}
		return result;
	}

	protected virtual bool _0024oTC()
	{
		if ((m_conf.SkillFlag & 0x40) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual bool _0024OTC()
	{
		if (_0024oTC())
		{
			return false;
		}
		if (m_charOwner != null && m_env._0024AvC()._0024xhC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune))
		{
			return false;
		}
		return true;
	}

	public Fix64 _0024zCA(BattleActorChar p1, ActorSign? p2 = null)
	{
		ActorSign actorSign = _0024MCA();
		ActorSign actorSign2 = (p2.HasValue ? p2.Value : p1._0024XgC());
		Fix64 fix = Fix64.Zero;
		PropertiesId? any2SignEnhancePropertiesIdByTargetSign = ActorSignMultHelper.GetAny2SignEnhancePropertiesIdByTargetSign(actorSign2);
		if (any2SignEnhancePropertiesIdByTargetSign.HasValue)
		{
			fix = _0024YeA(any2SignEnhancePropertiesIdByTargetSign.Value);
		}
		bool flag = p1._0024xhC(FightLogicFlag.FightLogicFlag_IngoreRestrainedAsTarget);
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2);
		if (flag && actorSignRestraint == 1)
		{
			return fix;
		}
		if (m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_RestrainedDisable) || p1._0024xhC(FightLogicFlag.FightLogicFlag_RestrainedDisable))
		{
			return fix;
		}
		bool flag2 = false;
		switch (actorSignRestraint)
		{
		case -1:
			flag2 = m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign2)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
					break;
				}
			}
			break;
		case 1:
			flag2 = p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= p1._0024xhC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
					break;
				}
			}
			break;
		}
		if (flag2)
		{
			return fix;
		}
		fix += ActorSignMultHelper.GetActorSignRestrainedMult(actorSign, actorSign2);
		Fix64 fix2 = Fix64.Zero;
		if (m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable) || p1._0024xhC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable))
		{
			fix2 = ActorSignMultHelper.GetActorSignRestrainedStormMult(actorSign, actorSign2);
		}
		PropertiesId? actorSignEnhancePropertiesIdFinal = ActorSignMultHelper.GetActorSignEnhancePropertiesIdFinal(actorSign, actorSign2);
		Fix64 fix3 = Fix64.Zero;
		if (actorSignEnhancePropertiesIdFinal.HasValue)
		{
			fix3 = _0024YeA(actorSignEnhancePropertiesIdFinal.Value) + _0024YeA(PropertiesId.PropertiesId_TotalSignEnhance_S) + _0024YeA(PropertiesId.PropertiesId_TotalSignEnhance_D) + _0024YeA(PropertiesId.PropertiesId_TotalSignEnhance_NC);
		}
		PropertiesId? actorSignEnhanceAsTargetPropertiesId = ActorSignMultHelper.GetActorSignEnhanceAsTargetPropertiesId(actorSign, actorSign2);
		if (actorSignEnhanceAsTargetPropertiesId.HasValue)
		{
			fix3 += p1._0024LGC(actorSignEnhanceAsTargetPropertiesId.Value);
		}
		Fix64 fix4 = _0024ZCA(p1, p2);
		Fix64 fix5 = fix + fix2 + fix3 + fix4;
		if (fix4 < Fix64.Zero && fix > Fix64.Zero && fix5 < Fix64.Zero)
		{
			fix5 = Fix64.Zero;
		}
		return fix5;
	}

	public Fix64 _0024ZCA(BattleActorChar p1, ActorSign? p2 = null)
	{
		ActorSign actorSign = _0024MCA();
		ActorSign actorSign2 = (p2.HasValue ? p2.Value : p1._0024XgC());
		Fix64 zero = Fix64.Zero;
		if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) > 0)
		{
			if ((actorSign == ActorSign.ActorSign_God || actorSign == ActorSign.ActorSign_Demon) && m_owner._0024QjC())
			{
				List<int> p3 = m_charOwner._0024Ej();
				int p4 = m_owner._0024ujC(p1: true, p3, actorSign2);
				zero += new Fix64(p4);
			}
			if (actorSign2 == ActorSign.ActorSign_God || actorSign2 == ActorSign.ActorSign_Demon)
			{
				List<int> p5 = p1._0024Ej();
				int p6 = p1._0024ujC(p1: false, p5, actorSign);
				zero -= new Fix64(p6);
			}
		}
		return zero;
	}

	protected Fix64 _0024adA(BattleActorChar p1)
	{
		ActorSign actorSign = _0024MCA();
		PropertiesId? propertiesId = null;
		switch (actorSign)
		{
		case ActorSign.ActorSign_Fire:
			propertiesId = PropertiesId.PropertiesId_FireDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Ice:
			propertiesId = PropertiesId.PropertiesId_IceDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Electricity:
			propertiesId = PropertiesId.PropertiesId_ElectricityDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Light:
			propertiesId = PropertiesId.PropertiesId_LightDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Shadow:
			propertiesId = PropertiesId.PropertiesId_ShadowDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Dusk:
			propertiesId = PropertiesId.PropertiesId_DuskDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_God:
			propertiesId = PropertiesId.PropertiesId_GodDamageAdditionalSub_F;
			break;
		case ActorSign.ActorSign_Demon:
			propertiesId = PropertiesId.PropertiesId_DemonDamageAdditionalSub_F;
			break;
		}
		if (!propertiesId.HasValue)
		{
			return Fix64.Zero;
		}
		return p1._0024LGC(propertiesId.Value);
	}

	protected bool _0024AdA()
	{
		return m_env._0024ERC()._0024kEd() == m_owner;
	}

	protected DamageInfo _0024bdA(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = p1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Physic;
		damageInfo.m_damageSign = _0024MCA();
		damageInfo.m_isFromActiveSkill = _0024ICA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024wtC());
		}
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		Fix64 fix5;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_PhysicDamageImmune) && !m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024kdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024DdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024LGC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace p6 = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(p1._0024wgC()))
			{
				Fix64 p7 = p1._0024NgC();
				if (_0024TdA(p7, p5, p1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 p8 = _0024gdA();
			Fix64[] array = _0024idA(fix);
			Fix64 p9 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
			Fix64 p10 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
			Fix64 p11 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
			Fix64 p12 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
			Fix64 p13 = (Fix64)p1._0024UGC();
			Fix64 p14 = (Fix64)p1.GetCurrHp();
			Fix64 p15 = (Fix64)m_charOwner._0024UGC();
			Fix64 p16 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 p17 = _0024qdA() - p1._0024LGC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 p18 = p1._0024ogC();
			Fix64 p19 = p1._0024OgC();
			Fix64 p20 = _0024adA(battleActorChar);
			Fix64 p21 = _0024IdA();
			Fix64 p22 = _0024YeA(PropertiesId.PropertiesId_PhysicDefendBreakThrough_F);
			Fix64 fix2 = _0024zCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix2;
			Fix64 p23 = _0024YeA(PropertiesId.PropertiesId_PhysicDamageAdditionalAdd_S) + _0024YeA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 p24 = p1._0024LGC(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_S) + p1._0024LGC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 p25 = _0024YeA(PropertiesId.PropertiesId_PhysicDamageAdd_F);
			bool flag2 = _0024udA(p17, p5);
			Fix64 p26 = _0024YeA(PropertiesId.PropertiesId_CriticalAdd_F) - p1._0024LGC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 p27 = _0024SdA();
			Fix64 p28 = _0024tdA();
			Fix64 p29 = Formula.Fix64_10000;
			if (_0024kTC())
			{
				p29 = _0024YeA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 p30 = _0024YeA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 p31 = _0024YeA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 p32 = p1._0024qgC();
			Fix64 p33 = p1._0024QgC();
			Fix64 fix3 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix4 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			fix5 = Formula._0024SF(p33: fix3 + fix4, p1: p8, p2: p9, p3: p10, p4: p11, p5: p12, p6: p13, p7: p14, p8: p15, p9: p16, p10: _0024GdA(), p11: array, p12: p21, p13: p18, p14: p22, p15: fix2, p16: p23, p17: p24, p18: p25, p19: flag2, p20: p26, p21: p27, p22: p28, p23: p2, p24: p29, p25: p3, p26: p30, p27: p4, p28: p31, p29: p19, p30: p20, p31: p32, p32: p33, p34: p6);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix5 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix5;
		if (fix5 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024BdA(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = p1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Magic;
		damageInfo.m_damageSign = _0024MCA();
		damageInfo.m_isFromActiveSkill = _0024ICA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024wtC());
		}
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		Fix64 fix6;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_MagicDamageImmune) && !m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024kdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024DdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024LGC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace p6 = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(p1._0024wgC()))
			{
				Fix64 p7 = p1._0024NgC();
				if (_0024TdA(p7, p5, p1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 p8 = _0024gdA();
			Fix64[] array = _0024idA(fix);
			Fix64 p9 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
			Fix64 p10 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
			Fix64 p11 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
			Fix64 p12 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
			Fix64 fix2 = (Fix64)p1._0024UGC();
			Fix64 p13 = (Fix64)p1.GetCurrHp();
			Fix64 p14 = (Fix64)m_charOwner._0024UGC();
			_ = (Fix64)m_charOwner.GetCurrHp();
			Fix64 p15 = _0024qdA() - p1._0024LGC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 p16 = p1._0024pgC();
			Fix64 p17 = p1._0024PgC();
			Fix64 p18 = _0024adA(battleActorChar);
			Fix64 p19 = _0024IdA();
			Fix64 p20 = _0024YeA(PropertiesId.PropertiesId_MagicDefendBreakThrough_F);
			Fix64 fix3 = _0024zCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix3;
			Fix64 p21 = _0024YeA(PropertiesId.PropertiesId_MagicDamageAdditionalAdd_S) + _0024YeA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 p22 = p1._0024LGC(PropertiesId.PropertiesId_MagicDamageAdditionalSub_S) + p1._0024LGC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 p23 = _0024YeA(PropertiesId.PropertiesId_MagicDamageAdd_F);
			bool flag2 = _0024udA(p15, p5);
			Fix64 p24 = _0024YeA(PropertiesId.PropertiesId_CriticalAdd_F) - p1._0024LGC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 p25 = _0024SdA();
			Fix64 p26 = _0024tdA();
			Fix64 p27 = Formula.Fix64_10000;
			if (_0024kTC())
			{
				p27 = _0024YeA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 p28 = _0024YeA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 p29 = _0024YeA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 p30 = p1._0024qgC();
			Fix64 p31 = p1._0024QgC();
			Fix64 fix4 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix5 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			fix6 = Formula._0024tF(p33: fix4 + fix5, p1: p8, p2: p9, p3: p10, p4: p11, p5: p12, p6: fix2, p7: p13, p8: p14, p9: fix2, p10: _0024GdA(), p11: array, p12: p19, p13: p16, p14: p20, p15: fix3, p16: p21, p17: p22, p18: p23, p19: flag2, p20: p24, p21: p25, p22: p26, p23: p2, p24: p27, p25: p3, p26: p28, p27: p4, p28: p29, p29: p17, p30: p18, p31: p30, p32: p31, p34: p6);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix6 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix6;
		if (fix6 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024cdA(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = p1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.m_damageSign = m_owner._0024XgC();
		damageInfo.m_isFromActiveSkill = _0024ICA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024wtC());
		}
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		Fix64 fix4;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune) && !m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024kdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024DdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024LGC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace p6 = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(p1._0024wgC()))
			{
				Fix64 p7 = p1._0024NgC();
				if (_0024TdA(p7, p5, p1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 p8 = _0024gdA();
			Fix64[] array = _0024idA(fix);
			Fix64 p9 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
			Fix64 p10 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
			Fix64 p11 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
			Fix64 p12 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
			Fix64 p13 = (Fix64)p1._0024UGC();
			Fix64 p14 = (Fix64)p1.GetCurrHp();
			Fix64 p15 = (Fix64)m_charOwner._0024UGC();
			Fix64 p16 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 p17 = _0024adA(battleActorChar);
			bool flag2 = false;
			Fix64 zero = Fix64.Zero;
			Fix64 p18 = Formula.Fix64_10000;
			if (_0024kTC())
			{
				p18 = _0024YeA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 p19 = _0024YeA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 p20 = _0024YeA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix2 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix3 = p1._0024LGC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			fix4 = Formula._0024TF(p21: fix2 + fix3, p22: p1._0024LGC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_D), p23: p1._0024LGC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_NC), p24: p1._0024LGC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSubLevel2_NC), p1: p8, p2: p9, p3: p10, p4: p11, p5: p12, p6: p13, p7: p14, p8: p15, p9: p16, p10: _0024GdA(), p11: array, p12: flag2, p13: zero, p14: p2, p15: p18, p16: p3, p17: p19, p18: p4, p19: p20, p20: p17, p25: p6);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix4 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix4;
		if (fix4 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024CdA(BattleActorBase p1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = p1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.SkillDamageType = SkillDamageType.SkillDamageType_SpecialAbsolute;
		damageInfo.m_damageSign = m_owner._0024XgC();
		damageInfo.m_isFromActiveSkill = _0024ICA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024wtC());
		}
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		if (p1 != null && p1._0024xhC(FightLogicFlag.FightLogicFlag_SpecialAbsoluteImmune))
		{
			damageInfo.m_damageFlag |= 4;
			return damageInfo;
		}
		Fix64 fix;
		if (m_charOwner != null && battleActorChar != null)
		{
			FormulaTrace p2 = null;
			Fix64 p3 = _0024gdA();
			Fix64[] array = _0024idA();
			Fix64 p4 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
			Fix64 p5 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
			Fix64 p6 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
			Fix64 p7 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
			Fix64 p8 = (Fix64)p1._0024UGC();
			Fix64 p9 = (Fix64)p1.GetCurrHp();
			Fix64 p10 = (Fix64)m_charOwner._0024UGC();
			Fix64 p11 = (Fix64)m_charOwner.GetCurrHp();
			fix = Formula._0024uF(p3, p4, p5, p6, p7, p8, p9, p10, p11, _0024GdA(), array, p2);
		}
		else
		{
			fix = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix;
		if (fix > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024ddA(BattleActorBase p1)
	{
		int currHp = p1.GetCurrHp();
		currHp += p1._0024wGC();
		DamageInfo damageInfo = new DamageInfo(null, p1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, currHp, currHp, 0, p9: false, p10: false, p11: false, null, 0, DamageSourceInfo.None);
		damageInfo.m_damage = currHp;
		if (currHp > 0)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	private bool _0024DdA()
	{
		bool flag = true;
		for (int i = 0; i < 8; i++)
		{
			if (_0024HdA(i) != Fix64.Zero && i != 4 && i != 5 && i != 7)
			{
				flag = false;
				break;
			}
		}
		if (flag && _0024HdA(4) == Fix64.Zero && _0024HdA(5) == Fix64.Zero && _0024HdA(7) == Fix64.Zero)
		{
			flag = false;
		}
		return flag;
	}

	protected bool _0024edA()
	{
		if (m_healIgnorePropertiesAdd.HasValue && m_healIgnorePropertiesAdd.Value)
		{
			return true;
		}
		if (_0024HdA(4) != Fix64.Zero)
		{
			return true;
		}
		if (_0024HdA(5) != Fix64.Zero)
		{
			return true;
		}
		if (_0024HdA(7) != Fix64.Zero)
		{
			return true;
		}
		return false;
	}

	protected HealInfo _0024EdA(BattleActorBase p1)
	{
		HealInfo healInfo = new HealInfo();
		healInfo.m_srcActor = m_charOwner;
		healInfo.m_destActor = p1 as BattleActorChar;
		healInfo.m_isFromActiveSkill = _0024ICA();
		BattleActorChar battleActorChar = (BattleActorChar)p1;
		if (battleActorChar != null && battleActorChar._0024IHC(healInfo))
		{
			return healInfo;
		}
		Fix64 p2 = _0024gdA();
		Fix64[] array = _0024idA();
		Fix64 p3 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
		Fix64 p4 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
		Fix64 p5 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
		Fix64 p6 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
		Fix64 p7 = (Fix64)p1._0024UGC();
		Fix64 p8 = (Fix64)p1.GetCurrHp();
		Fix64 p9 = (Fix64)m_charOwner._0024UGC();
		Fix64 p10 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 p11 = Fix64.Zero;
		Fix64 p12 = Fix64.Zero;
		Fix64 p13 = Fix64.Zero;
		Fix64 p14 = Fix64.Zero;
		if (!_0024edA())
		{
			p11 = _0024YeA(PropertiesId.PropertiesId_HealAdd_F);
			p13 = _0024YeA(PropertiesId.PropertiesId_HealAdd_S);
			p12 = p1._0024LGC(PropertiesId.PropertiesId_BeHealSub_F);
			p14 = p1._0024LGC(PropertiesId.PropertiesId_BeHealSub_S);
		}
		FormulaTrace p15 = null;
		int heal = (int)(long)Formula._0024UF(p2, p3, p4, p5, p6, p7, p8, p9, p10, _0024GdA(), array, p11, p12, p13, p14, p15);
		healInfo.m_heal = heal;
		return healInfo;
	}

	protected HealInfo _0024fdA(BattleActorBase p1)
	{
		HealInfo healInfo = new HealInfo
		{
			m_srcActor = m_charOwner,
			m_destActor = (p1 as BattleActorChar),
			m_isFromActiveSkill = _0024ICA()
		};
		_ = (BattleActorChar)p1;
		Fix64 p2 = _0024gdA();
		Fix64[] array = _0024idA();
		Fix64 p3 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024pdA() : Fix64.Zero);
		Fix64 p4 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024QdA() : Fix64.Zero);
		Fix64 p5 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024rdA() : Fix64.Zero);
		Fix64 p6 = (_0024FdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024RdA() : Fix64.Zero);
		Fix64 p7 = (Fix64)p1._0024UGC();
		Fix64 p8 = (Fix64)p1.GetCurrHp();
		Fix64 p9 = (Fix64)m_charOwner._0024UGC();
		Fix64 p10 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 p11 = _0024YeA(PropertiesId.PropertiesId_ShieldHealAdd_F);
		Fix64 p12 = p1._0024LGC(PropertiesId.PropertiesId_BeShieldHealSub_NC);
		FormulaTrace p13 = null;
		healInfo.m_showShieldHeal = (healInfo.m_shieldHeal = (int)(long)Formula._0024vF(p2, p3, p4, p5, p6, p7, p8, p9, p10, (Fix64)m_env._0024ERC()._0024Wed().ActionInitiatorBloodCost, array, p11, p12, p13));
		return healInfo;
	}

	protected bool _0024FdA(Fix64[] p1, SkillDamageFactorType p2)
	{
		return p1[(int)p2] != Fix64.Zero;
	}

	private Fix64 _0024gdA()
	{
		if (m_baseDamage.HasValue)
		{
			return (Fix64)((long?)m_baseDamage).Value;
		}
		return _0024YeA(PropertiesId.PropertiesId_SkillDamageBaseAdd);
	}

	private Fix64 _0024GdA()
	{
		if (m_bloodCost.HasValue)
		{
			return (Fix64)((long?)m_bloodCost).Value;
		}
		return Fix64.Zero;
	}

	private Fix64 _0024hdA(SkillDamageFactorType p1)
	{
		return _0024HdA((int)p1);
	}

	private Fix64 _0024HdA(int p1)
	{
		Fix64 result = Fix64.Zero;
		if (m_damageAddParams[p1].HasValue)
		{
			result = (Fix64)((long?)m_damageAddParams[p1]).Value;
		}
		else
		{
			PropertiesId? propertiesId = null;
			switch (p1)
			{
			case 0:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam1;
				break;
			case 1:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam2;
				break;
			case 2:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam3;
				break;
			case 3:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam4;
				break;
			case 4:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam5;
				break;
			case 5:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam6;
				break;
			case 6:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam7;
				break;
			case 7:
				propertiesId = PropertiesId.PropertiesId_SkillDamagePropAddParam8;
				break;
			}
			if (propertiesId.HasValue && _0024zeA(propertiesId.Value))
			{
				result = _0024YeA(propertiesId.Value);
			}
		}
		if (_0024YdA())
		{
			int num = _0024pTC();
			if (num > 0)
			{
				result /= (Fix64)num;
			}
		}
		return result;
	}

	private Fix64[] _0024idA(Fix64? p1 = null)
	{
		Fix64[] array = new Fix64[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = _0024hdA((SkillDamageFactorType)i);
		}
		if (p1.HasValue)
		{
			array[4] = _0024hdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax) * ((Formula.Fix64_10000 - p1.Value) / Formula.Fix64_10000);
			array[5] = _0024hdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp) * ((Formula.Fix64_10000 - p1.Value) / Formula.Fix64_10000);
			array[7] = _0024hdA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp) * ((Formula.Fix64_10000 - p1.Value) / Formula.Fix64_10000);
		}
		return array;
	}

	private Fix64 _0024IdA()
	{
		int num = _0024jdA();
		Fix64 fix = Fix64.Zero;
		switch (num)
		{
		case 1:
			fix = _0024pdA();
			break;
		case 2:
			fix = _0024QdA();
			break;
		case 3:
			fix = _0024rdA();
			break;
		case 4:
			fix = _0024RdA();
			break;
		}
		return fix * ((Fix64)_0024JdA() / Formula.Fix64_10000);
	}

	private int _0024jdA()
	{
		if (m_defendSubSrc.HasValue)
		{
			return m_defendSubSrc.Value;
		}
		return m_conf.DefendSubSrc;
	}

	private int _0024JdA()
	{
		if (m_defendSubCovertRatio.HasValue)
		{
			return m_defendSubCovertRatio.Value;
		}
		return m_conf.DefendSubConvertRatio;
	}

	protected bool _0024kdA(BattleActorChar p1)
	{
		switch (_0024MCA())
		{
		case ActorSign.ActorSign_Fire:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_FireImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Ice:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_IceImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Electricity:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_ElectricityImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Light:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_LightImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Shadow:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_ShadowImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Dusk:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_DuskImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_God:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_GodImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Demon:
			if (p1._0024xhC(FightLogicFlag.FightLogicFlag_DemonImmune))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024KdA(SkillDamageType p1)
	{
		m_damageType = p1;
	}

	public void _0024ldA(ActorSign? p1)
	{
		m_skillSign = p1;
	}

	public void _0024LdA(int p1)
	{
		m_baseDamage = p1;
	}

	public void _0024mdA(int p1)
	{
		m_bloodCost = p1;
	}

	public void _0024MdA(int p1)
	{
		m_bloodCost += p1;
	}

	public void _0024ndA(SkillDamageFactorType p1, int p2)
	{
		m_damageAddParams[(int)p1] = p2;
	}

	public void _0024NdA(int p1)
	{
		m_defendSubSrc = p1;
	}

	public void _0024odA(int p1)
	{
		m_defendSubCovertRatio = p1;
	}

	public void _0024OdA(bool p1)
	{
		m_healIgnorePropertiesAdd = p1;
	}

	public Fix64 _0024pdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024PdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024qdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_RealCriticalRate_F);
	}

	public Fix64 _0024QdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024rdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024RdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024sdA()
	{
		return _0024YeA(PropertiesId.PropertiesId_Speed_F);
	}

	protected Fix64 _0024SdA()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024tdA()
	{
		return Fix64.Zero;
	}

	private bool _0024TdA(Fix64 p1, bool p2, BattleActorBase p3)
	{
		if (p1 < Fix64.Zero)
		{
			return false;
		}
		if (_0024SCA() && (m_charOwner == null || !m_charOwner._0024FJC()))
		{
			foreach (ActorBufBase item in p3._0024NhC(BufFuncType.BufFuncType_DodgeAOE))
			{
				if (item._0024WlC())
				{
					return true;
				}
			}
		}
		if (!m_srcBufId.HasValue && (m_charOwner == null || !m_charOwner._0024FJC()))
		{
			foreach (ActorBufDodgeBySkillGroup item2 in p3._0024ohC<ActorBufDodgeBySkillGroup>(BufFuncType.BufFuncType_DodgeBySkillGroup))
			{
				if (item2._0024gKB(this) && item2._0024WlC())
				{
					return true;
				}
			}
		}
		if (!_0024kCA(SkillFlag.SkillFlag_DodgeEnable))
		{
			return false;
		}
		if (p2)
		{
			return false;
		}
		if (m_env._0024ERC()._0024Rgd(10000) < (int)(long)p1)
		{
			return true;
		}
		return false;
	}

	private bool _0024udA(Fix64 p1, bool p2)
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanCritical))
		{
			return false;
		}
		if (m_srcBufId > 0)
		{
			return false;
		}
		if (p2)
		{
			return false;
		}
		int num = ((IBattleActorCompOwner)m_env._0024AvC())._0024OtC()._0024Rgd(10000);
		return (int)(long)p1 > num;
	}

	public Fix64 _0024UdA()
	{
		Fix64 fix = ((!m_conf.IsCommonSkill) ? m_owner._0024LGC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D) : m_owner._0024LGC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D));
		if (_0024sCA())
		{
			return fix + m_owner._0024LGC(PropertiesId.PropertiesId_AdditionalSingleSkillSelectRange_D);
		}
		if (_0024SCA())
		{
			return fix + m_owner._0024LGC(PropertiesId.PropertiesId_AdditionalAOESkillSelectRange_D);
		}
		return fix;
	}

	public Fix64 _0024vdA()
	{
		return m_owner._0024LGC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	protected Fix64 _0024VdA()
	{
		if (m_conf.IsCommonSkill)
		{
			return m_owner._0024LGC(PropertiesId.PropertiesId_CommonSkillSelectRangeMax_D);
		}
		return m_owner._0024LGC(PropertiesId.PropertiesId_SkillSelectRangeMax_D);
	}

	public IBattleActorEnv _0024wdA()
	{
		return ((IBattleActorCompOwner)m_owner)._0024OtC();
	}

	public void _0024WdA(Grid2D p1)
	{
		m_centerGridForSeveralAoeSkill = p1;
	}

	public void _0024xdA(Grid2D p1)
	{
		m_centerEfxGridForSeveralAoeSkill = p1;
	}

	public void _0024XdA(Grid2D p1)
	{
		m_lookAtTargetGrid = p1;
	}

	public void _0024ydA()
	{
		m_overrideDamageShareFlag = true;
	}

	protected virtual int _0024pTC()
	{
		return m_skillPipeTargetList.Count;
	}

	public bool _0024YdA()
	{
		if (m_overrideDamageShareFlag)
		{
			return m_overrideDamageShareFlag;
		}
		return _0024kCA(SkillFlag.SkillFlag_DamageShare);
	}

	public bool _0024zdA()
	{
		return m_conf.IsCastOnDead;
	}

	public void _0024ZdA(IActorSkillProxy p1)
	{
		m_skillProxy = p1;
	}

	public void _0024aDA(int p1)
	{
		m_specialSkillFlag |= SpecialSkillFlag.TempSkill;
		m_remainUseCount = p1;
	}

	public bool _0024ADA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.TempSkill) > (SpecialSkillFlag)0;
	}

	public int _0024bDA()
	{
		if (_0024ADA())
		{
			return m_remainUseCount;
		}
		return -1;
	}

	public void _0024BDA()
	{
		if (_0024ADA() && m_remainUseCount > 0)
		{
			m_remainUseCount--;
		}
	}

	public void _0024cDA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ReinforceSkill;
	}

	public bool _0024CDA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ReinforceSkill) > (SpecialSkillFlag)0;
	}

	public bool _0024dDA(int p1)
	{
		if (p1 > 0)
		{
			return (int)((uint)m_specialSkillFlag & (uint)p1) > 0;
		}
		return false;
	}

	public virtual int _0024PTC()
	{
		return 0;
	}

	public void _0024DDA()
	{
		if (_0024wdA()._0024Wed().CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024iO = true;
		}
	}

	public bool _0024eDA()
	{
		return _0024iO;
	}

	public void _0024EDA(ActorSkillBase p1)
	{
		if (m_skillSign.HasValue && _0024aTC() && _0024ATC() == p1._0024ATC())
		{
			p1._0024ldA(m_skillSign);
		}
	}

	public virtual bool _0024qTC(BattleActorBase p1)
	{
		if (!_0024CDA())
		{
			return false;
		}
		if (p1._0024cGC()._0024lIA(_0024wtC()))
		{
			return false;
		}
		m_env = ((IBattleActorCharCompOwner)p1)._0024StC();
		if (m_env != null)
		{
			m_owner = m_env._0024bvC();
			m_charOwner = m_env._0024AvC();
			_0024VeA();
		}
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024JoC()
	{
		return m_conf.BufIds;
	}

	protected void _0024fDA(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3, Action<bool> p4 = null, bool p5 = false, List<int> p6 = null)
	{
		Dictionary<int, bool> skillAttackCountImmuneResults = m_skillAttackCountImmuneResults;
		bool isCooperateSkillAttack = m_isCooperateSkillAttack;
		m_skillAttackCountImmuneResults = null;
		m_isCooperateSkillAttack = false;
		try
		{
			_0024XEA(p1, p2, p3, p4, p5, p6);
		}
		finally
		{
			m_skillAttackCountImmuneResults = skillAttackCountImmuneResults;
			m_isCooperateSkillAttack = isCooperateSkillAttack;
		}
	}

	private void _0024XEA(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3, Action<bool> p4, bool p5, List<int> p6)
	{
		BattleBase battleBase = (BattleBase)((IBattleActorCompOwner)m_charOwner)._0024OtC();
		bool obj = false;
		if (_0024iTC(p1, p2, p3))
		{
			_0024ReA();
			_0024tTC();
			if (_0024ICA())
			{
				_0024PDA();
				m_owner._0024ghC().CurStage = BattleActionStage.BeforeCastSkill;
				_0024rTC();
			}
			m_owner._0024ghC().CurSkill = this;
			ContextState contextState = m_owner._0024ghC()._0024kYA();
			contextState.TriggeredSkill = this;
			_0024uDA();
			if (_0024ICA())
			{
				bool p7 = false;
				int p8 = 0;
				_0024TTC(ref p7, ref p8);
				_0024GDA(1);
				_0024LDA();
				_0024XDA();
				if (m_conf.TriggerBuf4SelfBeforeCastSkill > 0)
				{
					m_charOwner._0024AHC(m_conf.TriggerBuf4SelfBeforeCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024UDA();
				_0024uDA();
				_0024xDA();
				_0024QTC();
				m_processSkillHead.m_isTriggerCooperateDefend = p7;
				if (p7)
				{
					m_processSkillHead.m_cooperateDefenderId = m_cooperateDefender._0024wgC();
					m_processSkillHead.m_cooperateDefendBufId = p8;
				}
				_0024aeA(p1: true);
				_0024GDA(2);
			}
			else
			{
				_0024xDA();
				bool flag = true;
				if (m_skillProxy != null && m_skillProxy._0024uUC())
				{
					if (m_skillPipeTargetList != null && m_skillPipeTargetList.Count > 0)
					{
						m_processSkillHead = ProcessPushHelper._0024HAb(p4: m_skillPipeTargetList.get_Item(0)._0024GGC(), p5: (m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024DH() : Grid2D.Null, p1: m_owner, p2: m_owner, p3: _0024FDA(), p6: m_skillPipeTargetList.get_Item(0)._0024wgC(), p7: true);
						flag = false;
					}
					else
					{
						m_skillProxy._0024TUC(p1: false);
					}
				}
				if (flag)
				{
					m_owner._0024IAb(m_owner, _0024FDA(), m_srcBufId);
				}
			}
			if (1 != 0)
			{
				if (_0024iO)
				{
					if (m_processSkillHead != null)
					{
						m_processSkillHead.m_isBreak = true;
					}
				}
				else if ((m_conf.IsCastOnDead || !m_owner._0024iGC()) && (!_0024yDA() || !_0024ICA()))
				{
					_0024eTC(p1, p2: false, p6);
				}
			}
			if (_0024ICA())
			{
				m_owner._0024ghC().CurStage = BattleActionStage.AfterCastSkill;
			}
			_0024IDA();
			m_owner._0024hAb();
			if (_0024ICA())
			{
				m_owner._0024iAb(m_owner);
				_0024YDA();
				_0024vTC();
				if (m_conf.TriggerBuf4SelfAfterCastSkill > 0)
				{
					m_charOwner._0024AHC(m_conf.TriggerBuf4SelfAfterCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024aeA(p1: false);
				m_owner._0024ghC().ActiveSkillAttackInfo = _0024VDA();
			}
			else
			{
				_0024YDA();
				if (m_skillProxy != null && m_skillProxy._0024uUC())
				{
					m_owner._0024iAb(m_owner);
				}
				else
				{
					m_owner._0024jAb(_0024FDA(), m_srcBufId);
				}
			}
			contextState.CurAttackInfo = _0024VDA();
			_0024KDA();
			_0024lDA();
			_0024uDA();
			_0024PeA();
			if (_0024ICA())
			{
				_0024beA();
				_0024HeA();
				_0024IeA();
				_0024wTC(p1: false);
				m_env._0024ERC()._0024Mgd();
				_0024zDA();
				_0024AeA();
				_0024BeA();
				_0024YTC();
				bool flag2 = _0024CeA();
				if (!flag2)
				{
					_0024ceA(flag2);
				}
				_0024WTC();
				_0024xTC();
				_0024XTC();
				_0024KDA();
				_0024lDA(p1: true);
				m_owner._0024ghC().ActorPropSnapShot._0024pYA();
				_0024JeA();
			}
			else
			{
				_0024DeA();
				_0024KDA();
				_0024lDA(p1: true);
			}
			_0024jDA();
			if (_0024ICA())
			{
				_0024deA();
			}
			_0024zTC();
			_0024HDA();
			_0024RTC(p1);
			FightCtx fightCtx = m_owner._0024ghC();
			if (fightCtx.ActionInitiatorActiveSkill == null || (fightCtx.ActionInitiatorActiveSkill == fightCtx.ActiveSkill && fightCtx.ActionInitiatorActiveSkill == this) || !fightCtx._0024KYA(fightCtx.ActionInitiatorActiveSkill._0024wtC()))
			{
				m_env._0024ERC()._0024bfd();
			}
			obj = true;
		}
		_0024ITC();
		m_owner._0024ghC().CurSkill = null;
		p4?.Invoke(obj);
		if (_0024HO != null)
		{
			_0024HO();
		}
		battleBase?._0024RyA($"Actor:{m_charOwner._0024wgC()}({m_charOwner._0024IJC()}) cast skill {_0024wtC()} end");
	}

	private int _0024FDA()
	{
		if (m_skillProxy != null)
		{
			return m_skillProxy._0024SUC();
		}
		return _0024wtC();
	}

	protected bool _0024gDA(BattleGrid p1)
	{
		return _0024REA(p1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter);
	}

	protected virtual void _0024QTC()
	{
		BattleGrid battleGrid = ((!_0024uCA() && m_skillPipeSelectGrid._0024kH()) ? m_skillPipeSelectGrid._0024KH() : m_skillPipeSelectGrid);
		Grid2D p = ((m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024DH() : Grid2D.Null);
		int p2 = battleGrid._0024JH()?._0024wgC() ?? 0;
		m_processSkillHead = m_owner._0024HAb(m_owner, _0024wtC(), battleGrid._0024DH(), p, p2);
	}

	protected void _0024GDA(int p1)
	{
		if (m_conf.IsFadeCamera <= 0)
		{
			return;
		}
		List<ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot> list = new List<ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot>();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar)
			{
				ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot = new ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot();
				battleActorPropSnapshot.m_actorId = skillPipeTarget._0024wgC();
				battleActorPropSnapshot.m_actorSign = skillPipeTarget._0024XgC();
				ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024MJC();
				Fix64 value = actorSkillNormalAttackBase?._0024pdA() ?? battleActorChar.GetAttack();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, value));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, battleActorChar._0024ogC()));
				Fix64 value2 = actorSkillNormalAttackBase?._0024QdA() ?? battleActorChar.GetSpirit();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, value2));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, battleActorChar._0024pgC()));
				list.Add(battleActorPropSnapshot);
			}
		}
		if (!m_skillPipeTargetList.Contains(m_owner))
		{
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2 = new ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot();
			battleActorPropSnapshot2.m_actorId = m_owner._0024wgC();
			battleActorPropSnapshot2.m_actorSign = m_owner._0024XgC();
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, _0024pdA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, m_owner._0024ogC()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, _0024QdA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, m_owner._0024pgC()));
			list.Add(battleActorPropSnapshot2);
		}
		m_owner._0024SAb(list, p1);
	}

	protected abstract void _0024rTC();

	protected void _0024hDA(BattleActorChar p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024wgC();
			ActorPropSnapShotInfoBeforeCaskSkill actorPropSnapShot = m_owner._0024ghC().ActorPropSnapShot;
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrAtt, p1.GetAttack());
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrMag, p1.GetSpirit());
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrPhyDef, p1._0024ogC());
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrMagDef, p1._0024pgC());
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrCurHp, new Fix64(p1.GetCurrHp()));
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrCurHpPercent, new Fix64(p1.GetHpPercent()));
			actorPropSnapShot._0024oYA(p2, CompareAttribute.AttrCritical, p1._0024rgC());
		}
	}

	public void _0024HDA()
	{
		for (int i = 0; i < m_skillPipePosChangeList.Count; i++)
		{
			BattleActorBase battleActorBase = m_skillPipePosChangeList.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024OtC()._0024vFd(battleActorBase._0024GGC())?._0024IH(battleActorBase, p2: false);
		}
		m_skillPipePosChangeList.Clear();
		m_skillPipeCanHandlePosChange = false;
	}

	public bool _0024iDA()
	{
		return m_skillPipeCanHandlePosChange;
	}

	protected void _0024IDA()
	{
	}

	protected void _0024jDA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			IBattleActorCompBasicCtx battleActorCompBasicCtx = ((IBattleActorCharCompOwner)skillPipeAffectTarget)._0024PtC();
			BattleActorBase p = battleActorCompBasicCtx._0024qPC();
			DamageSourceInfo p2 = battleActorCompBasicCtx._0024QPC();
			switch (skillPipeAffectTarget._0024pi(p, p2, p3: false))
			{
			case 1:
				list.Add(skillPipeAffectTarget);
				break;
			case 2:
				list2.Add(skillPipeAffectTarget);
				break;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			BattleActorBase battleActorBase = list.get_Item(i);
			BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)battleActorBase)._0024PtC()._0024qPC() as BattleActorChar;
			int p3 = 0;
			int p4 = 0;
			if (battleActorChar != null)
			{
				p3 = battleActorChar._0024wgC();
				p4 = battleActorChar._0024kJC();
			}
			battleActorBase._0024xab(battleActorBase, DeadType.DeadType_Normal, p4: true, 0, 0, p3, p4);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			BattleActorBase battleActorBase2 = list2.get_Item(j);
			BattleActorChar battleActorChar2 = ((IBattleActorCharCompOwner)battleActorBase2)._0024PtC()._0024qPC() as BattleActorChar;
			int p5 = 0;
			int p6 = 0;
			if (battleActorChar2 != null)
			{
				p5 = battleActorChar2._0024wgC();
				p6 = battleActorChar2._0024kJC();
			}
			battleActorBase2._0024xab(battleActorBase2, DeadType.DeadType_Normal, p4: true, 0, 0, p5, p6);
		}
		m_env._0024ERC()._0024hAb();
	}

	protected virtual void _0024RTC(BattleGrid p1)
	{
		bool flag = false;
		if (m_conf.CanTriggerSelectFacilitie)
		{
			flag = true;
			BattleActorBase battleActorBase = null;
			if (m_conf.CanSelectFacilitie)
			{
				battleActorBase = p1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
			}
			foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond)
			{
				if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie)
				{
					battleActorBase = p1._0024oH();
				}
			}
			if (battleActorBase is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie)
			{
				battleActorFacilitie.CurrentState._0024WcA(null, p2: true);
			}
		}
		if (m_conf.GroundBufID > 0)
		{
			flag = true;
			BattleActorBase p2 = null;
			m_owner._0024hAb();
			int p3;
			if (m_conf.GroundBufGenerateRule)
			{
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
				{
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
					if (m_env._0024ERC()._0024Ggd(m_conf.GroundBufID, (int)m_owner._0024BGC(), m_owner._0024bGC(), skillPipeTarget._0024GGC().m_x, skillPipeTarget._0024GGC().m_y, 0, out p2, out p3, m_owner))
					{
						(p2 as BattleActorGroundBuf)._0024icA(m_owner._0024wgC());
						m_owner._0024QAb(m_owner, p2, 0, 0, m_owner._0024GGC());
					}
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			else
			{
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
				{
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
					BattleGrid battleGrid = skillPipeGrid;
					if (m_env._0024ERC()._0024Ggd(m_conf.GroundBufID, (int)m_owner._0024BGC(), m_owner._0024bGC(), battleGrid._0024DH().m_x, battleGrid._0024DH().m_y, 0, out p2, out p3, m_owner))
					{
						(p2 as BattleActorGroundBuf)._0024icA(m_owner._0024wgC());
						m_owner._0024QAb(m_owner, p2);
					}
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			m_owner._0024hAb();
		}
		if (m_conf.GroundBufConvert > 0)
		{
			flag = true;
			ConfigDataGroundBufConvertRule configDataGroundBufConvertRule = ConfigDataLoader.Instance.GetConfigDataGroundBufConvertRule(m_conf.GroundBufConvert);
			if (configDataGroundBufConvertRule != null)
			{
				if (m_conf.GroundBufGenerateRule)
				{
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
					{
						Grid2D p4 = skillPipeTarget2._0024GGC();
						BattleGrid p5 = m_env._0024ERC()._0024vFd(p4);
						_0024kDA(p5, configDataGroundBufConvertRule);
					}
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
				else
				{
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleGrid skillPipeGrid2 in m_skillPipeGridList)
					{
						m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
						BattleGrid p6 = skillPipeGrid2;
						_0024kDA(p6, configDataGroundBufConvertRule);
						m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
					}
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
			}
		}
		if (m_conf.FacilitieID > 0)
		{
			flag = true;
			BattleActorBase p7 = null;
			m_owner._0024hAb();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			foreach (BattleGrid skillPipeGrid3 in m_skillPipeGridList)
			{
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleGrid battleGrid2 = skillPipeGrid3;
				if (m_env._0024ERC()._0024ggd(m_conf.FacilitieID, 0, 10000, 7, m_owner._0024bGC(), battleGrid2._0024DH().m_x, battleGrid2._0024DH().m_y, 0, out p7, out var _, battleActorChar))
				{
					(p7 as BattleActorFacilitie)._0024TBA(battleActorChar);
					m_owner._0024QAb(m_owner, p7, 0, 0, m_owner._0024GGC());
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024hAb();
		}
		if (m_conf.WeatherBufID > 0)
		{
			flag = true;
			_0024JDA(m_conf.WeatherBufID);
		}
		if (flag)
		{
			m_env._0024ERC()._0024Ngd();
		}
	}

	private void _0024JDA(int p1)
	{
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(p1);
		if (configDataWeatherBufInfo == null)
		{
			return;
		}
		m_owner._0024hAb();
		if (configDataWeatherBufInfo.ElapseTurn == 0 || p1 == 999)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_charOwner)._0024OtC();
			BattleActorWeatherBuf battleActorWeatherBuf = battleActorEnv._0024Xed();
			if (battleActorWeatherBuf != null)
			{
				battleActorWeatherBuf._0024KkC();
				battleActorWeatherBuf._0024uAb(battleActorWeatherBuf, p3: false);
				battleActorWeatherBuf._0024ncA();
				battleActorEnv._0024mfd();
			}
		}
		else
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024ERC()._0024Hgd(m_owner, p1, (int)m_owner._0024BGC(), m_owner._0024bGC(), m_owner._0024GGC().m_x, m_owner._0024GGC().m_y, 0, out var p2, out var _) && p2 is BattleActorWeatherBuf)
			{
				m_owner._0024QAb(m_owner, p2);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024hAb();
		}
	}

	private void _0024kDA(BattleGrid p1, ConfigDataGroundBufConvertRule p2)
	{
		if (p1 == null)
		{
			return;
		}
		BattleActorGroundBuf battleActorGroundBuf = p1._0024OH();
		if (battleActorGroundBuf == null || p2.NewGroundBuf.Count == 0 || !p2.OldGroundBuf.Contains(battleActorGroundBuf.Config.ID))
		{
			return;
		}
		_0024NO.Clear();
		for (int i = 0; i < p2.NewGroundBuf.Count; i++)
		{
			if (p2.NewGroundBuf.get_Item(i) != battleActorGroundBuf.Config.ID)
			{
				_0024NO.Add(p2.NewGroundBuf.get_Item(i));
			}
		}
		if (_0024NO.Count != 0)
		{
			BattleActorBase p3 = null;
			int index = m_env._0024ERC()._0024Rgd(_0024NO.Count);
			battleActorGroundBuf._0024KkC();
			battleActorGroundBuf._0024uAb(battleActorGroundBuf, p3: false);
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024ERC()._0024Ggd(_0024NO.get_Item(index), (int)m_owner._0024BGC(), m_owner._0024bGC(), p1._0024DH().m_x, p1._0024DH().m_y, 0, out p3, out var _, m_owner))
			{
				battleActorGroundBuf = p3 as BattleActorGroundBuf;
				battleActorGroundBuf._0024icA(m_owner._0024wgC());
				m_owner._0024QAb(m_owner, p3, 0, 0, m_owner._0024GGC());
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	public void _0024KDA()
	{
		m_skillPipeAffectTargetList.Clear();
		m_skillPipeAffectTargetList.AddRange(m_skillPipeTargetList);
		if (!m_skillPipeAffectTargetList.Contains(m_owner))
		{
			m_skillPipeAffectTargetList.Add(m_owner);
		}
		FightCtx fightCtx = m_owner._0024ghC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024qYA())
			{
				if (item != null && !m_skillPipeAffectTargetList.Contains(item.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item.m_destActor);
				}
			}
		}
		if (_0024YCA())
		{
			return;
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024qYA())
			{
				if (item2 != null && !m_skillPipeAffectTargetList.Contains(item2.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item2.m_destActor);
				}
			}
		}
	}

	protected void _0024lDA(bool p1 = false)
	{
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			skillPipeAffectTarget._0024oi(p1);
		}
	}

	public virtual void _0024sTC(BattleGrid p1, IEnumerable<BattleActorBase> p2 = null)
	{
		if (m_conf.CanBeATrigerSrc)
		{
			DebugUtility._0024WDb("InnerSkill CantBeATriggerSrc skillId:" + _0024wtC());
		}
		else
		{
			_0024fDA(p1, null, p2, null, p5: true);
		}
	}

	protected virtual bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		_0024ITC(p1: true);
		if (p3 != null)
		{
			foreach (BattleActorBase item in p3)
			{
				if (!item._0024SHC(m_owner))
				{
					m_skillPipeTargetList.Add(item);
				}
			}
		}
		if (p1 != null)
		{
			m_skillPipeSelectGrid = p1;
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024JH();
		}
		if (p2 != null)
		{
			m_skillPipeSelectGrid2 = p2;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024JH();
		}
		m_processSkillHead = null;
		m_skillPipeCanHandlePosChange = true;
		return true;
	}

	protected virtual void _0024STC(List<BattleGrid> p1, List<BattleActorBase> p2)
	{
		foreach (BattleGrid item in p1)
		{
			BattleActorBase battleActorBase = item._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
			if (battleActorBase != null && !battleActorBase._0024SHC(m_owner) && _0024SEA(battleActorBase._0024oGC(), m_conf.CastTargetFilterType) && !p2.Contains(battleActorBase))
			{
				p2.Add(battleActorBase);
			}
		}
		if (m_skillPipeSelectGrid != null && m_skillPipeSelectGrid != m_owner._0024oGC())
		{
			int num = p2.FindIndex((BattleActorBase battleActorBase2) => battleActorBase2._0024oGC() == m_skillPipeSelectGrid);
			if (num > 0)
			{
				BattleActorBase value = p2.get_Item(num);
				p2.set_Item(num, p2.get_Item(0));
				p2.set_Item(0, value);
			}
		}
	}

	protected virtual void _0024tTC()
	{
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Clear();
			m_skillPipeExtraLogicGridList.Clear();
			foreach (BattleGridInfo4Attack item in _0024gTC(m_skillPipeSelectGrid, p2: false, p3: false, m_skillPipeSelectGrid2))
			{
				m_skillPipeGridList.Add(item.m_battleGrid);
				if (item.m_extraLogic)
				{
					m_skillPipeExtraLogicGridList.Add(item.m_battleGrid);
				}
			}
			_0024STC(m_skillPipeGridList, m_skillPipeTargetList);
			if (m_conf.SkillTargetMax > 0 && m_skillPipeTargetList.Count > m_conf.SkillTargetMax)
			{
				int num = m_skillPipeTargetList.Count - m_conf.SkillTargetMax;
				for (int i = 0; i < num || m_skillPipeTargetList.Count == 0; i++)
				{
					int index = m_env._0024ERC()._0024Rgd(m_skillPipeTargetList.Count);
					m_skillPipeTargetList.RemoveAt(index);
				}
			}
			_0024STC(m_skillPipeExtraLogicGridList, m_skillPipeExtraLogicTargetList);
		}
		else
		{
			m_skillPipeTargetList.RemoveAll((BattleActorBase p1) => !_0024SEA(p1._0024oGC(), m_conf.CastTargetFilterType));
		}
		_0024MDA();
		_0024nDA();
	}

	protected void _0024LDA()
	{
		if (!_0024ICA())
		{
			return;
		}
		if (_0024AdA())
		{
			m_owner._0024XGC(BattleActorAttackState.BattleActorAttackState_Attack);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				skillPipeTarget._0024XGC(BattleActorAttackState.BattleActorAttackState_BeAttack);
			}
		}
	}

	protected void _0024mDA()
	{
		m_owner._0024XGC(BattleActorAttackState.BattleActorAttackState_Invalid);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024XGC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024XGC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
	}

	protected void _0024MDA()
	{
		m_owner._0024YGC(p1: true);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024YGC(p1: true);
		}
	}

	protected void _0024nDA()
	{
		m_skillPipeTargetGridList.Clear();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				m_skillPipeTargetGridList.Add(skillPipeTarget._0024oGC());
			}
		}
	}

	public bool _0024NDA(BattleGrid p1)
	{
		return m_skillPipeTargetGridList.Contains(p1);
	}

	protected void _0024oDA()
	{
		m_owner._0024YGC(p1: false);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024YGC(p1: false);
		}
	}

	protected void _0024ODA(BattleActorBase p1, BattleActorBase p2, ActorSkillBase p3)
	{
		p1._0024ehC(p3, p2);
		p2._0024EhC(p3, p1);
	}

	protected void _0024pDA(BattleActorBase p1, BattleActorBase p2)
	{
		p1._0024fhC();
		p2._0024FhC();
	}

	private void _0024PDA()
	{
		m_owner._0024hAb();
		m_processSkillPipeLineBegin = m_owner._0024JAb(m_owner);
	}

	protected virtual void _0024TTC(ref bool p1, ref int p2)
	{
		if (!_0024kCA(SkillFlag.SkillFlag_ProtectIgnore) && m_skillPipeTargetList.Count != 0 && m_skillPipeTargetList.get_Item(0) is BattleActorChar battleActorChar)
		{
			BattleActorChar battleActorChar2 = battleActorChar._0024TJC(m_charOwner, this, out var p3);
			if (battleActorChar2 != null)
			{
				p1 = true;
				m_cooperateDefender = battleActorChar2;
				m_cooperateDefenderTarget = battleActorChar;
				m_skillPipeTargetList.get_Item(0)._0024YGC(p1: false);
				m_skillPipeTargetList.set_Item(0, (BattleActorBase)battleActorChar2);
				m_skillPipeTargetList.get_Item(0)._0024YGC(p1: true);
				_0024hDA(battleActorChar2);
				p3._0024QlC();
				m_owner._0024gjC(new CooperateDefendEventInfo
				{
					m_defender = battleActorChar2,
					m_defendTarget = battleActorChar,
					m_srcAttackActor = m_charOwner
				});
				battleActorChar2._0024NGC(new LogicEventCooperateDefend(battleActorChar2));
				p2 = p3._0024wK();
				m_owner._0024hAb();
			}
		}
	}

	public BattleActorChar _0024qDA()
	{
		return m_cooperateDefenderTarget;
	}

	public BattleActorChar _0024QDA()
	{
		return m_cooperateDefender;
	}

	public bool _0024rDA()
	{
		return _0024vCA(SkillGroup.SkillGroup_Show);
	}

	protected bool _0024RDA()
	{
		if (!_0024rDA())
		{
			return false;
		}
		m_cooperateAttacker = m_charOwner._0024sJC((BattleActorChar)_0024QeA());
		if (m_cooperateAttacker == null)
		{
			return false;
		}
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_cooperateAttacker._0024qhC(CooperateAttackBufFuncTypes))
		{
			if (item == null)
			{
				continue;
			}
			if (item.ToTarget)
			{
				BattleActorBase battleActorBase = _0024QeA();
				if (battleActorBase != null)
				{
					BattleGrid p = ((battleActorBase != m_cooperateDefender) ? battleActorBase._0024oGC() : m_cooperateDefenderTarget._0024oGC());
					if (item._0024Xm(p))
					{
						actorBufCooperateAttack = item;
						break;
					}
				}
			}
			else if (item._0024Xm(m_charOwner._0024oGC()))
			{
				actorBufCooperateAttack = item;
				break;
			}
		}
		if (actorBufCooperateAttack == null)
		{
			DebugUtility._0024wDb("ActorSkillBase::CastSkillPipeLineDealWithFindCooperateAttacker find cooperateAttacker, but preferredCooperateBuf is null");
			return false;
		}
		if (m_cooperateAttacker != null)
		{
			m_env._0024ERC()._0024lgd(m_cooperateAttacker);
		}
		m_cooperateBufAttack = actorBufCooperateAttack;
		m_isCooperateAttackBefore = actorBufCooperateAttack._0024Wm();
		m_isCooperateAttackAfter = actorBufCooperateAttack._0024xm();
		return true;
	}

	protected void _0024sDA(bool p1)
	{
		bool flag = (p1 && m_isCooperateAttackBefore) || (!p1 && m_isCooperateAttackAfter);
		if ((m_cooperateAttacker != null && m_cooperateBufAttack != null) & flag)
		{
			m_owner._0024ghC().CooperateAttackStage = CooperateAttackStage.CooperateAttackStart;
			ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack actorSkillCooperateAttack = new ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack((ActorSkillNonNormalAttackBase)m_cooperateAttacker._0024RiC(m_cooperateBufAttack.SkillId));
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!m_cooperateBufAttack.ToTarget) ? m_charOwner : _0024qeA());
			m_owner._0024hAb();
			List<int> p2 = null;
			if (p1)
			{
				p2 = new List<int> { 1 };
			}
			ActionProcessAttackBase actionProcessAttackBase = actorSkillCooperateAttack._0024SFA(battleActorChar, p2);
			AttackInfo attackInfo = actorSkillCooperateAttack._0024tFA();
			if (attackInfo != null)
			{
				_0024WDA(attackInfo);
			}
			m_owner._0024hAb();
			ActionProcessAttackBase actionProcessAttackBase2 = actionProcessAttackBase;
			if (actionProcessAttackBase2 != null)
			{
				actionProcessAttackBase2.m_skillId = m_cooperateBufAttack.SkillId;
				actionProcessAttackBase2.m_changeedSign = _0024tDA();
				actionProcessAttackBase2._0024Qab(battleActorChar._0024wgC());
			}
			m_processSkillHead.m_isTriggerCooperateAttack = true;
			m_owner._0024GjC(new CooperateAttackEventInfo
			{
				m_srcActor = m_charOwner,
				m_cooperateAttacker = m_cooperateAttacker,
				m_attackTarget = battleActorChar
			});
			m_cooperateBufAttack._0024QlC();
			_0024GDA(3);
			m_cooperateAttacker._0024NGC(new LogicEventCooperateAttack(m_cooperateAttacker));
			m_owner._0024ghC().CooperateAttackStage = CooperateAttackStage.CooperateAttackEnd;
		}
	}

	protected void _0024SDA()
	{
		m_changeedSkillSign = _0024tDA();
	}

	private ActorSign? _0024tDA()
	{
		List<ActorBufBase> list = m_env._0024yUC(BufFuncType.BufFuncType_SkillSignChange);
		if (list.Count == 0)
		{
			return null;
		}
		return ((ActorBufSkillSignChange)list.get_Item(0))?.ChangedSign;
	}

	protected void _0024TDA()
	{
		if (!m_changeedSkillSign.HasValue)
		{
			return;
		}
		m_changeedSkillSign = null;
		if (m_charOwner == null)
		{
			return;
		}
		foreach (ActorBufSkillSignChange item in m_charOwner._0024NhC<ActorBufSkillSignChange>(BufFuncType.BufFuncType_SkillSignChange))
		{
			if (!item._0024Fs())
			{
				m_charOwner._0024bHC(item);
			}
		}
	}

	protected void _0024uDA()
	{
		m_owner._0024hhC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024hhC();
		}
	}

	protected void _0024UDA()
	{
		m_owner._0024ghC().CurStage = BattleActionStage.BeforeCastSkill;
		((BattleActorChar)m_owner)._0024kKC()._0024esC(BattleStageType.BattleStageType_BeforeCastSkill, p2: true, 1, m_owner);
		_0024vDA(m_charOwner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024vDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024kKC()._0024esC(BattleStageType.BattleStageType_BeforeCastSkill, p2: false, 1, m_owner);
			}
		}
	}

	private void _0024vDA(BattleActorBase p1)
	{
	}

	public AttackInfo _0024VDA()
	{
		return _0024nO;
	}

	protected void _0024wDA()
	{
		_0024nO = null;
	}

	protected void _0024WDA(AttackInfo p1)
	{
		_0024MO.Add(p1);
		_0024nO = p1;
	}

	public virtual IEnumerable<AttackInfo> _0024uTC()
	{
		return _0024MO;
	}

	protected void _0024xDA()
	{
		_0024reA(_0024feA(), _0024FeA());
	}

	protected void _0024XDA()
	{
		_0024reA(_0024eeA(), _0024EeA());
	}

	private bool _0024yDA()
	{
		if (!m_owner._0024XhC(p1: false))
		{
			return _0024fCA();
		}
		return true;
	}

	protected abstract void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null);

	protected virtual bool _0024UTC()
	{
		return true;
	}

	protected void _0024YDA()
	{
		if (_0024MO.Count < 1)
		{
			return;
		}
		_0024nO = new AttackInfo();
		foreach (AttackInfo item in _0024MO)
		{
			_0024nO._0024rYA(item);
		}
		_0024nO.m_srcActor = m_charOwner;
		_0024nO.m_srcSkill = this;
	}

	protected virtual void _0024vTC()
	{
		_0024reA(_0024geA(), _0024GeA());
	}

	protected void _0024zDA()
	{
		_0024reA(_0024heA(), EnumerableEmptyRefs.EmptyListInts);
	}

	protected void _0024ZDA(int p1)
	{
		if (m_charOwner != null && !m_charOwner._0024iGC() && p1 != 0)
		{
			m_charOwner._0024AHC(p1, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected void _0024aeA(bool p1)
	{
		if (m_conf.DisperseAhead != p1 || m_charOwner._0024iGC())
		{
			return;
		}
		int disperseBufCategorySetId = m_conf.DisperseBufCategorySetId;
		if (disperseBufCategorySetId == 0)
		{
			return;
		}
		int disperseTargetMax = m_conf.DisperseTargetMax;
		int disperseBufCount = m_conf.DisperseBufCount;
		int num = 0;
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(disperseBufCategorySetId).Categories;
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024dHC(categories, disperseBufCount, p3: true);
			num++;
			if (disperseTargetMax > 0 && num >= disperseTargetMax)
			{
				break;
			}
		}
	}

	protected void _0024AeA()
	{
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024phC(BufFuncType.BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill);
			m_cooperateAttacker._0024phC(BufFuncType.BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill);
		}
	}

	protected void _0024beA()
	{
		((BattleActorChar)m_owner)._0024kKC()._0024fsC();
	}

	protected void _0024BeA()
	{
		((BattleActorChar)m_owner)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterCastSkill, p2: true, 1, m_owner);
		_0024vDA(m_owner);
		m_owner._0024LAb();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024vDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterCastSkill, p2: false, 2, m_owner);
			}
		}
		m_owner._0024mAb();
		m_env._0024ERC()._0024Ngd();
		((BattleActorChar)m_owner)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterCastSkill, p2: true, 2, m_owner);
	}

	protected void _0024ceA(bool p1)
	{
		if (m_skillPipeSelectGrid == null)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024QeA();
		if (battleActorBase == null)
		{
			return;
		}
		BattleActorBase battleActorBase2 = m_skillPipeSelectGrid._0024JH();
		if (battleActorBase2 == null)
		{
			battleActorBase2 = battleActorBase;
		}
		if (battleActorBase == m_owner)
		{
			return;
		}
		List<ActorBufDamageByTargetLocationAfterOtherCastSkill> list = null;
		foreach (BattleActorChar item in ((IBattleActorCharCompOwner)m_owner)._0024OtC()._0024QVC())
		{
			if (item == battleActorBase || item == battleActorBase2 || ((item == m_owner) & p1))
			{
				continue;
			}
			foreach (ActorBufBase item2 in item._0024qhC(_0024OO))
			{
				if (!(item2 is ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill))
				{
					continue;
				}
				if (item == m_owner && !actorBufDamageByTargetLocationAfterOtherCastSkill._0024DmC())
				{
					break;
				}
				if (actorBufDamageByTargetLocationAfterOtherCastSkill._0024cN(battleActorBase2))
				{
					if (list == null)
					{
						list = new List<ActorBufDamageByTargetLocationAfterOtherCastSkill>();
					}
					list.Add(actorBufDamageByTargetLocationAfterOtherCastSkill);
				}
			}
		}
		if (list == null)
		{
			return;
		}
		if (list.Count > 1)
		{
			Grid2D ownerLocation = m_charOwner._0024GGC();
			list.Sort((ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill2, ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill3) =>
			{
				int num = Grid2D._0024gFb(actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024GGC(), ownerLocation);
				int num2 = Grid2D._0024gFb(actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024GGC(), ownerLocation);
				return (num == num2) ? (actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024wgC() - actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024wgC()) : (num - num2);
			});
		}
		using List<ActorBufDamageByTargetLocationAfterOtherCastSkill>.Enumerator enumerator3 = list.GetEnumerator();
		while (enumerator3.MoveNext() && !enumerator3.Current._0024CN(battleActorBase, battleActorBase2, m_charOwner))
		{
		}
	}

	protected bool _0024CeA()
	{
		bool flag = false;
		foreach (ActorBufTriggerGarrisonAttack item in m_owner._0024ohC<ActorBufTriggerGarrisonAttack>(BufFuncType.BufFuncType_TriggerGarrisonAttack))
		{
			if (item._0024QlC())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		foreach (ActorBufBase item2 in m_owner._0024qhC(_0024pO).ToList())
		{
			if (item2 is IActorBufTriggerBySkill actorBufTriggerBySkill && actorBufTriggerBySkill._0024fmC(this))
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024deA()
	{
		((BattleActorChar)m_owner)._0024kKC()._0024FsC();
		_0024vDA(m_owner);
		m_owner._0024LAb();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024vDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024kKC()._0024FsC();
			}
		}
		m_owner._0024mAb();
	}

	protected void _0024DeA()
	{
		((BattleActorChar)m_owner)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterSkill, p2: true, 1, m_owner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				((BattleActorChar)skillPipeTarget)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterSkill, p2: false, 2, m_owner);
			}
		}
		((BattleActorChar)m_owner)._0024kKC()._0024esC(BattleStageType.BattleStageType_AfterSkill, p2: true, 2, m_owner);
	}

	protected IEnumerable<int> _0024eeA()
	{
		return _0024IO;
	}

	protected IEnumerable<int> _0024EeA()
	{
		return _0024jO;
	}

	protected IEnumerable<int> _0024feA()
	{
		return _0024JO;
	}

	protected IEnumerable<int> _0024FeA()
	{
		return _0024kO;
	}

	protected IEnumerable<int> _0024geA()
	{
		return _0024KO;
	}

	protected IEnumerable<int> _0024GeA()
	{
		return _0024lO;
	}

	protected IEnumerable<int> _0024heA()
	{
		return _0024LO;
	}

	protected virtual void _0024VTC()
	{
	}

	protected void _0024HeA()
	{
		if (m_owner._0024iGC())
		{
			return;
		}
		switch (m_conf.PassiveMove)
		{
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
		case PassiveMoveType.PassiveMoveType_PushBothSidesX:
		case PassiveMoveType.PassiveMoveType_PushBothSidesY:
		{
			List<BattleActorChar> list4 = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				if (skillPipeTarget is BattleActorChar item4)
				{
					list4.Add(item4);
				}
			}
			BattlePassiveMoveHelper._0024Vdb(m_env._0024ERC(), m_charOwner, list4, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, p10: true, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				if (!((BattleActorChar)skillPipeTarget2)._0024hJC() || skillPipeTarget2._0024iGC())
				{
					continue;
				}
				Grid2D? grid2D2 = _0024meA(m_env, this, m_charOwner, skillPipeTarget2 as BattleActorChar);
				if (grid2D2.HasValue)
				{
					ActionProcess actionProcess = m_owner._0024fAb(skillPipeTarget2, grid2D2.Value, p4: false, 0, 0);
					m_owner._0024EjC(skillPipeTarget2 as BattleActorChar);
					if (actionProcess != null && m_processSkillPipeLineBegin != null)
					{
						m_processSkillPipeLineBegin.m_passiveMoveProcessIdList.Add(actionProcess.m_id);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RandomShift:
			BattlePassiveMoveHelper._0024fdb(m_env._0024ERC(), m_skillPipeSelectGrid, m_owner._0024hGC(), m_skillPipeTargetList, m_conf.PassiveMoveValue, 0, 0, m_owner);
			break;
		case PassiveMoveType.PassiveMoveType_CrossPushBySkillSelectGrid:
		{
			List<BattleActorChar> list2 = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget3 in m_skillPipeTargetList)
			{
				if (skillPipeTarget3 is BattleActorChar item2)
				{
					list2.Add(item2);
				}
			}
			BattlePassiveMoveHelper._0024ADb(_0024CEA()._0024DH(), list2, out var p, out var p2, out var p3, out var p4);
			BattlePassiveMoveHelper._0024Wdb(m_env._0024ERC(), m_charOwner, p, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024CEA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024Wdb(m_env._0024ERC(), m_charOwner, p2, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024CEA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024Wdb(m_env._0024ERC(), m_charOwner, p3, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024CEA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024Wdb(m_env._0024ERC(), m_charOwner, p4, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024CEA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
		{
			List<BattleActorChar> list5 = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget4 in m_skillPipeTargetList)
			{
				if (skillPipeTarget4 is BattleActorChar item5)
				{
					list5.Add(item5);
				}
			}
			BattlePassiveMoveHelper._0024wdb(m_env._0024ERC(), m_charOwner, list5, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_PushUpFromTargetPos:
		case PassiveMoveType.PassiveMoveType_PushDownFromTargetPos:
		case PassiveMoveType.PassiveMoveType_PushLeftFromTargetPos:
		case PassiveMoveType.PassiveMoveType_PushRightFromTargetPos:
		{
			List<BattleActorChar> list6 = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget5 in m_skillPipeTargetList)
			{
				if (skillPipeTarget5 is BattleActorChar item6)
				{
					list6.Add(item6);
				}
			}
			BattleDir p6 = BattleDir.BattleDir_Up;
			if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushUpFromTargetPos)
			{
				p6 = BattleDir.BattleDir_Up;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushDownFromTargetPos)
			{
				p6 = BattleDir.BattleDir_Down;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushLeftFromTargetPos)
			{
				p6 = BattleDir.BattleDir_Left;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushRightFromTargetPos)
			{
				p6 = BattleDir.BattleDir_Right;
			}
			BattlePassiveMoveHelper._0024xdb(m_env._0024ERC(), p6, list6, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_PushByStoredDir:
		{
			List<BattleActorChar> list3 = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget6 in m_skillPipeTargetList)
			{
				if (skillPipeTarget6 is BattleActorChar item3)
				{
					list3.Add(item3);
				}
			}
			if (m_charOwner._0024FJC() && m_charOwner is BattleActorFacilitie battleActorFacilitie)
			{
				Grid2D? grid2D = battleActorFacilitie._0024GcA();
				if (grid2D.HasValue)
				{
					BattleDir p5 = GridUtility._0024Gf(grid2D.Value);
					BattlePassiveMoveHelper._0024xdb(m_env._0024ERC(), p5, list3, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirection:
		case PassiveMoveType.PassiveMoveType_DrawByVerticalDirection:
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
		{
			List<BattleActorChar> list = new List<BattleActorChar>();
			foreach (BattleActorBase skillPipeTarget7 in m_skillPipeTargetList)
			{
				if (skillPipeTarget7 is BattleActorChar item)
				{
					list.Add(item);
				}
			}
			BattlePassiveMoveHelper._0024Ydb(m_env._0024ERC(), m_charOwner, list, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_Exchange:
		case PassiveMoveType.PassiveMoveType_PushByGuardAttack:
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			break;
		}
	}

	public void _0024ieA(int p1)
	{
		BattleActorBase owner = m_owner;
		if (p1 > 0)
		{
			Dictionary<int, int> skillMoveDistanceByActor = m_env._0024ERC()._0024Wed().SkillMoveDistanceByActor;
			int key = owner._0024wgC();
			skillMoveDistanceByActor.TryGetValue(key, out var value);
			skillMoveDistanceByActor.set_Item(key, value + p1);
		}
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in owner._0024ohC<ActorBufAttachBuf4SelfFromAccumulatedMovement>(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024ck(p1);
		}
	}

	protected void _0024IeA()
	{
		if (m_owner._0024iGC())
		{
			return;
		}
		BattleGrid battleGrid = null;
		switch (m_conf.PositiveMove)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
		{
			bool p = m_conf.PassiveMove != PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2;
			BattlePassiveMoveHelper._0024BDb(m_env._0024ERC(), m_charOwner, this, _0024uCA(), p);
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024iDb(m_env._0024ERC(), m_charOwner, this);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!_0024uCA())
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024KFb(m_skillPipeSelectGrid._0024DH(), m_owner._0024GGC());
			int num = int.MaxValue;
			battleGrid = null;
			BattleGrid battleGrid2 = null;
			for (int i = 0; i < m_skillPipeGridList.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024KFb(m_skillPipeGridList.get_Item(i)._0024DH(), m_owner._0024GGC());
				if (grid2D.m_x == 0)
				{
					if (grid2D2.m_x != 0 || grid2D.m_y * grid2D2.m_y <= 0)
					{
						continue;
					}
				}
				else if (grid2D.m_y == 0 && (grid2D2.m_y != 0 || grid2D.m_x * grid2D2.m_x <= 0))
				{
					continue;
				}
				if (!m_skillPipeGridList.get_Item(i)._0024FH(m_charOwner))
				{
					int num2 = Math.Abs(grid2D2.m_y) + Math.Abs(grid2D2.m_x);
					if (num2 < num)
					{
						num = num2;
						battleGrid2 = m_skillPipeGridList.get_Item(i);
					}
				}
			}
			if (battleGrid2 == null || num <= 1)
			{
				break;
			}
			Grid2D grid2D3 = Grid2D._0024KFb(battleGrid2._0024DH(), m_owner._0024GGC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid = m_env._0024avC(m_owner._0024GGC().m_x, m_owner._0024GGC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid = m_env._0024avC(m_owner._0024GGC().m_x, m_owner._0024GGC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid = m_env._0024avC(m_owner._0024GGC().m_x + grid2D3.m_x - 1, m_owner._0024GGC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid = m_env._0024avC(m_owner._0024GGC().m_x + grid2D3.m_x + 1, m_owner._0024GGC().m_y);
				}
			}
			if (battleGrid != null)
			{
				_0024ieA(Grid2D._0024gFb(m_owner._0024GGC(), battleGrid._0024DH()));
				m_env._0024ERC()._0024hfd(m_charOwner, battleGrid._0024DH());
				m_owner._0024cAb(m_owner, battleGrid._0024DH(), p4: true, 0, 0);
				m_owner._0024EjC(m_owner as BattleActorChar);
			}
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			battleGrid = m_skillPipeSelectGrid;
			if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter)
			{
				m_owner._0024fAb(m_owner, m_skillPipeSelectGrid._0024DH(), p4: true, 0, 0);
				m_env._0024ERC()._0024hfd(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024DH());
				_0024neA(m_owner);
				m_charOwner._0024EjC(m_owner as BattleActorChar);
				m_charOwner._0024fjC(m_owner._0024wgC());
			}
			break;
		case PositveMoveType.PositveMoveType_ReversePush:
			BattlePassiveMoveHelper._0024IDb(m_env._0024ERC(), m_charOwner, m_conf.PositiveMoveValue, this);
			break;
		case PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange:
			break;
		}
	}

	protected virtual void _0024wTC(bool p1)
	{
	}

	protected virtual void _0024WTC()
	{
		if (_0024rCA())
		{
			BattleActorChar battleActorChar = _0024qeA();
			if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar) || !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)) && battleActorChar != m_owner && !m_owner._0024iGC())
			{
				_0024MeA(battleActorChar);
				m_owner._0024EjC(battleActorChar);
				m_owner._0024EjC(m_charOwner);
			}
		}
	}

	protected virtual void _0024xTC()
	{
		if (m_charOwner._0024iGC() || m_charOwner._0024OGC() == m_charOwner._0024oGC() || m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		foreach (ActorBufTriggerable item in m_owner._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_GotoOrgPosition))
		{
			if (item._0024QlC())
			{
				Grid2D grid2D = m_charOwner._0024OGC()._0024DH();
				if (m_charOwner != null && !m_charOwner._0024iGC() && Grid2D._0024HFb(m_charOwner._0024GGC(), grid2D))
				{
					m_env._0024ERC()._0024hfd(m_charOwner, grid2D);
					m_env._0024ERC()._0024Wab(m_charOwner, grid2D);
					m_env._0024ERC()._0024hAb();
				}
				break;
			}
		}
	}

	protected virtual void _0024XTC()
	{
		if (m_charOwner._0024iGC())
		{
			return;
		}
		foreach (ActorBufTurnBackTime item in m_owner._0024ohC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024mU(_0024wtC());
		}
	}

	protected void _0024jeA()
	{
	}

	private void _0024JeA()
	{
		m_owner._0024kAb(m_owner);
		m_owner._0024hAb();
	}

	protected virtual void _0024yTC(int p1, int p2)
	{
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024iGC())
		{
			charOwner._0024YhC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024YhC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
	}

	protected virtual void _0024YTC()
	{
		m_owner._0024hAb();
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024iGC())
		{
			charOwner._0024YhC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024YhC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		m_owner._0024hAb();
	}

	protected virtual void _0024zTC()
	{
		m_owner._0024hAb();
		_0024TDA();
		_0024keA(m_charOwner);
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			_0024keA(skillPipeTarget);
		}
		if (m_cooperateDefenderTarget != null)
		{
			_0024keA(m_cooperateDefenderTarget, p2: false);
		}
		m_owner._0024hAb();
	}

	private void _0024keA(BattleActorChar p1, bool p2 = true)
	{
		if (p1 == null || p1._0024iGC())
		{
			return;
		}
		if (p2)
		{
			p1._0024YhC(BufDetachPeriod.BufDetachPeriod_SkillEnd);
		}
		IBattleActorCompBufContainer battleActorCompBufContainer = ((IBattleActorCompOwner)p1)._0024stC();
		List<ActorBufBase> list = null;
		foreach (ActorBufBase item in battleActorCompBufContainer._0024LhC())
		{
			if (item.Config.CanDetachByInnerSkillHealOrDamageByTriggerTimes)
			{
				if (item._0024Ol())
				{
					if (list == null)
					{
						list = new List<ActorBufBase>();
					}
					list.Add(item);
				}
			}
			else if (item._0024Ol() && !_0024YCA())
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (ActorBufBase item2 in list)
		{
			battleActorCompBufContainer._0024bHC(item2);
		}
	}

	public Grid2D? _0024KeA(ISkillEnv p1, ActorSkillBase p2, BattleActorChar p3, BattleActorChar p4)
	{
		if (p4._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024bYA(p3, p4) && p4._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		Grid2D p5 = m_owner._0024GGC();
		return BattlePassiveMoveHelper._0024Sdb(m_env._0024ERC(), p4, p5);
	}

	public Grid2D? _0024leA(ISkillEnv p1, ActorSkillBase p2, BattleActorChar p3, BattleActorChar p4, int p5)
	{
		if (p4._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (p3._0024GGC().m_x != p4._0024GGC().m_x && p3._0024GGC().m_y != p4._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p3._0024GGC().m_x == p4._0024GGC().m_x)
		{
			BattleDir battleDir = ((p3._0024GGC().m_y <= p4._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p5; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p4._0024GGC().m_x, p4._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p4._0024GGC().m_x, p4._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p3._0024GGC().m_x > p4._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p5; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p4._0024GGC().m_x + j, p4._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p4._0024GGC().m_x - j, p4._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p4._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024ZUC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if ((battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC()) || !battleGrid._0024FH(p4))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p4)._0024OtC()._0024Igd(p4, list2);
			p4._0024PGC();
			p4._0024QGC();
			p4._0024qGC();
		}
		return result;
	}

	public Grid2D? _0024LeA(ISkillEnv p1, ActorSkillBase p2, BattleActorChar p3, BattleActorChar p4, int p5)
	{
		if (p4._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (p3._0024GGC().m_x != p4._0024GGC().m_x && p3._0024GGC().m_y != p4._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p3._0024GGC().m_x == p4._0024GGC().m_x)
		{
			BattleDir battleDir = ((p3._0024GGC().m_y <= p4._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= p5; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p4._0024GGC().m_x, p4._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p4._0024GGC().m_x, p4._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p3._0024GGC().m_x > p4._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= p5; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p4._0024GGC().m_x + j, p4._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p4._0024GGC().m_x - j, p4._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p4._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024ZUC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if ((battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC()) || !battleGrid._0024FH(p4))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p4)._0024OtC()._0024Igd(p4, list2);
			p4._0024PGC();
			p4._0024QGC();
			p4._0024qGC();
		}
		return result;
	}

	public Grid2D? _0024meA(ISkillEnv p1, ActorSkillBase p2, BattleActorChar p3, BattleActorChar p4)
	{
		Grid2D? grid2D = null;
		if (p4 == m_cooperateDefender)
		{
			return null;
		}
		Grid2D grid2D2 = p4._0024GGC();
		switch (p2._0024LCA())
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024leA(p1, p2, p3, p4, p2.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024LeA(p1, p2, p3, p4, p2.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024KeA(p1, p2, p3, p4);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D p5 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024HFb(grid2D3.GetValueOrDefault(), p5)))
			{
				_0024neA(p4);
			}
		}
		return grid2D;
	}

	public void _0024MeA(BattleActorChar p1)
	{
		BattleGrid battleGrid = m_charOwner._0024oGC();
		BattleGrid battleGrid2 = p1._0024oGC();
		if (!battleGrid._0024gH(p1._0024jI()) || !battleGrid2._0024gH(m_charOwner._0024jI()))
		{
			return;
		}
		bool flag = m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_Exchange;
		if (!flag)
		{
			foreach (ActorBufTriggerable item in m_owner._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition))
			{
				if (item._0024QlC())
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_env._0024ERC()._0024hfd(m_charOwner, Grid2D.Null);
			m_env._0024ERC()._0024hfd(p1, Grid2D.Null);
			m_env._0024ERC()._0024hfd(m_charOwner, battleGrid2._0024DH());
			m_env._0024ERC()._0024hfd(p1, battleGrid._0024DH());
			_0024neA(p1);
			m_env._0024ERC()._0024Wab(m_charOwner, battleGrid2._0024DH());
			m_env._0024ERC()._0024Wab(p1, battleGrid._0024DH());
			m_env._0024ERC()._0024hAb();
		}
	}

	public void _0024neA(BattleActorBase p1)
	{
		if (!m_skillPipePosChangeList.Contains(p1))
		{
			m_skillPipePosChangeList.Add(p1);
		}
	}

	public void _0024NeA(BattleActorBase p1)
	{
		if (!m_skillPipeReviveList.Contains(p1))
		{
			m_skillPipeReviveList.Add(p1);
		}
	}

	public IEnumerable<BattleActorBase> _0024oeA(bool p1)
	{
		if (!p1)
		{
			foreach (BattleActorBase skillPipeRevive in m_skillPipeReviveList)
			{
				yield return skillPipeRevive;
			}
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024Ki())
			{
				yield return skillPipeTarget;
			}
			if (m_skillPipeReviveList.Contains(skillPipeTarget))
			{
				yield return skillPipeTarget;
			}
		}
	}

	protected virtual void _0024ITC(bool p1 = false)
	{
		_0024mDA();
		_0024oDA();
		m_actorIdsDodgeOnActiveSkill.Clear();
		m_skillPipeTargetList.Clear();
		m_skillPipeExtraLogicTargetList.Clear();
		m_skillPipePosChangeList.Clear();
		m_skillPipeGridList.Clear();
		m_skillPipeExtraLogicGridList.Clear();
		m_skillPipeSelectGrid = null;
		m_skillPipeSelectGrid2 = null;
		m_actorCharInSelectGrid = null;
		m_actorCharInSelectGrid2 = null;
		m_cooperateDefenderTarget = null;
		m_cooperateAttacker = null;
		m_cooperateBufAttack = null;
		m_cooperateDefender = null;
		m_processSkillHead = null;
		m_processSkillPipeLineBegin = null;
		m_damageByTargetSkill = null;
		_0024MO.Clear();
		_0024nO = null;
		if (p1)
		{
			_0024iO = false;
		}
		_0024mdA(0);
		_0024oO = null;
		m_skillPipeTargetGridList.Clear();
		m_skillPipeReviveList.Clear();
	}

	protected virtual bool _0024ZTC(BattleActorBase p1)
	{
		return true;
	}

	protected void _0024OeA(AttackStage p1)
	{
		if (_0024ICA())
		{
			m_owner._0024ghC().AttackStage = p1;
		}
	}

	protected void _0024peA()
	{
		if (_0024ICA())
		{
			m_owner._0024ghC().AttackStage = AttackStage.NormalAttackStage_None;
		}
	}

	protected void _0024PeA()
	{
		int p = _0024JCA();
		if (p <= 0)
		{
			return;
		}
		foreach (ActorBufBanCDByBuffLevel item in m_owner._0024NhC<ActorBufBanCDByBuffLevel>(BufFuncType.BufFuncType_BanCDByBuffLevel))
		{
			item._0024qK(this, ref p);
			if (p <= 0)
			{
				break;
			}
		}
		if (p > 0)
		{
			_0024hCA(p);
		}
		else
		{
			_0024DCA(p1: true);
		}
	}

	public BattleActorChar _0024qeA()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024hJC())
			{
				return skillPipeTarget;
			}
		}
		return null;
	}

	protected BattleActorBase _0024QeA()
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return null;
		}
		return m_skillPipeTargetList.get_Item(0);
	}

	protected void _0024reA(IEnumerable<int> p1, IEnumerable<int> p2, IEnumerable<BattleActorBase> p3 = null, bool p4 = true)
	{
		if (m_charOwner != null && !m_charOwner._0024iGC())
		{
			foreach (int item in p1)
			{
				if (item != 0)
				{
					m_charOwner._0024AHC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		if (m_charOwner != null && m_charOwner._0024iGC())
		{
			return;
		}
		if (p4)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		}
		foreach (int item2 in p2)
		{
			if (item2 == 0)
			{
				continue;
			}
			foreach (BattleActorBase item3 in p3 ?? m_skillPipeTargetList)
			{
				if (item3 is BattleActorChar battleActorChar && !battleActorChar._0024iGC())
				{
					battleActorChar._0024AHC(item2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
					m_owner._0024tAb(m_owner, ProcessType.ProcessType_BlockBar);
				}
			}
		}
		if (p4)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
		}
	}

	protected virtual Grid2D _0024auC()
	{
		return Grid2D._0024KFb(_0024CEA()._0024DH(), m_owner._0024GGC());
	}

	protected void _0024ReA()
	{
		if (_0024CEA() == null)
		{
			_0024oO = new Grid2D(0, 0);
			return;
		}
		Grid2D value = _0024auC();
		if (value.X > 1)
		{
			value.m_x = 1;
		}
		else if (value.X < -1)
		{
			value.m_x = -1;
		}
		if (value.Y > 1)
		{
			value.m_y = 1;
		}
		else if (value.Y < -1)
		{
			value.m_y = -1;
		}
		_0024oO = value;
	}

	public Grid2D? _0024seA()
	{
		return _0024oO;
	}

	public BattleActorChar _0024SeA()
	{
		return m_cooperateAttacker;
	}

	public ActorBufCooperateAttack _0024teA()
	{
		return m_cooperateBufAttack;
	}

	public ActorSkillBase _0024TeA()
	{
		if (m_cooperateAttacker == null)
		{
			return null;
		}
		if (m_cooperateBufAttack == null)
		{
			return null;
		}
		return m_cooperateAttacker._0024RiC(m_cooperateBufAttack.SkillId);
	}

	public ActorSkillBase _0024ueA()
	{
		return m_damageByTargetSkill;
	}

	public void _0024UeA(ActorSkillBase p1)
	{
		m_damageByTargetSkill = p1;
	}

	protected void _0024veA(ISkillEnv p1)
	{
		LogicEventDefault p2 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_OugiSkillTrigered);
		p1._0024evC(p2);
	}

	protected void _0024VeA()
	{
		_0024weA();
		_0024WeA();
		_0024PO = m_env._0024oRC(this);
	}

	private void _0024weA()
	{
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024rw(properties.Id);
		}
	}

	private void _0024WeA()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			int num = PropertiesCalculater._0024Rw(properties.Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024AuC(int p1)
	{
		return (_0024duC() & (uint)(1 << p1)) != 0;
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AuC
		return this._0024AuC(p1);
	}

	protected virtual bool _0024buC(int p1)
	{
		return (_0024duC() & (uint)(1 << p1)) != 0;
	}

	private bool _0024BuC(PropertiesId p1)
	{
		return _0024cuC(p1);
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BuC
		return this._0024BuC(p1);
	}

	protected virtual bool _0024cuC(PropertiesId p1)
	{
		if (m_conf.PropIdFlags == null)
		{
			return false;
		}
		return m_conf.PropIdFlags.Get((int)p1);
	}

	private int _0024CuC()
	{
		return _0024duC();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CuC
		return this._0024CuC();
	}

	protected virtual int _0024duC()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024DuC(PropertiesId p1, out Fix64 p2)
	{
		return _0024euC(p1, out p2);
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DuC
		return this._0024DuC(p1, out p2);
	}

	protected virtual bool _0024euC(PropertiesId p1, out Fix64 p2)
	{
		if (_0024XeA(p1, out p2))
		{
			return true;
		}
		int num = 0;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == p1)
			{
				num += properties.Value;
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024EuC(PropertiesId p1, out Fix64 p2)
	{
		return _0024fuC(p1, out p2);
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EuC
		return this._0024EuC(p1, out p2);
	}

	protected virtual bool _0024fuC(PropertiesId p1, out Fix64 p2)
	{
		if (_0024XeA(p1, out p2))
		{
			return true;
		}
		int num = int.MaxValue;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == p1)
			{
				num = Math.Min(properties.Value, num);
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024FuC(PropertiesId p1, out Fix64 p2)
	{
		return _0024guC(p1, out p2);
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FuC
		return this._0024FuC(p1, out p2);
	}

	protected virtual bool _0024guC(PropertiesId p1, out Fix64 p2)
	{
		if (_0024XeA(p1, out p2))
		{
			return true;
		}
		int num = int.MinValue;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == p1)
			{
				num = Math.Max(properties.Value, num);
				flag = true;
			}
		}
		p2 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024GuC(PropertiesId p1, out Fix64 p2)
	{
		return _0024huC(p1, out p2);
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GuC
		return this._0024GuC(p1, out p2);
	}

	protected virtual bool _0024huC(PropertiesId p1, out Fix64 p2)
	{
		if (_0024XeA(p1, out p2))
		{
			return true;
		}
		p2 = Fix64.One;
		bool result = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == p1)
			{
				p2 *= Fix64.One + new Fix64(properties.Value);
				result = true;
			}
		}
		return result;
	}

	private bool _0024HuC(PropertiesId p1, out Fix64 p2)
	{
		return _0024xeA(p1, out p2);
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HuC
		return this._0024HuC(p1, out p2);
	}

	protected bool _0024xeA(PropertiesId p1, out Fix64 p2)
	{
		if (_0024XeA(p1, out p2))
		{
			return true;
		}
		p2 = Fix64.One;
		bool result = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == p1)
			{
				p2 *= Fix64.One - new Fix64(properties.Value);
				result = true;
			}
		}
		return result;
	}

	public bool _0024XeA(PropertiesId p1, out Fix64 p2)
	{
		if (m_overridePropertyDictionary.TryGetValue(p1, out var value))
		{
			p2 = new Fix64(value);
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	public void _0024yeA(PropertiesId p1, int p2)
	{
		m_overridePropertyDictionary.set_Item(p1, p2);
	}

	private void _0024iuC(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iuC
		this._0024iuC(p1);
	}

	private void _0024IuC(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IuC
		this._0024IuC(p1);
	}

	protected Fix64 _0024YeA(PropertiesId p1)
	{
		return _0024PO._0024LGC(p1);
	}

	protected bool _0024zeA(PropertiesId p1)
	{
		return _0024PO._0024doC(p1);
	}

	public void _0024DTC(ISkill p1)
	{
		if (!m_overridePropertyDictionary.Any() || !(p1 is ActorSkillBase actorSkillBase))
		{
			return;
		}
		foreach (KeyValuePair<PropertiesId, int> item in m_overridePropertyDictionary)
		{
			actorSkillBase._0024yeA(item.Key, item.Value);
		}
		m_overridePropertyDictionary.Clear();
	}

	public virtual List<BattleGridInfo4Select> _0024juC(BattleGrid p1, bool p2 = false, bool p3 = true)
	{
		SkillFormType skillFormType = _0024HEA();
		BattleDir? p4 = _0024UEA(null);
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p1, skillFormType, p4);
		List<BattleGridInfo4Select> p5 = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024wdA())._0024SDd();
		foreach (BattleGrid item in listUsePool)
		{
			if ((item._0024cH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024DfC() || m_charOwner._0024xI(item, battleCompMap)))
			{
				p5.Add(new BattleGridInfo4Select
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024if();
		if (p3 && skillFormType != SkillFormType.SkillFormType_Dir)
		{
			m_owner._0024iHC(ref p5, (BattleGrid battleGrid, BattleActorChar battleActorChar) =>
			{
				IBattleCompMap battleCompMap2 = ((IBattleCompOwner)_0024wdA())._0024SDd();
				if (battleGrid._0024cH() == GridType.GridType_Invalid && _0024HEA() != SkillFormType.SkillFormType_Dir)
				{
					return false;
				}
				return (!battleCompMap2._0024DfC() || battleActorChar._0024xI(battleGrid, battleCompMap2)) ? true : false;
			}, p2, _0024wtC());
		}
		_0024NEA(p5, p2);
		_0024AEA(p5, p1);
		return p5;
	}

	private bool _0024ZeA(BattleGrid p1, BattleActorChar p2)
	{
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024wdA())._0024SDd();
		if (p1._0024cH() == GridType.GridType_Invalid && _0024HEA() != SkillFormType.SkillFormType_Dir)
		{
			return false;
		}
		if (battleCompMap._0024DfC() && !p2._0024xI(p1, battleCompMap))
		{
			return false;
		}
		return true;
	}

	public List<BattleGridInfo4Select> _0024aEA(BattleGrid p1)
	{
		if (p1 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		BattleGrid p2 = _0024FTC(p1);
		SkillFormType skillFormType = _0024jEA();
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p2, skillFormType, null);
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024wdA())._0024SDd();
		BattleActorChar p3 = p1._0024JH();
		foreach (BattleGrid item2 in listUsePool)
		{
			if ((item2._0024cH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024DfC() || m_charOwner._0024xI(item2, battleCompMap)))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item2
				};
				if (item2 != p1 && _0024GTC(item2, p3, p1) && _0024JuC(item2, p3))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024if();
		_0024AEA(list, p1);
		return list;
	}

	protected virtual bool _0024JuC(BattleGrid p1, BattleActorChar p2)
	{
		return true;
	}

	protected virtual BattleGrid _0024FTC(BattleGrid p1)
	{
		return p1;
	}

	private static void _0024AEA(IList<BattleGridInfo4Select> p1, BattleGrid p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).m_battleGrid == p2)
			{
				BattleGridInfo4Select value = p1.get_Item(0);
				p1.set_Item(0, p1.get_Item(i));
				p1.set_Item(i, value);
				break;
			}
		}
	}

	public virtual bool _0024kuC()
	{
		return true;
	}

	protected virtual BattleDir _0024KuC(BattleGrid p1, BattleGrid p2)
	{
		return m_env._0024bvC()._0024HGC(p1._0024DH());
	}

	protected virtual BattleGrid _0024luC(BattleGrid p1, BattleGrid p2)
	{
		if (_0024gEA())
		{
			return m_owner._0024oGC();
		}
		return p1;
	}

	public virtual List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		if (p1 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		BattleDir value = _0024KuC(p1, p4);
		BattleGrid p6 = _0024luC(p1, p4);
		SkillFormType p7 = (p5.HasValue ? p5.Value : _0024kEA(p1));
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p6, p7, _0024UEA(value));
		if (listUsePool == null)
		{
			DebugUtility._0024WDb("InvalidEffectForm:" + _0024wtC());
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> p8 = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024cH() != GridType.GridType_Invalid || !_0024kuC())
			{
				p8.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024if();
		if (p2)
		{
			m_owner._0024iHC(ref p8, (BattleGrid battleGrid, BattleActorChar battleActorChar) => (battleGrid._0024cH() != GridType.GridType_Invalid || !_0024kuC()) ? true : false, p3, _0024wtC());
		}
		_0024oEA(p8);
		_0024NuC(p8, p1, p4);
		ListUsePool<BattleGrid> listUsePool2 = _0024nEA(p6, _0024kEA(p1), value);
		if (listUsePool2 != null)
		{
			_0024OEA(p8, listUsePool2);
			listUsePool2._0024if();
		}
		_0024BEA(p8, p1);
		return p8;
	}

	public virtual List<BattleGridInfo4Attack> _0024LuC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null)
	{
		return EnumerableEmptyRefs.Empty4AttGridLst;
	}

	private bool _0024bEA(BattleGrid p1, BattleActorChar p2)
	{
		if (p1._0024cH() == GridType.GridType_Invalid && _0024kuC())
		{
			return false;
		}
		return true;
	}

	protected static void _0024BEA(IList<BattleGridInfo4Attack> p1, BattleGrid p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).m_battleGrid == p2)
			{
				BattleGridInfo4Attack value = p1.get_Item(0);
				p1.set_Item(0, p1.get_Item(i));
				p1.set_Item(i, value);
				break;
			}
		}
	}

	public virtual List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleDir value = _0024KuC(p2, p3);
		BattleGrid p4 = _0024luC(p2, p3);
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p4, _0024LEA(p2), _0024UEA(value));
		SkillCastTargetFilterType p5 = _0024TEA();
		foreach (BattleGrid item in listUsePool)
		{
			if (_0024tEA(item, p5, out var p6))
			{
				if (p6 == null)
				{
					p6 = item._0024JH();
				}
				if (!list.Contains(p6))
				{
					list.Add(p6);
				}
			}
		}
		listUsePool._0024if();
		return new List<BattleActorChar>(list);
	}

	public virtual bool _0024MuC(BattleGrid p1, BattleGrid p2)
	{
		return p1 == p2;
	}

	public List<BattleActorBase> _0024cEA()
	{
		return m_skillPipeTargetList;
	}

	public BattleGrid _0024CEA()
	{
		return m_skillPipeSelectGrid;
	}

	public BattleGrid _0024dEA()
	{
		return m_skillPipeSelectGrid2;
	}

	public BattleActorChar _0024DEA()
	{
		return m_actorCharInSelectGrid;
	}

	public BattleActorChar _0024eEA()
	{
		return m_actorCharInSelectGrid2;
	}

	public List<BattleGrid> _0024EEA()
	{
		return m_skillPipeGridList;
	}

	public List<BattleGrid> _0024fEA()
	{
		return m_skillPipeExtraLogicGridList;
	}

	public List<BattleActorBase> _0024FEA()
	{
		return m_skillPipeExtraLogicTargetList;
	}

	public bool _0024gEA()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by19 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line16by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line15by33 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line1by3ExtraLogicLine1by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by3ExtraLogicLine2by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3ExtraLogicLine6by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3ExtraLogicLine7by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine6by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine7by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides6by3)
		{
			return true;
		}
		return false;
	}

	protected SkillFormType _0024GEA()
	{
		return m_conf.GridSelectFormType;
	}

	public SkillFormType _0024hEA()
	{
		return m_conf.CastAreaFormType;
	}

	public SkillFormType _0024HEA()
	{
		int p;
		return _0024iEA(out p);
	}

	public SkillFormType _0024iEA(out int p1)
	{
		return _0024IEA(_0024GEA(), out p1);
	}

	protected SkillFormType _0024IEA(SkillFormType p1, out int p2)
	{
		p2 = 0;
		if (_0024FCA())
		{
			return p1;
		}
		int num = (int)(long)_0024UdA();
		SkillFormType skillFormType;
		if (num == 0)
		{
			skillFormType = p1;
		}
		else
		{
			skillFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(p1, num);
			p2 = num;
		}
		int num2 = (int)(long)_0024VdA();
		if (num2 != 0)
		{
			skillFormType = SkillRangeInfoHelper.GetSkillSelectFormByFixedSelectRange(skillFormType, num2, ref p2);
		}
		return skillFormType;
	}

	public SkillFormType _0024jEA()
	{
		int p;
		return _0024IEA(_0024JEA(), out p);
	}

	protected SkillFormType _0024JEA()
	{
		return m_conf.GridSelectFormType2;
	}

	public SkillFormType _0024kEA(BattleGrid p1)
	{
		int num = 0;
		if (!_0024FCA())
		{
			num = (int)(long)_0024vdA();
		}
		if (num == 0)
		{
			SkillFormType p2 = _0024hEA();
			return _0024KEA(p2, p1);
		}
		return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(m_conf.CastAreaFormType, num);
	}

	private SkillFormType _0024KEA(SkillFormType p1, BattleGrid p2)
	{
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToFarWithSelect && p2 != null && _0024lEA(p1))
		{
			switch (Grid2D._0024gFb(m_owner._0024oGC()._0024DH(), p2._0024DH()))
			{
			case 1:
				return SkillFormType.SkillFormType_Line1;
			case 2:
				return SkillFormType.SkillFormType_Line2;
			case 3:
				return SkillFormType.SkillFormType_Line3;
			case 4:
				return SkillFormType.SkillFormType_Line4;
			case 5:
				return SkillFormType.SkillFormType_Line5;
			case 6:
				return SkillFormType.SkillFormType_Line6;
			case 7:
				return SkillFormType.SkillFormType_Line7;
			case 8:
				return SkillFormType.SkillFormType_Line8;
			case 9:
				return SkillFormType.SkillFormType_Line9;
			}
		}
		return p1;
	}

	private static bool _0024lEA(SkillFormType p1)
	{
		if (p1 != SkillFormType.SkillFormType_Line1 && p1 != SkillFormType.SkillFormType_Line2 && p1 != SkillFormType.SkillFormType_Line3 && p1 != SkillFormType.SkillFormType_Line4 && p1 != SkillFormType.SkillFormType_Line5 && p1 != SkillFormType.SkillFormType_Line6 && p1 != SkillFormType.SkillFormType_Line7 && p1 != SkillFormType.SkillFormType_Line8)
		{
			return p1 == SkillFormType.SkillFormType_Line9;
		}
		return true;
	}

	public SkillFormType _0024LEA(BattleGrid p1)
	{
		if (_0024vCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		if (_0024vCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillFormType.SkillFormType_Rhombus2;
		}
		if (_0024vCA(SkillGroup.SkillGroup_CooperateAttack) || _0024vCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		return _0024kEA(p1);
	}

	protected ListUsePool<BattleGrid> _0024mEA(BattleGrid p1, SkillFormType p2, BattleDir? p3)
	{
		if (p2 == SkillFormType.SkillFormType_TargetDirFullLine)
		{
			return _0024MEA(p3);
		}
		bool flag = m_charOwner != null && m_charOwner._0024LI();
		bool p4 = false;
		if (flag && _0024nuC())
		{
			p4 = Grid2D._0024hFb(m_charOwner._0024oGC()._0024DH(), p1._0024DH());
		}
		int num = 0;
		if (m_conf.GridSelectParam.Count > 0)
		{
			num += m_conf.GridSelectParam.get_Item(0);
			if (num > 0 && p3.HasValue)
			{
				Grid2D grid2D = p1._0024DH();
				Grid2D value = p3.Value._0024gf().Value;
				for (int i = 1; i <= num; i++)
				{
					BattleGrid battleGrid = m_env._0024avC(grid2D.X + value.X * i, grid2D.Y + value.Y * i);
					if (battleGrid == null)
					{
						break;
					}
					p1 = battleGrid;
				}
			}
		}
		return m_env._0024BvC(p1, p2, p3, flag, p4, num);
	}

	private ListUsePool<BattleGrid> _0024MEA(BattleDir? p1)
	{
		IBattleActorEnv battleActorEnv = m_env._0024ERC();
		ListUsePool<BattleGrid> listUsePool = battleActorEnv._0024pfd()._0024Jf(1);
		if (!p1.HasValue)
		{
			return listUsePool;
		}
		Grid2D? grid2D = p1.Value._0024gf();
		if (!grid2D.HasValue)
		{
			return listUsePool;
		}
		bool flag = grid2D.Value.X != 0;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (BattleActorChar item in battleActorEnv._0024QVC())
		{
			if (!item._0024iGC() && !item._0024kkC())
			{
				BattleGrid battleGrid = item._0024oGC();
				if (battleGrid != null && _0024SEA(battleGrid, m_conf.CastTargetFilterType))
				{
					Grid2D grid2D2 = item._0024GGC();
					hashSet.Add(flag ? grid2D2.Y : grid2D2.X);
				}
			}
		}
		foreach (BattleGrid item2 in battleActorEnv._0024EaC())
		{
			Grid2D grid2D3 = item2._0024DH();
			if (hashSet.Contains(flag ? grid2D3.Y : grid2D3.X))
			{
				listUsePool.Add(item2);
			}
		}
		return listUsePool;
	}

	protected virtual bool _0024nuC()
	{
		return true;
	}

	protected ListUsePool<BattleGrid> _0024nEA(BattleGrid p1, SkillFormType p2, BattleDir? p3)
	{
		if (p2 == SkillFormType.SkillFormType_TargetDirFullLine)
		{
			return null;
		}
		return m_env._0024cvC(p1, p2, p3);
	}

	protected void _0024NEA(List<BattleGridInfo4Select> p1, bool p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if ((p2 && _0024puC(p1.get_Item(i).m_battleGrid)) || _0024fTC(p1.get_Item(i).m_battleGrid))
			{
				BattleGrid battleGrid = p1.get_Item(i).m_battleGrid;
				p1.set_Item(i, new BattleGridInfo4Select
				{
					m_battleGrid = battleGrid,
					m_selectable = true
				});
			}
		}
	}

	protected void _0024oEA(List<BattleGridInfo4Attack> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (_0024SEA(p1.get_Item(i).m_battleGrid, m_conf.CastTargetFilterType))
			{
				BattleGrid battleGrid = p1.get_Item(i).m_battleGrid;
				p1.set_Item(i, new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid,
					m_attackable = true
				});
			}
		}
	}

	public virtual void _0024NuC(List<BattleGridInfo4Attack> p1, BattleGrid p2, BattleGrid p3)
	{
	}

	protected void _0024OEA(List<BattleGridInfo4Attack> p1, ListUsePool<BattleGrid> p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p2.Contains(p1.get_Item(i).m_battleGrid))
			{
				BattleGrid battleGrid = p1.get_Item(i).m_battleGrid;
				bool attackable = p1.get_Item(i).m_attackable;
				p1.set_Item(i, new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid,
					m_attackable = attackable,
					m_extraLogic = true
				});
			}
		}
	}

	protected virtual bool _0024ouC(BattleGrid p1)
	{
		List<BattleGridInfo4Select> list = _0024juC(m_env._0024bvC()._0024oGC());
		bool result = false;
		foreach (BattleGridInfo4Select item in list)
		{
			if (item.m_selectable && item.m_battleGrid == p1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected virtual bool _0024fTC(BattleGrid p1)
	{
		return _0024pEA(p1, p2: false);
	}

	protected virtual bool _0024OuC(BattleGrid p1)
	{
		return _0024pEA(p1, p2: false, p3: true);
	}

	protected virtual bool _0024puC(BattleGrid p1)
	{
		return _0024pEA(p1, p2: true);
	}

	private bool _0024pEA(BattleGrid p1, bool p2, bool p3 = false)
	{
		if (!_0024REA(p1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter, p3))
		{
			if (p3)
			{
				DebugUtility._0024WDb("CheckSelectGridCommonImpl is false.");
			}
			return false;
		}
		BattleActorBase battleActorBase = p1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (battleActorBase != null && battleActorBase._0024SHC(m_owner))
		{
			if (p3)
			{
				DebugUtility._0024WDb("targetId={0} {1} teamType={2} IsImmuneSkillAndBufSelect", battleActorBase._0024wgC(), battleActorBase._0024oGC(), battleActorBase._0024BGC());
			}
			return false;
		}
		if (!_0024OCA() || !m_owner._0024wIC())
		{
			if (m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere))
			{
				return true;
			}
			if (!p2 && battleActorBase != null && !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorBase) && _0024HEA() != SkillFormType.SkillFormType_Dir && !m_owner._0024tHC(battleActorBase, p3))
			{
				if (p3)
				{
					DebugUtility._0024WDb("targetId={0} {1} teamType={2} CanSelectEnemy is false.", battleActorBase._0024wgC(), battleActorBase._0024oGC(), battleActorBase._0024BGC());
					m_owner._0024tHC(battleActorBase, p2: true);
					_0024PEA(m_owner, battleActorBase);
				}
				return false;
			}
			if (!p2 && battleActorBase != null && !m_owner._0024THC(battleActorBase) && _0024HEA() != SkillFormType.SkillFormType_Dir)
			{
				if (p3)
				{
					DebugUtility._0024WDb("targetId={0} CanSelectTargetInFog is false.", battleActorBase._0024wgC());
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private void _0024PEA(BattleActorBase p1, BattleActorBase p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		DebugUtility._0024VDb("DetailDebugForCanSelectEnemy targetId={0} start", p2._0024wgC());
		if (p2._0024sHC(p1))
		{
			DebugUtility._0024VDb("DetailDebugForCanSelectEnemy targetId={0} IsImmuneEnemySelect", p2._0024wgC());
			return;
		}
		foreach (ActorBufImmuneSelectSrcActor item2 in p1._0024ohC<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (item2._0024WlC())
			{
				DebugUtility._0024VDb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor bufId={0}", item2._0024wK());
				if (item2._0024bl() == p2 && !p2._0024xhC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
				{
					DebugUtility._0024VDb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor targetId={0} ", p2._0024wgC());
					return;
				}
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		IEnumerable<ActorBufBase> enumerable = p1._0024RhC(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (enumerable.Count() != 0)
		{
			foreach (ActorBufBase item3 in enumerable)
			{
				if (item3._0024WlC())
				{
					if (item3._0024bl() == p2)
					{
						DebugUtility._0024WDb("DetailDebugForCanSelectEnemy OnlySelectSrcActor bufId={0} Return true", item3._0024wK());
						return;
					}
					BattleActorChar item = item3._0024bl();
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					DebugUtility._0024WDb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectSrcActor bufId={0}", p2._0024wgC(), item3._0024wK());
				}
			}
		}
		List<BattleActorChar> list2 = _0024wdA()._0024QVC();
		IEnumerable<ActorBufBase> enumerable2 = p1._0024RhC(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (enumerable2.Count() > 0)
		{
			foreach (ActorBufBase item4 in enumerable2)
			{
				if (!item4._0024WlC() || item4.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int p3 = item4.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item5 in list2)
				{
					if (ActorBufTargetFilter._0024vx(p1, item5, p3, item4))
					{
						if (item5 == p2)
						{
							DebugUtility._0024WDb("DetailDebugForCanSelectEnemy OnlySelectWithParam bufId={0} Return true", item4._0024wK());
							return;
						}
						if (!list.Contains(item5))
						{
							list.Add(item5);
						}
					}
				}
				DebugUtility._0024WDb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectWithParam bufId={0}", p2._0024wgC(), item4._0024wK());
			}
		}
		if (list.Count != 0)
		{
			List<bool> list3 = new List<bool>();
			foreach (BattleActorChar item6 in list)
			{
				if (item6 == null)
				{
					list3.Add(item: false);
				}
				else if (item6._0024iGC() || item6._0024kkC())
				{
					list3.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024bYA(item6, p1))
				{
					list3.Add(item: false);
				}
				else
				{
					list3.Add(item: true);
				}
			}
			if (!list3.Contains(item: true))
			{
				DebugUtility._0024VDb("DetailDebugForCanSelectEnemy OnlySelectSrcActor canSelectList Return true");
				return;
			}
		}
		DebugUtility._0024VDb("DetailDebugForCanSelectEnemy targetId={0} end", p2._0024wgC());
	}

	protected virtual bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		return _0024REA(p1, m_conf.GridSelectCond2, null);
	}

	private bool _0024qEA(List<SkillTargetGridSelectCondType> p1)
	{
		foreach (SkillTargetGridSelectCondType item in p1)
		{
			if (_0024qO.ContainsForSkillTargetGridSelectCondType(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual Grid2D _0024PuC(Grid2D? p1 = null)
	{
		return m_owner._0024GGC();
	}

	protected bool _0024QEA(BattleGrid p1, Grid2D? p2 = null)
	{
		Grid2D p3 = _0024PuC(p2);
		return _0024rEA(p1._0024DH(), p3);
	}

	protected bool _0024rEA(Grid2D p1, Grid2D p2)
	{
		int num = Grid2D._0024gFb(p1, p2);
		int num2 = 1;
		if (m_conf.GridSelectParam.Count > 0)
		{
			num2 += m_conf.GridSelectParam.get_Item(0);
		}
		if (m_charOwner._0024LI())
		{
			if (num != num2 + 1)
			{
				return num == num2;
			}
			return true;
		}
		return num == num2;
	}

	protected virtual bool _0024HTC(BattleActorBase p1)
	{
		return true;
	}

	private bool _0024REA(BattleGrid p1, List<SkillTargetGridSelectCondType> p2, List<BufCategoryFilter> p3, bool p4 = false)
	{
		BattleActorBase battleActorBase = p1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (_0024qEA(p2) && battleActorBase != null)
		{
			if (battleActorBase != m_owner && m_env._0024wUC(battleActorBase) && battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill))
			{
				if (p4)
				{
					DebugUtility._0024WDb("targetId={0} {1} HasBufWithFightLogicFlag={2} teamType={3}", battleActorBase._0024wgC(), battleActorBase._0024oGC(), battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill), battleActorBase._0024BGC());
				}
				return false;
			}
			if (p3 != null && p3.Count > 0)
			{
				foreach (BufCategoryFilter item in p3)
				{
					bool flag = battleActorBase._0024WHC(item.BufCategory);
					bool flag2 = item.IsInclude > 0;
					if (flag ^ flag2)
					{
						return false;
					}
				}
			}
			if (!_0024HTC(battleActorBase))
			{
				return false;
			}
		}
		foreach (SkillTargetGridSelectCondType item2 in p2)
		{
			switch (item2)
			{
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotFriendly:
				if (battleActorBase == null)
				{
					if (p4)
					{
						DebugUtility._0024WDb("targetId is null. cond={0}", item2);
					}
					return false;
				}
				if (m_env._0024wUC(battleActorBase))
				{
					if (p4)
					{
						DebugUtility._0024WDb("targetId={0} {1} teamType={2}", battleActorBase._0024wgC(), battleActorBase._0024oGC(), battleActorBase._0024BGC());
					}
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Friendly:
			{
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024wUC(battleActorBase))
				{
					return false;
				}
				List<SkillGroup> p7 = _0024UCA();
				if ((p7.ContainsForSkillGroup(SkillGroup.SkillGroup_SingleHeal) || p7.ContainsForSkillGroup(SkillGroup.SkillGroup_AOEHeal)) && battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BeIgnoreByFriendlyTargetSkill))
				{
					return false;
				}
				break;
			}
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace:
				if (battleActorBase != null)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir:
				if (!_0024QEA(p1))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024wUC(battleActorBase) || battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024wUC(battleActorBase))
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar3 && !battleActorChar3._0024HkC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie:
				battleActorBase = p1._0024oH();
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase.MasterID != m_charOwner._0024wgC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Facilitie:
				battleActorBase = p1._0024oH();
				if (battleActorBase == null)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_SameTeamType:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024BGC() != m_owner._0024BGC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_AllTeam:
				if (battleActorBase == null)
				{
					return false;
				}
				return true;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_AllTeamConsiderCanSelectEnemy:
				if (battleActorBase == null)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_AllTeamConsiderCanSelectEnemyExceptSelf:
				if (battleActorBase == null || battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_SameTeamTypeExceptSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024BGC() != m_owner._0024BGC() || battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere:
				return true;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Master:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024BGC() != m_owner._0024BGC())
				{
					return false;
				}
				if (battleActorBase._0024wgC() != m_owner.MasterID)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotFriendlyAndSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_env._0024wUC(battleActorBase) && battleActorBase != m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ActorHasAngerSkillNotFull:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BanAngerGain))
				{
					return false;
				}
				if (battleActorBase._0024DiC() == 0)
				{
					return false;
				}
				if (battleActorBase._0024eiC() == 0)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelfAndNotFriendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ExceptSelf:
				if (battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ExceptSky:
				if (!p1._0024gH(MoveType.MoveType_Walk))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MonsterRefiner:
				if (!(battleActorBase is BattleActorChar p6) || !p6._0024HFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotMonsterRefiner:
				if (!(battleActorBase is BattleActorChar p5) || p5._0024HFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly:
				if (battleActorBase != null)
				{
					return false;
				}
				if (!_0024sEA(p1, battleActorBase))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_DifferentCharId:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_owner._0024mGC() == battleActorBase._0024mGC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_DifferentSkillId:
			{
				if (battleActorBase == null)
				{
					return false;
				}
				int num = _0024wtC();
				foreach (ActorSkillBase item3 in battleActorBase._0024biC())
				{
					if (num == item3._0024wtC())
					{
						return false;
					}
				}
				foreach (ActorPassiveSkill item4 in battleActorBase._0024PIC())
				{
					if (num == item4._0024wtC())
					{
						return false;
					}
				}
				break;
			}
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MySummons:
				if (battleActorBase == null || battleActorBase.MasterID != m_owner._0024wgC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_IsSummons:
				if (battleActorBase == null || battleActorBase.Master == null)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotSummons:
				if (battleActorBase == null || battleActorBase.Master != null)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3:
			{
				IEnumerable<BattleGrid> enumerable2 = SkillFormHelper._0024dy(m_env._0024ERC(), p1, null, SkillFormType.SkillFormType_Square1);
				if (enumerable2.Count() == 9)
				{
					foreach (BattleGrid item5 in enumerable2)
					{
						if (item5._0024tH() != null)
						{
							return false;
						}
						if (item5._0024oH() != null)
						{
							return false;
						}
					}
					break;
				}
				return false;
			}
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar2 && !battleActorChar2._0024HkC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar && battleActorChar._0024HkC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3:
			{
				IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024dy(m_env._0024ERC(), p1, null, SkillFormType.SkillFormType_Square1);
				if (enumerable.Count() == 9)
				{
					foreach (BattleGrid item6 in enumerable)
					{
						if (!m_charOwner._0024gkC(item6))
						{
							return false;
						}
					}
					break;
				}
				return false;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return true;
	}

	protected bool _0024sEA(BattleGrid p1, BattleActorBase p2)
	{
		foreach (GridOffset item in SkillFormHelper._0024Ey(SkillFormType.SkillFormType_Rhombus1to1, null))
		{
			BattleGrid battleGrid = m_env._0024avC(p1._0024DH().X + item.X, p1._0024DH().Y + item.Y);
			if (battleGrid != null)
			{
				BattleActorBase battleActorBase = battleGrid._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
				if (battleActorBase != p2 && battleActorBase != null && m_env._0024wUC(battleActorBase))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected virtual bool _0024hTC(BattleGrid p1)
	{
		return true;
	}

	protected bool _0024SEA(BattleGrid p1, SkillCastTargetFilterType p2)
	{
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = p1._0024tH(num);
		if (battleActorBase != null && !_0024HTC(battleActorBase))
		{
			return false;
		}
		BattleActorChar p3;
		return ActorSkillHelper._0024GFA(p1, p2, m_owner, m_env, num, out p3, this, m_conf.CastTargetFilterParam);
	}

	protected bool _0024tEA(BattleGrid p1, SkillCastTargetFilterType p2, out BattleActorChar p3)
	{
		p3 = null;
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = p1._0024tH(num);
		if (battleActorBase != null && !_0024HTC(battleActorBase))
		{
			return false;
		}
		return ActorSkillHelper._0024GFA(p1, p2, m_owner, m_env, num, out p3, this, m_conf.CastTargetFilterParam);
	}

	protected SkillCastTargetFilterType _0024TEA()
	{
		if (_0024vCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024vCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024vCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly;
		}
		if (_0024vCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		return m_conf.CastTargetFilterType;
	}

	public virtual bool _0024quC(BattleGrid p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (_0024juC(p1).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2)))
		{
			p4 = 0;
			return true;
		}
		p4 = 1031;
		return false;
	}

	public int _0024uEA(BattleDir p1)
	{
		int num = 0;
		SkillFormType p2 = _0024HEA();
		ListUsePool<BattleGrid> listUsePool = _0024mEA(m_owner._0024oGC(), p2, p1);
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar))
			{
				num++;
			}
		}
		listUsePool._0024if();
		return num;
	}

	protected BattleDir? _0024UEA(BattleDir? p1)
	{
		foreach (ActorBufFixedAttackDirOnStage item in m_owner._0024ohC<ActorBufFixedAttackDirOnStage>(BufFuncType.BufFuncType_FixedAttackDirOnStage))
		{
			BattleDir? result = item._0024Cp();
			if (result.HasValue)
			{
				return result;
			}
		}
		return p1;
	}
}
