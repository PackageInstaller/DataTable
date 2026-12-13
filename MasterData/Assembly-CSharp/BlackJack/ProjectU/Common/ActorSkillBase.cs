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
	private Action _0024gO;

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

	private bool _0024GO;

	private readonly IEnumerable<int> _0024hO;

	private readonly IEnumerable<int> _0024HO;

	private readonly IEnumerable<int> _0024iO;

	private readonly IEnumerable<int> _0024IO;

	private readonly IEnumerable<int> _0024jO;

	private readonly IEnumerable<int> _0024JO;

	private readonly IEnumerable<int> _0024kO;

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

	private List<AttackInfo> _0024KO = new List<AttackInfo>();

	private AttackInfo _0024lO;

	private List<int> _0024LO = new List<int>();

	private Grid2D? _0024mO;

	protected List<BattleGrid> m_skillPipeTargetGridList = new List<BattleGrid>();

	public static List<BufFuncType> CooperateAttackBufFuncTypes = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CooperateAttack,
		BufFuncType.BufFuncType_CooperateAttackHitAndAttachBuf
	};

	private static readonly List<BufFuncType> _0024MO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private static readonly List<BufFuncType> _0024nO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	private IPropertiesGet _0024NO;

	protected IBattleActorCompPropertiesCalc m_battleActorCompPropertiesCalc;

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	protected readonly Dictionary<PropertiesId, int> m_overridePropertyDictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	private readonly List<SkillTargetGridSelectCondType> _0024oO = new List<SkillTargetGridSelectCondType>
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
			Action action = _0024gO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gO, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024gO;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gO, value2, action2);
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
			m_owner = m_env._0024ePC();
			m_charOwner = m_env._0024DPC();
		}
		m_cd = 0;
		_0024hO = _1.BufIds4SelfBeforeCastSkillAndBuffTrigger;
		_0024HO = _1.BufIds4TargetBeforeCastSkillAndBuffTrigger;
		_0024iO = _1.BufIds4SelfBeforeCastSkill;
		_0024IO = _1.BufIds4TargetBeforeCastSkill;
		_0024jO = _1.BufIds4SelfAfterCastSkill;
		_0024JO = _1.BufIds4TargetAfterCastSkill;
		_0024kO = _1.BufIds4SelfAfterCastSkillAfterMove;
		if (m_env != null)
		{
			_0024teA();
		}
	}

	public bool _0024zcA(BattleGrid _1, BattleGrid _1, out int _1, bool _1 = false)
	{
		return _0024ZcA(_1, _1, out _1, _1);
	}

	private bool _0024ZcA(BattleGrid _1, BattleGrid _1, out int _1, bool _1 = false)
	{
		if (!_0024mCA())
		{
			if (!_1)
			{
				if (_1 != null && !_0024JoC(_1))
				{
					_1 = 1031;
					return false;
				}
			}
			else if (_1 != null && !_0024sOC(_1))
			{
				_1 = 1031;
				return false;
			}
		}
		m_skillPipeSelectGrid = _1;
		if (m_skillPipeSelectGrid != null)
		{
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024jH();
		}
		if (!_0024NoC(_1))
		{
			m_skillPipeSelectGrid = null;
			m_actorCharInSelectGrid = null;
			_1 = 1032;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024NoC(BattleGrid _1)
	{
		if (_1 != null)
		{
			return _0024LoC(_1);
		}
		return true;
	}

	public virtual bool _0024ooC(BattleGrid _1, BattleGrid _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		if (_0024BoC() > 0)
		{
			_1 = 1027;
			return false;
		}
		_0024ZcA(_1, _1, out _1);
		if (_1 != 0)
		{
			_0024GO = true;
		}
		m_env._0024JmC()._0024SYC()._0024NyA(null);
		_0024CDA(_1, _1, null, _1, _1, _1);
		if (m_conf.SkillDamageType == SkillDamageType.SkillDamageType_Heal && m_skillPipeTargetList.Count > 0)
		{
			LogicEventCastHeal logicEventCastHeal = new LogicEventCastHeal
			{
				m_isFromActiveSkill = _0024gCA()
			};
			m_owner._0024wbC(logicEventCastHeal);
		}
		m_env._0024JmC()._0024SYC()._0024oyA(null);
		_1 = 0;
		return true;
	}

	public BattleActorBase _0024boC()
	{
		return m_owner;
	}

	public BattleActorBase _0024aCA()
	{
		return m_currentCalcAttackTarget;
	}

	public int _0024BoC()
	{
		return m_cd;
	}

	public void _0024coC(int _1)
	{
		m_cd = _1;
	}

	public void _0024ACA(int _1)
	{
		if (!_0024aDA())
		{
			m_deltaCd4Config += _1;
		}
	}

	public void _0024bCA(bool _1)
	{
		m_isImmuneRemoveCDOnActionExec = _1;
	}

	public bool _0024BCA()
	{
		return _0024BoC() > 0;
	}

	public void _0024CoC(int _1, bool _1 = true, bool _1 = false)
	{
		if (_0024cCA())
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

	public bool _0024cCA()
	{
		if (_0024aDA())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_0024AoC()))
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024AoC());
			if (homologySkillParentIdByChildId != 0)
			{
				List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
				IEnumerable<ActorSkillBase> source = m_owner._0024JCC();
				foreach (int skillId in homologySkillChildIdsByParentId)
				{
					if (source.FirstOrDefault((ActorSkillBase actorSkillBase) => actorSkillBase._0024AoC() == skillId) == null)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public virtual bool _0024FoC(out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.IsHomologySkillParentId(_0024AoC()))
		{
			_1 = 1073;
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024WBC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkill))
		{
			if (item is ActorBufBanSpecificActiveSkill actorBufBanSpecificActiveSkill && actorBufBanSpecificActiveSkill._0024CgC() && actorBufBanSpecificActiveSkill._0024QK(_0024AoC()))
			{
				_1 = 1023;
				return false;
			}
		}
		foreach (ActorBufBase item2 in m_owner._0024WBC<ActorBufBase>(BufFuncType.BufFuncType_BanSpecificActiveSkillBySkillGroup))
		{
			if (item2 is ActorBufBanSpecificActiveSkillBySkillGroup actorBufBanSpecificActiveSkillBySkillGroup && actorBufBanSpecificActiveSkillBySkillGroup._0024CgC() && actorBufBanSpecificActiveSkillBySkillGroup._0024rK(this))
			{
				_1 = 1023;
				return false;
			}
		}
		if (_0024CCA())
		{
			_1 = 1023;
			return false;
		}
		if (!_0024aDA() && _0024BCA())
		{
			_1 = 1027;
			return false;
		}
		if (m_conf.BloodCostByHpMax > 0 && m_conf.BloodCostByHpMax > m_owner.GetHpPercent())
		{
			_1 = 1049;
			return false;
		}
		if (_0024EoC() && this._0024ZGA() > this._0024YGA())
		{
			_1 = 1060;
			return false;
		}
		if (_0024ydA() && m_remainUseCount == 0)
		{
			_1 = 1115;
			return false;
		}
		if (_0024aDA())
		{
			if (!m_owner._0024jeC())
			{
				_1 = 1131;
				return false;
			}
			if (m_owner.Master != null)
			{
				_1 = 1131;
				return false;
			}
			BattleTeamBase battleTeamBase = m_owner._0024KbC();
			if (battleTeamBase._0024ZiA(_0024AoC()))
			{
				_1 = 1128;
				return false;
			}
			if (battleTeamBase._0024aIA() > 0)
			{
				_1 = 1127;
				return false;
			}
		}
		return true;
	}

	private bool _0024CCA()
	{
		if (_0024GCA())
		{
			return false;
		}
		if (!_0024gCA())
		{
			return false;
		}
		if (!_0024aDA())
		{
			if (_0024OoC())
			{
				if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanCommonSkill))
				{
					return true;
				}
			}
			else if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanActiveSkill))
			{
				return true;
			}
			if (m_owner._0024GcC(FightLogicFlag.FightLogicFlag_BanSkillWithParam, _0024tCA()))
			{
				return true;
			}
		}
		if (m_owner._0024GcC(FightLogicFlag.FightLogicFlag_BanSkillAndReinforceWithParam, _0024tCA()))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024goC()
	{
		List<int> list = null;
		foreach (ActorBufBase item in m_env._0024BPC())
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

	public IEnumerable<int> _0024GoC()
	{
		return m_conf.BufIds;
	}

	public void _0024hoC(ISkill _1)
	{
		if (_1 is ActorSkillBase actorSkillBase)
		{
			m_isImmuneRemoveCDOnActionExec = actorSkillBase._0024eCA();
			if (_1._0024EoC())
			{
				_0024coC(_1._0024BoC());
			}
		}
	}

	public bool _0024HoC()
	{
		return ConfigDataLoader.Instance.IsHomologySkillChildId(_0024AoC());
	}

	public bool _0024dCA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ExtraSkill) > (SpecialSkillFlag)0;
	}

	public void _0024DCA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ExtraSkill;
	}

	public bool _0024eCA()
	{
		return m_isImmuneRemoveCDOnActionExec;
	}

	public void _0024ECA(int _1 = 0)
	{
		int num = _0024hCA();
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

	public void _0024fCA(int _1 = 0, bool _1 = false)
	{
		m_cd = _1;
		if (!_1 || !_0024HoC())
		{
			return;
		}
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_0024AoC());
		if (homologySkillParentIdByChildId == 0)
		{
			return;
		}
		foreach (int item in ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId))
		{
			if (item != _0024AoC())
			{
				m_owner._0024XCC(item)?._0024coC(_1);
			}
		}
	}

	public bool _0024FCA()
	{
		if (m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_All && m_conf.CastTargetFilterType != SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly)
		{
			return m_conf.CastTargetFilterType == SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf;
		}
		return true;
	}

	protected internal bool _0024gCA()
	{
		return m_conf.CanBeATrigerSrc;
	}

	protected bool _0024GCA()
	{
		return m_conf.IgnoreBan;
	}

	public int _0024hCA()
	{
		return m_conf.SkillCD + m_deltaCd4Config;
	}

	public bool _0024HCA(SkillFlag _1)
	{
		return ((uint)m_conf.SkillFlag & (uint)_1) != 0;
	}

	protected bool _0024iCA()
	{
		return m_owner.GetCurrHp() <= 0;
	}

	public virtual bool _0024OoC()
	{
		return false;
	}

	public SkillTypeEnum _0024zNC()
	{
		return SkillTypeEnum.PositiveSkill;
	}

	public SkillFuncType _0024ICA()
	{
		return m_conf.SkillFuncType;
	}

	public bool _0024ZNC()
	{
		return true;
	}

	public bool _0024aoC()
	{
		return false;
	}

	public int _0024AoC()
	{
		return m_conf.ID;
	}

	public PassiveMoveType _0024jCA()
	{
		return m_conf.PassiveMove;
	}

	public int _0024JCA()
	{
		return m_conf.PositiveMoveValue;
	}

	public ActorSign _0024kCA()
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

	public bool _0024doC()
	{
		if (m_conf.SkillSwap <= 0)
		{
			return m_conf.SkillSwapList.Count > 0;
		}
		return true;
	}

	public int _0024DoC()
	{
		return m_conf.SkillSwap;
	}

	public List<int> _0024eoC()
	{
		return m_conf.SkillSwapList;
	}

	public bool _0024EoC()
	{
		return m_conf.AngerSlot > 0;
	}

	public int _0024foC()
	{
		return m_conf.AngerSlot;
	}

	public void _0024KCA(int? _1)
	{
		m_srcBufId = _1;
	}

	public DeadType _0024lCA()
	{
		return m_conf.DeadType;
	}

	public int _0024LCA()
	{
		return m_conf.CastWeight;
	}

	public bool _0024mCA()
	{
		return m_conf.AISkillCastType == AISkillCastType.AISkillCastType_Predict;
	}

	public bool _0024MCA()
	{
		return m_conf.PredictTargetLockType == 0;
	}

	public bool _0024nCA()
	{
		return m_conf.PredictTargetLockType == 1;
	}

	public bool _0024NCA()
	{
		return m_conf.PredictTargetLockType == 2;
	}

	public int _0024oCA()
	{
		return m_conf.PredictTurnCount;
	}

	public bool _0024OCA()
	{
		return m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024pCA()
	{
		return _0024SCA(SkillGroup.SkillGroup_Battle);
	}

	public bool _0024PCA()
	{
		return _0024SCA(SkillGroup.SkillGroup_Single);
	}

	public bool _0024qCA()
	{
		return _0024SCA(SkillGroup.SkillGroup_Limits);
	}

	public bool _0024QCA()
	{
		return m_conf.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public bool _0024rCA()
	{
		if (!m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace) && !m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3))
		{
			return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly);
		}
		return true;
	}

	public virtual BattleGrid _0024poC()
	{
		return m_owner._0024WbC();
	}

	public bool _0024RCA()
	{
		return m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir);
	}

	public List<SkillGroup> _0024sCA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(m_conf.SkillGroupSet).SkillGroupList;
	}

	public bool _0024SCA(SkillGroup _1)
	{
		return _0024sCA().ContainsForSkillGroup(_1);
	}

	protected List<int> _0024tCA()
	{
		if (m_skillGroupList == null)
		{
			m_skillGroupList = new List<int>();
			foreach (SkillGroup item in _0024sCA())
			{
				m_skillGroupList.Add((int)item);
			}
		}
		return m_skillGroupList;
	}

	public bool _0024TCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsRange(_0024AoC());
	}

	public bool _0024uCA()
	{
		return ConfigDataLoader.Instance.CheckSkillIsMelee(_0024AoC());
	}

	public AISkillCastType _0024UCA()
	{
		return m_conf.AISkillCastType;
	}

	public AITargetFlag _0024vCA()
	{
		return m_conf.AITargetFlag;
	}

	public PropertiesCache _0024VCA()
	{
		PropertiesCache propertiesCache = null;
		if (m_conf.IsUseMasterPropertyCache && m_owner.Master != null)
		{
			return new PropertiesCache(((IBattleActorCompOwner)m_owner.Master)._0024UNC());
		}
		return new PropertiesCache(_0024NO);
	}

	public bool _0024wCA()
	{
		if (m_conf.ID != 8051)
		{
			return m_conf.ID == 8053;
		}
		return true;
	}

	protected virtual bool _0024PoC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024qoC(int _1, BattleActorBase _1)
	{
		int result = 0;
		if (_1 is BattleActorChar)
		{
			Fix64 fix = _0024NO._0024ubC(PropertiesId.PropertiesId_Vampire_F);
			Fix64 fix2 = _0024NO._0024ubC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024vF(new Fix64(_1), fix, fix2);
		}
		return result;
	}

	protected virtual bool _0024QoC()
	{
		if ((m_conf.SkillFlag & 0x10) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual int _0024roC(int _1, BattleActorBase _1)
	{
		int result = 0;
		if (_1 is BattleActorChar)
		{
			Fix64 fix = _0024NO._0024ubC(PropertiesId.PropertiesId_HealByVampire_F);
			Fix64 fix2 = _0024NO._0024ubC(PropertiesId.PropertiesId_BeHealSub_F);
			result = (int)(long)Formula._0024VF(new Fix64(_1), fix, fix2);
		}
		return result;
	}

	protected virtual bool _0024RoC()
	{
		if ((m_conf.SkillFlag & 0x40) != 0)
		{
			return true;
		}
		return false;
	}

	protected virtual bool _0024soC()
	{
		if (_0024RoC())
		{
			return false;
		}
		if (m_charOwner != null && m_env._0024DPC()._0024FcC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune))
		{
			return false;
		}
		return true;
	}

	public Fix64 _0024WCA(BattleActorChar _1, ActorSign? _1 = null)
	{
		ActorSign actorSign = _0024kCA();
		ActorSign actorSign2 = (_1.HasValue ? _1.Value : _1._0024gbC());
		Fix64 fix = Fix64.Zero;
		PropertiesId? any2SignEnhancePropertiesIdByTargetSign = ActorSignMultHelper.GetAny2SignEnhancePropertiesIdByTargetSign(actorSign2);
		if (any2SignEnhancePropertiesIdByTargetSign.HasValue)
		{
			fix = _0024weA(any2SignEnhancePropertiesIdByTargetSign.Value);
		}
		bool flag = _1._0024FcC(FightLogicFlag.FightLogicFlag_IngoreRestrainedAsTarget);
		int actorSignRestraint = ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2);
		if (flag && actorSignRestraint == 1)
		{
			return fix;
		}
		if (m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_RestrainedDisable) || _1._0024FcC(FightLogicFlag.FightLogicFlag_RestrainedDisable))
		{
			return fix;
		}
		bool flag2 = false;
		switch (actorSignRestraint)
		{
		case -1:
			flag2 = m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign2)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
					break;
				}
			}
			break;
		case 1:
			flag2 = _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedDisable);
			if (!flag2)
			{
				switch (actorSign)
				{
				case ActorSign.ActorSign_Fire:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByFireDisable);
					break;
				case ActorSign.ActorSign_Ice:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByIceDisable);
					break;
				case ActorSign.ActorSign_Electricity:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByElectricityDisable);
					break;
				case ActorSign.ActorSign_Light:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByLightDisable);
					break;
				case ActorSign.ActorSign_Shadow:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByShadowDisable);
					break;
				case ActorSign.ActorSign_Dusk:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByDuskDisable);
					break;
				case ActorSign.ActorSign_God:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByGodDisable);
					break;
				case ActorSign.ActorSign_Demon:
					flag2 |= _1._0024FcC(FightLogicFlag.FightLogicFlag_BeRestrainedByDemonDisable);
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
		if (m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable) || _1._0024FcC(FightLogicFlag.FightLogicFlag_RestrainedStormEnable))
		{
			fix2 = ActorSignMultHelper.GetActorSignRestrainedStormMult(actorSign, actorSign2);
		}
		PropertiesId? actorSignEnhancePropertiesIdFinal = ActorSignMultHelper.GetActorSignEnhancePropertiesIdFinal(actorSign, actorSign2);
		Fix64 fix3 = Fix64.Zero;
		if (actorSignEnhancePropertiesIdFinal.HasValue)
		{
			fix3 = _0024weA(actorSignEnhancePropertiesIdFinal.Value) + _0024weA(PropertiesId.PropertiesId_TotalSignEnhance_S) + _0024weA(PropertiesId.PropertiesId_TotalSignEnhance_D) + _0024weA(PropertiesId.PropertiesId_TotalSignEnhance_NC);
		}
		PropertiesId? actorSignEnhanceAsTargetPropertiesId = ActorSignMultHelper.GetActorSignEnhanceAsTargetPropertiesId(actorSign, actorSign2);
		if (actorSignEnhanceAsTargetPropertiesId.HasValue)
		{
			fix3 += _1._0024ubC(actorSignEnhanceAsTargetPropertiesId.Value);
		}
		Fix64 fix4 = _0024xCA(_1, _1);
		Fix64 fix5 = fix + fix2 + fix3 + fix4;
		if (fix4 < Fix64.Zero && fix > Fix64.Zero && fix5 < Fix64.Zero)
		{
			fix5 = Fix64.Zero;
		}
		return fix5;
	}

	public Fix64 _0024xCA(BattleActorChar _1, ActorSign? _1 = null)
	{
		ActorSign actorSign = _0024kCA();
		ActorSign actorSign2 = (_1.HasValue ? _1.Value : _1._0024gbC());
		Fix64 zero = Fix64.Zero;
		if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) > 0)
		{
			if ((actorSign == ActorSign.ActorSign_God || actorSign == ActorSign.ActorSign_Demon) && m_owner._0024zDC())
			{
				List<int> list = m_charOwner._0024Ej();
				int num = m_owner._0024CeC(_1: true, list, actorSign2);
				zero += new Fix64(num);
			}
			if (actorSign2 == ActorSign.ActorSign_God || actorSign2 == ActorSign.ActorSign_Demon)
			{
				List<int> list2 = _1._0024Ej();
				int num2 = _1._0024CeC(_1: false, list2, actorSign);
				zero -= new Fix64(num2);
			}
		}
		return zero;
	}

	protected Fix64 _0024XCA(BattleActorChar _1)
	{
		ActorSign actorSign = _0024kCA();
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
		return _1._0024ubC(propertiesId.Value);
	}

	protected bool _0024yCA()
	{
		return m_env._0024JmC()._0024gzC() == m_owner;
	}

	protected DamageInfo _0024YCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Physic;
		damageInfo.m_damageSign = _0024kCA();
		damageInfo.m_isFromActiveSkill = _0024gCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024AoC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix33;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_PhysicDamageImmune) && !m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024HdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024bdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024ubC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024EbC()))
			{
				Fix64 fix2 = _1._0024wAC();
				if (_0024rdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024DdA();
			Fix64[] array = _0024FdA(fix);
			Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
			Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
			Fix64 fix6 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
			Fix64 fix7 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024dBC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024dBC();
			Fix64 fix11 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix12 = _0024NdA() - _1._0024ubC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 fix13 = _1._0024WAC();
			Fix64 fix14 = _1._0024xAC();
			Fix64 fix15 = _0024XCA(battleActorChar);
			Fix64 fix16 = _0024gdA();
			Fix64 fix17 = _0024weA(PropertiesId.PropertiesId_PhysicDefendBreakThrough_F);
			Fix64 fix18 = _0024WCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix18;
			Fix64 fix19 = _0024weA(PropertiesId.PropertiesId_PhysicDamageAdditionalAdd_S) + _0024weA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 fix20 = _1._0024ubC(PropertiesId.PropertiesId_PhysicDamageAdditionalSub_S) + _1._0024ubC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 fix21 = _0024weA(PropertiesId.PropertiesId_PhysicDamageAdd_F);
			bool flag2 = _0024RdA(fix12, _1);
			Fix64 fix22 = _0024weA(PropertiesId.PropertiesId_CriticalAdd_F) - _1._0024ubC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 fix23 = _0024qdA();
			Fix64 fix24 = _0024QdA();
			Fix64 fix25 = Formula.Fix64_10000;
			if (_0024OoC())
			{
				fix25 = _0024weA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix26 = _0024weA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix27 = _0024weA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix28 = _1._0024YAC();
			Fix64 fix29 = _1._0024zAC();
			Fix64 fix30 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix31 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix32 = fix30 + fix31;
			fix33 = Formula._0024sF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix11, _0024edA(), array, fix16, fix13, fix17, fix18, fix19, fix20, fix21, flag2, fix22, fix23, fix24, _1, fix25, _1, fix26, _1, fix27, fix14, fix15, fix28, fix29, fix32, formulaTrace);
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

	protected DamageInfo _0024zCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Magic;
		damageInfo.m_damageSign = _0024kCA();
		damageInfo.m_isFromActiveSkill = _0024gCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024AoC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix32;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_MagicDamageImmune) && !m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024HdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024bdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024ubC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024EbC()))
			{
				Fix64 fix2 = _1._0024wAC();
				if (_0024rdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024DdA();
			Fix64[] array = _0024FdA(fix);
			Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
			Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
			Fix64 fix6 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
			Fix64 fix7 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024dBC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024dBC();
			_ = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix11 = _0024NdA() - _1._0024ubC(PropertiesId.PropertiesId_CriticalRateSub_F);
			Fix64 fix12 = _1._0024XAC();
			Fix64 fix13 = _1._0024yAC();
			Fix64 fix14 = _0024XCA(battleActorChar);
			Fix64 fix15 = _0024gdA();
			Fix64 fix16 = _0024weA(PropertiesId.PropertiesId_MagicDefendBreakThrough_F);
			Fix64 fix17 = _0024WCA(battleActorChar);
			damageInfo.m_signRestraint = (int)(long)fix17;
			Fix64 fix18 = _0024weA(PropertiesId.PropertiesId_MagicDamageAdditionalAdd_S) + _0024weA(PropertiesId.PropertiesId_TotalDamageAdd_S);
			Fix64 fix19 = _1._0024ubC(PropertiesId.PropertiesId_MagicDamageAdditionalSub_S) + _1._0024ubC(PropertiesId.PropertiesId_TotalDamageSub_S);
			Fix64 fix20 = _0024weA(PropertiesId.PropertiesId_MagicDamageAdd_F);
			bool flag2 = _0024RdA(fix11, _1);
			Fix64 fix21 = _0024weA(PropertiesId.PropertiesId_CriticalAdd_F) - _1._0024ubC(PropertiesId.PropertiesId_CriticalAddSub_F);
			Fix64 fix22 = _0024qdA();
			Fix64 fix23 = _0024QdA();
			Fix64 fix24 = Formula.Fix64_10000;
			if (_0024OoC())
			{
				fix24 = _0024weA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix25 = _0024weA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix26 = _0024weA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix27 = _1._0024YAC();
			Fix64 fix28 = _1._0024zAC();
			Fix64 fix29 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix30 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix31 = fix29 + fix30;
			fix32 = Formula._0024SF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix8, _0024edA(), array, fix15, fix12, fix16, fix17, fix18, fix19, fix20, flag2, fix21, fix22, fix23, _1, fix24, _1, fix25, _1, fix26, fix13, fix14, fix27, fix28, fix31, formulaTrace);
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

	protected DamageInfo _0024ZCA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.m_damageSign = m_owner._0024gbC();
		damageInfo.m_isFromActiveSkill = _0024gCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024AoC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		Fix64 fix22;
		if (m_charOwner != null && battleActorChar != null)
		{
			if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_AbsoluteDamageImmune) && !m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_DamageIgnoreImmune))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			if (_0024HdA(battleActorChar))
			{
				damageInfo.m_damageFlag |= 4;
				return damageInfo;
			}
			bool flag = _0024bdA();
			Fix64? fix = null;
			if (flag)
			{
				fix = battleActorChar._0024ubC(PropertiesId.PropertiesId_HpMultDamageSub_F);
				if (fix == Formula.Fix64_10000)
				{
					damageInfo.m_damageFlag |= 4;
					return damageInfo;
				}
			}
			FormulaTrace formulaTrace = null;
			if (!m_actorIdsDodgeOnActiveSkill.Contains(_1._0024EbC()))
			{
				Fix64 fix2 = _1._0024wAC();
				if (_0024rdA(fix2, _1, _1))
				{
					damageInfo.m_damageFlag |= 2;
					return damageInfo;
				}
			}
			Fix64 fix3 = _0024DdA();
			Fix64[] array = _0024FdA(fix);
			Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
			Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
			Fix64 fix6 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
			Fix64 fix7 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
			Fix64 fix8 = (Fix64)_1._0024dBC();
			Fix64 fix9 = (Fix64)_1.GetCurrHp();
			Fix64 fix10 = (Fix64)m_charOwner._0024dBC();
			Fix64 fix11 = (Fix64)m_charOwner.GetCurrHp();
			Fix64 fix12 = _0024XCA(battleActorChar);
			bool flag2 = false;
			Fix64 zero = Fix64.Zero;
			Fix64 fix13 = Formula.Fix64_10000;
			if (_0024OoC())
			{
				fix13 = _0024weA(PropertiesId.PropertiesId_FightbackAttackDamageMult_F);
			}
			Fix64 fix14 = _0024weA(PropertiesId.PropertiesId_DoubleHitAttackDamageMult_F);
			Fix64 fix15 = _0024weA(PropertiesId.PropertiesId_ChaseHitAttackDamageMult_F);
			Fix64 fix16 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_D);
			Fix64 fix17 = _1._0024ubC(PropertiesId.PropertiesId_HigherTotalDamageSub_NC);
			Fix64 fix18 = fix16 + fix17;
			Fix64 fix19 = _1._0024ubC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_D);
			Fix64 fix20 = _1._0024ubC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSub_NC);
			Fix64 fix21 = _1._0024ubC(PropertiesId.PropertiesId_AbsoluteDamageAdditionalSubLevel2_NC);
			fix22 = Formula._0024tF(fix3, fix4, fix5, fix6, fix7, fix8, fix9, fix10, fix11, _0024edA(), array, flag2, zero, _1, fix13, _1, fix14, _1, fix15, fix12, fix18, fix19, fix20, fix21, formulaTrace);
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

	protected DamageInfo _0024adA(BattleActorBase _1)
	{
		DamageInfo damageInfo = new DamageInfo();
		damageInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_charOwner);
		damageInfo.m_directSrcActor = m_charOwner;
		damageInfo.m_destActor = _1;
		damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
		damageInfo.SkillDamageType = SkillDamageType.SkillDamageType_SpecialAbsolute;
		damageInfo.m_damageSign = m_owner._0024gbC();
		damageInfo.m_isFromActiveSkill = _0024gCA();
		if (m_srcBufId.HasValue)
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, m_srcBufId.Value);
		}
		else
		{
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Skill, _0024AoC());
		}
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		if (_1 != null && _1._0024FcC(FightLogicFlag.FightLogicFlag_SpecialAbsoluteImmune))
		{
			damageInfo.m_damageFlag |= 4;
			return damageInfo;
		}
		Fix64 fix10;
		if (m_charOwner != null && battleActorChar != null)
		{
			FormulaTrace formulaTrace = null;
			Fix64 fix = _0024DdA();
			Fix64[] array = _0024FdA();
			Fix64 fix2 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
			Fix64 fix3 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
			Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
			Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
			Fix64 fix6 = (Fix64)_1._0024dBC();
			Fix64 fix7 = (Fix64)_1.GetCurrHp();
			Fix64 fix8 = (Fix64)m_charOwner._0024dBC();
			Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
			fix10 = Formula._0024TF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, _0024edA(), array, formulaTrace);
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

	protected DamageInfo _0024AdA(BattleActorBase _1)
	{
		int currHp = _1.GetCurrHp();
		currHp += _1._0024EBC();
		DamageInfo damageInfo = new DamageInfo(null, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, currHp, currHp, 0, _1: false, _1: false, _1: false, null, 0, DamageSourceInfo.None);
		damageInfo.m_damage = currHp;
		if (currHp > 0)
		{
			damageInfo.m_damageFlag |= 32;
		}
		return damageInfo;
	}

	private bool _0024bdA()
	{
		bool flag = true;
		for (int i = 0; i < 8; i++)
		{
			if (_0024fdA(i) != Fix64.Zero && i != 4 && i != 5 && i != 7)
			{
				flag = false;
				break;
			}
		}
		if (flag && _0024fdA(4) == Fix64.Zero && _0024fdA(5) == Fix64.Zero && _0024fdA(7) == Fix64.Zero)
		{
			flag = false;
		}
		return flag;
	}

	protected bool _0024BdA()
	{
		if (m_healIgnorePropertiesAdd.HasValue && m_healIgnorePropertiesAdd.Value)
		{
			return true;
		}
		if (_0024fdA(4) != Fix64.Zero)
		{
			return true;
		}
		if (_0024fdA(5) != Fix64.Zero)
		{
			return true;
		}
		if (_0024fdA(7) != Fix64.Zero)
		{
			return true;
		}
		return false;
	}

	protected HealInfo _0024cdA(BattleActorBase _1)
	{
		HealInfo healInfo = new HealInfo();
		healInfo.m_srcActor = m_charOwner;
		healInfo.m_destActor = _1 as BattleActorChar;
		healInfo.m_isFromActiveSkill = _0024gCA();
		BattleActorChar battleActorChar = (BattleActorChar)_1;
		if (battleActorChar != null && battleActorChar._0024rcC(healInfo))
		{
			return healInfo;
		}
		Fix64 fix = _0024DdA();
		Fix64[] array = _0024FdA();
		Fix64 fix2 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
		Fix64 fix3 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
		Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
		Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
		Fix64 fix6 = (Fix64)_1._0024dBC();
		Fix64 fix7 = (Fix64)_1.GetCurrHp();
		Fix64 fix8 = (Fix64)m_charOwner._0024dBC();
		Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 fix10 = Fix64.Zero;
		Fix64 fix11 = Fix64.Zero;
		Fix64 fix12 = Fix64.Zero;
		Fix64 fix13 = Fix64.Zero;
		if (!_0024BdA())
		{
			fix10 = _0024weA(PropertiesId.PropertiesId_HealAdd_F);
			fix12 = _0024weA(PropertiesId.PropertiesId_HealAdd_S);
			fix11 = _1._0024ubC(PropertiesId.PropertiesId_BeHealSub_F);
			fix13 = _1._0024ubC(PropertiesId.PropertiesId_BeHealSub_S);
		}
		FormulaTrace formulaTrace = null;
		int heal = (int)(long)Formula._0024uF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, _0024edA(), array, fix10, fix11, fix12, fix13, formulaTrace);
		healInfo.m_heal = heal;
		return healInfo;
	}

	protected HealInfo _0024CdA(BattleActorBase _1)
	{
		HealInfo healInfo = new HealInfo
		{
			m_srcActor = m_charOwner,
			m_destActor = (_1 as BattleActorChar),
			m_isFromActiveSkill = _0024gCA()
		};
		_ = (BattleActorChar)_1;
		Fix64 fix = _0024DdA();
		Fix64[] array = _0024FdA();
		Fix64 fix2 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Attack) ? _0024MdA() : Fix64.Zero);
		Fix64 fix3 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_Spirit) ? _0024odA() : Fix64.Zero);
		Fix64 fix4 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_PhysicDefend) ? _0024OdA() : Fix64.Zero);
		Fix64 fix5 = (_0024ddA(array, SkillDamageFactorType.SkillDamageFactorType_MagicDefend) ? _0024pdA() : Fix64.Zero);
		Fix64 fix6 = (Fix64)_1._0024dBC();
		Fix64 fix7 = (Fix64)_1.GetCurrHp();
		Fix64 fix8 = (Fix64)m_charOwner._0024dBC();
		Fix64 fix9 = (Fix64)m_charOwner.GetCurrHp();
		Fix64 fix10 = _0024weA(PropertiesId.PropertiesId_ShieldHealAdd_F);
		Fix64 fix11 = _1._0024ubC(PropertiesId.PropertiesId_BeShieldHealSub_NC);
		FormulaTrace formulaTrace = null;
		healInfo.m_showShieldHeal = (healInfo.m_shieldHeal = (int)(long)Formula._0024UF(fix, fix2, fix3, fix4, fix5, fix6, fix7, fix8, fix9, (Fix64)m_env._0024JmC()._0024SYC().ActionInitiatorBloodCost, array, fix10, fix11, formulaTrace));
		return healInfo;
	}

	protected bool _0024ddA(Fix64[] _1, SkillDamageFactorType _1)
	{
		return _1[(int)_1] != Fix64.Zero;
	}

	private Fix64 _0024DdA()
	{
		if (m_baseDamage.HasValue)
		{
			return (Fix64)((long?)m_baseDamage).Value;
		}
		return _0024weA(PropertiesId.PropertiesId_SkillDamageBaseAdd);
	}

	private Fix64 _0024edA()
	{
		if (m_bloodCost.HasValue)
		{
			return (Fix64)((long?)m_bloodCost).Value;
		}
		return Fix64.Zero;
	}

	private Fix64 _0024EdA(SkillDamageFactorType _1)
	{
		return _0024fdA((int)_1);
	}

	private Fix64 _0024fdA(int _1)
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
			if (propertiesId.HasValue && _0024WeA(propertiesId.Value))
			{
				result = _0024weA(propertiesId.Value);
			}
		}
		if (_0024wdA())
		{
			int num = _0024SoC();
			if (num > 0)
			{
				result /= (Fix64)num;
			}
		}
		return result;
	}

	private Fix64[] _0024FdA(Fix64? _1 = null)
	{
		Fix64[] array = new Fix64[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = _0024EdA((SkillDamageFactorType)i);
		}
		if (_1.HasValue)
		{
			array[4] = _0024EdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
			array[5] = _0024EdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
			array[7] = _0024EdA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp) * ((Formula.Fix64_10000 - _1.Value) / Formula.Fix64_10000);
		}
		return array;
	}

	private Fix64 _0024gdA()
	{
		int num = _0024GdA();
		Fix64 fix = Fix64.Zero;
		switch (num)
		{
		case 1:
			fix = _0024MdA();
			break;
		case 2:
			fix = _0024odA();
			break;
		case 3:
			fix = _0024OdA();
			break;
		case 4:
			fix = _0024pdA();
			break;
		}
		return fix * ((Fix64)_0024hdA() / Formula.Fix64_10000);
	}

	private int _0024GdA()
	{
		if (m_defendSubSrc.HasValue)
		{
			return m_defendSubSrc.Value;
		}
		return m_conf.DefendSubSrc;
	}

	private int _0024hdA()
	{
		if (m_defendSubCovertRatio.HasValue)
		{
			return m_defendSubCovertRatio.Value;
		}
		return m_conf.DefendSubConvertRatio;
	}

	protected bool _0024HdA(BattleActorChar _1)
	{
		switch (_0024kCA())
		{
		case ActorSign.ActorSign_Fire:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_FireImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Ice:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_IceImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Electricity:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_ElectricityImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Light:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_LightImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Shadow:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_ShadowImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Dusk:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_DuskImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_God:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_GodImmune))
			{
				return true;
			}
			break;
		case ActorSign.ActorSign_Demon:
			if (_1._0024FcC(FightLogicFlag.FightLogicFlag_DemonImmune))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024idA(SkillDamageType _1)
	{
		m_damageType = _1;
	}

	public void _0024IdA(ActorSign? _1)
	{
		m_skillSign = _1;
	}

	public void _0024jdA(int _1)
	{
		m_baseDamage = _1;
	}

	public void _0024JdA(int _1)
	{
		m_bloodCost = _1;
	}

	public void _0024kdA(int _1)
	{
		m_bloodCost += _1;
	}

	public void _0024KdA(SkillDamageFactorType _1, int _1)
	{
		m_damageAddParams[(int)_1] = _1;
	}

	public void _0024ldA(int _1)
	{
		m_defendSubSrc = _1;
	}

	public void _0024LdA(int _1)
	{
		m_defendSubCovertRatio = _1;
	}

	public void _0024mdA(bool _1)
	{
		m_healIgnorePropertiesAdd = _1;
	}

	public Fix64 _0024MdA()
	{
		return _0024weA(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024ndA()
	{
		return _0024weA(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024NdA()
	{
		return _0024weA(PropertiesId.PropertiesId_RealCriticalRate_F);
	}

	public Fix64 _0024odA()
	{
		return _0024weA(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024OdA()
	{
		return _0024weA(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024pdA()
	{
		return _0024weA(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024PdA()
	{
		return _0024weA(PropertiesId.PropertiesId_Speed_F);
	}

	protected Fix64 _0024qdA()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024QdA()
	{
		return Fix64.Zero;
	}

	private bool _0024rdA(Fix64 _1, bool _1, BattleActorBase _1)
	{
		if (_1 < Fix64.Zero)
		{
			return false;
		}
		if (_0024qCA() && (m_charOwner == null || !m_charOwner._0024oeC()))
		{
			foreach (ActorBufBase item in _1._0024wBC(BufFuncType.BufFuncType_DodgeAOE))
			{
				if (item._0024CgC())
				{
					return true;
				}
			}
		}
		if (!_0024HCA(SkillFlag.SkillFlag_DodgeEnable))
		{
			return false;
		}
		if (_1)
		{
			return false;
		}
		if (m_env._0024JmC()._0024NAd(10000) < (int)(long)_1)
		{
			return true;
		}
		return false;
	}

	private bool _0024RdA(Fix64 _1, bool _1)
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanCritical))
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
		int num = ((IBattleActorCompOwner)m_env._0024DPC())._0024tNC()._0024NAd(10000);
		return (int)(long)_1 > num;
	}

	public Fix64 _0024sdA()
	{
		Fix64 fix = ((!m_conf.IsCommonSkill) ? m_owner._0024ubC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D) : m_owner._0024ubC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D));
		if (_0024PCA())
		{
			return fix + m_owner._0024ubC(PropertiesId.PropertiesId_AdditionalSingleSkillSelectRange_D);
		}
		if (_0024qCA())
		{
			return fix + m_owner._0024ubC(PropertiesId.PropertiesId_AdditionalAOESkillSelectRange_D);
		}
		return fix;
	}

	public Fix64 _0024SdA()
	{
		return m_owner._0024ubC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	protected Fix64 _0024tdA()
	{
		if (m_conf.IsCommonSkill)
		{
			return m_owner._0024ubC(PropertiesId.PropertiesId_CommonSkillSelectRangeMax_D);
		}
		return m_owner._0024ubC(PropertiesId.PropertiesId_SkillSelectRangeMax_D);
	}

	public IBattleActorEnv _0024TdA()
	{
		return ((IBattleActorCompOwner)m_owner)._0024tNC();
	}

	public void _0024udA(Grid2D _1)
	{
		m_centerGridForSeveralAoeSkill = _1;
	}

	public void _0024UdA(Grid2D _1)
	{
		m_centerEfxGridForSeveralAoeSkill = _1;
	}

	public void _0024vdA(Grid2D _1)
	{
		m_lookAtTargetGrid = _1;
	}

	public void _0024VdA()
	{
		m_overrideDamageShareFlag = true;
	}

	protected virtual int _0024SoC()
	{
		return m_skillPipeTargetList.Count;
	}

	public bool _0024wdA()
	{
		if (m_overrideDamageShareFlag)
		{
			return m_overrideDamageShareFlag;
		}
		return _0024HCA(SkillFlag.SkillFlag_DamageShare);
	}

	public bool _0024WdA()
	{
		return m_conf.IsCastOnDead;
	}

	public void _0024xdA(IActorSkillProxy _1)
	{
		m_skillProxy = _1;
	}

	public void _0024XdA(int _1)
	{
		m_specialSkillFlag |= SpecialSkillFlag.TempSkill;
		m_remainUseCount = _1;
	}

	public bool _0024ydA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.TempSkill) > (SpecialSkillFlag)0;
	}

	public int _0024YdA()
	{
		if (_0024ydA())
		{
			return m_remainUseCount;
		}
		return -1;
	}

	public void _0024zdA()
	{
		if (_0024ydA() && m_remainUseCount > 0)
		{
			m_remainUseCount--;
		}
	}

	public void _0024ZdA()
	{
		m_specialSkillFlag |= SpecialSkillFlag.ReinforceSkill;
	}

	public bool _0024aDA()
	{
		return (m_specialSkillFlag & SpecialSkillFlag.ReinforceSkill) > (SpecialSkillFlag)0;
	}

	public bool _0024ADA(int _1)
	{
		if (_1 > 0)
		{
			return (int)((uint)m_specialSkillFlag & (uint)_1) > 0;
		}
		return false;
	}

	public virtual int _0024toC()
	{
		return 0;
	}

	public void _0024bDA()
	{
		if (_0024TdA()._0024SYC().CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024GO = true;
		}
	}

	public bool _0024BDA()
	{
		return _0024GO;
	}

	public void _0024cDA(ActorSkillBase _1)
	{
		if (m_skillSign.HasValue && _0024EoC() && _0024foC() == _1._0024foC())
		{
			_1._0024IdA(m_skillSign);
		}
	}

	public virtual bool _0024ToC(BattleActorBase _1)
	{
		if (!_0024aDA())
		{
			return false;
		}
		if (_1._0024KbC()._0024ZiA(_0024AoC()))
		{
			return false;
		}
		m_env = ((IBattleActorCharCompOwner)_1)._0024xNC();
		if (m_env != null)
		{
			m_owner = m_env._0024ePC();
			m_charOwner = m_env._0024DPC();
			_0024teA();
		}
		return true;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024OIC()
	{
		return m_conf.BufIds;
	}

	protected void _0024CDA(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		BattleBase battleBase = (BattleBase)((IBattleActorCompOwner)m_charOwner)._0024tNC();
		bool obj = false;
		if (_0024MoC(_1, _1, _1))
		{
			_0024peA();
			_0024WoC();
			if (_0024gCA())
			{
				_0024nDA();
				m_owner._0024OBC().CurStage = BattleActionStage.BeforeCastSkill;
				_0024UoC();
			}
			m_owner._0024OBC().CurSkill = this;
			ContextState contextState = m_owner._0024OBC()._0024OyA();
			contextState.TriggeredSkill = this;
			_0024RDA();
			if (_0024gCA())
			{
				bool _2 = false;
				int _3 = 0;
				_0024xoC(ref _2, ref _3);
				_0024eDA(1);
				_0024jDA();
				_0024vDA();
				if (m_conf.TriggerBuf4SelfBeforeCastSkill > 0)
				{
					m_charOwner._0024jcC(m_conf.TriggerBuf4SelfBeforeCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024sDA();
				_0024RDA();
				_0024UDA();
				_0024uoC();
				m_processSkillHead.m_isTriggerCooperateDefend = _2;
				if (_2)
				{
					m_processSkillHead.m_cooperateDefenderId = m_cooperateDefender._0024EbC();
					m_processSkillHead.m_cooperateDefendBufId = _3;
				}
				_0024XDA(_1: true);
				_0024eDA(2);
			}
			else
			{
				_0024UDA();
				bool flag = true;
				if (m_skillProxy != null && m_skillProxy._0024xpC())
				{
					if (m_skillPipeTargetList != null && m_skillPipeTargetList.Count > 0)
					{
						Grid2D grid2D = m_skillPipeTargetList.get_Item(0)._0024pbC();
						Grid2D grid2D2 = ((m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024dH() : Grid2D.Null);
						m_processSkillHead = m_owner._0024Bab(m_owner, _0024dDA(), grid2D, grid2D2, m_skillPipeTargetList.get_Item(0)._0024EbC(), _1: true);
						flag = false;
					}
					else
					{
						m_skillProxy._0024WpC(_1: false);
					}
				}
				if (flag)
				{
					m_owner._0024Cab(m_owner, _0024dDA(), m_srcBufId);
				}
			}
			if (1 != 0)
			{
				if (_0024GO)
				{
					if (m_processSkillHead != null)
					{
						m_processSkillHead.m_isBreak = true;
					}
				}
				else if ((m_conf.IsCastOnDead || !m_owner._0024QbC()) && (!_0024VDA() || !_0024gCA()))
				{
					_0024IoC(_1, _1: false, _1);
				}
			}
			if (_0024gCA())
			{
				m_owner._0024OBC().CurStage = BattleActionStage.AfterCastSkill;
			}
			_0024gDA();
			m_owner._0024bab();
			if (_0024gCA())
			{
				m_owner._0024cab(m_owner);
				_0024wDA();
				_0024YoC();
				if (m_conf.TriggerBuf4SelfAfterCastSkill > 0)
				{
					m_charOwner._0024jcC(m_conf.TriggerBuf4SelfAfterCastSkill, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				_0024XDA(_1: false);
				m_owner._0024OBC().ActiveSkillAttackInfo = _0024tDA();
			}
			else
			{
				_0024wDA();
				if (m_skillProxy != null && m_skillProxy._0024xpC())
				{
					m_owner._0024cab(m_owner);
				}
				else
				{
					m_owner._0024dab(_0024dDA(), m_srcBufId);
				}
			}
			contextState.CurAttackInfo = _0024tDA();
			_0024iDA();
			_0024IDA();
			_0024RDA();
			_0024neA();
			if (_0024gCA())
			{
				_0024YDA();
				_0024feA();
				_0024geA();
				_0024ZoC(_1: false);
				m_env._0024JmC()._0024IAd();
				_0024WDA();
				_0024yDA();
				_0024zDA();
				_0024cOC();
				bool flag2 = _0024aeA();
				if (!flag2)
				{
					_0024ZDA(flag2);
				}
				_0024aOC();
				_0024AOC();
				_0024bOC();
				_0024iDA();
				_0024IDA(_1: true);
				m_owner._0024OBC().ActorPropSnapShot._0024TyA();
				_0024heA();
			}
			else
			{
				_0024beA();
				_0024iDA();
				_0024IDA(_1: true);
			}
			_0024GDA();
			if (_0024gCA())
			{
				_0024AeA();
			}
			_0024COC();
			_0024fDA();
			_0024voC(_1);
			FightCtx fightCtx = m_owner._0024OBC();
			if (fightCtx.ActionInitiatorActiveSkill == null || (fightCtx.ActionInitiatorActiveSkill == fightCtx.ActiveSkill && fightCtx.ActionInitiatorActiveSkill == this) || !fightCtx._0024pyA(fightCtx.ActionInitiatorActiveSkill._0024AoC()))
			{
				m_env._0024JmC()._0024xzC();
			}
			obj = true;
		}
		_0024noC();
		m_owner._0024OBC().CurSkill = null;
		_1?.Invoke(obj);
		if (_0024gO != null)
		{
			_0024gO();
		}
		battleBase?._0024wXA($"Actor:{m_charOwner._0024EbC()}({m_charOwner._0024QeC()}) cast skill {_0024AoC()} end");
	}

	private int _0024dDA()
	{
		if (m_skillProxy != null)
		{
			return m_skillProxy._0024VpC();
		}
		return _0024AoC();
	}

	protected bool _0024DDA(BattleGrid _1)
	{
		return _0024OEA(_1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter);
	}

	protected virtual void _0024uoC()
	{
		BattleGrid battleGrid = ((!_0024RCA() && m_skillPipeSelectGrid._0024JH()) ? m_skillPipeSelectGrid._0024kH() : m_skillPipeSelectGrid);
		Grid2D grid2D = ((m_skillPipeSelectGrid2 != null) ? m_skillPipeSelectGrid2._0024dH() : Grid2D.Null);
		int num = battleGrid._0024jH()?._0024EbC() ?? 0;
		m_processSkillHead = m_owner._0024Bab(m_owner, _0024AoC(), battleGrid._0024dH(), grid2D, num);
	}

	protected void _0024eDA(int _1)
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
				battleActorPropSnapshot.m_actorId = skillPipeTarget._0024EbC();
				battleActorPropSnapshot.m_actorSign = skillPipeTarget._0024gbC();
				ActorSkillNormalAttackBase actorSkillNormalAttackBase = battleActorChar._0024UeC();
				Fix64 value = actorSkillNormalAttackBase?._0024MdA() ?? battleActorChar.GetAttack();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, value));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, battleActorChar._0024WAC()));
				Fix64 value2 = actorSkillNormalAttackBase?._0024odA() ?? battleActorChar.GetSpirit();
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, value2));
				battleActorPropSnapshot.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, battleActorChar._0024XAC()));
				list.Add(battleActorPropSnapshot);
			}
		}
		if (!m_skillPipeTargetList.Contains(m_owner))
		{
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2 = new ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot();
			battleActorPropSnapshot2.m_actorId = m_owner._0024EbC();
			battleActorPropSnapshot2.m_actorSign = m_owner._0024gbC();
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Attack_F, _0024MdA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_PhysicDefend_F, m_owner._0024WAC()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_Spirit_F, _0024odA()));
			battleActorPropSnapshot2.m_props.Add(new KeyValuePair<PropertiesId, Fix64>(PropertiesId.PropertiesId_MagicDefend_F, m_owner._0024XAC()));
			list.Add(battleActorPropSnapshot2);
		}
		m_owner._0024Mab(list, _1);
	}

	protected abstract void _0024UoC();

	protected void _0024EDA(BattleActorChar _1)
	{
		if (_1 != null)
		{
			int num = _1._0024EbC();
			ActorPropSnapShotInfoBeforeCaskSkill actorPropSnapShot = m_owner._0024OBC().ActorPropSnapShot;
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrAtt, _1.GetAttack());
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrMag, _1.GetSpirit());
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrPhyDef, _1._0024WAC());
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrMagDef, _1._0024XAC());
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrCurHp, new Fix64(_1.GetCurrHp()));
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrCurHpPercent, new Fix64(_1.GetHpPercent()));
			actorPropSnapShot._0024SyA(num, CompareAttribute.AttrCritical, _1._0024ZAC());
		}
	}

	public void _0024fDA()
	{
		for (int i = 0; i < m_skillPipePosChangeList.Count; i++)
		{
			BattleActorBase battleActorBase = m_skillPipePosChangeList.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024tNC()._0024rad(battleActorBase._0024pbC())?._0024iH(battleActorBase, _1: false);
		}
		m_skillPipePosChangeList.Clear();
		m_skillPipeCanHandlePosChange = false;
	}

	public bool _0024FDA()
	{
		return m_skillPipeCanHandlePosChange;
	}

	protected void _0024gDA()
	{
	}

	protected void _0024GDA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			IBattleActorCompBasicCtx battleActorCompBasicCtx = ((IBattleActorCharCompOwner)skillPipeAffectTarget)._0024uNC();
			BattleActorBase battleActorBase = battleActorCompBasicCtx._0024vkC();
			DamageSourceInfo damageSourceInfo = battleActorCompBasicCtx._0024VkC();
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
			BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)battleActorBase2)._0024uNC()._0024vkC() as BattleActorChar;
			int num = 0;
			int num2 = 0;
			if (battleActorChar != null)
			{
				num = battleActorChar._0024EbC();
				num2 = battleActorChar._0024seC();
			}
			battleActorBase2._0024rZA(battleActorBase2, DeadType.DeadType_Normal, _1: true, 0, 0, num, num2);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			BattleActorBase battleActorBase3 = list2.get_Item(j);
			BattleActorChar battleActorChar2 = ((IBattleActorCharCompOwner)battleActorBase3)._0024uNC()._0024vkC() as BattleActorChar;
			int num3 = 0;
			int num4 = 0;
			if (battleActorChar2 != null)
			{
				num3 = battleActorChar2._0024EbC();
				num4 = battleActorChar2._0024seC();
			}
			battleActorBase3._0024rZA(battleActorBase3, DeadType.DeadType_Normal, _1: true, 0, 0, num3, num4);
		}
		m_env._0024JmC()._0024bab();
	}

	protected virtual void _0024voC(BattleGrid _1)
	{
		bool flag = false;
		if (m_conf.CanTriggerSelectFacilitie)
		{
			flag = true;
			BattleActorBase battleActorBase = null;
			if (m_conf.CanSelectFacilitie)
			{
				battleActorBase = _1._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
			}
			foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond)
			{
				if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie)
				{
					battleActorBase = _1._0024NH();
				}
			}
			if (battleActorBase is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie)
			{
				battleActorFacilitie.CurrentState._0024ucA(null, _1: true);
			}
		}
		if (m_conf.GroundBufID > 0)
		{
			flag = true;
			BattleActorBase _2 = null;
			m_owner._0024bab();
			int _3;
			if (m_conf.GroundBufGenerateRule)
			{
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
				{
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
					if (m_env._0024JmC()._0024CAd(m_conf.GroundBufID, (int)m_owner._0024kbC(), m_owner._0024JbC(), skillPipeTarget._0024pbC().m_x, skillPipeTarget._0024pbC().m_y, 0, out _2, out _3, m_owner))
					{
						(_2 as BattleActorGroundBuf)._0024FcA(m_owner._0024EbC());
						m_owner._0024Kab(m_owner, _2, 0, 0, m_owner._0024pbC());
					}
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			else
			{
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
				foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
				{
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
					BattleGrid battleGrid = skillPipeGrid;
					if (m_env._0024JmC()._0024CAd(m_conf.GroundBufID, (int)m_owner._0024kbC(), m_owner._0024JbC(), battleGrid._0024dH().m_x, battleGrid._0024dH().m_y, 0, out _2, out _3, m_owner))
					{
						(_2 as BattleActorGroundBuf)._0024FcA(m_owner._0024EbC());
						m_owner._0024Kab(m_owner, _2);
					}
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			}
			m_owner._0024bab();
		}
		if (m_conf.GroundBufConvert > 0)
		{
			flag = true;
			ConfigDataGroundBufConvertRule configDataGroundBufConvertRule = ConfigDataLoader.Instance.GetConfigDataGroundBufConvertRule(m_conf.GroundBufConvert);
			if (configDataGroundBufConvertRule != null)
			{
				if (m_conf.GroundBufGenerateRule)
				{
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
					{
						Grid2D grid2D = skillPipeTarget2._0024pbC();
						BattleGrid battleGrid2 = m_env._0024JmC()._0024rad(grid2D);
						_0024HDA(battleGrid2, configDataGroundBufConvertRule);
					}
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
				else
				{
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
					foreach (BattleGrid skillPipeGrid2 in m_skillPipeGridList)
					{
						m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
						BattleGrid battleGrid3 = skillPipeGrid2;
						_0024HDA(battleGrid3, configDataGroundBufConvertRule);
						m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
					}
					m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
				}
			}
		}
		if (m_conf.FacilitieID > 0)
		{
			flag = true;
			BattleActorBase _4 = null;
			m_owner._0024bab();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			foreach (BattleGrid skillPipeGrid3 in m_skillPipeGridList)
			{
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleGrid battleGrid4 = skillPipeGrid3;
				if (m_env._0024JmC()._0024cAd(m_conf.FacilitieID, 0, 10000, 7, m_owner._0024JbC(), battleGrid4._0024dH().m_x, battleGrid4._0024dH().m_y, 0, out _4, out var _, battleActorChar))
				{
					(_4 as BattleActorFacilitie)._0024rBA(battleActorChar);
					m_owner._0024Kab(m_owner, _4, 0, 0, m_owner._0024pbC());
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024bab();
		}
		if (m_conf.WeatherBufID > 0)
		{
			flag = true;
			_0024hDA(m_conf.WeatherBufID);
		}
		if (flag)
		{
			m_env._0024JmC()._0024JAd();
		}
	}

	private void _0024hDA(int _1)
	{
		ConfigDataWeatherBufInfo configDataWeatherBufInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufInfo(_1);
		if (configDataWeatherBufInfo == null)
		{
			return;
		}
		m_owner._0024bab();
		if (configDataWeatherBufInfo.ElapseTurn == 0 || _1 == 999)
		{
			IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_charOwner)._0024tNC();
			BattleActorWeatherBuf battleActorWeatherBuf = battleActorEnv._0024TYC();
			if (battleActorWeatherBuf != null)
			{
				battleActorWeatherBuf._0024SEC();
				battleActorWeatherBuf._0024oab(battleActorWeatherBuf, false);
				battleActorWeatherBuf._0024KcA();
				battleActorEnv._0024iZC();
			}
		}
		else
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024JmC()._0024DAd(m_owner, _1, (int)m_owner._0024kbC(), m_owner._0024JbC(), m_owner._0024pbC().m_x, m_owner._0024pbC().m_y, 0, out var _2, out var _) && _2 is BattleActorWeatherBuf)
			{
				m_owner._0024Kab(m_owner, _2);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024bab();
		}
	}

	private void _0024HDA(BattleGrid _1, ConfigDataGroundBufConvertRule _1)
	{
		if (_1 == null)
		{
			return;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024oH();
		if (battleActorGroundBuf == null || _1.NewGroundBuf.Count == 0 || !_1.OldGroundBuf.Contains(battleActorGroundBuf.Config.ID))
		{
			return;
		}
		_0024LO.Clear();
		for (int i = 0; i < _1.NewGroundBuf.Count; i++)
		{
			if (_1.NewGroundBuf.get_Item(i) != battleActorGroundBuf.Config.ID)
			{
				_0024LO.Add(_1.NewGroundBuf.get_Item(i));
			}
		}
		if (_0024LO.Count != 0)
		{
			BattleActorBase _2 = null;
			int index = m_env._0024JmC()._0024NAd(_0024LO.Count);
			battleActorGroundBuf._0024SEC();
			battleActorGroundBuf._0024oab(battleActorGroundBuf, false);
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024JmC()._0024CAd(_0024LO.get_Item(index), (int)m_owner._0024kbC(), m_owner._0024JbC(), _1._0024dH().m_x, _1._0024dH().m_y, 0, out _2, out var _, m_owner))
			{
				battleActorGroundBuf = _2 as BattleActorGroundBuf;
				battleActorGroundBuf._0024FcA(m_owner._0024EbC());
				m_owner._0024Kab(m_owner, _2, 0, 0, m_owner._0024pbC());
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	public void _0024iDA()
	{
		m_skillPipeAffectTargetList.Clear();
		m_skillPipeAffectTargetList.AddRange(m_skillPipeTargetList);
		if (!m_skillPipeAffectTargetList.Contains(m_owner))
		{
			m_skillPipeAffectTargetList.Add(m_owner);
		}
		FightCtx fightCtx = m_owner._0024OBC();
		AttackInfo currentAttackInfo = fightCtx.CurrentAttackInfo;
		if (currentAttackInfo != null)
		{
			foreach (AttackEffectInfo item in currentAttackInfo._0024UyA())
			{
				if (item != null && !m_skillPipeAffectTargetList.Contains(item.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item.m_destActor);
				}
			}
		}
		if (_0024wCA())
		{
			return;
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item2 in mapPassiveSkillAttackInfo.Value._0024UyA())
			{
				if (item2 != null && !m_skillPipeAffectTargetList.Contains(item2.m_destActor))
				{
					m_skillPipeAffectTargetList.Add(item2.m_destActor);
				}
			}
		}
	}

	protected void _0024IDA(bool _1 = false)
	{
		foreach (BattleActorBase skillPipeAffectTarget in m_skillPipeAffectTargetList)
		{
			skillPipeAffectTarget._0024oi(_1);
		}
	}

	public virtual void _0024VoC(BattleGrid _1, IEnumerable<BattleActorBase> _1 = null)
	{
		if (m_conf.CanBeATrigerSrc)
		{
			DebugUtility._0024Pdb("InnerSkill CantBeATriggerSrc skillId:" + _0024AoC());
		}
		else
		{
			_0024CDA(_1, null, _1, null, true);
		}
	}

	protected virtual bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		_0024noC(_1: true);
		if (_1 != null)
		{
			foreach (BattleActorBase item in _1)
			{
				if (!item._0024bCC(m_owner))
				{
					m_skillPipeTargetList.Add(item);
				}
			}
		}
		if (_1 != null)
		{
			m_skillPipeSelectGrid = _1;
			m_actorCharInSelectGrid = m_skillPipeSelectGrid._0024jH();
		}
		if (_1 != null)
		{
			m_skillPipeSelectGrid2 = _1;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024jH();
		}
		m_processSkillHead = null;
		m_skillPipeCanHandlePosChange = true;
		return true;
	}

	protected virtual void _0024woC(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		foreach (BattleGrid item in _1)
		{
			BattleActorBase battleActorBase = item._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
			if (battleActorBase != null && !battleActorBase._0024bCC(m_owner) && _0024PEA(battleActorBase._0024WbC(), m_conf.CastTargetFilterType) && !_1.Contains(battleActorBase))
			{
				_1.Add(battleActorBase);
			}
		}
		if (m_skillPipeSelectGrid != null && m_skillPipeSelectGrid != m_owner._0024WbC())
		{
			int num = _1.FindIndex((BattleActorBase battleActorBase2) => battleActorBase2._0024WbC() == m_skillPipeSelectGrid);
			if (num > 0)
			{
				BattleActorBase value = _1.get_Item(num);
				_1.set_Item(num, _1.get_Item(0));
				_1.set_Item(0, value);
			}
		}
	}

	protected virtual void _0024WoC()
	{
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Clear();
			m_skillPipeExtraLogicGridList.Clear();
			foreach (BattleGridInfo4Attack item in _0024KoC(m_skillPipeSelectGrid, _1: false, _1: false, m_skillPipeSelectGrid2))
			{
				m_skillPipeGridList.Add(item.m_battleGrid);
				if (item.m_extraLogic)
				{
					m_skillPipeExtraLogicGridList.Add(item.m_battleGrid);
				}
			}
			_0024woC(m_skillPipeGridList, m_skillPipeTargetList);
			if (m_conf.SkillTargetMax > 0 && m_skillPipeTargetList.Count > m_conf.SkillTargetMax)
			{
				int num = m_skillPipeTargetList.Count - m_conf.SkillTargetMax;
				for (int i = 0; i < num || m_skillPipeTargetList.Count == 0; i++)
				{
					int index = m_env._0024JmC()._0024NAd(m_skillPipeTargetList.Count);
					m_skillPipeTargetList.RemoveAt(index);
				}
			}
			_0024woC(m_skillPipeExtraLogicGridList, m_skillPipeExtraLogicTargetList);
		}
		else
		{
			m_skillPipeTargetList.RemoveAll((BattleActorBase battleActorBase) => !_0024PEA(battleActorBase._0024WbC(), m_conf.CastTargetFilterType));
		}
		_0024kDA();
		_0024KDA();
	}

	protected void _0024jDA()
	{
		if (!_0024gCA())
		{
			return;
		}
		if (_0024yCA())
		{
			m_owner._0024gBC(BattleActorAttackState.BattleActorAttackState_Attack);
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				skillPipeTarget._0024gBC(BattleActorAttackState.BattleActorAttackState_BeAttack);
			}
		}
	}

	protected void _0024JDA()
	{
		m_owner._0024gBC(BattleActorAttackState.BattleActorAttackState_Invalid);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024gBC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024gBC(BattleActorAttackState.BattleActorAttackState_Invalid);
		}
	}

	protected void _0024kDA()
	{
		m_owner._0024hBC(_1: true);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024hBC(_1: true);
		}
	}

	protected void _0024KDA()
	{
		m_skillPipeTargetGridList.Clear();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				m_skillPipeTargetGridList.Add(skillPipeTarget._0024WbC());
			}
		}
	}

	public bool _0024lDA(BattleGrid _1)
	{
		return m_skillPipeTargetGridList.Contains(_1);
	}

	protected void _0024LDA()
	{
		m_owner._0024hBC(_1: false);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024hBC(_1: false);
		}
	}

	protected void _0024mDA(BattleActorBase _1, BattleActorBase _1, ActorSkillBase _1)
	{
		_1._0024MBC(_1, _1);
		_1._0024nBC(_1, _1);
	}

	protected void _0024MDA(BattleActorBase _1, BattleActorBase _1)
	{
		_1._0024NBC();
		_1._0024oBC();
	}

	private void _0024nDA()
	{
		m_owner._0024bab();
		m_processSkillPipeLineBegin = m_owner._0024Dab(m_owner);
	}

	protected virtual void _0024xoC(ref bool _1, ref int _1)
	{
		if (!_0024HCA(SkillFlag.SkillFlag_ProtectIgnore) && m_skillPipeTargetList.Count != 0 && m_skillPipeTargetList.get_Item(0) is BattleActorChar battleActorChar)
		{
			BattleActorChar battleActorChar2 = battleActorChar._0024BEC(m_charOwner, this, out var _2);
			if (battleActorChar2 != null)
			{
				_1 = true;
				m_cooperateDefender = battleActorChar2;
				m_cooperateDefenderTarget = battleActorChar;
				m_skillPipeTargetList.get_Item(0)._0024hBC(_1: false);
				m_skillPipeTargetList.set_Item(0, (BattleActorBase)battleActorChar2);
				m_skillPipeTargetList.get_Item(0)._0024hBC(_1: true);
				_0024EDA(battleActorChar2);
				_2._0024WFC();
				m_owner._0024ODC(new CooperateDefendEventInfo
				{
					m_defender = battleActorChar2,
					m_defendTarget = battleActorChar,
					m_srcAttackActor = m_charOwner
				});
				battleActorChar2._0024wbC(new LogicEventCooperateDefend(battleActorChar2));
				_1 = _2._0024wK();
				m_owner._0024bab();
			}
		}
	}

	public BattleActorChar _0024NDA()
	{
		return m_cooperateDefenderTarget;
	}

	public BattleActorChar _0024oDA()
	{
		return m_cooperateDefender;
	}

	public bool _0024ODA()
	{
		return _0024SCA(SkillGroup.SkillGroup_Show);
	}

	protected bool _0024pDA()
	{
		if (!_0024ODA())
		{
			return false;
		}
		m_cooperateAttacker = m_charOwner._0024aEC((BattleActorChar)_0024oeA());
		if (m_cooperateAttacker == null)
		{
			return false;
		}
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_cooperateAttacker._0024YBC(CooperateAttackBufFuncTypes))
		{
			if (item == null)
			{
				continue;
			}
			if (item.ToTarget)
			{
				BattleActorBase battleActorBase = _0024oeA();
				if (battleActorBase != null)
				{
					BattleGrid battleGrid = ((battleActorBase != m_cooperateDefender) ? battleActorBase._0024WbC() : m_cooperateDefenderTarget._0024WbC());
					if (item._0024Xm(battleGrid))
					{
						actorBufCooperateAttack = item;
						break;
					}
				}
			}
			else if (item._0024Xm(m_charOwner._0024WbC()))
			{
				actorBufCooperateAttack = item;
				break;
			}
		}
		if (actorBufCooperateAttack == null)
		{
			DebugUtility._0024pdb("ActorSkillBase::CastSkillPipeLineDealWithFindCooperateAttacker find cooperateAttacker, but preferredCooperateBuf is null");
			return false;
		}
		if (m_cooperateAttacker != null)
		{
			m_env._0024JmC()._0024hAd(m_cooperateAttacker);
		}
		m_cooperateBufAttack = actorBufCooperateAttack;
		m_isCooperateAttackBefore = actorBufCooperateAttack._0024Wm();
		m_isCooperateAttackAfter = actorBufCooperateAttack._0024xm();
		return true;
	}

	protected void _0024PDA(bool _1)
	{
		bool flag = (_1 && m_isCooperateAttackBefore) || (!_1 && m_isCooperateAttackAfter);
		if ((m_cooperateAttacker != null && m_cooperateBufAttack != null) & flag)
		{
			m_owner._0024OBC().CooperateAttackStage = CooperateAttackStage.CooperateAttackStart;
			ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack actorSkillCooperateAttack = new ActorSkillNonNormalAttackBase.ActorSkillCooperateAttack((ActorSkillNonNormalAttackBase)m_cooperateAttacker._0024adC(m_cooperateBufAttack.SkillId));
			BattleActorChar battleActorChar = null;
			battleActorChar = ((!m_cooperateBufAttack.ToTarget) ? m_charOwner : _0024NeA());
			m_owner._0024bab();
			List<int> list = null;
			if (_1)
			{
				list = new List<int> { 1 };
			}
			ActionProcessAttackBase actionProcessAttackBase = actorSkillCooperateAttack._0024mFA(battleActorChar, list);
			AttackInfo attackInfo = actorSkillCooperateAttack._0024MFA();
			if (attackInfo != null)
			{
				_0024uDA(attackInfo);
			}
			m_owner._0024bab();
			ActionProcessAttackBase actionProcessAttackBase2 = actionProcessAttackBase;
			if (actionProcessAttackBase2 != null)
			{
				actionProcessAttackBase2.m_skillId = m_cooperateBufAttack.SkillId;
				actionProcessAttackBase2.m_changeedSign = _0024QDA();
				actionProcessAttackBase2._0024KZA(battleActorChar._0024EbC());
			}
			m_processSkillHead.m_isTriggerCooperateAttack = true;
			m_owner._0024pDC(new CooperateAttackEventInfo
			{
				m_srcActor = m_charOwner,
				m_cooperateAttacker = m_cooperateAttacker,
				m_attackTarget = battleActorChar
			});
			m_cooperateBufAttack._0024WFC();
			_0024eDA(3);
			m_cooperateAttacker._0024wbC(new LogicEventCooperateAttack(m_cooperateAttacker));
			m_owner._0024OBC().CooperateAttackStage = CooperateAttackStage.CooperateAttackEnd;
		}
	}

	protected void _0024qDA()
	{
		m_changeedSkillSign = _0024QDA();
	}

	private ActorSign? _0024QDA()
	{
		List<ActorBufBase> list = m_env._0024bPC(BufFuncType.BufFuncType_SkillSignChange);
		if (list.Count == 0)
		{
			return null;
		}
		return ((ActorBufSkillSignChange)list.get_Item(0))?.ChangedSign;
	}

	protected void _0024rDA()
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
		foreach (ActorBufSkillSignChange item in m_charOwner._0024wBC<ActorBufSkillSignChange>(BufFuncType.BufFuncType_SkillSignChange))
		{
			if (!item._0024fs())
			{
				m_charOwner._0024JcC(item);
			}
		}
	}

	protected void _0024RDA()
	{
		m_owner._0024PBC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget._0024PBC();
		}
	}

	protected void _0024sDA()
	{
		m_owner._0024OBC().CurStage = BattleActionStage.BeforeCastSkill;
		((BattleActorChar)m_owner)._0024qfC()._0024jMC(BattleStageType.BattleStageType_BeforeCastSkill, _1: true, 1, m_owner);
		_0024SDA(m_charOwner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024SDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024qfC()._0024jMC(BattleStageType.BattleStageType_BeforeCastSkill, _1: false, 1, m_owner);
			}
		}
	}

	private void _0024SDA(BattleActorBase _1)
	{
	}

	public AttackInfo _0024tDA()
	{
		return _0024lO;
	}

	protected void _0024TDA()
	{
		_0024lO = null;
	}

	protected void _0024uDA(AttackInfo _1)
	{
		_0024KO.Add(_1);
		_0024lO = _1;
	}

	public virtual IEnumerable<AttackInfo> _0024XoC()
	{
		return _0024KO;
	}

	protected void _0024UDA()
	{
		_0024OeA(_0024CeA(), _0024deA());
	}

	protected void _0024vDA()
	{
		_0024OeA(_0024BeA(), _0024ceA());
	}

	private bool _0024VDA()
	{
		if (!m_owner._0024gcC(false, true))
		{
			return _0024CCA();
		}
		return true;
	}

	protected abstract void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null);

	protected virtual bool _0024yoC()
	{
		return true;
	}

	protected void _0024wDA()
	{
		if (_0024KO.Count < 1)
		{
			return;
		}
		_0024lO = new AttackInfo();
		foreach (AttackInfo item in _0024KO)
		{
			_0024lO._0024VyA(item);
		}
		_0024lO.m_srcActor = m_charOwner;
		_0024lO.m_srcSkill = this;
	}

	protected virtual void _0024YoC()
	{
		_0024OeA(_0024DeA(), _0024eeA());
	}

	protected void _0024WDA()
	{
		_0024OeA(_0024EeA(), EnumerableEmptyRefs.EmptyListInts);
	}

	protected void _0024xDA(int _1)
	{
		if (m_charOwner != null && !m_charOwner._0024QbC() && _1 != 0)
		{
			m_charOwner._0024jcC(_1, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected void _0024XDA(bool _1)
	{
		if (m_conf.DisperseAhead != _1 || m_charOwner._0024QbC())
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
			skillPipeTarget._0024LcC(categories, disperseBufCount, _1: true, null, _1: false);
			num++;
			if (disperseTargetMax > 0 && num >= disperseTargetMax)
			{
				break;
			}
		}
	}

	protected void _0024yDA()
	{
		if (m_cooperateAttacker != null)
		{
			m_cooperateAttacker._0024XBC(BufFuncType.BufFuncType_AttachBuf4SelfFromCooperateAfterCastSkill);
			m_cooperateAttacker._0024XBC(BufFuncType.BufFuncType_AttachBufOrConvert4SelfFromCooperateAfterCastSkill);
		}
	}

	protected void _0024YDA()
	{
		((BattleActorChar)m_owner)._0024qfC()._0024kMC();
	}

	protected void _0024zDA()
	{
		((BattleActorChar)m_owner)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterCastSkill, _1: true, 1, m_owner);
		_0024SDA(m_owner);
		m_owner._0024Fab();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024SDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterCastSkill, _1: false, 2, m_owner);
			}
		}
		m_owner._0024gab();
		m_env._0024JmC()._0024JAd();
		((BattleActorChar)m_owner)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterCastSkill, _1: true, 2, m_owner);
	}

	protected void _0024ZDA(bool _1)
	{
		if (m_skillPipeSelectGrid == null)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024oeA();
		if (battleActorBase == null)
		{
			return;
		}
		BattleActorBase battleActorBase2 = m_skillPipeSelectGrid._0024jH();
		if (battleActorBase2 == null)
		{
			battleActorBase2 = battleActorBase;
		}
		if (battleActorBase == m_owner)
		{
			return;
		}
		List<ActorBufDamageByTargetLocationAfterOtherCastSkill> list = null;
		foreach (BattleActorChar item in ((IBattleActorCharCompOwner)m_owner)._0024tNC()._0024NqC())
		{
			if (item == battleActorBase || item == battleActorBase2 || ((item == m_owner) & _1))
			{
				continue;
			}
			foreach (ActorBufBase item2 in item._0024YBC(_0024MO))
			{
				if (!(item2 is ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill))
				{
					continue;
				}
				if (item == m_owner && !actorBufDamageByTargetLocationAfterOtherCastSkill._0024JGC())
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
			Grid2D ownerLocation = m_charOwner._0024pbC();
			list.Sort((ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill2, ActorBufDamageByTargetLocationAfterOtherCastSkill actorBufDamageByTargetLocationAfterOtherCastSkill3) =>
			{
				int num = Grid2D._0024YEb(actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024pbC(), ownerLocation);
				int num2 = Grid2D._0024YEb(actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024pbC(), ownerLocation);
				return (num == num2) ? (actorBufDamageByTargetLocationAfterOtherCastSkill2._0024al()._0024EbC() - actorBufDamageByTargetLocationAfterOtherCastSkill3._0024al()._0024EbC()) : (num - num2);
			});
		}
		using List<ActorBufDamageByTargetLocationAfterOtherCastSkill>.Enumerator enumerator3 = list.GetEnumerator();
		while (enumerator3.MoveNext() && !enumerator3.Current._0024CN(battleActorBase, battleActorBase2, m_charOwner))
		{
		}
	}

	protected bool _0024aeA()
	{
		bool flag = false;
		foreach (ActorBufTriggerGarrisonAttack item in m_owner._0024WBC<ActorBufTriggerGarrisonAttack>(BufFuncType.BufFuncType_TriggerGarrisonAttack))
		{
			if (item._0024WFC())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		foreach (ActorBufBase item2 in m_owner._0024YBC(_0024nO).ToList())
		{
			if (item2 is IActorBufTriggerBySkill actorBufTriggerBySkill && actorBufTriggerBySkill._0024lGC(this))
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024AeA()
	{
		((BattleActorChar)m_owner)._0024qfC()._0024KMC();
		_0024SDA(m_owner);
		m_owner._0024Fab();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				_0024SDA(skillPipeTarget);
				((BattleActorChar)skillPipeTarget)._0024qfC()._0024KMC();
			}
		}
		m_owner._0024gab();
	}

	protected void _0024beA()
	{
		((BattleActorChar)m_owner)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterSkill, _1: true, 1, m_owner);
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget != m_owner)
			{
				((BattleActorChar)skillPipeTarget)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterSkill, _1: false, 2, m_owner);
			}
		}
		((BattleActorChar)m_owner)._0024qfC()._0024jMC(BattleStageType.BattleStageType_AfterSkill, _1: true, 2, m_owner);
	}

	protected IEnumerable<int> _0024BeA()
	{
		return _0024hO;
	}

	protected IEnumerable<int> _0024ceA()
	{
		return _0024HO;
	}

	protected IEnumerable<int> _0024CeA()
	{
		return _0024iO;
	}

	protected IEnumerable<int> _0024deA()
	{
		return _0024IO;
	}

	protected IEnumerable<int> _0024DeA()
	{
		return _0024jO;
	}

	protected IEnumerable<int> _0024eeA()
	{
		return _0024JO;
	}

	protected IEnumerable<int> _0024EeA()
	{
		return _0024kO;
	}

	protected virtual void _0024zoC()
	{
	}

	protected void _0024feA()
	{
		if (m_owner._0024QbC())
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
			BattlePassiveMoveHelper._0024pCb(m_env._0024JmC(), m_charOwner, list4, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _1: true, m_conf.AttachBufIdWhenPassiveMoveResist);
			break;
		}
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
			{
				if (!((BattleActorChar)skillPipeTarget2)._0024PeC() || skillPipeTarget2._0024QbC())
				{
					continue;
				}
				Grid2D? grid2D2 = _0024JeA(m_env, this, m_charOwner, skillPipeTarget2 as BattleActorChar);
				if (grid2D2.HasValue)
				{
					ActionProcess actionProcess = m_owner._0024zZA(skillPipeTarget2, grid2D2.Value, _1: false, 0, 0);
					m_owner._0024nDC(skillPipeTarget2 as BattleActorChar);
					if (actionProcess != null && m_processSkillPipeLineBegin != null)
					{
						m_processSkillPipeLineBegin.m_passiveMoveProcessIdList.Add(actionProcess.m_id);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RandomShift:
			BattlePassiveMoveHelper._0024Ycb(m_env._0024JmC(), m_skillPipeSelectGrid, m_owner._0024PbC(), m_skillPipeTargetList, m_conf.PassiveMoveValue, 0, 0, m_owner);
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
			BattlePassiveMoveHelper._0024uCb(_0024aEA()._0024dH(), list2, out var , out var _2, out var _3, out var _4);
			BattlePassiveMoveHelper._0024qCb(m_env._0024JmC(), m_charOwner, , PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024aEA()._0024dH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024qCb(m_env._0024JmC(), m_charOwner, _2, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024aEA()._0024dH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024qCb(m_env._0024JmC(), m_charOwner, _3, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024aEA()._0024dH(), m_conf.AttachBufIdWhenPassiveMoveResist);
			BattlePassiveMoveHelper._0024qCb(m_env._0024JmC(), m_charOwner, _4, PassiveMoveType.PassiveMoveType_Push, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, _0024aEA()._0024dH(), m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattlePassiveMoveHelper._0024PCb(m_env._0024JmC(), m_charOwner, list5, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattlePassiveMoveHelper._0024QCb(m_env._0024JmC(), battleDir2, list6, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			if (m_charOwner._0024oeC() && m_charOwner is BattleActorFacilitie battleActorFacilitie)
			{
				Grid2D? grid2D = battleActorFacilitie._0024ecA();
				if (grid2D.HasValue)
				{
					BattleDir battleDir = GridUtility._0024gf(grid2D.Value);
					BattlePassiveMoveHelper._0024QCb(m_env._0024JmC(), battleDir, list3, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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
			BattlePassiveMoveHelper._0024sCb(m_env._0024JmC(), m_charOwner, list, m_conf.PassiveMove, m_conf.PassiveMoveValue, m_conf.AttachBufIdWhenBlockByPassiveMove, this, null, null, m_conf.AttachBufIdWhenPassiveMoveResist);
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

	public void _0024FeA(int _1)
	{
		BattleActorBase owner = m_owner;
		if (_1 > 0)
		{
			Dictionary<int, int> skillMoveDistanceByActor = m_env._0024JmC()._0024SYC().SkillMoveDistanceByActor;
			int key = owner._0024EbC();
			skillMoveDistanceByActor.TryGetValue(key, out var value);
			skillMoveDistanceByActor.set_Item(key, value + _1);
		}
		foreach (ActorBufAttachBuf4SelfFromAccumulatedMovement item in owner._0024WBC<ActorBufAttachBuf4SelfFromAccumulatedMovement>(BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
		{
			item._0024ck(_1);
		}
	}

	protected void _0024geA()
	{
		if (m_owner._0024QbC())
		{
			return;
		}
		BattleGrid battleGrid = null;
		switch (m_conf.PositiveMove)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
		{
			bool flag = m_conf.PassiveMove != PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2;
			BattlePassiveMoveHelper._0024vCb(m_env._0024JmC(), m_charOwner, this, _0024RCA(), flag);
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024bdb(m_env._0024JmC(), m_charOwner, this);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!_0024RCA())
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024dfb(m_skillPipeSelectGrid._0024dH(), m_owner._0024pbC());
			int num = int.MaxValue;
			battleGrid = null;
			BattleGrid battleGrid2 = null;
			for (int i = 0; i < m_skillPipeGridList.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024dfb(m_skillPipeGridList.get_Item(i)._0024dH(), m_owner._0024pbC());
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
				if (!m_skillPipeGridList.get_Item(i)._0024fH(m_charOwner))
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
			Grid2D grid2D3 = Grid2D._0024dfb(battleGrid2._0024dH(), m_owner._0024pbC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid = m_env._0024dPC(m_owner._0024pbC().m_x, m_owner._0024pbC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid = m_env._0024dPC(m_owner._0024pbC().m_x, m_owner._0024pbC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid = m_env._0024dPC(m_owner._0024pbC().m_x + grid2D3.m_x - 1, m_owner._0024pbC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid = m_env._0024dPC(m_owner._0024pbC().m_x + grid2D3.m_x + 1, m_owner._0024pbC().m_y);
				}
			}
			if (battleGrid != null)
			{
				_0024FeA(Grid2D._0024YEb(m_owner._0024pbC(), battleGrid._0024dH()));
				m_env._0024JmC()._0024dZC(m_charOwner, battleGrid._0024dH());
				m_owner._0024wZA(m_owner, battleGrid._0024dH(), _1: true, 0, 0);
				m_owner._0024nDC(m_owner as BattleActorChar);
			}
			break;
		}
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			battleGrid = m_skillPipeSelectGrid;
			if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter)
			{
				m_owner._0024zZA(m_owner, m_skillPipeSelectGrid._0024dH(), _1: true, 0, 0);
				m_env._0024JmC()._0024dZC(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024dH());
				_0024KeA(m_owner);
				m_charOwner._0024nDC(m_owner as BattleActorChar);
				m_charOwner._0024NDC(m_owner._0024EbC());
			}
			break;
		case PositveMoveType.PositveMoveType_ReversePush:
			BattlePassiveMoveHelper._0024Bdb(m_env._0024JmC(), m_charOwner, m_conf.PositiveMoveValue, this);
			break;
		case PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange:
			break;
		}
	}

	protected virtual void _0024ZoC(bool _1)
	{
	}

	protected virtual void _0024aOC()
	{
		if (_0024OCA())
		{
			BattleActorChar battleActorChar = _0024NeA();
			if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024FyA(m_owner, battleActorChar) || !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)) && battleActorChar != m_owner && !m_owner._0024QbC())
			{
				_0024keA(battleActorChar);
				m_owner._0024nDC(battleActorChar);
				m_owner._0024nDC(m_charOwner);
			}
		}
	}

	protected virtual void _0024AOC()
	{
		if (m_charOwner._0024QbC() || m_charOwner._0024xbC() == m_charOwner._0024WbC() || m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		foreach (ActorBufTriggerable item in m_owner._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_GotoOrgPosition))
		{
			if (item._0024WFC())
			{
				Grid2D grid2D = m_charOwner._0024xbC()._0024dH();
				if (m_charOwner != null && !m_charOwner._0024QbC() && Grid2D._0024afb(m_charOwner._0024pbC(), grid2D))
				{
					m_env._0024JmC()._0024dZC(m_charOwner, grid2D);
					m_env._0024JmC()._0024QZA(m_charOwner, grid2D);
					m_env._0024JmC()._0024bab();
				}
				break;
			}
		}
	}

	protected virtual void _0024bOC()
	{
		if (m_charOwner._0024QbC())
		{
			return;
		}
		foreach (ActorBufTurnBackTime item in m_owner._0024WBC<ActorBufTurnBackTime>(BufFuncType.BufFuncType_TurnBackTime))
		{
			item._0024lU(_0024AoC());
		}
	}

	protected void _0024GeA()
	{
	}

	private void _0024heA()
	{
		m_owner._0024eab(m_owner);
		m_owner._0024bab();
	}

	protected virtual void _0024BOC(int _1, int _1)
	{
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024QbC())
		{
			charOwner._0024hcC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024hcC(BufDetachPeriod.BufDetachPeriod_AfterAttack);
		}
	}

	protected virtual void _0024cOC()
	{
		m_owner._0024bab();
		BattleActorChar charOwner = m_charOwner;
		if (charOwner != null && !charOwner._0024QbC())
		{
			charOwner._0024hcC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			skillPipeTarget?._0024hcC(BufDetachPeriod.BufDetachPeriod_AfterCastSkill);
		}
		m_owner._0024bab();
	}

	protected virtual void _0024COC()
	{
		m_owner._0024bab();
		_0024rDA();
		_0024HeA(m_charOwner);
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			_0024HeA(skillPipeTarget);
		}
		if (m_cooperateDefenderTarget != null)
		{
			_0024HeA(m_cooperateDefenderTarget, _1: false);
		}
		m_owner._0024bab();
	}

	private void _0024HeA(BattleActorChar _1, bool _1 = true)
	{
		if (_1 == null || _1._0024QbC())
		{
			return;
		}
		if (_1)
		{
			_1._0024hcC(BufDetachPeriod.BufDetachPeriod_SkillEnd);
		}
		IBattleActorCompBufContainer battleActorCompBufContainer = ((IBattleActorCompOwner)_1)._0024WNC();
		List<ActorBufBase> list = null;
		foreach (ActorBufBase item in battleActorCompBufContainer._0024uBC())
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
			else if (item._0024Ol() && !_0024wCA())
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
			battleActorCompBufContainer._0024JcC(item2);
		}
	}

	public Grid2D? _0024ieA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024FyA(_1, _1) && _1._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		Grid2D grid2D = m_owner._0024pbC();
		return BattlePassiveMoveHelper._0024mCb(m_env._0024JmC(), _1, grid2D);
	}

	public Grid2D? _0024IeA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (_1._0024pbC().m_x != _1._0024pbC().m_x && _1._0024pbC().m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024pbC().m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1._0024pbC().m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024pbC().m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024pbC().m_x + j, _1._0024pbC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024pbC().m_x - j, _1._0024pbC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024WbC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024CPC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if ((battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC()) || !battleGrid._0024fH(_1))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024tNC()._0024EAd(_1, list2);
			_1._0024ybC();
			_1._0024zbC();
			_1._0024YbC();
		}
		return result;
	}

	public Grid2D? _0024jeA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			return null;
		}
		if (_1._0024pbC().m_x != _1._0024pbC().m_x && _1._0024pbC().m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024pbC().m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1._0024pbC().m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024pbC().m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024pbC().m_x + j, _1._0024pbC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024pbC().m_x - j, _1._0024pbC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024WbC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024CPC(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if ((battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC()) || !battleGrid._0024fH(_1))
			{
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024tNC()._0024EAd(_1, list2);
			_1._0024ybC();
			_1._0024zbC();
			_1._0024YbC();
		}
		return result;
	}

	public Grid2D? _0024JeA(ISkillEnv _1, ActorSkillBase _1, BattleActorChar _1, BattleActorChar _1)
	{
		Grid2D? grid2D = null;
		if (_1 == m_cooperateDefender)
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024pbC();
		switch (_1._0024jCA())
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024IeA(_1, _1, _1, _1, _1.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024jeA(_1, _1, _1, _1, _1.m_conf.PassiveMoveValue);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024ieA(_1, _1, _1, _1);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024afb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				_0024KeA(_1);
			}
		}
		return grid2D;
	}

	public void _0024keA(BattleActorChar _1)
	{
		BattleGrid battleGrid = m_charOwner._0024WbC();
		BattleGrid battleGrid2 = _1._0024WbC();
		if (!battleGrid._0024FH(_1._0024jI()) || !battleGrid2._0024FH(m_charOwner._0024jI()))
		{
			return;
		}
		bool flag = m_conf.PassiveMove == PassiveMoveType.PassiveMoveType_Exchange;
		if (!flag)
		{
			foreach (ActorBufTriggerable item in m_owner._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition))
			{
				if (item._0024WFC())
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_env._0024JmC()._0024dZC(m_charOwner, Grid2D.Null);
			m_env._0024JmC()._0024dZC(_1, Grid2D.Null);
			m_env._0024JmC()._0024dZC(m_charOwner, battleGrid2._0024dH());
			m_env._0024JmC()._0024dZC(_1, battleGrid._0024dH());
			_0024KeA(_1);
			m_env._0024JmC()._0024QZA(m_charOwner, battleGrid2._0024dH());
			m_env._0024JmC()._0024QZA(_1, battleGrid._0024dH());
			m_env._0024JmC()._0024bab();
		}
	}

	public void _0024KeA(BattleActorBase _1)
	{
		if (!m_skillPipePosChangeList.Contains(_1))
		{
			m_skillPipePosChangeList.Add(_1);
		}
	}

	public void _0024leA(BattleActorBase _1)
	{
		if (!m_skillPipeReviveList.Contains(_1))
		{
			m_skillPipeReviveList.Add(_1);
		}
	}

	public IEnumerable<BattleActorBase> _0024LeA(bool _1)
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

	protected virtual void _0024noC(bool _1 = false)
	{
		_0024JDA();
		_0024LDA();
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
		_0024KO.Clear();
		_0024lO = null;
		if (_1)
		{
			_0024GO = false;
		}
		_0024JdA(0);
		_0024mO = null;
		m_skillPipeTargetGridList.Clear();
		m_skillPipeReviveList.Clear();
	}

	protected virtual bool _0024dOC(BattleActorBase _1)
	{
		return true;
	}

	protected void _0024meA(AttackStage _1)
	{
		if (_0024gCA())
		{
			m_owner._0024OBC().AttackStage = _1;
		}
	}

	protected void _0024MeA()
	{
		if (_0024gCA())
		{
			m_owner._0024OBC().AttackStage = AttackStage.NormalAttackStage_None;
		}
	}

	protected void _0024neA()
	{
		int  = _0024hCA();
		if ( <= 0)
		{
			return;
		}
		foreach (ActorBufBanCDByBuffLevel item in m_owner._0024wBC<ActorBufBanCDByBuffLevel>(BufFuncType.BufFuncType_BanCDByBuffLevel))
		{
			item._0024qK(this, ref );
			if ( <= 0)
			{
				break;
			}
		}
		if ( > 0)
		{
			_0024ECA();
		}
		else
		{
			_0024bCA(_1: true);
		}
	}

	public BattleActorChar _0024NeA()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024PeC())
			{
				return skillPipeTarget;
			}
		}
		return null;
	}

	protected BattleActorBase _0024oeA()
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return null;
		}
		return m_skillPipeTargetList.get_Item(0);
	}

	protected void _0024OeA(IEnumerable<int> _1, IEnumerable<int> _1, IEnumerable<BattleActorBase> _1 = null)
	{
		if (m_charOwner != null && !m_charOwner._0024QbC())
		{
			foreach (int item in _1)
			{
				if (item != 0)
				{
					m_charOwner._0024jcC(item, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		if (m_charOwner != null && m_charOwner._0024QbC())
		{
			return;
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		foreach (int item2 in _1)
		{
			if (item2 == 0)
			{
				continue;
			}
			foreach (BattleActorBase item3 in _1 ?? m_skillPipeTargetList)
			{
				if (item3 is BattleActorChar battleActorChar && !battleActorChar._0024QbC())
				{
					battleActorChar._0024jcC(item2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
					m_owner._0024nab(m_owner, ProcessType.ProcessType_BlockBar);
				}
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
	}

	protected virtual Grid2D _0024DOC()
	{
		return Grid2D._0024dfb(_0024aEA()._0024dH(), m_owner._0024pbC());
	}

	protected void _0024peA()
	{
		if (_0024aEA() == null)
		{
			_0024mO = new Grid2D(0, 0);
			return;
		}
		Grid2D value = _0024DOC();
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
		_0024mO = value;
	}

	public Grid2D? _0024PeA()
	{
		return _0024mO;
	}

	public BattleActorChar _0024qeA()
	{
		return m_cooperateAttacker;
	}

	public ActorBufCooperateAttack _0024QeA()
	{
		return m_cooperateBufAttack;
	}

	public ActorSkillBase _0024reA()
	{
		if (m_cooperateAttacker == null)
		{
			return null;
		}
		if (m_cooperateBufAttack == null)
		{
			return null;
		}
		return m_cooperateAttacker._0024adC(m_cooperateBufAttack.SkillId);
	}

	public ActorSkillBase _0024ReA()
	{
		return m_damageByTargetSkill;
	}

	public void _0024seA(ActorSkillBase _1)
	{
		m_damageByTargetSkill = _1;
	}

	protected void _0024SeA(ISkillEnv _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_OugiSkillTrigered);
		_1._0024hPC(logicEventDefault);
	}

	protected void _0024teA()
	{
		_0024TeA();
		_0024ueA();
		_0024NO = m_env._0024tmC(this);
	}

	private void _0024TeA()
	{
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024qw(properties.Id);
		}
	}

	private void _0024ueA()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (CommonPropertyInfo properties in m_conf.PropertiesList)
		{
			int num = PropertiesCalculater._0024Qw(properties.Id);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	private bool _0024eOC(int _1)
	{
		return (_0024GOC() & (uint)(1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eOC
		return this._0024eOC(_1);
	}

	protected virtual bool _0024EOC(int _1)
	{
		return (_0024GOC() & (uint)(1 << _1)) != 0;
	}

	private bool _0024fOC(PropertiesId _1)
	{
		return _0024FOC(_1);
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fOC
		return this._0024fOC(_1);
	}

	protected virtual bool _0024FOC(PropertiesId _1)
	{
		if (m_conf.PropIdFlags == null)
		{
			return false;
		}
		return m_conf.PropIdFlags.Get((int)_1);
	}

	private int _0024gOC()
	{
		return _0024GOC();
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gOC
		return this._0024gOC();
	}

	protected virtual int _0024GOC()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024hOC(PropertiesId _1, out Fix64 _1)
	{
		return _0024HOC(_1, out _1);
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hOC
		return this._0024hOC(_1, out _1);
	}

	protected virtual bool _0024HOC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024veA(_1, out _1))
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

	private bool _0024iOC(PropertiesId _1, out Fix64 _1)
	{
		return _0024IOC(_1, out _1);
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iOC
		return this._0024iOC(_1, out _1);
	}

	protected virtual bool _0024IOC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024veA(_1, out _1))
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

	private bool _0024jOC(PropertiesId _1, out Fix64 _1)
	{
		return _0024JOC(_1, out _1);
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jOC
		return this._0024jOC(_1, out _1);
	}

	protected virtual bool _0024JOC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024veA(_1, out _1))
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

	private bool _0024kOC(PropertiesId _1, out Fix64 _1)
	{
		return _0024KOC(_1, out _1);
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kOC
		return this._0024kOC(_1, out _1);
	}

	protected virtual bool _0024KOC(PropertiesId _1, out Fix64 _1)
	{
		if (_0024veA(_1, out _1))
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

	private bool _0024lOC(PropertiesId _1, out Fix64 _1)
	{
		return _0024UeA(_1, out _1);
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lOC
		return this._0024lOC(_1, out _1);
	}

	protected bool _0024UeA(PropertiesId _1, out Fix64 _1)
	{
		if (_0024veA(_1, out _1))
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

	public bool _0024veA(PropertiesId _1, out Fix64 _1)
	{
		if (m_overridePropertyDictionary.TryGetValue(_1, out var value))
		{
			_1 = new Fix64(value);
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	public void _0024VeA(PropertiesId _1, int _1)
	{
		m_overridePropertyDictionary.set_Item(_1, _1);
	}

	private void _0024LOC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LOC
		this._0024LOC(_1);
	}

	private void _0024mOC(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mOC
		this._0024mOC(_1);
	}

	protected Fix64 _0024weA(PropertiesId _1)
	{
		return _0024NO._0024ubC(_1);
	}

	protected bool _0024WeA(PropertiesId _1)
	{
		return _0024NO._0024iIC(_1);
	}

	public void _0024ioC(ISkill _1)
	{
		if (!m_overridePropertyDictionary.Any() || !(_1 is ActorSkillBase actorSkillBase))
		{
			return;
		}
		foreach (KeyValuePair<PropertiesId, int> item in m_overridePropertyDictionary)
		{
			actorSkillBase._0024VeA(item.Key, item.Value);
		}
		m_overridePropertyDictionary.Clear();
	}

	public virtual List<BattleGridInfo4Select> _0024MOC(BattleGrid _1, bool _1 = false, bool _1 = true)
	{
		SkillFormType skillFormType = _0024fEA();
		BattleDir? battleDir = _0024REA(null);
		ListUsePool<BattleGrid> listUsePool = _0024JEA(_1, skillFormType, battleDir);
		List<BattleGridInfo4Select> _2 = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		foreach (BattleGrid item in listUsePool)
		{
			if ((item._0024BH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024MZc() || m_charOwner._0024xI(item, battleCompMap)))
			{
				_2.Add(new BattleGridInfo4Select
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024Hf();
		if (_1 && skillFormType != SkillFormType.SkillFormType_Dir)
		{
			m_owner._0024QcC(ref _2, (BattleGrid battleGrid, BattleActorChar battleActorChar) =>
			{
				IBattleCompMap battleCompMap2 = ((IBattleCompOwner)_0024TdA())._0024OyC();
				if (battleGrid._0024BH() == GridType.GridType_Invalid && _0024fEA() != SkillFormType.SkillFormType_Dir)
				{
					return false;
				}
				return (!battleCompMap2._0024MZc() || battleActorChar._0024xI(battleGrid, battleCompMap2)) ? true : false;
			}, _1, _0024AoC());
		}
		_0024KEA(_2, _1);
		_0024yeA(_2, _1);
		return _2;
	}

	private bool _0024xeA(BattleGrid _1, BattleActorChar _1)
	{
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		if (_1._0024BH() == GridType.GridType_Invalid && _0024fEA() != SkillFormType.SkillFormType_Dir)
		{
			return false;
		}
		if (battleCompMap._0024MZc() && !_1._0024xI(_1, battleCompMap))
		{
			return false;
		}
		return true;
	}

	public List<BattleGridInfo4Select> _0024XeA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		BattleGrid battleGrid = _0024koC(_1);
		SkillFormType skillFormType = _0024GEA();
		ListUsePool<BattleGrid> listUsePool = _0024JEA(battleGrid, skillFormType, null);
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>(listUsePool.Count);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		BattleActorChar battleActorChar = _1._0024jH();
		foreach (BattleGrid item2 in listUsePool)
		{
			if ((item2._0024BH() != GridType.GridType_Invalid || skillFormType == SkillFormType.SkillFormType_Dir) && (!battleCompMap._0024MZc() || m_charOwner._0024xI(item2, battleCompMap)))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item2
				};
				if (item2 != _1 && _0024loC(item2, battleActorChar, _1) && _0024nOC(item2, battleActorChar))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024Hf();
		_0024yeA(list, _1);
		return list;
	}

	protected virtual bool _0024nOC(BattleGrid _1, BattleActorChar _1)
	{
		return true;
	}

	protected virtual BattleGrid _0024koC(BattleGrid _1)
	{
		return _1;
	}

	private static void _0024yeA(IList<BattleGridInfo4Select> _1, BattleGrid _1)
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

	public virtual bool _0024NOC()
	{
		return true;
	}

	protected virtual BattleDir _0024oOC(BattleGrid _1, BattleGrid _1)
	{
		return m_env._0024ePC()._0024qbC(_1._0024dH());
	}

	protected virtual BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		if (_0024DEA())
		{
			return m_owner._0024WbC();
		}
		return _1;
	}

	public virtual List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		BattleDir value = _0024oOC(_1, _1);
		BattleGrid battleGrid = _0024OOC(_1, _1);
		SkillFormType skillFormType = (_1.HasValue ? _1.Value : _0024HEA(_1));
		ListUsePool<BattleGrid> listUsePool = _0024JEA(battleGrid, skillFormType, _0024REA(value));
		if (listUsePool == null)
		{
			DebugUtility._0024Pdb("InvalidEffectForm:" + _0024AoC());
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> _2 = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024BH() != GridType.GridType_Invalid || !_0024NOC())
			{
				_2.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = item
				});
			}
		}
		listUsePool._0024Hf();
		if (_1)
		{
			m_owner._0024QcC(ref _2, (BattleGrid battleGrid2, BattleActorChar battleActorChar) => (battleGrid2._0024BH() != GridType.GridType_Invalid || !_0024NOC()) ? true : false, _1, _0024AoC());
		}
		_0024lEA(_2);
		_0024rOC(_2, _1, _1);
		ListUsePool<BattleGrid> listUsePool2 = _0024kEA(battleGrid, _0024HEA(_1), value);
		if (listUsePool2 != null)
		{
			_0024LEA(_2, listUsePool2);
			listUsePool2._0024Hf();
		}
		_0024zeA(_2, _1);
		return _2;
	}

	public virtual List<BattleGridInfo4Attack> _0024pOC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null)
	{
		return EnumerableEmptyRefs.Empty4AttGridLst;
	}

	private bool _0024YeA(BattleGrid _1, BattleActorChar _1)
	{
		if (_1._0024BH() == GridType.GridType_Invalid && _0024NOC())
		{
			return false;
		}
		return true;
	}

	protected static void _0024zeA(IList<BattleGridInfo4Attack> _1, BattleGrid _1)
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

	public virtual List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleDir value = _0024oOC(_1, _1);
		BattleGrid battleGrid = _0024OOC(_1, _1);
		ListUsePool<BattleGrid> listUsePool = _0024JEA(battleGrid, _0024jEA(_1), _0024REA(value));
		SkillCastTargetFilterType skillCastTargetFilterType = _0024QEA();
		foreach (BattleGrid item in listUsePool)
		{
			if (_0024qEA(item, skillCastTargetFilterType, out var _2))
			{
				if (_2 == null)
				{
					_2 = item._0024jH();
				}
				if (!list.Contains(_2))
				{
					list.Add(_2);
				}
			}
		}
		listUsePool._0024Hf();
		return new List<BattleActorChar>(list);
	}

	public virtual bool _0024qOC(BattleGrid _1, BattleGrid _1)
	{
		return _1 == _1;
	}

	public List<BattleActorBase> _0024ZeA()
	{
		return m_skillPipeTargetList;
	}

	public BattleGrid _0024aEA()
	{
		return m_skillPipeSelectGrid;
	}

	public BattleGrid _0024AEA()
	{
		return m_skillPipeSelectGrid2;
	}

	public BattleActorChar _0024bEA()
	{
		return m_actorCharInSelectGrid;
	}

	public BattleActorChar _0024BEA()
	{
		return m_actorCharInSelectGrid2;
	}

	public List<BattleGrid> _0024cEA()
	{
		return m_skillPipeGridList;
	}

	public List<BattleGrid> _0024CEA()
	{
		return m_skillPipeExtraLogicGridList;
	}

	public List<BattleActorBase> _0024dEA()
	{
		return m_skillPipeExtraLogicTargetList;
	}

	public bool _0024DEA()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident2 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident4 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident6 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident8 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Trident9 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line2by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line8by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by19 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line16by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line15by33 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by5 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by7 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line5by3NoLine5by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line6by3NoLine6by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line7by3NoLine7by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_Line4by3NoLine4by1 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides1by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides2by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides3by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides4by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides5by3 || m_conf.CastAreaFormType == SkillFormType.SkillFormType_DirBothSides6by3)
		{
			return true;
		}
		return false;
	}

	protected SkillFormType _0024eEA()
	{
		return m_conf.GridSelectFormType;
	}

	public SkillFormType _0024EEA()
	{
		return m_conf.CastAreaFormType;
	}

	public SkillFormType _0024fEA()
	{
		int ;
		return _0024FEA(out );
	}

	public SkillFormType _0024FEA(out int _1)
	{
		return _0024gEA(_0024eEA(), out _1);
	}

	protected SkillFormType _0024gEA(SkillFormType _1, out int _1)
	{
		_1 = 0;
		if (_0024dCA())
		{
			return _1;
		}
		int num = (int)(long)_0024sdA();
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
		int num2 = (int)(long)_0024tdA();
		if (num2 != 0)
		{
			skillFormType = SkillRangeInfoHelper.GetSkillSelectFormByFixedSelectRange(skillFormType, num2, ref _1);
		}
		return skillFormType;
	}

	public SkillFormType _0024GEA()
	{
		int ;
		return _0024gEA(_0024hEA(), out );
	}

	protected SkillFormType _0024hEA()
	{
		return m_conf.GridSelectFormType2;
	}

	public SkillFormType _0024HEA(BattleGrid _1)
	{
		int num = 0;
		if (!_0024dCA())
		{
			num = (int)(long)_0024SdA();
		}
		if (num == 0)
		{
			SkillFormType skillFormType = _0024EEA();
			return _0024iEA(skillFormType, _1);
		}
		return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(m_conf.CastAreaFormType, num);
	}

	private SkillFormType _0024iEA(SkillFormType _1, BattleGrid _1)
	{
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToFarWithSelect && _1 != null && _0024IEA(_1))
		{
			switch (Grid2D._0024YEb(m_owner._0024WbC()._0024dH(), _1._0024dH()))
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

	private static bool _0024IEA(SkillFormType _1)
	{
		if (_1 != SkillFormType.SkillFormType_Line1 && _1 != SkillFormType.SkillFormType_Line2 && _1 != SkillFormType.SkillFormType_Line3 && _1 != SkillFormType.SkillFormType_Line4 && _1 != SkillFormType.SkillFormType_Line5 && _1 != SkillFormType.SkillFormType_Line6 && _1 != SkillFormType.SkillFormType_Line7 && _1 != SkillFormType.SkillFormType_Line8)
		{
			return _1 == SkillFormType.SkillFormType_Line9;
		}
		return true;
	}

	public SkillFormType _0024jEA(BattleGrid _1)
	{
		if (_0024SCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		if (_0024SCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillFormType.SkillFormType_Rhombus2;
		}
		if (_0024SCA(SkillGroup.SkillGroup_CooperateAttack) || _0024SCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillFormType.SkillFormType_Rhombus1to2;
		}
		return _0024HEA(_1);
	}

	protected ListUsePool<BattleGrid> _0024JEA(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		bool flag = m_charOwner != null && m_charOwner._0024LI();
		bool flag2 = false;
		if (flag && _0024QOC())
		{
			flag2 = Grid2D._0024ZEb(m_charOwner._0024WbC()._0024dH(), _1._0024dH());
		}
		int num = 0;
		if (m_conf.GridSelectParam.Count > 0)
		{
			num += m_conf.GridSelectParam.get_Item(0);
			if (num > 0 && _1.HasValue)
			{
				Grid2D grid2D = _1._0024dH();
				Grid2D value = _1.Value._0024Ff().Value;
				for (int i = 1; i <= num; i++)
				{
					BattleGrid battleGrid = m_env._0024dPC(grid2D.X + value.X * i, grid2D.Y + value.Y * i);
					if (battleGrid == null)
					{
						break;
					}
					_1 = battleGrid;
				}
			}
		}
		return m_env._0024EPC(_1, _1, _1, flag, flag2, num);
	}

	protected virtual bool _0024QOC()
	{
		return true;
	}

	protected ListUsePool<BattleGrid> _0024kEA(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return m_env._0024fPC(_1, _1, _1);
	}

	protected void _0024KEA(List<BattleGridInfo4Select> _1, bool _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if ((_1 && _0024SOC(_1.get_Item(i).m_battleGrid)) || _0024JoC(_1.get_Item(i).m_battleGrid))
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

	protected void _0024lEA(List<BattleGridInfo4Attack> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_0024PEA(_1.get_Item(i).m_battleGrid, m_conf.CastTargetFilterType))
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

	public virtual void _0024rOC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
	}

	protected void _0024LEA(List<BattleGridInfo4Attack> _1, ListUsePool<BattleGrid> _1)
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

	protected virtual bool _0024ROC(BattleGrid _1)
	{
		List<BattleGridInfo4Select> list = _0024MOC(m_env._0024ePC()._0024WbC());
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

	protected virtual bool _0024JoC(BattleGrid _1)
	{
		return _0024mEA(_1, false, false);
	}

	protected virtual bool _0024sOC(BattleGrid _1)
	{
		return _0024mEA(_1, false, true);
	}

	protected virtual bool _0024SOC(BattleGrid _1)
	{
		return _0024mEA(_1, true, false);
	}

	private bool _0024mEA(BattleGrid _1, bool _1, bool _1 = false)
	{
		if (!_0024OEA(_1, m_conf.GridSelectCond, m_conf.GridSelectBufCategoryFilter, _1))
		{
			if (_1)
			{
				DebugUtility._0024Pdb("CheckSelectGridCommonImpl is false.");
			}
			return false;
		}
		BattleActorBase battleActorBase = _1._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (battleActorBase != null && battleActorBase._0024bCC(m_owner))
		{
			if (_1)
			{
				DebugUtility._0024Pdb("targetId={0} {1} teamType={2} IsImmuneSkillAndBufSelect", battleActorBase._0024EbC(), battleActorBase._0024WbC(), battleActorBase._0024kbC());
			}
			return false;
		}
		if (!_0024mCA() || !m_owner._0024EDC())
		{
			if (m_conf.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere))
			{
				return true;
			}
			if (!_1 && battleActorBase != null && !BattleTeamTypeRelationship._0024FyA(m_owner, battleActorBase) && _0024fEA() != SkillFormType.SkillFormType_Dir && !m_owner._0024BCC(battleActorBase, _1))
			{
				if (_1)
				{
					DebugUtility._0024Pdb("targetId={0} {1} teamType={2} CanSelectEnemy is false.", battleActorBase._0024EbC(), battleActorBase._0024WbC(), battleActorBase._0024kbC());
					m_owner._0024BCC(battleActorBase, _1: true);
					_0024MEA(m_owner, battleActorBase);
				}
				return false;
			}
			if (!_1 && battleActorBase != null && !m_owner._0024cCC(battleActorBase) && _0024fEA() != SkillFormType.SkillFormType_Dir)
			{
				if (_1)
				{
					DebugUtility._0024Pdb("targetId={0} CanSelectTargetInFog is false.", battleActorBase._0024EbC());
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private void _0024MEA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		DebugUtility._0024Odb("DetailDebugForCanSelectEnemy targetId={0} start", _1._0024EbC());
		if (_1._0024ACC(_1))
		{
			DebugUtility._0024Odb("DetailDebugForCanSelectEnemy targetId={0} IsImmuneEnemySelect", _1._0024EbC());
			return;
		}
		foreach (ActorBufImmuneSelectSrcActor item2 in _1._0024WBC<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (item2._0024CgC())
			{
				DebugUtility._0024Odb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor bufId={0}", item2._0024wK());
				if (item2._0024bl() == _1 && !_1._0024FcC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
				{
					DebugUtility._0024Odb("DetailDebugForCanSelectEnemy ImmuneSelectSrcActor targetId={0} ", _1._0024EbC());
					return;
				}
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		IEnumerable<ActorBufBase> enumerable = _1._0024acC(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (enumerable.Count() != 0)
		{
			foreach (ActorBufBase item3 in enumerable)
			{
				if (item3._0024CgC())
				{
					if (item3._0024bl() == _1)
					{
						DebugUtility._0024Pdb("DetailDebugForCanSelectEnemy OnlySelectSrcActor bufId={0} Return true", item3._0024wK());
						return;
					}
					BattleActorChar item = item3._0024bl();
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					DebugUtility._0024Pdb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectSrcActor bufId={0}", _1._0024EbC(), item3._0024wK());
				}
			}
		}
		List<BattleActorChar> list2 = _0024TdA()._0024NqC();
		IEnumerable<ActorBufBase> enumerable2 = _1._0024acC(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (enumerable2.Count() > 0)
		{
			foreach (ActorBufBase item4 in enumerable2)
			{
				if (!item4._0024CgC() || item4.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int num = item4.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item5 in list2)
				{
					if (ActorBufTargetFilter._0024VT(_1, item5, num, item4))
					{
						if (item5 == _1)
						{
							DebugUtility._0024Pdb("DetailDebugForCanSelectEnemy OnlySelectWithParam bufId={0} Return true", item4._0024wK());
							return;
						}
						if (!list.Contains(item5))
						{
							list.Add(item5);
						}
					}
				}
				DebugUtility._0024Pdb("DetailDebugForCanSelectEnemy targetId={0} OnlySelectWithParam bufId={0}", _1._0024EbC(), item4._0024wK());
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
				else if (item6._0024QbC() || item6._0024sEC())
				{
					list3.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024FyA(item6, _1))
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
				DebugUtility._0024Odb("DetailDebugForCanSelectEnemy OnlySelectSrcActor canSelectList Return true");
				return;
			}
		}
		DebugUtility._0024Odb("DetailDebugForCanSelectEnemy targetId={0} end", _1._0024EbC());
	}

	protected virtual bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		return _0024OEA(_1, m_conf.GridSelectCond2, null);
	}

	private bool _0024nEA(List<SkillTargetGridSelectCondType> _1)
	{
		foreach (SkillTargetGridSelectCondType item in _1)
		{
			if (_0024oO.ContainsForSkillTargetGridSelectCondType(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual Grid2D _0024tOC(Grid2D? _1 = null)
	{
		return m_owner._0024pbC();
	}

	protected bool _0024NEA(BattleGrid _1, Grid2D? _1 = null)
	{
		Grid2D grid2D = _0024tOC(_1);
		return _0024oEA(_1._0024dH(), grid2D);
	}

	protected bool _0024oEA(Grid2D _1, Grid2D _1)
	{
		int num = Grid2D._0024YEb(_1, _1);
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

	protected virtual bool _0024moC(BattleActorBase _1)
	{
		return true;
	}

	private bool _0024OEA(BattleGrid _1, List<SkillTargetGridSelectCondType> _1, List<BufCategoryFilter> _1, bool _1 = false)
	{
		BattleActorBase battleActorBase = _1._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
		if (_0024nEA(_1) && battleActorBase != null)
		{
			if (battleActorBase != m_owner && m_env._0024zpC(battleActorBase) && battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill))
			{
				if (_1)
				{
					DebugUtility._0024Pdb("targetId={0} {1} HasBufWithFightLogicFlag={2} teamType={3}", battleActorBase._0024EbC(), battleActorBase._0024WbC(), battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BeIgnoreByOtherFriendlySelectSkill), battleActorBase._0024kbC());
				}
				return false;
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (BufCategoryFilter item in _1)
				{
					bool flag = battleActorBase._0024fCC(item.BufCategory);
					bool flag2 = item.IsInclude > 0;
					if (flag ^ flag2)
					{
						return false;
					}
				}
			}
			if (!_0024moC(battleActorBase))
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
						DebugUtility._0024Pdb("targetId is null. cond={0}", item2);
					}
					return false;
				}
				if (m_env._0024zpC(battleActorBase))
				{
					if (_1)
					{
						DebugUtility._0024Pdb("targetId={0} {1} teamType={2}", battleActorBase._0024EbC(), battleActorBase._0024WbC(), battleActorBase._0024kbC());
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
				if (!m_env._0024zpC(battleActorBase))
				{
					return false;
				}
				List<SkillGroup> list = _0024sCA();
				if ((list.ContainsForSkillGroup(SkillGroup.SkillGroup_SingleHeal) || list.ContainsForSkillGroup(SkillGroup.SkillGroup_AOEHeal)) && battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BeIgnoreByFriendlyTargetSkill))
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
				if (!_0024NEA(_1))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024zpC(battleActorBase) || battleActorBase == m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!m_env._0024zpC(battleActorBase))
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar4 && !battleActorChar4._0024PEC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie:
				battleActorBase = _1._0024NH();
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase.MasterID != m_charOwner._0024EbC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Facilitie:
				battleActorBase = _1._0024NH();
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
				if (battleActorBase._0024kbC() != m_owner._0024kbC())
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
				if (battleActorBase._0024kbC() != m_owner._0024kbC() || battleActorBase == m_owner)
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
				if (battleActorBase._0024kbC() != m_owner._0024kbC())
				{
					return false;
				}
				if (battleActorBase._0024EbC() != m_owner.MasterID)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotFriendlyAndSelf:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_env._0024zpC(battleActorBase) && battleActorBase != m_owner)
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ActorHasAngerSkillNotFull:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BanAngerGain))
				{
					return false;
				}
				if (battleActorBase._0024mCC() == 0)
				{
					return false;
				}
				if (battleActorBase._0024MCC() == 0)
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
				if (!_1._0024FH(MoveType.MoveType_Walk))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MonsterRefiner:
				if (!(battleActorBase is BattleActorChar battleActorChar5) || !battleActorChar5._0024eFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotMonsterRefiner:
				if (!(battleActorBase is BattleActorChar battleActorChar2) || battleActorChar2._0024eFA())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly:
				if (battleActorBase != null)
				{
					return false;
				}
				if (!_0024pEA(_1, battleActorBase))
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_DifferentCharId:
				if (battleActorBase == null)
				{
					return false;
				}
				if (m_owner._0024UbC() == battleActorBase._0024UbC())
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
				int num = _0024AoC();
				foreach (ActorSkillBase item3 in battleActorBase._0024JCC())
				{
					if (num == item3._0024AoC())
					{
						return false;
					}
				}
				foreach (ActorPassiveSkill item4 in battleActorBase._0024ydC())
				{
					if (num == item4._0024AoC())
					{
						return false;
					}
				}
				break;
			}
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MySummons:
				if (battleActorBase == null || battleActorBase.MasterID != m_owner._0024EbC())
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
				IEnumerable<BattleGrid> enumerable2 = SkillFormHelper._0024by(m_env._0024JmC(), _1, null, SkillFormType.SkillFormType_Square1);
				if (enumerable2.Count() == 9)
				{
					foreach (BattleGrid item5 in enumerable2)
					{
						if (item5._0024SH() != null)
						{
							return false;
						}
						if (item5._0024NH() != null)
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
				if (battleActorBase is BattleActorChar battleActorChar3 && !battleActorChar3._0024PEC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_NotActionEnd:
				if (battleActorBase == null)
				{
					return false;
				}
				if (battleActorBase is BattleActorChar battleActorChar && battleActorChar._0024PEC())
				{
					return false;
				}
				break;
			case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3:
			{
				IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024by(m_env._0024JmC(), _1, null, SkillFormType.SkillFormType_Square1);
				if (enumerable.Count() == 9)
				{
					foreach (BattleGrid item6 in enumerable)
					{
						if (!m_charOwner._0024oEC(item6))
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

	protected bool _0024pEA(BattleGrid _1, BattleActorBase _1)
	{
		foreach (GridOffset item in SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Rhombus1to1, null))
		{
			BattleGrid battleGrid = m_env._0024dPC(_1._0024dH().X + item.X, _1._0024dH().Y + item.Y);
			if (battleGrid != null)
			{
				BattleActorBase battleActorBase = battleGrid._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
				if (battleActorBase != _1 && battleActorBase != null && m_env._0024zpC(battleActorBase))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected virtual bool _0024LoC(BattleGrid _1)
	{
		return true;
	}

	protected bool _0024PEA(BattleGrid _1, SkillCastTargetFilterType _1)
	{
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = _1._0024SH(num);
		if (battleActorBase != null && !_0024moC(battleActorBase))
		{
			return false;
		}
		BattleActorChar _2;
		return ActorSkillHelper._0024dFA(_1, _1, m_owner, m_env, num, out _2, this, m_conf.CastTargetFilterParam);
	}

	protected bool _0024qEA(BattleGrid _1, SkillCastTargetFilterType _1, out BattleActorChar _1)
	{
		_1 = null;
		int num = (m_conf.CanTargetFacilitie ? 1 : 0);
		BattleActorBase battleActorBase = _1._0024SH(num);
		if (battleActorBase != null && !_0024moC(battleActorBase))
		{
			return false;
		}
		return ActorSkillHelper._0024dFA(_1, _1, m_owner, m_env, num, out _1, this, m_conf.CastTargetFilterParam);
	}

	protected SkillCastTargetFilterType _0024QEA()
	{
		if (_0024SCA(SkillGroup.SkillGroup_Protected))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024SCA(SkillGroup.SkillGroup_Aura))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		if (_0024SCA(SkillGroup.SkillGroup_CooperateAttack))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly;
		}
		if (_0024SCA(SkillGroup.SkillGroup_CooperateEnhance))
		{
			return SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly;
		}
		return m_conf.CastTargetFilterType;
	}

	public virtual bool _0024TOC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (_0024MOC(_1).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1)))
		{
			_1 = 0;
			return true;
		}
		_1 = 1031;
		return false;
	}

	public int _0024rEA(BattleDir _1)
	{
		int num = 0;
		SkillFormType skillFormType = _0024fEA();
		ListUsePool<BattleGrid> listUsePool = _0024JEA(m_owner._0024WbC(), skillFormType, _1);
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024FyA(m_owner, battleActorChar))
			{
				num++;
			}
		}
		listUsePool._0024Hf();
		return num;
	}

	protected BattleDir? _0024REA(BattleDir? _1)
	{
		foreach (ActorBufFixedAttackDirOnStage item in m_owner._0024WBC<ActorBufFixedAttackDirOnStage>(BufFuncType.BufFuncType_FixedAttackDirOnStage))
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
