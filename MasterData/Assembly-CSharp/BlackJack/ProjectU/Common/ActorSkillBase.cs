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
	private Action _0024aO;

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

	protected BattleActorBase m_srcBufSrcActor;

	protected ActorBufBase m_directSrcBuf;

	private bool _0024AO;

	private readonly IEnumerable<int> _0024bO;

	private readonly IEnumerable<int> _0024BO;

	private readonly IEnumerable<int> _0024cO;

	private readonly IEnumerable<int> _0024CO;

	private readonly IEnumerable<int> _0024dO;

	private readonly IEnumerable<int> _0024DO;

	private readonly IEnumerable<int> _0024eO;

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

	private List<AttackInfo> _0024fO = new List<AttackInfo>();

	private AttackInfo _0024FO;

	private List<int> _0024gO = new List<int>();

	private Grid2D? _0024GO;

	protected List<BattleGrid> m_skillPipeTargetGridList = new List<BattleGrid>();

	public static List<BufFuncType> CooperateAttackBufFuncTypes = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CooperateAttack,
		BufFuncType.BufFuncType_CooperateAttackHitAndAttachBuf
	};

	private static readonly List<BufFuncType> _0024hO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private static readonly List<BufFuncType> _0024HO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private IPropertiesGet _0024iO;

	protected IBattleActorCompPropertiesCalc m_battleActorCompPropertiesCalc;

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	protected readonly Dictionary<PropertiesId, int> m_overridePropertyDictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	private readonly List<SkillTargetGridSelectCondType> _0024IO = new List<SkillTargetGridSelectCondType>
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
			Action action = _0024aO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aO, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024aO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aO, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected ActorSkillBase()
	{
	}

	protected ActorSkillBase(ConfigDataSkillInfo _1, ISkillEnv _1)
	{
		m_conf = _1;
		m_env = _1;
		if (m_env != null)
		{
			m_owner = m_env._0024AuC();
			m_charOwner = m_env._0024auC();
		}
		m_cd = 0;
		_0024bO = _1.BufIds4SelfBeforeCastSkillAndBuffTrigger;
		_0024BO = _1.BufIds4TargetBeforeCastSkillAndBuffTrigger;
		_0024cO = _1.BufIds4SelfBeforeCastSkill;
		_0024CO = _1.BufIds4TargetBeforeCastSkill;
		_0024dO = _1.BufIds4SelfAfterCastSkill;
		_0024DO = _1.BufIds4TargetAfterCastSkill;
		_0024eO = _1.BufIds4SelfAfterCastSkillAfterMove;
		if (m_env != null)
		{
			_0024reA();
		}
	}

	public bool _0024WcA(BattleGrid _1, BattleGrid _1, out int _1, bool _1 = false)
	{
		return _0024xcA(_1, _1, out _1, _1);
	}

	private bool _0024xcA(BattleGrid _1, BattleGrid _1, out int _1, bool _1 = false)
	{
		if (!_0024JCA())
		{
			if (!_1)
			{
				if (_1 != null && !_0024GSC(_1))
				{
					_1 = 1031;
					return false;
				}
			}
			else if (_1 != null && !_0024OtC(_1))
			{
				_1 = 1031;
				return false;
			}
		}
		m_skillPipeSelectGrid = _1;
		if (m_skillPipeSelectGrid != null)
		{
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024JH();
		}
		if (!_0024KSC(_1))
		{
			m_skillPipeSelectGrid = null;
			m_actorCharInSelectGrid = null;
			_1 = 1032;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024KSC(BattleGrid _1)
	{
		if (_1 != null)
		{
			return _0024ISC(_1);
		}
		return true;
	}

	public virtual bool _0024lSC(BattleGrid _1, BattleGrid _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		if (_0024YsC() > 0)
		{
			_1 = 1027;
			return false;
		}
		_0024xcA(_1, _1, out _1);
		if (_1 != 0)
		{
			_0024AO = true;
		}
		m_env._0024gQC()._0024Udd()._0024pyA(null);
		_0024aDA(_1, _1, null, _1, _1, _1);
		if (m_conf.SkillDamageType == SkillDamageType.SkillDamageType_Heal && m_skillPipeTargetList.Count > 0)
		{
			LogicEventCastHeal logicEventCastHeal = new LogicEventCastHeal
			{
				m_isFromActiveSkill = _0024DCA()
			};
			m_owner._0024sFC(logicEventCastHeal);
		}
		m_env._0024gQC()._0024Udd()._0024PyA(null);
		_1 = 0;
		return true;
	}

	public BattleActorBase _0024ysC()
	{
		return m_owner;
	}

	public BattleActorBase _0024XcA()
	{
		return m_currentCalcAttackTarget;
	}

	public int _0024YsC()
	{
		return m_cd;
	}

	public void _0024zsC(int _1)
	{
		m_cd = _1;
	}

	public void _0024ycA(int _1)
	{
		if (!_0024XdA())
		{
			m_deltaCd4Config += _1;
		}
	}

	public void _0024YcA(bool _1)
	{
		m_isImmuneRemoveCDOnActionExec = _1;
	}

	public bool _0024zcA()
	{
		return _0024YsC() > 0;
	}

	public void _0024ZsC(int _1, bool _1 = true, bool _1 = false)
	{
		if (_0024ZcA())
		{
			if (m_isImmuneRemoveCDOnActionExec && !_1)
			{
				m_isImmuneRemoveCDOnActionExec = false;
			}
			else if (!_1 || _1)
			{
				m_cd -= _1;
				m_cd = Math.Max(0, m_cd);
			}
		}
	}

	public bool _0024ZcA()
	{
		if (_0024XdA())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_0024XsC()))
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024XsC());
			if (homologySkillParentIdByChildId != 0)
			{
				List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
				IEnumerable<ActorSkillBase> source = m_owner._0024fhC();
				foreach (int skillId in homologySkillChildIdsByParentId)
				{
					if (source.FirstOrDefault((ActorSkillBase actorSkillBase) => actorSkillBase._0024XsC() == skillId) == null)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool _0024CSC(out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.IsHomologySkillParentId(_0024XsC()))
		{
			_1 = 1073;
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024sgC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkill))
		{
			if (item is ActorBufBanSpecificActiveSkill actorBufBanSpecificActiveSkill && actorBufBanSpecificActiveSkill._0024zkC() && actorBufBanSpecificActiveSkill._0024QK(_0024XsC()))
			{
				_1 = 1023;
				return false;
			}
		}
		foreach (ActorBufBase item2 in m_owner._0024sgC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkillBySkillGroup))
		{
			if (item2 is ActorBufBanSpecificActiveSkillBySkillGroup actorBufBanSpecificActiveSkillBySkillGroup && actorBufBanSpecificActiveSkillBySkillGroup._0024zkC() && actorBufBanSpecificActiveSkillBySkillGroup._0024rK(this))
			{
				_1 = 1023;
				return false;
			}
		}
		if (_0024aCA())
		{
			_1 = 1023;
			return false;
		}
		if (!_0024XdA() && _0024zcA())
		{
			_1 = 1027;
			return false;
		}
		if (m_conf.BloodCostByHpMax > 0 && m_conf.BloodCostByHpMax > m_owner.GetHpPercent())
		{
			_1 = 1049;
			return false;
		}
		if (_0024BSC() && this._0024WGA() > this._0024VGA())
		{
			_1 = 1060;
			return false;
		}
		if (_0024VdA() && m_remainUseCount == 0)
		{
			_1 = 1115;
			return false;
		}
		if (_0024XdA())
		{
			if (!m_owner._0024EIC())
			{
				_1 = 1131;
				return false;
			}
			if (m_owner.Master != null)
			{
				_1 = 1131;
				return false;
			}
			BattleTeamBase battleTeamBase = m_owner._0024GFC();
			if (battleTeamBase._0024wiA(_0024XsC()))
			{
				_1 = 1128;
				return false;
			}
			if (battleTeamBase._0024WiA() > 0)
			{
				_1 = 1127;
				return false;
			}
		}
		return true;
	}

	private bool _0024aCA()
	{
		if (_0024eCA())
		{
			return false;
		}
		if (!_0024DCA())
		{
			return false;
		}
		if (!_0024XdA())
		{
			if (_0024LSC())
			{
				if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanCommonSkill))
				{
					return true;
				}
			}
			else if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanActiveSkill))
			{
				return true;
			}
			if (m_owner._0024cGC(FightLogicFlag.FightLogicFlag_BanSkillWithParam, _0024QCA()))
			{
				return true;
			}
		}
		if (m_owner._0024cGC(FightLogicFlag.FightLogicFlag_BanSkillAndReinforceWithParam, _0024QCA()))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024dSC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in m_env._0024yTC())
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

	public IEnumerable<int> _0024DSC()
	{
		return m_conf.BufIds;
	}

	public void _0024eSC(ISkill _1)
	{
		if (_1 is ActorSkillBase actorSkillBase)
		{
			m_isImmuneRemoveCDOnActionExec = actorSkillBase._0024BCA();
			if (_1._0024BSC())
			{
				_0024zsC(_1._0024YsC());
			}
		}
	}

	public bool _0024ESC()
	{
		return ConfigDataLoader.Instance.IsHomologySkillChildId(_0024XsC());
	}

	public bool _0024ACA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ExtraSkill) > (SpecialSkillFlag)0;
	}

	public void _0024bCA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ExtraSkill;
	}

	public bool _0024BCA()
	{
		return m_isImmuneRemoveCDOnActionExec;
	}

	public void _0024cCA(int _1 = 0)
	{
		int num = _0024ECA();
		if (_1 <= 0 && num > 0)
		{
			_1 = num;
		}
		if (_1 > 0)
		{
			m_cd = _1;
		}
		m_isImmuneRemoveCDOnActionExec = true;
	}

	public void _0024CCA(int _1 = 0, bool _1 = false)
	{
		m_cd = _1;
		if (!_1 || !_0024ESC())
		{
			return;
		}
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024XsC());
		if (homologySkillParentIdByChildId == 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId))
		{
			if (item != _0024XsC())
			{
				m_owner._0024thC(item)?._0024zsC(_1);
			}
		}
	}

	public bool _0024dCA()
	{
		if (m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All && m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly)
		{
			return m_conf.CastTargetFilterType == SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf;
		}
		return true;
	}

	protected internal bool _0024DCA()
	{
		return m_conf.CanBeATrigerSrc;
	}

	protected bool _0024eCA()
	{
		return m_conf.IgnoreBan;
	}

	public int _0024ECA()
	{
		return m_conf.SkillCD + m_deltaCd4Config;
	}

	public bool _0024fCA(SkillFlag _1)
	{
		return ((uint)m_conf.SkillFlag & (uint)_1) != 0;
	}

	protected bool _0024FCA()
	{
		return m_owner.GetCurrHp() <= 0;
	}

	public virtual bool _0024LSC()
	{
		return false;
	}

	public SkillTypeEnum _0024wsC()
	{
		return SkillTypeEnum.PositiveSkill;
	}

	public SkillFuncType _0024gCA()
	{
		return m_conf.SkillFuncType;
	}

	public bool _0024WsC()
	{
		return true;
	}

	public bool _0024xsC()
	{
		return false;
	}

	public int _0024XsC()
	{
		return m_conf.ID;
	}

	public PassiveMoveType _0024GCA()
	{
		return m_conf.PassiveMove;
	}

	public int _0024hCA()
	{
		return m_conf.PositiveMoveValue;
	}

	public ActorSign _0024HCA()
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

	public bool _0024aSC()
	{
		if (m_conf.SkillSwap <= 0)
		{
			return m_conf.SkillSwapList.Count > 0;
		}
		return true;
	}

	public int _0024ASC()
	{
		return m_conf.SkillSwap;
	}

	public List<int> _0024bSC()
	{
		return m_conf.SkillSwapList;
	}

	public bool _0024BSC()
	{
		return m_conf.AngerSlot > 0;
	}

	public int _0024cSC()
	{
		return m_conf.AngerSlot;
	}

	public void _0024iCA(int? _1)
	{
		m_srcBufId = _1;
	}

	public DeadType _0024ICA()
	{
		return m_conf.DeadType;
	}

	public int _0024jCA()
	{
		return m_conf.CastWeight;
	}

	public bool _0024JCA()
	{
		return m_conf.AISkillCastType == AISkillCastType.AISkillCastType_Predict;
	}

	public bool _0024kCA()
	{
		return m_conf.PredictTargetLockType == 0;
	}

	public bool _0024KCA()
	{
		return m_conf.PredictTargetLockType == 1;
	}

	public bool _0024lCA()
	{
		return m_conf.PredictTargetLockType == 2;
	}

	public int _0024LCA()
	{
		return m_conf.PredictTurnCount;
	}

	public bool _0024mCA()
	{
		return m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024MCA()
	{
		return _0024qCA(SkillGroup.SkillGroup_Battle);
	}

	public bool _0024nCA()
	{
		return _0024qCA(SkillGroup.SkillGroup_Single);
	}

	public bool _0024NCA()
	{
		return _0024qCA(SkillGroup.SkillGroup_Limits);
	}

	public bool _0024oCA()
	{
		return m_conf.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024OCA()
	{
		if (!m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3))
		{
			return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly);
		}
		return true;
	}

	public virtual BattleGrid _0024mSC()
	{
		return m_owner._0024SFC();
	}

	public bool _0024pCA()
	{
		return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir);
	}

	public List<SkillGroup> _0024PCA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(m_conf.SkillGroupSet).SkillGroupList;
	}

	public bool _0024qCA(SkillGroup _1)
	{
		return _0024PCA().ContainsForSkillGroup(_1);
	}

	protected List<int> _0024QCA()
	{
		if (m_skillGroupList == null)
		{
			m_skillGroupList = new List<int>();
			foreach (SkillGroup item in _0024PCA())
			{
				m_skillGroupList.Add((int)item);
			}
		}
		return m_skillGroupList;
	}

	public bool _0024rCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsRange(_0024XsC());
	}

	public bool _0024RCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsMelee(_0024XsC());
	}

	public AISkillCastType _0024sCA()
	{
		return m_conf.AISkillCastType;
	}

	public AITargetFlag _0024SCA()
	{
		return m_conf.AITargetFlag;
	}

	public PropertiesCache _0024tCA()
	{
		PropertiesCache propertiesCache = null;
		if (m_conf.IsUseMasterPropertyCache && m_owner.Master != null)
		{
			return new PropertiesCache(((IBattleActorCompOwner)m_owner.Master)._0024RsC());
		}
		return new PropertiesCache(_0024iO);
	}

	public bool _0024TCA()
	{
		if (m_conf.ID != 8051)
		{
			return m_conf.ID == 8053;
		}
		return true;
	}

	protected virtual bool _0024MSC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024nSC(int _1, BattleActorBase _1)
	{
		int result = 0;
		if (_1 is BattleActorChar)
		{
			Fix64 fix = _0024iO._0024qFC(PropertiesId.PropertiesId_Vampire_F);
			Fix64 fix2 = _0024iO._0024qFC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024VF(new Fix64(_1), fix, fix2);
		}
		return result;
	}

	protected virtual bool _0024NSC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024oSC(int _1, BattleActorBase _1)
	{
		int result = 0;
		if (_1 is BattleActorChar)
		{
			Fix64 fix = _0024iO._0024qFC(PropertiesId.PropertiesId_HealByVampire_F);
			Fix64 fix2 = _0024iO._0024qFC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024wF(new Fix64(_1), fix, fix2);
		}
		return result;
	}

	protected virtual bool _0024OSC()
	{
		if ((m_conf.SkillFlag & 0x40) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual bool _0024pSC()
	{
		if (_0024OSC())
		{
			return false;
		}
		if (m_charOwner != null && m_env._0024auC()._0024bGC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune))
		{
			return false;
		}
		return true;
	}

	public Fix64 _0024uCA(BattleActorChar _1, ActorSign? _1 = null)
	{
		ActorSign actorSign = _0024HCA();
		ActorSign actorSign2 = (_1.HasValue ? _1.Value : _1._0024cFC());
		Fix64 fix = Fix64.Zero;
		PropertiesId? any2SignEnhancePropertiesIdByTargetSign = ActorSignMultHelper.GetAny2SignEnhancePropertiesIdByTargetSign(actorSign2);
		if (any2SignEnhancePropertiesIdByTargetSign.HasValue)
		{
			fix = _0024ueA(any2SignEnhancePropertiesIdByTargetSign.Value);
		}
		bool flag = _1._0024bGC(FightLogicFlag.FightLogicFlag_IngoreRestrainedAsTarget);
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2);
		if (flag && actorSignRestraint == 1)
		{
			return fix;
		}
		if (m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_RestrainedDisable) || _1._0024bGC(FightLogicFlag.FightLogicFlag_RestrainedDisable))
		{
			return fix;
		}
		bool flag2 = false;
		switch (actorSignRestraint)
		{
		case -1:
			flag2 = m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign2)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
					break;
				}
			}
			break;
		case 1:
			flag2 = _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= _1._0024bGC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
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
		if (m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable) || _1._0024bGC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable))
		{
			fix2 = ActorSignMultHelper.GetActorSignRestrainedStormMult(actorSign, actorSign2);
		}
		PropertiesId? actorSignEnhancePropertiesIdFinal = ActorSignMultHelper.GetActorSignEnhancePropertiesIdFinal(actorSign, actorSign2);
		Fix64 fix3 = Fix64.Zero;
		if (actorSignEnhancePropertiesIdFinal.HasValue)
		{
			fix3 = _0024ueA(actorSignEnhancePropertiesIdFinal.Value) + _0024ueA(PropertiesId.PropertiesId_TotalSignEnhance_S) + _0024ueA(PropertiesId.PropertiesId_TotalSignEnhance_D) + _0024ueA(PropertiesId.PropertiesId_TotalSignEnhance_NC);
		}
		PropertiesId? actorSignEnhanceAsTargetPropertiesId = ActorSignMultHelper.GetActorSignEnhanceAsTargetPropertiesId(actorSign, actorSign2);
		if (actorSignEnhanceAsTargetPropertiesId.HasValue)
		{
			fix3 += _1._0024qFC(actorSignEnhanceAsTargetPropertiesId.Value);
		}
		Fix64 fix4 = _0024UCA(_1, _1);
		Fix64 fix5 = fix + fix2 + fix3 + fix4;
		if (fix4 < Fix64.Zero && fix > Fix64.Zero && fix5 < Fix64.Zero)
		{
			fix5 = Fix64.Zero;
		}
		return fix5;
	}

	public Fix64 _0024UCA(BattleActorChar _1, ActorSign? _1 = null)
	{
		ActorSign actorSign = _0024HCA();
		ActorSign actorSign2 = (_1.HasValue ? _1.Value : _1._0024cFC());
		Fix64 zero = Fix64.Zero;
		if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) > 0)
		{
			if ((actorSign == ActorSign.ActorSign_God || actorSign == ActorSign.ActorSign_Demon) && m_owner._0024UiC())
			{
				List<int> list = m_charOwner._0024Ej();
				int num = m_owner._0024yiC(_1: true, list, actorSign2);
				zero += new Fix64(num);
			}
			if (actorSign2 == ActorSign.ActorSign_God || actorSign2 == ActorSign.ActorSign_Demon)
			{
				List<int> list2 = _1._0024Ej();
				int num2 = _1._0024yiC(_1: false, list2, actorSign);
				zero -= new Fix64(num2);
			}
		}
		return zero;
	}

	protected Fix64 _0024vCA(BattleActorChar _1)
	{
		ActorSign actorSign = _0024HCA();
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
		return _1._0024qFC(propertiesId.Value);
	}

	protected bool _0024VCA()
	{
		return m_env._0024gQC()._0024iDd() == m_owner;
	}

	protected DamageInfo _0024wCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Physic;
		damageInfo.m_damageSign = _0024HCA();
		damageInfo.m_isFromActiveSkill = _0024DCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024XsC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix33;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_PhysicDamageImmune) && !m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024fdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024YCA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024qFC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024AFC()))
			{
				Fix64 fix2 = _1._0024sfC();
				if (_0024OdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024bdA();
			Fix64[] array = _0024ddA(fix);
			Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
			Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
			Fix64 fix6 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
			Fix64 fix7 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024zFC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024zFC();
			Fix64 fix11 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix12 = _0024ldA() - _1._0024qFC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 fix13 = _1._0024SfC();
			Fix64 fix14 = _1._0024tfC();
			Fix64 fix15 = _0024vCA(battleActorChar);
			Fix64 fix16 = _0024DdA();
			Fix64 fix17 = _0024ueA(PropertiesId.PropertiesId_PhysicDefendBreakThrough_F);
			Fix64 fix18 = _0024uCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix18;
			Fix64 fix19 = _0024ueA(PropertiesId.PropertiesId_PhysicDamageAdditionalAdd_S) + _0024ueA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 fix20 = _1._0024qFC(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_S) + _1._0024qFC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 fix21 = _0024ueA(PropertiesId.PropertiesId_PhysicDamageAdd_F);
			bool flag2 = _0024pdA(fix12, _1);
			Fix64 fix22 = _0024ueA(PropertiesId.PropertiesId_CriticalAdd_F) - _1._0024qFC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 fix23 = _0024NdA();
			Fix64 fix24 = _0024odA();
			Fix64 fix25 = Formula.Fix64_10000;
			if (_0024LSC())
			{
				fix25 = _0024ueA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix26 = _0024ueA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix27 = _0024ueA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix28 = _1._0024UfC();
			Fix64 fix29 = _1._0024vfC();
			Fix64 fix30 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix31 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix32 = fix30 + fix31;
			fix33 = Formula._0024SF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix11, _0024BdA(), array, fix16, fix13, fix17, fix18, fix19, fix20, fix21, flag2, fix22, fix23, fix24, _1, fix25, _1, fix26, _1, fix27, fix14, fix15, fix28, fix29, fix32, formulaTrace);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix33 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix33;
		if (fix33 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024WCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Magic;
		damageInfo.m_damageSign = _0024HCA();
		damageInfo.m_isFromActiveSkill = _0024DCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024XsC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix32;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_MagicDamageImmune) && !m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024fdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024YCA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024qFC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024AFC()))
			{
				Fix64 fix2 = _1._0024sfC();
				if (_0024OdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024bdA();
			Fix64[] array = _0024ddA(fix);
			Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
			Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
			Fix64 fix6 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
			Fix64 fix7 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024zFC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024zFC();
			_ = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix11 = _0024ldA() - _1._0024qFC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 fix12 = _1._0024TfC();
			Fix64 fix13 = _1._0024ufC();
			Fix64 fix14 = _0024vCA(battleActorChar);
			Fix64 fix15 = _0024DdA();
			Fix64 fix16 = _0024ueA(PropertiesId.PropertiesId_MagicDefendBreakThrough_F);
			Fix64 fix17 = _0024uCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix17;
			Fix64 fix18 = _0024ueA(PropertiesId.PropertiesId_MagicDamageAdditionalAdd_S) + _0024ueA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 fix19 = _1._0024qFC(PropertiesId.PropertiesId_MagicDamageAdditionalSub_S) + _1._0024qFC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 fix20 = _0024ueA(PropertiesId.PropertiesId_MagicDamageAdd_F);
			bool flag2 = _0024pdA(fix11, _1);
			Fix64 fix21 = _0024ueA(PropertiesId.PropertiesId_CriticalAdd_F) - _1._0024qFC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 fix22 = _0024NdA();
			Fix64 fix23 = _0024odA();
			Fix64 fix24 = Formula.Fix64_10000;
			if (_0024LSC())
			{
				fix24 = _0024ueA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix25 = _0024ueA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix26 = _0024ueA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix27 = _1._0024UfC();
			Fix64 fix28 = _1._0024vfC();
			Fix64 fix29 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix30 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix31 = fix29 + fix30;
			fix32 = Formula._0024tF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix8, _0024BdA(), array, fix15, fix12, fix16, fix17, fix18, fix19, fix20, flag2, fix21, fix22, fix23, _1, fix24, _1, fix25, _1, fix26, fix13, fix14, fix27, fix28, fix31, formulaTrace);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix32 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix32;
		if (fix32 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024xCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.m_damageSign = m_owner._0024cFC();
		damageInfo.m_isFromActiveSkill = _0024DCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024XsC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix22;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune) && !m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024fdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024YCA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024qFC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024AFC()))
			{
				Fix64 fix2 = _1._0024sfC();
				if (_0024OdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024bdA();
			Fix64[] array = _0024ddA(fix);
			Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
			Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
			Fix64 fix6 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
			Fix64 fix7 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024zFC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024zFC();
			Fix64 fix11 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix12 = _0024vCA(battleActorChar);
			bool flag2 = false;
			Fix64 zero = Fix64.Zero;
			Fix64 fix13 = Formula.Fix64_10000;
			if (_0024LSC())
			{
				fix13 = _0024ueA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix14 = _0024ueA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix15 = _0024ueA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix16 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix17 = _1._0024qFC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix18 = fix16 + fix17;
			Fix64 fix19 = _1._0024qFC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_D);
			Fix64 fix20 = _1._0024qFC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_NC);
			Fix64 fix21 = _1._0024qFC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSubLevel2_NC);
			fix22 = Formula._0024TF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix11, _0024BdA(), array, flag2, zero, _1, fix13, _1, fix14, _1, fix15, fix12, fix18, fix19, fix20, fix21, formulaTrace);
			if (flag2)
			{
				damageInfo.m_damageFlag |= 1;
			}
		}
		else
		{
			fix22 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix22;
		if (fix22 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024XCA(BattleActorBase _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.SkillDamageType = SkillDamageType.SkillDamageType_SpecialAbsolute;
		damageInfo.m_damageSign = m_owner._0024cFC();
		damageInfo.m_isFromActiveSkill = _0024DCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024XsC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		if (_1 != null && _1._0024bGC(FightLogicFlag.FightLogicFlag_SpecialAbsoluteImmune))
		{
			damageInfo.m_damageFlag |= 4;
			return damageInfo;
		}
		Fix64 fix10;
		if (m_charOwner != null && battleActorChar != null)
		{
			FormulaTrace formulaTrace = null;
			Fix64 fix = _0024bdA();
			Fix64[] array = _0024ddA();
			Fix64 fix2 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
			Fix64 fix3 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
			Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
			Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
			Fix64 fix6 = (Fix64)_1._0024zFC();
			Fix64 fix7 = (Fix64)_1.GetCurrHp();
			Fix64 fix8 = (Fix64)m_charOwner._0024zFC();
			Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
			fix10 = Formula._0024uF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, _0024BdA(), array, formulaTrace);
		}
		else
		{
			fix10 = Fix64.One;
		}
		damageInfo.m_damage = (int)(long)fix10;
		if (fix10 > Fix64.Zero)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	protected DamageInfo _0024yCA(BattleActorBase _1)
	{
		int currHp = _1.GetCurrHp();
		currHp += _1._0024AgC();
		DamageInfo damageInfo = new DamageInfo(null, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, currHp, currHp, 0, _1: false, _1: false, _1: false, null, 0, DamageSourceInfo.None);
		damageInfo.m_damage = currHp;
		if (currHp > 0)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	private bool _0024YCA()
	{
		bool flag = true;
		for (int i = 0; i < 8; i++)
		{
			if (_0024CdA(i) != Fix64.Zero && i != 4 && i != 5 && i != 7)
			{
				flag = false;
				break;
			}
		}
		if (flag && _0024CdA(4) == Fix64.Zero && _0024CdA(5) == Fix64.Zero && _0024CdA(7) == Fix64.Zero)
		{
			flag = false;
		}
		return flag;
	}

	protected bool _0024zCA()
	{
		if (m_healIgnorePropertiesAdd.HasValue && m_healIgnorePropertiesAdd.Value)
		{
			return true;
		}
		if (_0024CdA(4) != Fix64.Zero)
		{
			return true;
		}
		if (_0024CdA(5) != Fix64.Zero)
		{
			return true;
		}
		if (_0024CdA(7) != Fix64.Zero)
		{
			return true;
		}
		return false;
	}

	protected HealInfo _0024ZCA(BattleActorBase _1)
	{
		HealInfo healInfo = new HealInfo();
		healInfo.m_srcActor = m_charOwner;
		healInfo.m_destActor = _1 as BattleActorChar;
		healInfo.m_isFromActiveSkill = _0024DCA();
		BattleActorChar battleActorChar = (BattleActorChar)_1;
		if (battleActorChar != null && battleActorChar._0024MGC(healInfo))
		{
			return healInfo;
		}
		Fix64 fix = _0024bdA();
		Fix64[] array = _0024ddA();
		Fix64 fix2 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
		Fix64 fix3 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
		Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
		Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
		Fix64 fix6 = (Fix64)_1._0024zFC();
		Fix64 fix7 = (Fix64)_1.GetCurrHp();
		Fix64 fix8 = (Fix64)m_charOwner._0024zFC();
		Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 fix10 = Fix64.Zero;
		Fix64 fix11 = Fix64.Zero;
		Fix64 fix12 = Fix64.Zero;
		Fix64 fix13 = Fix64.Zero;
		if (!_0024zCA())
		{
			fix10 = _0024ueA(PropertiesId.PropertiesId_HealAdd_F);
			fix12 = _0024ueA(PropertiesId.PropertiesId_HealAdd_S);
			fix11 = _1._0024qFC(PropertiesId.PropertiesId_BeHealSub_F);
			fix13 = _1._0024qFC(PropertiesId.PropertiesId_BeHealSub_S);
		}
		FormulaTrace formulaTrace = null;
		int heal = (int)(long)Formula._0024UF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, _0024BdA(), array, fix10, fix11, fix12, fix13, formulaTrace);
		healInfo.m_heal = heal;
		return healInfo;
	}

	protected HealInfo _0024adA(BattleActorBase _1)
	{
		HealInfo healInfo = new HealInfo
		{
			m_srcActor = m_charOwner,
			m_destActor = (_1 as BattleActorChar),
			m_isFromActiveSkill = _0024DCA()
		};
		_ = (BattleActorChar)_1;
		Fix64 fix = _0024bdA();
		Fix64[] array = _0024ddA();
		Fix64 fix2 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024kdA() : Fix64.Zero);
		Fix64 fix3 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024LdA() : Fix64.Zero);
		Fix64 fix4 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024mdA() : Fix64.Zero);
		Fix64 fix5 = (_0024AdA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024MdA() : Fix64.Zero);
		Fix64 fix6 = (Fix64)_1._0024zFC();
		Fix64 fix7 = (Fix64)_1.GetCurrHp();
		Fix64 fix8 = (Fix64)m_charOwner._0024zFC();
		Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 fix10 = _0024ueA(PropertiesId.PropertiesId_ShieldHealAdd_F);
		Fix64 fix11 = _1._0024qFC(PropertiesId.PropertiesId_BeShieldHealSub_NC);
		FormulaTrace formulaTrace = null;
		healInfo.m_showShieldHeal = (healInfo.m_shieldHeal = (int)(long)Formula._0024vF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, (Fix64)m_env._0024gQC()._0024Udd().ActionInitiatorBloodCost, array, fix10, fix11, formulaTrace));
		return healInfo;
	}

	protected bool _0024AdA(Fix64[] _1, SkillDamageFactorType _1)
	{
		return _1[(int)_1] != Fix64.Zero;
	}

	private Fix64 _0024bdA()
	{
		if (m_baseDamage.HasValue)
		{
			return (Fix64)((long?)m_baseDamage).Value;
		}
		return _0024ueA(PropertiesId.PropertiesId_SkillDamageBaseAdd);
	}

	private Fix64 _0024BdA()
	{
		if (m_bloodCost.HasValue)
		{
			return (Fix64)((long?)m_bloodCost).Value;
		}
		return Fix64.Zero;
	}

	private Fix64 _0024cdA(SkillDamageFactorType _1)
	{
		return _0024CdA((int)_1);
	}

	private Fix64 _0024CdA(int _1)
	{
		Fix64 result = Fix64.Zero;
		if (m_damageAddParams[_1].HasValue)
		{
			result = (Fix64)((long?)m_damageAddParams[_1]).Value;
		}
		else
		{
			PropertiesId? propertiesId = null;
			switch (_1)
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
			if (propertiesId.HasValue && _0024UeA(propertiesId.Value))
			{
				result = _0024ueA(propertiesId.Value);
			}
		}
		if (_0024TdA())
		{
			int num = _0024PSC();
			if (num > 0)
			{
				result /= (Fix64)num;
			}
		}
		return result;
	}

	private Fix64[] _0024ddA(Fix64? _1 = null)
	{
		Fix64[] array = new Fix64[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = _0024cdA((SkillDamageFactorType)i);
		}
		if (_1.HasValue)
		{
			array[4] = _0024cdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
			array[5] = _0024cdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
			array[7] = _0024cdA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
		}
		return array;
	}

	private Fix64 _0024DdA()
	{
		int num = _0024edA();
		Fix64 fix = Fix64.Zero;
		switch (num)
		{
		case 1:
			fix = _0024kdA();
			break;
		case 2:
			fix = _0024LdA();
			break;
		case 3:
			fix = _0024mdA();
			break;
		case 4:
			fix = _0024MdA();
			break;
		}
		return fix * ((Fix64)_0024EdA() / Formula.Fix64_10000);
	}

	private int _0024edA()
	{
		if (m_defendSubSrc.HasValue)
		{
			return m_defendSubSrc.Value;
		}
		return m_conf.DefendSubSrc;
	}

	private int _0024EdA()
	{
		if (m_defendSubCovertRatio.HasValue)
		{
			return m_defendSubCovertRatio.Value;
		}
		return m_conf.DefendSubConvertRatio;
	}

	protected bool _0024fdA(BattleActorChar _1)
	{
		switch (_0024HCA())
		{
		case ActorSign.ActorSign_Fire:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_FireImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Ice:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_IceImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Electricity:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_ElectricityImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Light:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_LightImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Shadow:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_ShadowImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Dusk:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_DuskImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_God:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_GodImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Demon:
			if (_1._0024bGC(FightLogicFlag.FightLogicFlag_DemonImmune))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024FdA(SkillDamageType _1)
	{
		m_damageType = _1;
	}

	public void _0024gdA(ActorSign? _1)
	{
		m_skillSign = _1;
	}

	public void _0024GdA(int _1)
	{
		m_baseDamage = _1;
	}

	public void _0024hdA(int _1)
	{
		m_bloodCost = _1;
	}

	public void _0024HdA(int _1)
	{
		m_bloodCost += _1;
	}

	public void _0024idA(SkillDamageFactorType _1, int _1)
	{
		m_damageAddParams[(int)_1] = _1;
	}

	public void _0024IdA(int _1)
	{
		m_defendSubSrc = _1;
	}

	public void _0024jdA(int _1)
	{
		m_defendSubCovertRatio = _1;
	}

	public void _0024JdA(bool _1)
	{
		m_healIgnorePropertiesAdd = _1;
	}

	public Fix64 _0024kdA()
	{
		return _0024ueA(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024KdA()
	{
		return _0024ueA(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024ldA()
	{
		return _0024ueA(PropertiesId.PropertiesId_RealCriticalRate_F);
	}

	public Fix64 _0024LdA()
	{
		return _0024ueA(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024mdA()
	{
		return _0024ueA(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024MdA()
	{
		return _0024ueA(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024ndA()
	{
		return _0024ueA(PropertiesId.PropertiesId_Speed_F);
	}

	protected Fix64 _0024NdA()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024odA()
	{
		return Fix64.Zero;
	}

	private bool _0024OdA(Fix64 _1, bool _1, BattleActorBase _1)
	{
		if (_1 < Fix64.Zero)
		{
			return false;
		}
		if (_0024NCA() && (m_charOwner == null || !m_charOwner._0024JIC()))
		{
			foreach (ActorBufBase item in _1._0024RgC(BufFuncType.BufFuncType_DodgeAOE))
			{
				if (item._0024zkC())
				{
					return true;
				}
			}
		}
		if (!_0024fCA(SkillFlag.SkillFlag_DodgeEnable))
		{
			return false;
		}
		if (_1)
		{
			return false;
		}
		if (m_env._0024gQC()._0024Pfd(10000) < (int)(long)_1)
		{
			return true;
		}
		return false;
	}

	private bool _0024pdA(Fix64 _1, bool _1)
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanCritical))
		{
			return false;
		}
		if (m_srcBufId > 0)
		{
			return false;
		}
		if (_1)
		{
			return false;
		}
		int num = ((IBattleActorCompOwner)m_env._0024auC())._0024qsC()._0024Pfd(10000);
		return (int)(long)_1 > num;
	}

	public Fix64 _0024PdA()
	{
		Fix64 fix = ((!m_conf.IsCommonSkill) ? m_owner._0024qFC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D) : m_owner._0024qFC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D));
		if (_0024nCA())
		{
			return fix + m_owner._0024qFC(PropertiesId.PropertiesId_AdditionalSingleSkillSelectRange_D);
		}
		if (_0024NCA())
		{
			return fix + m_owner._0024qFC(PropertiesId.PropertiesId_AdditionalAOESkillSelectRange_D);
		}
		return fix;
	}

	public Fix64 _0024qdA()
	{
		return m_owner._0024qFC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	protected Fix64 _0024QdA()
	{
		if (m_conf.IsCommonSkill)
		{
			return m_owner._0024qFC(PropertiesId.PropertiesId_CommonSkillSelectRangeMax_D);
		}
		return m_owner._0024qFC(PropertiesId.PropertiesId_SkillSelectRangeMax_D);
	}

	public IBattleActorEnv _0024rdA()
	{
		return ((IBattleActorCompOwner)m_owner)._0024qsC();
	}

	public void _0024RdA(Grid2D _1)
	{
		m_centerGridForSeveralAoeSkill = _1;
	}

	public void _0024sdA(Grid2D _1)
	{
		m_centerEfxGridForSeveralAoeSkill = _1;
	}

	public void _0024SdA(Grid2D _1)
	{
		m_lookAtTargetGrid = _1;
	}

	public void _0024tdA()
	{
		m_overrideDamageShareFlag = true;
	}

	protected virtual int _0024PSC()
	{
		return m_skillPipeTargetList.Count;
	}

	public bool _0024TdA()
	{
		if (m_overrideDamageShareFlag)
		{
			return m_overrideDamageShareFlag;
		}
		return _0024fCA(SkillFlag.SkillFlag_DamageShare);
	}

	public bool _0024udA()
	{
		return m_conf.IsCastOnDead;
	}

	public void _0024UdA(IActorSkillProxy _1)
	{
		m_skillProxy = _1;
	}

	public void _0024vdA(int _1)
	{
		m_specialSkillFlag |= SpecialSkillFlag.TempSkill;
		m_remainUseCount = _1;
	}

	public bool _0024VdA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.TempSkill) > (SpecialSkillFlag)0;
	}

	public int _0024wdA()
	{
		if (_0024VdA())
		{
			return m_remainUseCount;
		}
		return -1;
	}

	public void _0024WdA()
	{
		if (_0024VdA() && m_remainUseCount > 0)
		{
			m_remainUseCount--;
		}
	}

	public void _0024xdA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ReinforceSkill;
	}

	public bool _0024XdA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ReinforceSkill) > (SpecialSkillFlag)0;
	}

	public bool _0024ydA(int _1)
	{
		if (_1 > 0)
		{
			return (int)((uint)m_specialSkillFlag & (uint)_1) > 0;
		}
		return false;
	}

	public virtual int _0024qSC()
	{
		return 0;
	}

	public void _0024YdA()
	{
		if (_0024rdA()._0024Udd().CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024AO = true;
		}
	}

	public bool _0024zdA()
	{
		return _0024AO;
	}

	public void _0024ZdA(ActorSkillBase _1)
	{
		if (m_skillSign.HasValue && _0024BSC() && _0024cSC() == _1._0024cSC())
		{
			_1._0024gdA(m_skillSign);
		}
	}

	public virtual bool _0024QSC(BattleActorBase _1)
	{
		if (!_0024XdA())
		{
			return false;
		}
		if (_1._0024GFC()._0024wiA(_0024XsC()))
		{
			return false;
		}
		m_env = ((IBattleActorCharCompOwner)_1)._0024usC();
		if (m_env != null)
		{
			m_owner = m_env._0024AuC();
			m_charOwner = m_env._0024auC();
			_0024reA();
		}
		return true;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024lnC()
	{
		return m_conf.BufIds;
	}

	protected void _0024aDA(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		BattleBase battleBase = (BattleBase)((IBattleActorCompOwner)m_charOwner)._0024qsC();
		bool obj = false;
		if (_0024JSC(_1, _1, _1))
		{
			_0024neA();
			_0024tSC();
			if (_0024DCA())
			{
				_0024lDA();
				m_owner._0024kgC().CurStage = BattleActionStage.BeforeCastSkill;
				_0024RSC();
			}
			m_owner._0024kgC().CurSkill = this;
			ContextState contextState = m_owner._0024kgC()._0024qyA();
			contextState.TriggeredSkill = this;
			_0024PDA();
			if (_0024DCA())
			{
				bool _2 = false;
				int _3 = 0;
				_0024TSC(ref _2, ref _3);
				_0024BDA(1);
				_0024hDA();
				_0024tDA();
				if (m_conf.TriggerBuf4SelfBeforeCastSkill > 0)
				{
					m_charOwner._0024EGC(m_conf.TriggerBuf4SelfBeforeCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024qDA();
				_0024PDA();
				_0024SDA();
				_0024rSC();
				m_processSkillHead.m_isTriggerCooperateDefend = _2;
				if (_2)
				{
					m_processSkillHead.m_cooperateDefenderId = m_cooperateDefender._0024AFC();
					m_processSkillHead.m_cooperateDefendBufId = _3;
				}
				_0024VDA(_1: true);
				_0024BDA(2);
			}
			else
			{
				_0024SDA();
				bool flag = true;
				if (m_skillProxy != null && m_skillProxy._0024TTC())
				{
					if (m_skillPipeTargetList != null && m_skillPipeTargetList.Count > 0)
					{
						Grid2D grid2D = m_skillPipeTargetList.get_Item(0)._0024lFC();
						Grid2D grid2D2 = ((m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024DH() : Grid2D.Null);
						m_processSkillHead = m_owner._0024dab(m_owner, _0024ADA(), grid2D, grid2D2, m_skillPipeTargetList.get_Item(0)._0024AFC(), _1: true);
						flag = false;
					}
					else
					{
						m_skillProxy._0024tTC(_1: false);
					}
				}
				if (flag)
				{
					m_owner._0024eab(m_owner, _0024ADA(), m_srcBufId);
				}
			}
			if (1 != 0)
			{
				if (_0024AO)
				{
					if (m_processSkillHead != null)
					{
						m_processSkillHead.m_isBreak = true;
					}
				}
				else if ((m_conf.IsCastOnDead || !m_owner._0024MFC()) && (!_0024TDA() || !_0024DCA()))
				{
					_0024FSC(_1, _1: false, _1);
				}
			}
			if (_0024DCA())
			{
				m_owner._0024kgC().CurStage = BattleActionStage.AfterCastSkill;
			}
			_0024DDA();
			m_owner._0024Cab();
			if (_0024DCA())
			{
				m_owner._0024Dab(m_owner);
				_0024uDA();
				_0024vSC();
				if (m_conf.TriggerBuf4SelfAfterCastSkill > 0)
				{
					m_charOwner._0024EGC(m_conf.TriggerBuf4SelfAfterCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024VDA(_1: false);
				m_owner._0024kgC().ActiveSkillAttackInfo = _0024rDA();
			}
			else
			{
				_0024uDA();
				if (m_skillProxy != null && m_skillProxy._0024TTC())
				{
					m_owner._0024Dab(m_owner);
				}
				else
				{
					m_owner._0024Eab(_0024ADA(), m_srcBufId);
				}
			}
			contextState.CurAttackInfo = _0024rDA();
			_0024FDA();
			_0024gDA();
			_0024PDA();
			_0024leA();
			if (_0024DCA())
			{
				_0024WDA();
				_0024deA();
				_0024eeA();
				_0024wSC(_1: false);
				m_env._0024gQC()._0024Kfd();
				_0024UDA();
				_0024wDA();
				_0024xDA();
				_0024YSC();
				bool flag2 = _0024yDA();
				if (!flag2)
				{
					_0024XDA(flag2);
				}
				_0024WSC();
				_0024xSC();
				_0024XSC();
				_0024FDA();
				_0024gDA(_1: true);
				m_owner._0024kgC().ActorPropSnapShot._0024vyA();
				_0024feA();
			}
			else
			{
				_0024zDA();
				_0024FDA();
				_0024gDA(_1: true);
			}
			_0024eDA();
			if (_0024DCA())
			{
				_0024YDA();
			}
			_0024zSC();
			_0024CDA();
			_0024sSC(_1);
			FightCtx fightCtx = m_owner._0024kgC();
			if (fightCtx.ActionInitiatorActiveSkill == null || (fightCtx.ActionInitiatorActiveSkill == fightCtx.ActiveSkill && fightCtx.ActionInitiatorActiveSkill == this) || !fightCtx._0024QyA(fightCtx.ActionInitiatorActiveSkill._0024XsC()))
			{
				m_env._0024gQC()._0024zDd();
			}
			obj = true;
		}
		_0024kSC();
		m_owner._0024kgC().CurSkill = null;
		_1?.Invoke(obj);
		if (_0024aO != null)
		{
			_0024aO();
		}
		battleBase?._0024XXA($"Actor:{m_charOwner._0024AFC()}({m_charOwner._0024MIC()}) cast skill {_0024XsC()} end");
	}

	private int _0024ADA()
	{
		if (m_skillProxy != null)
		{
			return m_skillProxy._0024sTC();
		}
		return _0024XsC();
	}

	protected bool _0024bDA(BattleGrid _1)
	{
		return _0024MEA(_1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter);
	}

	protected virtual void _0024rSC()
	{
		BattleGrid battleGrid = ((!_0024pCA() && m_skillPipeSelectGrid._0024kH()) ? m_skillPipeSelectGrid._0024KH() : m_skillPipeSelectGrid);
		Grid2D grid2D = ((m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024DH() : Grid2D.Null);
		int num = battleGrid._0024JH()?._0024AFC() ?? 0;
		m_processSkillHead = m_owner._0024dab(m_owner, _0024XsC(), battleGrid._0024DH(), grid2D, num);
	}

	protected void _0024BDA(int _1)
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
				battleActorPropSnapshot.m_actorId = skillPipeTarget._0024AFC();
				battleActorPropSnapshot.m_actorSign = skillPipeTarget._0024cFC();
				ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024QIC();
				Fix64 value = actorSkillNormalAttackBase?._0024kdA() ?? battleActorChar.GetAttack();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, value));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, battleActorChar._0024SfC()));
				Fix64 value2 = actorSkillNormalAttackBase?._0024LdA() ?? battleActorChar.GetSpirit();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, value2));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, battleActorChar._0024TfC()));
				list.Add(battleActorPropSnapshot);
			}
		}
		if (!m_skillPipeTargetList.Contains(m_owner))
		{
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2 = new ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot();
			battleActorPropSnapshot2.m_actorId = m_owner._0024AFC();
			battleActorPropSnapshot2.m_actorSign = m_owner._0024cFC();
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, _0024kdA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, m_owner._0024SfC()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, _0024LdA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, m_owner._0024TfC()));
			list.Add(battleActorPropSnapshot2);
		}
		m_owner._0024oab(list, _1);
	}

	protected abstract void _0024RSC();

	protected void _0024cDA(BattleActorChar _1)
	{
		if (_1 != null)
		{
			int num = _1._0024AFC();
			ActorPropSnapShotInfoBeforeCaskSkill actorPropSnapShot = m_owner._0024kgC().ActorPropSnapShot;
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrAtt, _1.GetAttack());
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrMag, _1.GetSpirit());
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrPhyDef, _1._0024SfC());
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrMagDef, _1._0024TfC());
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrCurHp, new Fix64(_1.GetCurrHp()));
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrCurHpPercent, new Fix64(_1.GetHpPercent()));
			actorPropSnapShot._0024uyA(num, CompareAttribute.AttrCritical, _1._0024VfC());
		}
	}

	public void _0024CDA()
	{
		for (int i = 0; i < m_skillPipePosChangeList.Count; i++)
		{
			BattleActorBase battleActorBase = m_skillPipePosChangeList.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024qsC()._0024tEd(battleActorBase._0024lFC())?._0024IH(battleActorBase, _1: false);
		}
		m_skillPipePosChangeList.Clear();
		m_skillPipeCanHandlePosChange = false;
	}

	public bool _0024dDA()
	{
		return m_skillPipeCanHandlePosChange;
	}

	protected void _0024DDA()
	{
	}

	protected void _0024eDA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			IBattleActorCompBasicCtx battleActorCompBasicCtx = ((IBattleActorCharCompOwner)skillPipeAffectTarget)._0024rsC();
			BattleActorBase battleActorBase = battleActorCompBasicCtx._0024ROC();
			DamageSourceInfo damageSourceInfo = battleActorCompBasicCtx._0024sOC();
			switch (skillPipeAffectTarget._0024pi(battleActorBase, damageSourceInfo, _1: false))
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
			BattleActorBase battleActorBase2 = list.get_Item(i);
			BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)battleActorBase2)._0024rsC()._0024ROC() as BattleActorChar;
			int num = 0;
			int num2 = 0;
			if (battleActorChar != null)
			{
				num = battleActorChar._0024AFC();
				num2 = battleActorChar._0024oIC();
			}
			battleActorBase2._0024SZA(battleActorBase2, DeadType.DeadType_Normal, _1: true, 0, 0, num, num2);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			BattleActorBase battleActorBase3 = list2.get_Item(j);
			BattleActorChar battleActorChar2 = ((IBattleActorCharCompOwner)battleActorBase3)._0024rsC()._0024ROC() as BattleActorChar;
			int num3 = 0;
			int num4 = 0;
			if (battleActorChar2 != null)
			{
				num3 = battleActorChar2._0024AFC();
				num4 = battleActorChar2._0024oIC();
			}
			battleActorBase3._0024SZA(battleActorBase3, DeadType.DeadType_Normal, _1: true, 0, 0, num3, num4);
		}
		m_env._0024gQC()._0024Cab();
	}

	protected virtual void _0024sSC(BattleGrid _1)
	{
		bool flag = false;
		if (m_conf.CanTriggerSelectFacilitie)
		{
			flag = true;
			BattleActorBase battleActorBase = null;
			if (m_conf.CanSelectFacilitie)
			{
				battleActorBase = _1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
			}
			foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond)
			{
				if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie)
				{
					battleActorBase = _1._0024oH();
				}
			}
			if (battleActorBase is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie)
			{
				battleActorFacilitie.CurrentState._0024RcA(null, _1: true);
			}
		}
		if (m_conf.GroundBufID > 0)
		{
			flag = true;
			BattleActorBase _2 = null;
			m_owner._0024Cab();
			int _3;
			if (m_conf.GroundBufGenerateRule)
			{
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
				{
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
					if (m_env._0024gQC()._0024Efd(m_conf.GroundBufID, (int)m_owner._0024gFC(), m_owner._0024FFC(), skillPipeTarget._0024lFC().m_x, skillPipeTarget._0024lFC().m_y, 0, out _2, out _3, m_owner))
					{
						(_2 as BattleActorGroundBuf)._0024dcA(m_owner._0024AFC());
						m_owner._0024mab(m_owner, _2, 0, 0, m_owner._0024lFC());
					}
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			else
			{
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
				{
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
					BattleGrid battleGrid = skillPipeGrid;
					if (m_env._0024gQC()._0024Efd(m_conf.GroundBufID, (int)m_owner._0024gFC(), m_owner._0024FFC(), battleGrid._0024DH().m_x, battleGrid._0024DH().m_y, 0, out _2, out _3, m_owner))
					{
						(_2 as BattleActorGroundBuf)._0024dcA(m_owner._0024AFC());
						m_owner._0024mab(m_owner, _2);
					}
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			m_owner._0024Cab();
		}
		if (m_conf.GroundBufConvert > 0)
		{
			flag = true;
			ConfigDataGroundBufConvertRule configDataGroundBufConvertRule = ConfigDataLoader.Instance.GetConfigDataGroundBufConvertRule(m_conf.GroundBufConvert);
			if (configDataGroundBufConvertRule != null)
			{
				if (m_conf.GroundBufGenerateRule)
				{
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
					{
						Grid2D grid2D = skillPipeTarget2._0024lFC();
						BattleGrid battleGrid2 = m_env._0024gQC()._0024tEd(grid2D);
						_0024fDA(battleGrid2, configDataGroundBufConvertRule);
					}
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
				else
				{
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleGrid skillPipeGrid2 in m_skillPipeGridList)
					{
						m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
						BattleGrid battleGrid3 = skillPipeGrid2;
						_0024fDA(battleGrid3, configDataGroundBufConvertRule);
						m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
					}
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
			}
		}
		if (m_conf.FacilitieID > 0)
		{
			flag = true;
			BattleActorBase _4 = null;
			m_owner._0024Cab();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			foreach (BattleGrid skillPipeGrid3 in m_skillPipeGridList)
			{
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleGrid battleGrid4 = skillPipeGrid3;
				if (m_env._0024gQC()._0024efd(m_conf.FacilitieID, 0, 10000, 7, m_owner._0024FFC(), battleGrid4._0024DH().m_x, battleGrid4._0024DH().m_y, 0, out _4, out var _, battleActorChar))
				{
					(_4 as BattleActorFacilitie)._0024OBA(battleActorChar);
					m_owner._0024mab(m_owner, _4, 0, 0, m_owner._0024lFC());
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024Cab();
		}
		if (m_conf.WeatherBufID > 0)
		{
			flag = true;
			_0024EDA(m_conf.WeatherBufID);
		}
		if (flag)
		{
			m_env._0024gQC()._0024Lfd();
		}
	}

	private void _0024EDA(int _1)
	{
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(_1);
		if (configDataWeatherBufInfo == null)
		{
			return;
		}
		m_owner._0024Cab();
		if (configDataWeatherBufInfo.ElapseTurn == 0 || _1 == 999)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_charOwner)._0024qsC();
			BattleActorWeatherBuf battleActorWeatherBuf = battleActorEnv._0024Vdd();
			if (battleActorWeatherBuf != null)
			{
				battleActorWeatherBuf._0024OjC();
				battleActorWeatherBuf._0024Pab(battleActorWeatherBuf, false);
				battleActorWeatherBuf._0024icA();
				battleActorEnv._0024ked();
			}
		}
		else
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024gQC()._0024Ffd(m_owner, _1, (int)m_owner._0024gFC(), m_owner._0024FFC(), m_owner._0024lFC().m_x, m_owner._0024lFC().m_y, 0, out var _2, out var _) && _2 is BattleActorWeatherBuf)
			{
				m_owner._0024mab(m_owner, _2);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024Cab();
		}
	}

	private void _0024fDA(BattleGrid _1, ConfigDataGroundBufConvertRule _1)
	{
		if (_1 == null)
		{
			return;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024OH();
		if (battleActorGroundBuf == null || _1.NewGroundBuf.Count == 0 || !_1.OldGroundBuf.Contains(battleActorGroundBuf.Config.ID))
		{
			return;
		}
		_0024gO.Clear();
		for (int i = 0; i < _1.NewGroundBuf.Count; i++)
		{
			if (_1.NewGroundBuf.get_Item(i) != battleActorGroundBuf.Config.ID)
			{
				_0024gO.Add(_1.NewGroundBuf.get_Item(i));
			}
		}
		if (_0024gO.Count != 0)
		{
			BattleActorBase _2 = null;
			int index = m_env._0024gQC()._0024Pfd(_0024gO.Count);
			battleActorGroundBuf._0024OjC();
			battleActorGroundBuf._0024Pab(battleActorGroundBuf, false);
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024gQC()._0024Efd(_0024gO.get_Item(index), (int)m_owner._0024gFC(), m_owner._0024FFC(), _1._0024DH().m_x, _1._0024DH().m_y, 0, out _2, out var _, m_owner))
			{
				battleActorGroundBuf = _2 as BattleActorGroundBuf;
				battleActorGroundBuf._0024dcA(m_owner._0024AFC());
				m_owner._0024mab(m_owner, _2, 0, 0, m_owner._0024lFC());
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	public void _0024FDA()
	{
		m_skillPipeAffectTargetList.Clear();
		m_skillPipeAffectTargetList.AddRange(m_skillPipeTargetList);
		if (!m_skillPipeAffectTargetList.Contains(m_owner))
		{
			m_skillPipeAffectTargetList.Add(m_owner);
		}
		FightCtx fightCtx = m_owner._0024kgC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024wyA())
			{
				if (item != null && !m_skillPipeAffectTargetList.Contains(item.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item.m_destActor);
				}
			}
		}
		if (_0024TCA())
		{
			return;
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024wyA())
			{
				if (item2 != null && !m_skillPipeAffectTargetList.Contains(item2.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item2.m_destActor);
				}
			}
		}
	}

	protected void _0024gDA(bool _1 = false)
	{
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			skillPipeAffectTarget._0024oi(_1);
		}
	}

	public virtual void _0024SSC(BattleGrid _1, IEnumerable<BattleActorBase> _1 = null)
	{
		if (m_conf.CanBeATrigerSrc)
		{
			DebugUtility._0024rdb("InnerSkill CantBeATriggerSrc skillId:" + _0024XsC());
		}
		else
		{
			_0024aDA(_1, null, _1, null, true);
		}
	}

	protected virtual bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		_0024kSC(_1: true);
		if (_1 != null)
		{
			foreach (BattleActorBase item in _1)
			{
				if (!item._0024WGC(m_owner))
				{
					m_skillPipeTargetList.Add(item);
				}
			}
		}
		if (_1 != null)
		{
			m_skillPipeSelectGrid = _1;
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024JH();
		}
		if (_1 != null)
		{
			m_skillPipeSelectGrid2 = _1;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024JH();
		}
		m_processSkillHead = null;
		m_skillPipeCanHandlePosChange = true;
		return true;
	}

	protected virtual void _0024GDA(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		foreach (BattleGrid item in _1)
		{
			BattleActorBase battleActorBase = item._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
			if (battleActorBase != null && !battleActorBase._0024WGC(m_owner) && _0024NEA(battleActorBase._0024SFC(), m_conf.CastTargetFilterType) && !_1.Contains(battleActorBase))
			{
				_1.Add(battleActorBase);
			}
		}
		if (m_skillPipeSelectGrid != null && m_skillPipeSelectGrid != m_owner._0024SFC())
		{
			int num = _1.FindIndex((BattleActorBase battleActorBase2) => battleActorBase2._0024SFC() == m_skillPipeSelectGrid);
			if (num > 0)
			{
				BattleActorBase value = _1.get_Item(num);
				_1.set_Item(num, _1.get_Item(0));
				_1.set_Item(0, value);
			}
		}
	}

	protected virtual void _0024tSC()
	{
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Clear();
			m_skillPipeExtraLogicGridList.Clear();
			foreach (BattleGridInfo4Attack item in _0024HSC(m_skillPipeSelectGrid, _1: false, _1: false, m_skillPipeSelectGrid2))
			{
				m_skillPipeGridList.Add(item.m_battleGrid);
				if (item.m_extraLogic)
				{
					m_skillPipeExtraLogicGridList.Add(item.m_battleGrid);
				}
			}
			_0024GDA(m_skillPipeGridList, m_skillPipeTargetList);
			if (m_conf.SkillTargetMax > 0 && m_skillPipeTargetList.Count > m_conf.SkillTargetMax)
			{
				int num = m_skillPipeTargetList.Count - m_conf.SkillTargetMax;
				for (int i = 0; i < num || m_skillPipeTargetList.Count == 0; i++)
				{
					int index = m_env._0024gQC()._0024Pfd(m_skillPipeTargetList.Count);
					m_skillPipeTargetList.RemoveAt(index);
				}
			}
			_0024GDA(m_skillPipeExtraLogicGridList, m_skillPipeExtraLogicTargetList);
		}
		else
		{
			m_skillPipeTargetList.RemoveAll((BattleActorBase battleActorBase) => !_0024NEA(battleActorBase._0024SFC(), m_conf.CastTargetFilterType));
		}
		_0024iDA();
		_0024IDA();
	}

	protected void _0024hDA()
	{
		if (!_0024DCA())
		{
			return;
		}
		if (_0024VCA())
		{
			m_owner._0024cgC(BattleActorAttackState.BattleActorAttackState_Attack);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				skillPipeTarget._0024cgC(BattleActorAttackState.BattleActorAttackState_BeAttack);
			}
		}
	}

	protected void _0024HDA()
	{
		m_owner._0024cgC(BattleActorAttackState.BattleActorAttackState_Invalid);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024cgC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024cgC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
	}

	protected void _0024iDA()
	{
		m_owner._0024dgC(_1: true);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024dgC(_1: true);
		}
	}

	protected void _0024IDA()
	{
		m_skillPipeTargetGridList.Clear();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				m_skillPipeTargetGridList.Add(skillPipeTarget._0024SFC());
			}
		}
	}

	public bool _0024jDA(BattleGrid _1)
	{
		return m_skillPipeTargetGridList.Contains(_1);
	}

	protected void _0024JDA()
	{
		m_owner._0024dgC(_1: false);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024dgC(_1: false);
		}
	}

	protected void _0024kDA(BattleActorBase _1, BattleActorBase _1, ActorSkillBase _1)
	{
		_1._0024igC(_1, _1);
		_1._0024IgC(_1, _1);
	}

	protected void _0024KDA(BattleActorBase _1, BattleActorBase _1)
	{
		_1._0024jgC();
		_1._0024JgC();
	}

	private void _0024lDA()
	{
		m_owner._0024Cab();
		m_processSkillPipeLineBegin = m_owner._0024fab(m_owner);
	}

	protected virtual void _0024TSC(ref bool _1, ref int _1)
	{
		if (!_0024fCA(SkillFlag.SkillFlag_ProtectIgnore) && m_skillPipeTargetList.Count != 0 && m_skillPipeTargetList.get_Item(0) is BattleActorChar battleActorChar)
		{
			BattleActorChar battleActorChar2 = battleActorChar._0024XIC(m_charOwner, this, out var _2);
			if (battleActorChar2 != null)
			{
				_1 = true;
				m_cooperateDefender = battleActorChar2;
				m_cooperateDefenderTarget = battleActorChar;
				m_skillPipeTargetList.get_Item(0)._0024dgC(_1: false);
				m_skillPipeTargetList.set_Item(0, (BattleActorBase)battleActorChar2);
				m_skillPipeTargetList.get_Item(0)._0024dgC(_1: true);
				_0024cDA(battleActorChar2);
				_2._0024tkC();
				m_owner._0024kiC(new CooperateDefendEventInfo
				{
					m_defender = battleActorChar2,
					m_defendTarget = battleActorChar,
					m_srcAttackActor = m_charOwner
				});
				battleActorChar2._0024sFC(new LogicEventCooperateDefend(battleActorChar2));
				_1 = _2._0024wK();
				m_owner._0024Cab();
			}
		}
	}

	public BattleActorChar _0024LDA()
	{
		return m_cooperateDefenderTarget;
	}

	public BattleActorChar _0024mDA()
	{
		return m_cooperateDefender;
	}

	public bool _0024MDA()
	{
		return _0024qCA(SkillGroup.SkillGroup_Show);
	}

	protected bool _0024nDA()
	{
		if (!_0024MDA())
		{
			return false;
		}
		m_cooperateAttacker = m_charOwner._0024wIC((BattleActorChar)_0024meA());
		if (m_cooperateAttacker == null)
		{
			return false;
		}
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_cooperateAttacker._0024ugC(CooperateAttackBufFuncTypes))
		{
			if (item == null)
			{
				continue;
			}
			if (item.ToTarget)
			{
				BattleActorBase battleActorBase = _0024meA();
				if (battleActorBase != null)
				{
					BattleGrid battleGrid = ((battleActorBase != m_cooperateDefender) ? battleActorBase._0024SFC() : m_cooperateDefenderTarget._0024SFC());
					if (item._0024Xm(battleGrid))
					{
						actorBufCooperateAttack = item;
						break;
					}
				}
			}
			else if (item._0024Xm(m_charOwner._0024SFC()))
			{
				actorBufCooperateAttack = item;
				break;
			}
		}
		if (actorBufCooperateAttack == null)
		{
			DebugUtility._0024Qdb("ActorSkillBase::CastSkillPipeLineDealWithFindCooperateAttacker find cooperateAttacker, but preferredCooperateBuf is null");
			return false;
		}
		if (m_cooperateAttacker != null)
		{
			m_env._0024gQC()._0024jfd(m_cooperateAttacker);
		}
		m_cooperateBufAttack = actorBufCooperateAttack;
		m_isCooperateAttackBefore = actorBufCooperateAttack._0024Wm();
		m_isCooperateAttackAfter = actorBufCooperateAttack._0024xm();
		return true;
	}

	protected void _0024NDA(bool _1)
	{
		bool flag = (_1 && m_isCooperateAttackBefore) || (!_1 && m_isCooperateAttackAfter);
		if ((m_cooperateAttacker != null && m_cooperateBufAttack != null) & flag)
		{
			m_owner._0024kgC().CooperateAttackStage = CooperateAttackStage.CooperateAttackStart;
			ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack actorSkillCooperateAttack = new ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack((ActorSkillNonNormalAttackBase)m_cooperateAttacker._0024VhC(m_cooperateBufAttack.SkillId));
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!m_cooperateBufAttack.ToTarget) ? m_charOwner : _0024LeA());
			m_owner._0024Cab();
			List<int> list = null;
			if (_1)
			{
				list = new List<int> { 1 };
			}
			ActionProcessAttackBase actionProcessAttackBase = actorSkillCooperateAttack._0024kFA(battleActorChar, list);
			AttackInfo attackInfo = actorSkillCooperateAttack._0024KFA();
			if (attackInfo != null)
			{
				_0024sDA(attackInfo);
			}
			m_owner._0024Cab();
			ActionProcessAttackBase actionProcessAttackBase2 = actionProcessAttackBase;
			if (actionProcessAttackBase2 != null)
			{
				actionProcessAttackBase2.m_skillId = m_cooperateBufAttack.SkillId;
				actionProcessAttackBase2.m_changeedSign = _0024ODA();
				actionProcessAttackBase2._0024mZA(battleActorChar._0024AFC());
			}
			m_processSkillHead.m_isTriggerCooperateAttack = true;
			m_owner._0024KiC(new CooperateAttackEventInfo
			{
				m_srcActor = m_charOwner,
				m_cooperateAttacker = m_cooperateAttacker,
				m_attackTarget = battleActorChar
			});
			m_cooperateBufAttack._0024tkC();
			_0024BDA(3);
			m_cooperateAttacker._0024sFC(new LogicEventCooperateAttack(m_cooperateAttacker));
			m_owner._0024kgC().CooperateAttackStage = CooperateAttackStage.CooperateAttackEnd;
		}
	}

	protected void _0024oDA()
	{
		m_changeedSkillSign = _0024ODA();
	}

	private ActorSign? _0024ODA()
	{
		List<ActorBufBase> list = m_env._0024XTC(BufFuncType.BufFuncType_SkillSignChange);
		if (list.Count == 0)
		{
			return null;
		}
		return ((ActorBufSkillSignChange)list.get_Item(0))?.ChangedSign;
	}

	protected void _0024pDA()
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
		foreach (ActorBufSkillSignChange item in m_charOwner._0024RgC<ActorBufSkillSignChange>(BufFuncType.BufFuncType_SkillSignChange))
		{
			if (!item._0024Es())
			{
				m_charOwner._0024fGC(item);
			}
		}
	}

	protected void _0024PDA()
	{
		m_owner._0024lgC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024lgC();
		}
	}

	protected void _0024qDA()
	{
		m_owner._0024kgC().CurStage = BattleActionStage.BeforeCastSkill;
		((BattleActorChar)m_owner)._0024MJC()._0024FrC(BattleStageType.BattleStageType_BeforeCastSkill, _1: true, 1, m_owner);
		_0024QDA(m_charOwner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024QDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024MJC()._0024FrC(BattleStageType.BattleStageType_BeforeCastSkill, _1: false, 1, m_owner);
			}
		}
	}

	private void _0024QDA(BattleActorBase _1)
	{
	}

	public AttackInfo _0024rDA()
	{
		return _0024FO;
	}

	protected void _0024RDA()
	{
		_0024FO = null;
	}

	protected void _0024sDA(AttackInfo _1)
	{
		_0024fO.Add(_1);
		_0024FO = _1;
	}

	public virtual IEnumerable<AttackInfo> _0024uSC()
	{
		return _0024fO;
	}

	protected void _0024SDA()
	{
		_0024qEA(_0024AeA(), _0024beA());
	}

	protected void _0024tDA()
	{
		_0024qEA(_0024ZDA(), _0024aeA());
	}

	private bool _0024TDA()
	{
		if (!m_owner._0024BGC(false, true))
		{
			return _0024aCA();
		}
		return true;
	}

	protected abstract void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null);

	protected virtual bool _0024USC()
	{
		return true;
	}

	protected void _0024uDA()
	{
		if (_0024fO.Count < 1)
		{
			return;
		}
		_0024FO = new AttackInfo();
		foreach (AttackInfo item in _0024fO)
		{
			_0024FO._0024xyA(item);
		}
		_0024FO.m_srcActor = m_charOwner;
		_0024FO.m_srcSkill = this;
	}

	protected virtual void _0024vSC()
	{
		_0024qEA(_0024BeA(), _0024ceA());
	}

	protected void _0024UDA()
	{
		_0024qEA(_0024CeA(), EnumerableEmptyRefs.EmptyListInts);
	}

	protected void _0024vDA(int _1)
	{
		if (m_charOwner != null && !m_charOwner._0024MFC() && _1 != 0)
		{
			m_charOwner._0024EGC(_1, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected void _0024VDA(bool _1)
	{
		if (m_conf.DisperseAhead != _1 || m_charOwner._0024MFC())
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
			skillPipeTarget._0024hGC(categories, disperseBufCount, _1: true, null, _1: false);
			num++;
			if (disperseTargetMax > 0 && num >= disperseTargetMax)
			{
				break;
			}
		}
	}

	protected void _0024wDA()
	{
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024tgC(BufFuncType.BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill);
			m_cooperateAttacker._0024tgC(BufFuncType.BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill);
		}
	}

	protected void _0024WDA()
	{
		((BattleActorChar)m_owner)._0024MJC()._0024GrC();
	}

	protected void _0024xDA()
	{
		((BattleActorChar)m_owner)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterCastSkill, _1: true, 1, m_owner);
		_0024QDA(m_owner);
		m_owner._0024hab();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024QDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterCastSkill, _1: false, 2, m_owner);
			}
		}
		m_owner._0024Hab();
		m_env._0024gQC()._0024Lfd();
		((BattleActorChar)m_owner)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterCastSkill, _1: true, 2, m_owner);
	}

	protected void _0024XDA(bool _1)
	{
		if (m_skillPipeSelectGrid == null)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024meA();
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
		foreach (BattleActorChar item in ((IBattleActorCharCompOwner)m_owner)._0024qsC()._0024qUC())
		{
			if (item == battleActorBase || item == battleActorBase2 || ((item == m_owner) & _1))
			{
				continue;
			}
			foreach (ActorBufBase item2 in item._0024ugC(_0024hO))
			{
				if (!(item2 is ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill))
				{
					continue;
				}
				if (item == m_owner && !actorBufDamageByTargetLocationAfterOtherCastSkill._0024glC())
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
			Grid2D ownerLocation = m_charOwner._0024lFC();
			list.Sort((ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill2, ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill3) =>
			{
				int num = Grid2D._0024afb(actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024lFC(), ownerLocation);
				int num2 = Grid2D._0024afb(actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024lFC(), ownerLocation);
				return (num == num2) ? (actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024AFC() - actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024AFC()) : (num - num2);
			});
		}
		using List<ActorBufDamageByTargetLocationAfterOtherCastSkill>.Enumerator enumerator3 = list.GetEnumerator();
		while (enumerator3.MoveNext() && !enumerator3.Current._0024CN(battleActorBase, battleActorBase2, m_charOwner))
		{
		}
	}

	protected bool _0024yDA()
	{
		bool flag = false;
		foreach (ActorBufTriggerGarrisonAttack item in m_owner._0024sgC<ActorBufTriggerGarrisonAttack>(BufFuncType.BufFuncType_TriggerGarrisonAttack))
		{
			if (item._0024tkC())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		foreach (ActorBufBase item2 in m_owner._0024ugC(_0024HO).ToList())
		{
			if (item2 is IActorBufTriggerBySkill actorBufTriggerBySkill && actorBufTriggerBySkill._0024HlC(this))
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024YDA()
	{
		((BattleActorChar)m_owner)._0024MJC()._0024hrC();
		_0024QDA(m_owner);
		m_owner._0024hab();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024QDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024MJC()._0024hrC();
			}
		}
		m_owner._0024Hab();
	}

	protected void _0024zDA()
	{
		((BattleActorChar)m_owner)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterSkill, _1: true, 1, m_owner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				((BattleActorChar)skillPipeTarget)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterSkill, _1: false, 2, m_owner);
			}
		}
		((BattleActorChar)m_owner)._0024MJC()._0024FrC(BattleStageType.BattleStageType_AfterSkill, _1: true, 2, m_owner);
	}

	protected IEnumerable<int> _0024ZDA()
	{
		return _0024bO;
	}

	protected IEnumerable<int> _0024aeA()
	{
		return _0024BO;
	}

	protected IEnumerable<int> _0024AeA()
	{
		return _0024cO;
	}

	protected IEnumerable<int> _0024beA()
	{
		return _0024CO;
	}

	protected IEnumerable<int> _0024BeA()
	{
		return _0024dO;
	}

	protected IEnumerable<int> _0024ceA()
	{
		return _0024DO;
	}

	protected IEnumerable<int> _0024CeA()
	{
		return _0024eO;
	}

	protected virtual void _0024VSC()
	{
	}

	protected void _0024deA()
	{
		if (m_owner._0024MFC())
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
			BattlePassiveMoveHelper._0024QCb(m_env._0024gQC(), m_charOwner, list4, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _1: true, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				if (!((BattleActorChar)skillPipeTarget2)._0024lIC() || skillPipeTarget2._0024MFC())
				{
					continue;
				}
				Grid2D? grid2D2 = _0024HeA(m_env, this, m_charOwner, skillPipeTarget2 as BattleActorChar);
				if (grid2D2.HasValue)
				{
					ActionProcess actionProcess = m_owner._0024Aab(skillPipeTarget2, grid2D2.Value, _1: false, 0, 0);
					m_owner._0024IiC(skillPipeTarget2 as BattleActorChar);
					if (actionProcess != null && m_processSkillPipeLineBegin != null)
					{
						m_processSkillPipeLineBegin.m_passiveMoveProcessIdList.Add(actionProcess.m_id);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RandomShift:
			BattlePassiveMoveHelper._0024aCb(m_env._0024gQC(), m_skillPipeSelectGrid, m_owner._0024LFC(), m_skillPipeTargetList, m_conf.PassiveMoveValue, 0, 0, m_owner);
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
			BattlePassiveMoveHelper._0024VCb(_0024yeA()._0024DH(), list2, out var , out var _2, out var _3, out var _4);
			BattlePassiveMoveHelper._0024RCb(m_env._0024gQC(), m_charOwner, , PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024yeA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024RCb(m_env._0024gQC(), m_charOwner, _2, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024yeA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024RCb(m_env._0024gQC(), m_charOwner, _3, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024yeA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024RCb(m_env._0024gQC(), m_charOwner, _4, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024yeA()._0024DH(), m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattlePassiveMoveHelper._0024rCb(m_env._0024gQC(), m_charOwner, list5, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattleDir battleDir2 = BattleDir.BattleDir_Up;
			if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushUpFromTargetPos)
			{
				battleDir2 = BattleDir.BattleDir_Up;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushDownFromTargetPos)
			{
				battleDir2 = BattleDir.BattleDir_Down;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushLeftFromTargetPos)
			{
				battleDir2 = BattleDir.BattleDir_Left;
			}
			else if (m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_PushRightFromTargetPos)
			{
				battleDir2 = BattleDir.BattleDir_Right;
			}
			BattlePassiveMoveHelper._0024sCb(m_env._0024gQC(), battleDir2, list6, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			if (m_charOwner._0024JIC() && m_charOwner is BattleActorFacilitie battleActorFacilitie)
			{
				Grid2D? grid2D = battleActorFacilitie._0024BcA();
				if (grid2D.HasValue)
				{
					BattleDir battleDir = GridUtility._0024Gf(grid2D.Value);
					BattlePassiveMoveHelper._0024sCb(m_env._0024gQC(), battleDir, list3, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattlePassiveMoveHelper._0024TCb(m_env._0024gQC(), m_charOwner, list, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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

	public void _0024DeA(int _1)
	{
		BattleActorBase owner = m_owner;
		if (_1 > 0)
		{
			Dictionary<int, int> skillMoveDistanceByActor = m_env._0024gQC()._0024Udd().SkillMoveDistanceByActor;
			int key = owner._0024AFC();
			skillMoveDistanceByActor.TryGetValue(key, out var value);
			skillMoveDistanceByActor.set_Item(key, value + _1);
		}
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in owner._0024sgC<ActorBufAttachBuf4SelfFromAccumulatedMovement>(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024ck(_1);
		}
	}

	protected void _0024eeA()
	{
		if (m_owner._0024MFC())
		{
			return;
		}
		BattleGrid battleGrid = null;
		switch (m_conf.PositiveMove)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
		{
			bool flag = m_conf.PassiveMove != PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2;
			BattlePassiveMoveHelper._0024WCb(m_env._0024gQC(), m_charOwner, this, _0024pCA(), flag);
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024Cdb(m_env._0024gQC(), m_charOwner, this);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!_0024pCA())
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024Efb(m_skillPipeSelectGrid._0024DH(), m_owner._0024lFC());
			int num = int.MaxValue;
			battleGrid = null;
			BattleGrid battleGrid2 = null;
			for (int i = 0; i < m_skillPipeGridList.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024Efb(m_skillPipeGridList.get_Item(i)._0024DH(), m_owner._0024lFC());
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
			Grid2D grid2D3 = Grid2D._0024Efb(battleGrid2._0024DH(), m_owner._0024lFC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid = m_env._0024ZTC(m_owner._0024lFC().m_x, m_owner._0024lFC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid = m_env._0024ZTC(m_owner._0024lFC().m_x, m_owner._0024lFC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid = m_env._0024ZTC(m_owner._0024lFC().m_x + grid2D3.m_x - 1, m_owner._0024lFC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid = m_env._0024ZTC(m_owner._0024lFC().m_x + grid2D3.m_x + 1, m_owner._0024lFC().m_y);
				}
			}
			if (battleGrid != null)
			{
				_0024DeA(Grid2D._0024afb(m_owner._0024lFC(), battleGrid._0024DH()));
				m_env._0024gQC()._0024fed(m_charOwner, battleGrid._0024DH());
				m_owner._0024XZA(m_owner, battleGrid._0024DH(), _1: true, 0, 0);
				m_owner._0024IiC(m_owner as BattleActorChar);
			}
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			battleGrid = m_skillPipeSelectGrid;
			if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter)
			{
				m_owner._0024Aab(m_owner, m_skillPipeSelectGrid._0024DH(), _1: true, 0, 0);
				m_env._0024gQC()._0024fed(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024DH());
				_0024IeA(m_owner);
				m_charOwner._0024IiC(m_owner as BattleActorChar);
				m_charOwner._0024jiC(m_owner._0024AFC());
			}
			break;
		case PositveMoveType.PositveMoveType_ReversePush:
			BattlePassiveMoveHelper._0024ddb(m_env._0024gQC(), m_charOwner, m_conf.PositiveMoveValue, this);
			break;
		case PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange:
			break;
		}
	}

	protected virtual void _0024wSC(bool _1)
	{
	}

	protected virtual void _0024WSC()
	{
		if (_0024mCA())
		{
			BattleActorChar battleActorChar = _0024LeA();
			if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar) || !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)) && battleActorChar != m_owner && !m_owner._0024MFC())
			{
				_0024ieA(battleActorChar);
				m_owner._0024IiC(battleActorChar);
				m_owner._0024IiC(m_charOwner);
			}
		}
	}

	protected virtual void _0024xSC()
	{
		if (m_charOwner._0024MFC() || m_charOwner._0024tFC() == m_charOwner._0024SFC() || m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		foreach (ActorBufTriggerable item in m_owner._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_GotoOrgPosition))
		{
			if (item._0024tkC())
			{
				Grid2D grid2D = m_charOwner._0024tFC()._0024DH();
				if (m_charOwner != null && !m_charOwner._0024MFC() && Grid2D._0024Bfb(m_charOwner._0024lFC(), grid2D))
				{
					m_env._0024gQC()._0024fed(m_charOwner, grid2D);
					m_env._0024gQC()._0024sZA(m_charOwner, grid2D);
					m_env._0024gQC()._0024Cab();
				}
				break;
			}
		}
	}

	protected virtual void _0024XSC()
	{
		if (m_charOwner._0024MFC())
		{
			return;
		}
		foreach (ActorBufTurnBackTime item in m_owner._0024sgC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024KU(_0024XsC());
		}
	}

	protected void _0024EeA()
	{
	}

	private void _0024feA()
	{
		m_owner._0024Fab(m_owner);
		m_owner._0024Cab();
	}

	protected virtual void _0024ySC(int _1, int _1)
	{
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024MFC())
		{
			charOwner._0024CGC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024CGC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
	}

	protected virtual void _0024YSC()
	{
		m_owner._0024Cab();
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024MFC())
		{
			charOwner._0024CGC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024CGC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		m_owner._0024Cab();
	}

	protected virtual void _0024zSC()
	{
		m_owner._0024Cab();
		_0024pDA();
		_0024FeA(m_charOwner);
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			_0024FeA(skillPipeTarget);
		}
		if (m_cooperateDefenderTarget != null)
		{
			_0024FeA(m_cooperateDefenderTarget, _1: false);
		}
		m_owner._0024Cab();
	}

	private void _0024FeA(BattleActorChar _1, bool _1 = true)
	{
		if (_1 == null || _1._0024MFC())
		{
			return;
		}
		if (_1)
		{
			_1._0024CGC(BufDetachPeriod.BufDetachPeriod_SkillEnd);
		}
		IBattleActorCompBufContainer battleActorCompBufContainer = ((IBattleActorCompOwner)_1)._0024TsC();
		List<ActorBufBase> list = null;
		foreach (ActorBufBase item in battleActorCompBufContainer._0024PgC())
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
			else if (item._0024Ol() && !_0024TCA())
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
			battleActorCompBufContainer._0024fGC(item2);
		}
	}

	public Grid2D? _0024geA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024hyA(_1, _1) && _1._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		Grid2D grid2D = m_owner._0024lFC();
		return BattlePassiveMoveHelper._0024NCb(m_env._0024gQC(), _1, grid2D);
	}

	public Grid2D? _0024GeA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (_1._0024lFC().m_x != _1._0024lFC().m_x && _1._0024lFC().m_y != _1._0024lFC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024lFC().m_x == _1._0024lFC().m_x)
		{
			BattleDir battleDir = ((_1._0024lFC().m_y <= _1._0024lFC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024lFC().m_x > _1._0024lFC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024lFC().m_x + j, _1._0024lFC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024lFC().m_x - j, _1._0024lFC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024SFC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024zTC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if ((battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC()) || !battleGrid._0024FH(_1))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024qsC()._0024Gfd(_1, list2);
			_1._0024uFC();
			_1._0024vFC();
			_1._0024UFC();
		}
		return result;
	}

	public Grid2D? _0024heA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (_1._0024lFC().m_x != _1._0024lFC().m_x && _1._0024lFC().m_y != _1._0024lFC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024lFC().m_x == _1._0024lFC().m_x)
		{
			BattleDir battleDir = ((_1._0024lFC().m_y <= _1._0024lFC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024lFC().m_x > _1._0024lFC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024lFC().m_x + j, _1._0024lFC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024lFC().m_x - j, _1._0024lFC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024SFC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024zTC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if ((battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC()) || !battleGrid._0024FH(_1))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024qsC()._0024Gfd(_1, list2);
			_1._0024uFC();
			_1._0024vFC();
			_1._0024UFC();
		}
		return result;
	}

	public Grid2D? _0024HeA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1)
	{
		Grid2D? grid2D = null;
		if (_1 == m_cooperateDefender)
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024lFC();
		switch (_1._0024GCA())
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024GeA(_1, _1, _1, _1, _1.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024heA(_1, _1, _1, _1, _1.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024geA(_1, _1, _1, _1);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024Bfb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				_0024IeA(_1);
			}
		}
		return grid2D;
	}

	public void _0024ieA(BattleActorChar _1)
	{
		BattleGrid battleGrid = m_charOwner._0024SFC();
		BattleGrid battleGrid2 = _1._0024SFC();
		if (!battleGrid._0024gH(_1._0024jI()) || !battleGrid2._0024gH(m_charOwner._0024jI()))
		{
			return;
		}
		bool flag = m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_Exchange;
		if (!flag)
		{
			foreach (ActorBufTriggerable item in m_owner._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition))
			{
				if (item._0024tkC())
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_env._0024gQC()._0024fed(m_charOwner, Grid2D.Null);
			m_env._0024gQC()._0024fed(_1, Grid2D.Null);
			m_env._0024gQC()._0024fed(m_charOwner, battleGrid2._0024DH());
			m_env._0024gQC()._0024fed(_1, battleGrid._0024DH());
			_0024IeA(_1);
			m_env._0024gQC()._0024sZA(m_charOwner, battleGrid2._0024DH());
			m_env._0024gQC()._0024sZA(_1, battleGrid._0024DH());
			m_env._0024gQC()._0024Cab();
		}
	}

	public void _0024IeA(BattleActorBase _1)
	{
		if (!m_skillPipePosChangeList.Contains(_1))
		{
			m_skillPipePosChangeList.Add(_1);
		}
	}

	public void _0024jeA(BattleActorBase _1)
	{
		if (!m_skillPipeReviveList.Contains(_1))
		{
			m_skillPipeReviveList.Add(_1);
		}
	}

	public IEnumerable<BattleActorBase> _0024JeA(bool _1)
	{
		if (!_1)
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

	protected virtual void _0024kSC(bool _1 = false)
	{
		_0024HDA();
		_0024JDA();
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
		_0024fO.Clear();
		_0024FO = null;
		if (_1)
		{
			_0024AO = false;
		}
		_0024hdA(0);
		_0024GO = null;
		m_skillPipeTargetGridList.Clear();
		m_skillPipeReviveList.Clear();
	}

	protected virtual bool _0024ZSC(BattleActorBase _1)
	{
		return true;
	}

	protected void _0024keA(AttackStage _1)
	{
		if (_0024DCA())
		{
			m_owner._0024kgC().AttackStage = _1;
		}
	}

	protected void _0024KeA()
	{
		if (_0024DCA())
		{
			m_owner._0024kgC().AttackStage = AttackStage.NormalAttackStage_None;
		}
	}

	protected void _0024leA()
	{
		int  = _0024ECA();
		if ( <= 0)
		{
			return;
		}
		foreach (ActorBufBanCDByBuffLevel item in m_owner._0024RgC<ActorBufBanCDByBuffLevel>(BufFuncType.BufFuncType_BanCDByBuffLevel))
		{
			item._0024qK(this, ref );
			if ( <= 0)
			{
				break;
			}
		}
		if ( > 0)
		{
			_0024cCA();
		}
		else
		{
			_0024YcA(_1: true);
		}
	}

	public BattleActorChar _0024LeA()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024lIC())
			{
				return skillPipeTarget;
			}
		}
		return null;
	}

	protected BattleActorBase _0024meA()
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return null;
		}
		return m_skillPipeTargetList.get_Item(0);
	}

	protected void _0024qEA(IEnumerable<int> _1, IEnumerable<int> _1, IEnumerable<BattleActorBase> _1 = null)
	{
		if (m_charOwner != null && !m_charOwner._0024MFC())
		{
			foreach (int item in _1)
			{
				if (item != 0)
				{
					m_charOwner._0024EGC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		if (m_charOwner != null && m_charOwner._0024MFC())
		{
			return;
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		foreach (int item2 in _1)
		{
			if (item2 == 0)
			{
				continue;
			}
			foreach (BattleActorBase item3 in _1 ?? m_skillPipeTargetList)
			{
				if (item3 is BattleActorChar battleActorChar && !battleActorChar._0024MFC())
				{
					battleActorChar._0024EGC(item2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
					m_owner._0024Oab(m_owner, ProcessType.ProcessType_BlockBar);
				}
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
	}

	protected virtual Grid2D _0024atC()
	{
		return Grid2D._0024Efb(_0024yeA()._0024DH(), m_owner._0024lFC());
	}

	protected void _0024neA()
	{
		if (_0024yeA() == null)
		{
			_0024GO = new Grid2D(0, 0);
			return;
		}
		Grid2D value = _0024atC();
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
		_0024GO = value;
	}

	public Grid2D? _0024NeA()
	{
		return _0024GO;
	}

	public BattleActorChar _0024oeA()
	{
		return m_cooperateAttacker;
	}

	public ActorBufCooperateAttack _0024OeA()
	{
		return m_cooperateBufAttack;
	}

	public ActorSkillBase _0024peA()
	{
		if (m_cooperateAttacker == null)
		{
			return null;
		}
		if (m_cooperateBufAttack == null)
		{
			return null;
		}
		return m_cooperateAttacker._0024VhC(m_cooperateBufAttack.SkillId);
	}

	public ActorSkillBase _0024PeA()
	{
		return m_damageByTargetSkill;
	}

	public void _0024qeA(ActorSkillBase _1)
	{
		m_damageByTargetSkill = _1;
	}

	protected void _0024QeA(ISkillEnv _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_OugiSkillTrigered);
		_1._0024DuC(logicEventDefault);
	}

	protected void _0024reA()
	{
		_0024ReA();
		_0024seA();
		_0024iO = m_env._0024PQC(this);
	}

	private void _0024ReA()
	{
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024Pw(properties.Id);
		}
	}

	private void _0024seA()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			int num = PropertiesCalculater._0024qw(properties.Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024AtC(int _1)
	{
		return (_0024dtC() & (uint)(1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AtC
		return this._0024AtC(_1);
	}

	protected virtual bool _0024btC(int _1)
	{
		return (_0024dtC() & (uint)(1 << _1)) != 0;
	}

	private bool _0024BtC(PropertiesId _1)
	{
		return _0024ctC(_1);
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BtC
		return this._0024BtC(_1);
	}

	protected virtual bool _0024ctC(PropertiesId _1)
	{
		if (m_conf.PropIdFlags == null)
		{
			return false;
		}
		return m_conf.PropIdFlags.Get((int)_1);
	}

	private int _0024CtC()
	{
		return _0024dtC();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CtC
		return this._0024CtC();
	}

	protected virtual int _0024dtC()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024DtC(PropertiesId _1, out Fix64 _1)
	{
		return _0024etC(_1, out _1);
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DtC
		return this._0024DtC(_1, out _1);
	}

	protected virtual bool _0024etC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024teA(_1, out _1))
		{
			return true;
		}
		int num = 0;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == _1)
			{
				num += properties.Value;
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024EtC(PropertiesId _1, out Fix64 _1)
	{
		return _0024ftC(_1, out _1);
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EtC
		return this._0024EtC(_1, out _1);
	}

	protected virtual bool _0024ftC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024teA(_1, out _1))
		{
			return true;
		}
		int num = int.MaxValue;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == _1)
			{
				num = Math.Min(properties.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024FtC(PropertiesId _1, out Fix64 _1)
	{
		return _0024gtC(_1, out _1);
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FtC
		return this._0024FtC(_1, out _1);
	}

	protected virtual bool _0024gtC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024teA(_1, out _1))
		{
			return true;
		}
		int num = int.MinValue;
		bool flag = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == _1)
			{
				num = Math.Max(properties.Value, num);
				flag = true;
			}
		}
		_1 = (flag ? new Fix64(num) : Fix64.Zero);
		return flag;
	}

	private bool _0024GtC(PropertiesId _1, out Fix64 _1)
	{
		return _0024htC(_1, out _1);
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GtC
		return this._0024GtC(_1, out _1);
	}

	protected virtual bool _0024htC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024teA(_1, out _1))
		{
			return true;
		}
		_1 = Fix64.One;
		bool result = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == _1)
			{
				_1 *= Fix64.One + new Fix64(properties.Value);
				result = true;
			}
		}
		return result;
	}

	private bool _0024HtC(PropertiesId _1, out Fix64 _1)
	{
		return _0024SeA(_1, out _1);
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HtC
		return this._0024HtC(_1, out _1);
	}

	protected bool _0024SeA(PropertiesId _1, out Fix64 _1)
	{
		if (_0024teA(_1, out _1))
		{
			return true;
		}
		_1 = Fix64.One;
		bool result = false;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			if (properties.Id == _1)
			{
				_1 *= Fix64.One - new Fix64(properties.Value);
				result = true;
			}
		}
		return result;
	}

	public bool _0024teA(PropertiesId _1, out Fix64 _1)
	{
		if (m_overridePropertyDictionary.TryGetValue(_1, out var value))
		{
			_1 = new Fix64(value);
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	public void _0024TeA(PropertiesId _1, int _1)
	{
		m_overridePropertyDictionary.set_Item(_1, _1);
	}

	private void _0024itC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $itC
		this._0024itC(_1);
	}

	private void _0024ItC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ItC
		this._0024ItC(_1);
	}

	protected Fix64 _0024ueA(PropertiesId _1)
	{
		return _0024iO._0024qFC(_1);
	}

	protected bool _0024UeA(PropertiesId _1)
	{
		return _0024iO._0024EnC(_1);
	}

	public void _0024fSC(ISkill _1)
	{
		if (!m_overridePropertyDictionary.Any() || !(_1 is ActorSkillBase actorSkillBase))
		{
			return;
		}
		foreach (KeyValuePair<PropertiesId, int> item in m_overridePropertyDictionary)
		{
			actorSkillBase._0024TeA(item.Key, item.Value);
		}
		m_overridePropertyDictionary.Clear();
	}

	public virtual List<BattleGridInfo4Select> _0024jtC(BattleGrid _1, bool _1 = false, bool _1 = true)
	{
		SkillFormType skillFormType = _0024dEA();
		BattleDir? battleDir = _0024PEA(null);
		ListUsePool<BattleGrid> listUsePool = _0024HEA(_1, skillFormType, battleDir);
		List<BattleGridInfo4Select> _2 = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		foreach (BattleGrid item in listUsePool)
		{
			if ((item._0024cH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024ieC() || m_charOwner._0024xI(item, battleCompMap)))
			{
				_2.Add(new BattleGridInfo4Select
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024if();
		if (_1 && skillFormType != SkillFormType.SkillFormType_Dir)
		{
			m_owner._0024mGC(ref _2, (BattleGrid battleGrid, BattleActorChar battleActorChar) =>
			{
				IBattleCompMap battleCompMap2 = ((IBattleCompOwner)_0024rdA())._0024QCd();
				if (battleGrid._0024cH() == GridType.GridType_Invalid && _0024dEA() != SkillFormType.SkillFormType_Dir)
				{
					return false;
				}
				return (!battleCompMap2._0024ieC() || battleActorChar._0024xI(battleGrid, battleCompMap2)) ? true : false;
			}, _1, _0024XsC());
		}
		_0024IEA(_2, _1);
		_0024weA(_2, _1);
		return _2;
	}

	private bool _0024veA(BattleGrid _1, BattleActorChar _1)
	{
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		if (_1._0024cH() == GridType.GridType_Invalid && _0024dEA() != SkillFormType.SkillFormType_Dir)
		{
			return false;
		}
		if (battleCompMap._0024ieC() && !_1._0024xI(_1, battleCompMap))
		{
			return false;
		}
		return true;
	}

	public List<BattleGridInfo4Select> _0024VeA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		BattleGrid battleGrid = _0024hSC(_1);
		SkillFormType skillFormType = _0024EEA();
		ListUsePool<BattleGrid> listUsePool = _0024HEA(battleGrid, skillFormType, null);
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		BattleActorChar battleActorChar = _1._0024JH();
		foreach (BattleGrid item2 in listUsePool)
		{
			if ((item2._0024cH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024ieC() || m_charOwner._0024xI(item2, battleCompMap)))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item2
				};
				if (item2 != _1 && _0024iSC(item2, battleActorChar, _1) && _0024JtC(item2, battleActorChar))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024if();
		_0024weA(list, _1);
		return list;
	}

	protected virtual bool _0024JtC(BattleGrid _1, BattleActorChar _1)
	{
		return true;
	}

	protected virtual BattleGrid _0024hSC(BattleGrid _1)
	{
		return _1;
	}

	private static void _0024weA(IList<BattleGridInfo4Select> _1, BattleGrid _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).m_battleGrid == _1)
			{
				BattleGridInfo4Select value = _1.get_Item(0);
				_1.set_Item(0, _1.get_Item(i));
				_1.set_Item(i, value);
				break;
			}
		}
	}

	public virtual bool _0024ktC()
	{
		return true;
	}

	protected virtual BattleDir _0024KtC(BattleGrid _1, BattleGrid _1)
	{
		return m_env._0024AuC()._0024mFC(_1._0024DH());
	}

	protected virtual BattleGrid _0024ltC(BattleGrid _1, BattleGrid _1)
	{
		if (_0024BEA())
		{
			return m_owner._0024SFC();
		}
		return _1;
	}

	public virtual List<BattleGridInfo4Attack> _0024HSC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		BattleDir value = _0024KtC(_1, _1);
		BattleGrid battleGrid = _0024ltC(_1, _1);
		SkillFormType skillFormType = (_1.HasValue ? _1.Value : _0024FEA(_1));
		ListUsePool<BattleGrid> listUsePool = _0024HEA(battleGrid, skillFormType, _0024PEA(value));
		if (listUsePool == null)
		{
			DebugUtility._0024rdb("InvalidEffectForm:" + _0024XsC());
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> _2 = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024cH() != GridType.GridType_Invalid || !_0024ktC())
			{
				_2.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024if();
		if (_1)
		{
			m_owner._0024mGC(ref _2, (BattleGrid battleGrid2, BattleActorChar battleActorChar) => (battleGrid2._0024cH() != GridType.GridType_Invalid || !_0024ktC()) ? true : false, _1, _0024XsC());
		}
		_0024jEA(_2);
		_0024NtC(_2, _1, _1);
		ListUsePool<BattleGrid> listUsePool2 = _0024iEA(battleGrid, _0024FEA(_1), value);
		if (listUsePool2 != null)
		{
			_0024JEA(_2, listUsePool2);
			listUsePool2._0024if();
		}
		_0024xeA(_2, _1);
		return _2;
	}

	public virtual List<BattleGridInfo4Attack> _0024LtC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null)
	{
		return EnumerableEmptyRefs.Empty4AttGridLst;
	}

	private bool _0024WeA(BattleGrid _1, BattleActorChar _1)
	{
		if (_1._0024cH() == GridType.GridType_Invalid && _0024ktC())
		{
			return false;
		}
		return true;
	}

	protected static void _0024xeA(IList<BattleGridInfo4Attack> _1, BattleGrid _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).m_battleGrid == _1)
			{
				BattleGridInfo4Attack value = _1.get_Item(0);
				_1.set_Item(0, _1.get_Item(i));
				_1.set_Item(i, value);
				break;
			}
		}
	}

	public virtual List<BattleActorChar> _0024mtC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleDir value = _0024KtC(_1, _1);
		BattleGrid battleGrid = _0024ltC(_1, _1);
		ListUsePool<BattleGrid> listUsePool = _0024HEA(battleGrid, _0024hEA(_1), _0024PEA(value));
		SkillCastTargetFilterType skillCastTargetFilterType = _0024OEA();
		foreach (BattleGrid item in listUsePool)
		{
			if (_0024oEA(item, skillCastTargetFilterType, out var _2))
			{
				if (_2 == null)
				{
					_2 = item._0024JH();
				}
				if (!list.Contains(_2))
				{
					list.Add(_2);
				}
			}
		}
		listUsePool._0024if();
		return new List<BattleActorChar>(list);
	}

	public virtual bool _0024MtC(BattleGrid _1, BattleGrid _1)
	{
		return _1 == _1;
	}

	public List<BattleActorBase> _0024XeA()
	{
		return m_skillPipeTargetList;
	}

	public BattleGrid _0024yeA()
	{
		return m_skillPipeSelectGrid;
	}

	public BattleGrid _0024YeA()
	{
		return m_skillPipeSelectGrid2;
	}

	public BattleActorChar _0024zeA()
	{
		return m_actorCharInSelectGrid;
	}

	public BattleActorChar _0024ZeA()
	{
		return m_actorCharInSelectGrid2;
	}

	public List<BattleGrid> _0024aEA()
	{
		return m_skillPipeGridList;
	}

	public List<BattleGrid> _0024AEA()
	{
		return m_skillPipeExtraLogicGridList;
	}

	public List<BattleActorBase> _0024bEA()
	{
		return m_skillPipeExtraLogicTargetList;
	}

	public bool _0024BEA()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by19 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line16by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line15by33 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine6by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine7by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides6by3)
		{
			return true;
		}
		return false;
	}

	protected SkillFormType _0024cEA()
	{
		return m_conf.GridSelectFormType;
	}

	public SkillFormType _0024CEA()
	{
		return m_conf.CastAreaFormType;
	}

	public SkillFormType _0024dEA()
	{
		int ;
		return _0024DEA(out );
	}

	public SkillFormType _0024DEA(out int _1)
	{
		return _0024eEA(_0024cEA(), out _1);
	}

	protected SkillFormType _0024eEA(SkillFormType _1, out int _1)
	{
		_1 = 0;
		if (_0024ACA())
		{
			return _1;
		}
		int num = (int)(long)_0024PdA();
		SkillFormType skillFormType;
		if (num == 0)
		{
			skillFormType = _1;
		}
		else
		{
			skillFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(_1, num);
			_1 = num;
		}
		int num2 = (int)(long)_0024QdA();
		if (num2 != 0)
		{
			skillFormType = SkillRangeInfoHelper.GetSkillSelectFormByFixedSelectRange(skillFormType, num2, ref _1);
		}
		return skillFormType;
	}

	public SkillFormType _0024EEA()
	{
		int ;
		return _0024eEA(_0024fEA(), out );
	}

	protected SkillFormType _0024fEA()
	{
		return m_conf.GridSelectFormType2;
	}

	public SkillFormType _0024FEA(BattleGrid _1)
	{
		int num = 0;
		if (!_0024ACA())
		{
			num = (int)(long)_0024qdA();
		}
		if (num == 0)
		{
			SkillFormType skillFormType = _0024CEA();
			return _0024gEA(skillFormType, _1);
		}
		return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(m_conf.CastAreaFormType, num);
	}

	private SkillFormType _0024gEA(SkillFormType _1, BattleGrid _1)
	{
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToFarWithSelect && _1 != null && _0024GEA(_1))
		{
			switch (Grid2D._0024afb(m_owner._0024SFC()._0024DH(), _1._0024DH()))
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
		return _1;
	}

	private static bool _0024GEA(SkillFormType _1)
	{
		if (_1 != SkillFormType.SkillFormType_Line1 && _1 != SkillFormType.SkillFormType_Line2 && _1 != SkillFormType.SkillFormType_Line3 && _1 != SkillFormType.SkillFormType_Line4 && _1 != SkillFormType.SkillFormType_Line5 && _1 != SkillFormType.SkillFormType_Line6 && _1 != SkillFormType.SkillFormType_Line7 && _1 != SkillFormType.SkillFormType_Line8)
		{
			return _1 == SkillFormType.SkillFormType_Line9;
		}
		return true;
	}

	public SkillFormType _0024hEA(BattleGrid _1)
	{
		if (_0024qCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		if (_0024qCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillFormType.SkillFormType_Rhombus2;
		}
		if (_0024qCA(SkillGroup.SkillGroup_CooperateAttack) || _0024qCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		return _0024FEA(_1);
	}

	protected ListUsePool<BattleGrid> _0024HEA(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		bool flag = m_charOwner != null && m_charOwner._0024LI();
		bool flag2 = false;
		if (flag && _0024ntC())
		{
			flag2 = Grid2D._0024bfb(m_charOwner._0024SFC()._0024DH(), _1._0024DH());
		}
		int num = 0;
		if (m_conf.GridSelectParam.Count > 0)
		{
			num += m_conf.GridSelectParam.get_Item(0);
			if (num > 0 && _1.HasValue)
			{
				Grid2D grid2D = _1._0024DH();
				Grid2D value = _1.Value._0024gf().Value;
				for (int i = 1; i <= num; i++)
				{
					BattleGrid battleGrid = m_env._0024ZTC(grid2D.X + value.X * i, grid2D.Y + value.Y * i);
					if (battleGrid == null)
					{
						break;
					}
					_1 = battleGrid;
				}
			}
		}
		return m_env._0024buC(_1, _1, _1, flag, flag2, num);
	}

	protected virtual bool _0024ntC()
	{
		return true;
	}

	protected ListUsePool<BattleGrid> _0024iEA(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return m_env._0024BuC(_1, _1, _1);
	}

	protected void _0024IEA(List<BattleGridInfo4Select> _1, bool _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if ((_1 && _0024ptC(_1.get_Item(i).m_battleGrid)) || _0024GSC(_1.get_Item(i).m_battleGrid))
			{
				BattleGrid battleGrid = _1.get_Item(i).m_battleGrid;
				_1.set_Item(i, new BattleGridInfo4Select
				{
					m_battleGrid = battleGrid,
					m_selectable = true
				});
			}
		}
	}

	protected void _0024jEA(List<BattleGridInfo4Attack> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_0024NEA(_1.get_Item(i).m_battleGrid, m_conf.CastTargetFilterType))
			{
				BattleGrid battleGrid = _1.get_Item(i).m_battleGrid;
				_1.set_Item(i, new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid,
					m_attackable = true
				});
			}
		}
	}

	public virtual void _0024NtC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
	}

	protected void _0024JEA(List<BattleGridInfo4Attack> _1, ListUsePool<BattleGrid> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.Contains(_1.get_Item(i).m_battleGrid))
			{
				BattleGrid battleGrid = _1.get_Item(i).m_battleGrid;
				bool attackable = _1.get_Item(i).m_attackable;
				_1.set_Item(i, new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid,
					m_attackable = attackable,
					m_extraLogic = true
				});
			}
		}
	}

	protected virtual bool _0024otC(BattleGrid _1)
	{
		List<BattleGridInfo4Select> list = _0024jtC(m_env._0024AuC()._0024SFC());
		bool result = false;
		foreach (BattleGridInfo4Select item in list)
		{
			if (item.m_selectable && item.m_battleGrid == _1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected virtual bool _0024GSC(BattleGrid _1)
	{
		return _0024kEA(_1, false, false);
	}

	protected virtual bool _0024OtC(BattleGrid _1)
	{
		return _0024kEA(_1, false, true);
	}

	protected virtual bool _0024ptC(BattleGrid _1)
	{
		return _0024kEA(_1, true, false);
	}

	private bool _0024kEA(BattleGrid _1, bool _1, bool _1 = false)
	{
		if (!_0024MEA(_1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter, _1))
		{
			if (_1)
			{
				DebugUtility._0024rdb("CheckSelectGridCommonImpl is false.");
			}
			return false;
		}
		BattleActorBase battleActorBase = _1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (battleActorBase != null && battleActorBase._0024WGC(m_owner))
		{
			if (_1)
			{
				DebugUtility._0024rdb("targetId={0} {1} teamType={2} IsImmuneSkillAndBufSelect", battleActorBase._0024AFC(), battleActorBase._0024SFC(), battleActorBase._0024gFC());
			}
			return false;
		}
		if (!_0024JCA() || !m_owner._0024aiC())
		{
			if (m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere))
			{
				return true;
			}
			if (!_1 && battleActorBase != null && !BattleTeamTypeRelationship._0024hyA(m_owner, battleActorBase) && _0024dEA() != SkillFormType.SkillFormType_Dir && !m_owner._0024xGC(battleActorBase, _1))
			{
				if (_1)
				{
					DebugUtility._0024rdb("targetId={0} {1} teamType={2} CanSelectEnemy is false.", battleActorBase._0024AFC(), battleActorBase._0024SFC(), battleActorBase._0024gFC());
					m_owner._0024xGC(battleActorBase, _1: true);
					_0024KEA(m_owner, battleActorBase);
				}
				return false;
			}
			if (!_1 && battleActorBase != null && !m_owner._0024XGC(battleActorBase) && _0024dEA() != SkillFormType.SkillFormType_Dir)
			{
				if (_1)
				{
					DebugUtility._0024rdb("targetId={0} CanSelectTargetInFog is false.", battleActorBase._0024AFC());
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private void _0024KEA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		DebugUtility._0024qdb("DetailDebugForCanSelectEnemy targetId={0} start", _1._0024AFC());
		if (_1._0024wGC(_1))
		{
			DebugUtility._0024qdb("DetailDebugForCanSelectEnemy targetId={0} IsImmuneEnemySelect", _1._0024AFC());
			return;
		}
		foreach (ActorBufImmuneSelectSrcActor item2 in _1._0024sgC<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (item2._0024zkC())
			{
				DebugUtility._0024qdb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor bufId={0}", item2._0024wK());
				if (item2._0024bl() == _1 && !_1._0024bGC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
				{
					DebugUtility._0024qdb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor targetId={0} ", _1._0024AFC());
					return;
				}
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		IEnumerable<ActorBufBase> enumerable = _1._0024VgC(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (enumerable.Count() != 0)
		{
			foreach (ActorBufBase item3 in enumerable)
			{
				if (item3._0024zkC())
				{
					if (item3._0024bl() == _1)
					{
						DebugUtility._0024rdb("DetailDebugForCanSelectEnemy OnlySelectSrcActor bufId={0} Return true", item3._0024wK());
						return;
					}
					BattleActorChar item = item3._0024bl();
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					DebugUtility._0024rdb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectSrcActor bufId={0}", _1._0024AFC(), item3._0024wK());
				}
			}
		}
		List<BattleActorChar> list2 = _0024rdA()._0024qUC();
		IEnumerable<ActorBufBase> enumerable2 = _1._0024VgC(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (enumerable2.Count() > 0)
		{
			foreach (ActorBufBase item4 in enumerable2)
			{
				if (!item4._0024zkC() || item4.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int num = item4.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item5 in list2)
				{
					if (ActorBufTargetFilter._0024vT(_1, item5, num, item4))
					{
						if (item5 == _1)
						{
							DebugUtility._0024rdb("DetailDebugForCanSelectEnemy OnlySelectWithParam bufId={0} Return true", item4._0024wK());
							return;
						}
						if (!list.Contains(item5))
						{
							list.Add(item5);
						}
					}
				}
				DebugUtility._0024rdb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectWithParam bufId={0}", _1._0024AFC(), item4._0024wK());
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
				else if (item6._0024MFC() || item6._0024ojC())
				{
					list3.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024hyA(item6, _1))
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
				DebugUtility._0024qdb("DetailDebugForCanSelectEnemy OnlySelectSrcActor canSelectList Return true");
				return;
			}
		}
		DebugUtility._0024qdb("DetailDebugForCanSelectEnemy targetId={0} end", _1._0024AFC());
	}

	protected virtual bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		return _0024MEA(_1, m_conf.GridSelectCond2, null);
	}

	private bool _0024lEA(List<SkillTargetGridSelectCondType> _1)
	{
		foreach (SkillTargetGridSelectCondType item in _1)
		{
			if (_0024IO.ContainsForSkillTargetGridSelectCondType(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual Grid2D _0024PtC(Grid2D? _1 = null)
	{
		return m_owner._0024lFC();
	}

	protected bool _0024LEA(BattleGrid _1, Grid2D? _1 = null)
	{
		Grid2D grid2D = _0024PtC(_1);
		return _0024mEA(_1._0024DH(), grid2D);
	}

	protected bool _0024mEA(Grid2D _1, Grid2D _1)
	{
		int num = Grid2D._0024afb(_1, _1);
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

	protected virtual bool _0024jSC(BattleActorBase _1)
	{
		return true;
	}

	private bool _0024MEA(BattleGrid _1, List<SkillTargetGridSelectCondType> _1, List<BufCategoryFilter> _1, bool _1 = false)
	{
		BattleActorBase battleActorBase = _1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (_0024lEA(_1) && battleActorBase != null)
		{
			if (battleActorBase != m_owner && m_env._0024VTC(battleActorBase) && battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill))
			{
				if (_1)
				{
					DebugUtility._0024rdb("targetId={0} {1} HasBufWithFightLogicFlag={2} teamType={3}", battleActorBase._0024AFC(), battleActorBase._0024SFC(), battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill), battleActorBase._0024gFC());
				}
				return false;
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (BufCategoryFilter item in _1)
				{
					bool flag = battleActorBase._0024AhC(item.BufCategory);
					bool flag2 = item.IsInclude > 0;
					if (flag ^ flag2)
					{
						return false;
					}
				}
			}
			if (!_0024jSC(battleActorBase))
			{
				return false;
			}
		}
		foreach (SkillTargetGridSelectCondType item2 in _1)
		{
			switch (item2)
			{
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotFriendly:
				if (battleActorBase == null)
				{
					if (_1)
					{
						DebugUtility._0024rdb("targetId is null. cond={0}", item2);
					}
					return false;
				}
				if (m_env._0024VTC(battleActorBase))
				{
					if (_1)
					{
						DebugUtility._0024rdb("targetId={0} {1} teamType={2}", battleActorBase._0024AFC(), battleActorBase._0024SFC(), battleActorBase._0024gFC());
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
				if (!m_env._0024VTC(battleActorBase))
				{
					return false;
				}
				List<SkillGroup> list = _0024PCA();
				if ((list.ContainsForSkillGroup(SkillGroup.SkillGroup_SingleHeal) || list.ContainsForSkillGroup(SkillGroup.SkillGroup_AOEHeal)) && battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BeIgnoreByFriendlyTargetSkill))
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
				if (!_0024LEA(_1))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024VTC(battleActorBase) || battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024VTC(battleActorBase))
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar4 && !battleActorChar4._0024LjC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie:
				battleActorBase = _1._0024oH();
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase.MasterID != m_charOwner._0024AFC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Facilitie:
				battleActorBase = _1._0024oH();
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
				if (battleActorBase._0024gFC() != m_owner._0024gFC())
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
				if (battleActorBase._0024gFC() != m_owner._0024gFC() || battleActorBase == m_owner)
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
				if (battleActorBase._0024gFC() != m_owner._0024gFC())
				{
					return false;
				}
				if (battleActorBase._0024AFC() != m_owner.MasterID)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotFriendlyAndSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_env._0024VTC(battleActorBase) && battleActorBase != m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ActorHasAngerSkillNotFull:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BanAngerGain))
				{
					return false;
				}
				if (battleActorBase._0024HhC() == 0)
				{
					return false;
				}
				if (battleActorBase._0024ihC() == 0)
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
				if (!_1._0024gH(MoveType.MoveType_Walk))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MonsterRefiner:
				if (!(battleActorBase is BattleActorChar battleActorChar5) || !battleActorChar5._0024cFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotMonsterRefiner:
				if (!(battleActorBase is BattleActorChar battleActorChar2) || battleActorChar2._0024cFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly:
				if (battleActorBase != null)
				{
					return false;
				}
				if (!_0024nEA(_1, battleActorBase))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_DifferentCharId:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_owner._0024QFC() == battleActorBase._0024QFC())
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
				int num = _0024XsC();
				foreach (ActorSkillBase item3 in battleActorBase._0024fhC())
				{
					if (num == item3._0024XsC())
					{
						return false;
					}
				}
				foreach (ActorPassiveSkill item4 in battleActorBase._0024THC())
				{
					if (num == item4._0024XsC())
					{
						return false;
					}
				}
				break;
			}
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MySummons:
				if (battleActorBase == null || battleActorBase.MasterID != m_owner._0024AFC())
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
				IEnumerable<BattleGrid> enumerable2 = SkillFormHelper._0024Ay(m_env._0024gQC(), _1, null, SkillFormType.SkillFormType_Square1);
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
				if (battleActorBase is BattleActorChar battleActorChar3 && !battleActorChar3._0024LjC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar && battleActorChar._0024LjC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3:
			{
				IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024Ay(m_env._0024gQC(), _1, null, SkillFormType.SkillFormType_Square1);
				if (enumerable.Count() == 9)
				{
					foreach (BattleGrid item6 in enumerable)
					{
						if (!m_charOwner._0024kjC(item6))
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

	protected bool _0024nEA(BattleGrid _1, BattleActorBase _1)
	{
		foreach (GridOffset item in SkillFormHelper._0024cy(SkillFormType.SkillFormType_Rhombus1to1, null))
		{
			BattleGrid battleGrid = m_env._0024ZTC(_1._0024DH().X + item.X, _1._0024DH().Y + item.Y);
			if (battleGrid != null)
			{
				BattleActorBase battleActorBase = battleGrid._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
				if (battleActorBase != _1 && battleActorBase != null && m_env._0024VTC(battleActorBase))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected virtual bool _0024ISC(BattleGrid _1)
	{
		return true;
	}

	protected bool _0024NEA(BattleGrid _1, SkillCastTargetFilterType _1)
	{
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = _1._0024tH(num);
		if (battleActorBase != null && !_0024jSC(battleActorBase))
		{
			return false;
		}
		BattleActorChar _2;
		return ActorSkillHelper._0024bFA(_1, _1, m_owner, m_env, num, out _2, this, m_conf.CastTargetFilterParam);
	}

	protected bool _0024oEA(BattleGrid _1, SkillCastTargetFilterType _1, out BattleActorChar _1)
	{
		_1 = null;
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = _1._0024tH(num);
		if (battleActorBase != null && !_0024jSC(battleActorBase))
		{
			return false;
		}
		return ActorSkillHelper._0024bFA(_1, _1, m_owner, m_env, num, out _1, this, m_conf.CastTargetFilterParam);
	}

	protected SkillCastTargetFilterType _0024OEA()
	{
		if (_0024qCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024qCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024qCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly;
		}
		if (_0024qCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		return m_conf.CastTargetFilterType;
	}

	public virtual bool _0024qtC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (_0024jtC(_1).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1)))
		{
			_1 = 0;
			return true;
		}
		_1 = 1031;
		return false;
	}

	public int _0024pEA(BattleDir _1)
	{
		int num = 0;
		SkillFormType skillFormType = _0024dEA();
		ListUsePool<BattleGrid> listUsePool = _0024HEA(m_owner._0024SFC(), skillFormType, _1);
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar))
			{
				num++;
			}
		}
		listUsePool._0024if();
		return num;
	}

	protected BattleDir? _0024PEA(BattleDir? _1)
	{
		foreach (ActorBufFixedAttackDirOnStage item in m_owner._0024sgC<ActorBufFixedAttackDirOnStage>(BufFuncType.BufFuncType_FixedAttackDirOnStage))
		{
			BattleDir? result = item._0024Cp();
			if (result.HasValue)
			{
				return result;
			}
		}
		return _1;
	}
}
