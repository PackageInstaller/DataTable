using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.BattlePower;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorBase : IBattleActorBase, IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon, IBattleActorCompOwner, ICommonActorCompOwner, IEquatable<BattleActorBase>
{
	public BattleActorChar m_masterActor;

	protected BattleActorChar m_bodyActor;

	protected List<ICommonActorComp> m_compList = new List<ICommonActorComp>();

	protected ICommonActorCompPropertiesEntry m_compPropertiesEntryCommon;

	protected ICommonActorCompTalent m_compTalentCommon;

	protected ICommonActorCompSkill m_compSkillCommon;

	protected ICommonActorCompPassiveSkill m_compPassiveSkillCommon;

	protected IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompBasicCtx m_compBasicCtx;

	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected IBattleActorCompPropertiesCalc m_compPlainPropertiesCalcCommon;

	protected IBattleActorCompPlainPropertiesEntry m_compPlainPropertiesEntry;

	protected IBattleActorCompGridCtx m_compGridCtx;

	protected IBattleActorCompPathFind m_compPathFind;

	protected IBattleActorCompAttackableTarget m_compAttackableTarget;

	protected IBattleActorCompFightCtx m_compFightCtx;

	protected IBattleActorCompBufContainer m_compBufContainer;

	protected IBattleActorCompBufTriggerProcess m_compBufTriggerProcess;

	protected IBattleActorCompTalent m_compTalent;

	protected IBattleActorCompSkillEnv m_compSkillEnv;

	protected IBattleActorCompSkill m_compSkill;

	protected IBattleActorCompEquip m_compEquip;

	protected IBattleActorCompAI m_compAI;

	protected IBattleActorCompEventDispatcher m_compEventDispatcher;

	protected IBattleActorCompBufProviderPostiveSkill m_compBufProviderPostiveSkill;

	protected IBattleActorCompBufProviderPassiveSkill m_compBufProviderPassiveSkill;

	protected ICommonActorCompWeapon m_compWeaponCommon;

	protected ICommonActorCompBasic m_compBasicCommon;

	protected ICommonActorCompEquip m_compEquipCommon;

	protected ICommonActorCompBattlePower m_compBattlePowerCommon;

	protected ICommonActorCompInnerPower m_compInnerPowerCommon;

	protected ICommonActorCompFetterGroup m_compFetterGroupCommon;

	protected ICommonActorCompStargazing m_compStargazingCommon;

	protected ICommonActorCompDivineWeapon m_compDivineWeaponCommon;

	protected ICommonActorCompStarCrystal m_compStarCrystalCommon;

	protected ICommonActorCompShield m_compShieldCommon;

	protected ICommonActorCompFaBao m_compFaBaoCommon;

	protected ICommonActorCompExtraProperties m_compExtraProperties;

	protected ICommonActorCompGodDemon m_compGodDemonCommon;

	protected IBattleActorEnv m_actorEnv;

	protected bool m_isProcessedDead;

	protected bool m_isPushedBattleEventOnActorDie;

	protected bool m_isEnterBattle;

	protected bool m_isStashed;

	protected bool m_isProcessingRevive;

	protected BattleActorSourceType m_sourceType;

	protected int m_actorId;

	protected int m_masterId;

	protected int m_level;

	protected int m_star;

	private int _0024Cg;

	private int _0024dg;

	private string _0024Dg;

	protected Dictionary<PropertiesId, Fix64> m_propertiesPreset;

	private Dictionary<PropertiesId, Fix64> _0024eg = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	private static readonly PropertiesId[] _0024Eg = new PropertiesId[5]
	{
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_MagicDefend_F,
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_CriticalRate_F
	};

	private static readonly List<BufFuncType> _0024fg = new List<BufFuncType> { BufFuncType.BufFuncType_MovementLimitToSpecialActor };

	private static readonly List<BufFuncType> _0024Fg = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ReplaceOnDeath,
		BufFuncType.BufFuncType_ReplaceOnDeathWithBuf
	};

	private static readonly List<BufFuncType> _0024gg = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ExtraSkillRange,
		BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage
	};

	public int MasterID
	{
		get
		{
			return m_masterId;
		}
		set
		{
			m_masterId = value;
		}
	}

	public BattleActorChar Master => m_masterActor;

	public bool Equals(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.m_actorId == m_actorId;
	}

	public bool _0024ai(int _1, int _1, int _1, int _1, int _1, string _1, BattleActorSourceType _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1)
	{
		m_actorId = _1;
		m_masterId = 0;
		m_actorEnv = _1;
		m_level = _1;
		m_star = _1;
		_0024Cg = _1;
		_0024dg = _1;
		_0024Dg = _1;
		m_sourceType = _1;
		m_propertiesPreset = _1;
		_0024DEC();
		if (!_0024Ai())
		{
			return false;
		}
		if (!_0024ci())
		{
			return false;
		}
		return true;
	}

	protected bool _0024Ai()
	{
		return _0024bi();
	}

	protected virtual void _0024DEC()
	{
		m_compPropertiesEntryCommon = new CommonActorCompPropertiesEntry(this);
		m_compBasicCommon = _0024wEC(m_propertiesPreset != null);
		m_compEquipCommon = _0024VEC();
		m_compWeaponCommon = _0024vEC();
		m_compTalentCommon = _0024mEC();
		m_compSkillCommon = _0024MEC();
		m_compPassiveSkillCommon = _0024nEC();
		m_compBattlePowerCommon = _0024xEC();
		m_compInnerPowerCommon = _0024XEC();
		m_compFetterGroupCommon = _0024yEC();
		m_compStargazingCommon = _0024WEC();
		m_compDivineWeaponCommon = _0024YEC();
		m_compStarCrystalCommon = _0024zEC();
		m_compShieldCommon = _0024ZEC();
		m_compExtraProperties = _0024bfC();
		m_compGodDemonCommon = _0024AfC();
		m_compEventPipe = _0024NEC();
		m_compBasicCtx = _0024oEC();
		m_compPropertiesCalc = _0024fi();
		m_compPlainPropertiesCalcCommon = _0024OEC();
		m_compPlainPropertiesEntry = new BattleActorCompPlainPropertiesEntry(this);
		m_compGridCtx = _0024pEC();
		m_compPathFind = _0024PEC();
		m_compAttackableTarget = _0024qEC();
		m_compFightCtx = _0024QEC(_0024Cg, _0024dg);
		m_compBufContainer = _0024Fi();
		m_compBufTriggerProcess = _0024gi();
		m_compTalent = _0024rEC();
		m_compSkillEnv = _0024REC();
		m_compSkill = _0024sEC();
		m_compBufProviderPostiveSkill = _0024uEC(m_compSkill);
		m_compBufProviderPassiveSkill = _0024UEC(m_compSkill);
		m_compEquip = _0024SEC();
		m_compAI = _0024tEC(_0024Dg);
		m_compEventDispatcher = _0024TEC();
		m_compList.Add(m_compPropertiesEntryCommon);
		m_compList.Add(m_compBasicCommon);
		m_compList.Add(m_compEquipCommon);
		m_compList.Add(m_compWeaponCommon);
		m_compList.Add(m_compTalentCommon);
		m_compList.Add(m_compSkillCommon);
		m_compList.Add(m_compPassiveSkillCommon);
		m_compList.Add(m_compDivineWeaponCommon);
		m_compList.Add(m_compEventPipe);
		m_compList.Add(m_compBasicCtx);
		m_compList.Add(m_compPropertiesCalc);
		m_compList.Add(m_compPlainPropertiesCalcCommon);
		m_compList.Add(m_compPlainPropertiesEntry);
		m_compList.Add(m_compGridCtx);
		m_compList.Add(m_compPathFind);
		m_compList.Add(m_compAttackableTarget);
		m_compList.Add(m_compBufContainer);
		m_compList.Add(m_compBufTriggerProcess);
		m_compList.Add(m_compTalent);
		m_compList.Add(m_compSkillEnv);
		m_compList.Add(m_compSkill);
		m_compList.Add(m_compEquip);
		m_compList.Add(m_compAI);
		m_compList.Add(m_compEventDispatcher);
		m_compList.Add(m_compInnerPowerCommon);
		m_compList.Add(m_compBattlePowerCommon);
		m_compList.Add(m_compStargazingCommon);
		m_compList.Add(m_compFetterGroupCommon);
		m_compList.Add(m_compStarCrystalCommon);
		m_compList.Add(m_compBufProviderPostiveSkill);
		m_compList.Add(m_compBufProviderPassiveSkill);
		m_compList.Add(m_compShieldCommon);
		m_compList.Add(m_compExtraProperties);
		m_compList.Add(m_compGodDemonCommon);
		m_compList.Add(m_compFightCtx);
	}

	protected bool _0024bi()
	{
		foreach (ICommonActorComp comp in m_compList)
		{
			if (comp != null && !comp._0024dnC())
			{
				throw new Exception(comp?.ToString() + "init fail");
			}
		}
		return true;
	}

	protected bool _0024Bi()
	{
		foreach (ICommonActorComp comp in m_compList)
		{
			if (comp != null && !comp._0024DnC())
			{
				throw new Exception(comp?.ToString() + "post init fail");
			}
		}
		return true;
	}

	public bool _0024ci()
	{
		return _0024Bi();
	}

	public void _0024eEC()
	{
		if (m_isEnterBattle)
		{
			_0024gEC();
			return;
		}
		_0024FEC();
		_0024gEC();
		m_isEnterBattle = true;
	}

	public virtual void _0024EEC(int _1 = -1)
	{
		_0024gEC();
		m_isEnterBattle = true;
		m_isStashed = false;
		m_actorEnv._0024Hfd(this);
	}

	public virtual void _0024fEC()
	{
		m_isStashed = true;
		m_actorEnv._0024hfd(this);
	}

	public void _0024Ci()
	{
		m_isStashed = false;
		m_actorEnv._0024Hfd(this);
	}

	public bool _0024di()
	{
		return m_isStashed;
	}

	public bool _0024Di()
	{
		return m_isEnterBattle;
	}

	protected virtual void _0024FEC()
	{
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
		_0024eIC();
		foreach (IBufProvider item in m_actorEnv._0024med(this as BattleActorChar))
		{
			m_compBufContainer._0024CNC(item);
		}
		m_compBufContainer._0024XPC();
		if (((IBattleCompOwner)m_actorEnv)._0024TCd()._0024hzC())
		{
			_0024SFC()?._0024IH(this, _1: false);
		}
		m_actorEnv._0024zEd(this);
		_0024ei();
	}

	private void _0024ei()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	protected abstract void _0024gEC();

	protected void _0024Ei()
	{
		_0024GEC();
	}

	protected abstract void _0024GEC();

	public abstract void _0024hEC();

	public abstract void _0024HEC();

	public virtual void _0024iEC(bool _1 = true)
	{
	}

	public virtual void _0024IEC()
	{
	}

	public virtual void _0024jEC()
	{
	}

	public virtual void _0024JEC()
	{
	}

	public virtual bool _0024kEC()
	{
		return true;
	}

	public virtual bool _0024KEC()
	{
		return false;
	}

	public virtual void _0024lEC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			LogicEventActorDead logicEventActorDead = new LogicEventActorDead(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor, battleEventOnActorDie.DamageSourceInfo);
			m_compEventPipe._0024sFC(logicEventActorDead);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
		{
			LogicEventActorLeaveBattle logicEventActorLeaveBattle = new LogicEventActorLeaveBattle((_1 as BattleEventOnActorLeaveBattle).Actor);
			m_compEventPipe._0024sFC(logicEventActorLeaveBattle);
			break;
		}
		}
	}

	public virtual void _0024LEC(BattleGrid _1)
	{
		_1._0024hH(this);
	}

	protected abstract ICommonActorCompTalent _0024mEC();

	protected abstract ICommonActorCompSkill _0024MEC();

	protected abstract ICommonActorCompPassiveSkill _0024nEC();

	protected virtual IBattleActorCompEventPipe _0024NEC()
	{
		return new BattleActorCompEventPipe(this);
	}

	protected abstract IBattleActorCompBasicCtx _0024oEC();

	protected IBattleActorCompPropertiesCalc _0024fi()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompPropertiesCalc _0024OEC()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompGridCtx _0024pEC()
	{
		return new BattleActorCompGridCtx(this);
	}

	protected virtual IBattleActorCompPathFind _0024PEC()
	{
		return new BattleActorCompPathFind(this);
	}

	protected abstract IBattleActorCompAttackableTarget _0024qEC();

	protected abstract IBattleActorCompFightCtx _0024QEC(int _1, int _1);

	protected IBattleActorCompBufContainer _0024Fi()
	{
		return new BattleActorCompBufContainer(this);
	}

	protected BattleActorCompBufTriggerProcess _0024gi()
	{
		return new BattleActorCompBufTriggerProcess(this);
	}

	protected abstract IBattleActorCompTalent _0024rEC();

	protected virtual IBattleActorCompSkillEnv _0024REC()
	{
		return new BattleActorCompSkillEnv(this);
	}

	protected abstract IBattleActorCompSkill _0024sEC();

	protected abstract IBattleActorCompEquip _0024SEC();

	protected virtual IBattleActorCompAI _0024tEC(string _1)
	{
		return new BattleActorCompAI(this, _1);
	}

	protected virtual IBattleActorCompEventDispatcher _0024TEC()
	{
		return new BattleActorCompEventDispatcher(this);
	}

	protected virtual IBattleActorCompBufProviderPostiveSkill _0024uEC(IBattleActorCompSkill _1)
	{
		return new BattleActorCompBufProviderPostiveSkill(this, _1);
	}

	protected virtual IBattleActorCompBufProviderPassiveSkill _0024UEC(IBattleActorCompSkill _1)
	{
		return new BattleActorCompBufProviderPassiveSkill(this, _1);
	}

	protected abstract ICommonActorCompWeapon _0024vEC();

	protected abstract ICommonActorCompEquip _0024VEC();

	protected abstract ICommonActorCompBasic _0024wEC(bool _1 = false);

	protected abstract ICommonActorCompStargazing _0024WEC();

	protected abstract ICommonActorCompBattlePower _0024xEC();

	protected abstract ICommonActorCompInnerPower _0024XEC();

	protected abstract ICommonActorCompFetterGroup _0024yEC();

	protected abstract ICommonActorCompDivineWeapon _0024YEC();

	protected abstract ICommonActorCompStarCrystal _0024zEC();

	protected abstract ICommonActorCompShield _0024ZEC();

	protected abstract ICommonActorCompFaBao _0024afC();

	protected abstract ICommonActorCompGodDemon _0024AfC();

	protected ICommonActorCompExtraProperties _0024bfC()
	{
		return new CommonActorCompExtraProperties(this);
	}

	private ICommonActorCompPropertiesEntry _0024BfC()
	{
		return m_compPropertiesEntryCommon;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024tGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BfC
		return this._0024BfC();
	}

	public ICommonActorTalent _0024cfC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompSkill _0024CfC()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024TGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CfC
		return this._0024CfC();
	}

	public ICommonActorCompPassiveSkill _0024dfC()
	{
		return m_compPassiveSkillCommon;
	}

	public ICommonActorCompStargazing _0024DfC()
	{
		return m_compStargazingCommon;
	}

	public ICommonActorCompBattlePower _0024efC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024EfC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024ffC()
	{
		return m_compFetterGroupCommon;
	}

	public IPropertiesCalculaterPool _0024FfC()
	{
		return m_actorEnv._0024oed();
	}

	public ICommonActorCompDivineWeapon _0024gfC()
	{
		return m_compDivineWeaponCommon;
	}

	private IActorCompPropertiesCalc _0024GfC()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024QGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GfC
		return this._0024GfC();
	}

	public IActorCompPropertiesCalc _0024hfC()
	{
		return m_compPlainPropertiesCalcCommon;
	}

	private ICommonActorCompBufContainer _0024HfC()
	{
		return m_compBufContainer;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024rGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HfC
		return this._0024HfC();
	}

	private ICommonActorCompEquip _0024ifC()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024RGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ifC
		return this._0024ifC();
	}

	private ICommonActorCompWeapon _0024IfC()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024sGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IfC
		return this._0024IfC();
	}

	private ICommonActorCompBasic _0024jfC()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024SGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jfC
		return this._0024jfC();
	}

	private IBattleActorEnv _0024JfC()
	{
		return m_actorEnv;
	}

	IBattleActorEnv IBattleActorCompOwner._0024qsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JfC
		return this._0024JfC();
	}

	private IBattleActorCompEventPipe _0024kfC()
	{
		return m_compEventPipe;
	}

	IBattleActorCompEventPipe IBattleActorCompOwner._0024QsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kfC
		return this._0024kfC();
	}

	private IBattleActorCompBasicCtx _0024KfC()
	{
		return m_compBasicCtx;
	}

	IBattleActorCompBasicCtx IBattleActorCompOwner._0024rsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KfC
		return this._0024KfC();
	}

	private IBattleActorCompPropertiesCalc _0024lfC()
	{
		return m_compPropertiesCalc;
	}

	IBattleActorCompPropertiesCalc IBattleActorCompOwner._0024RsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lfC
		return this._0024lfC();
	}

	private IBattleActorCompGridCtx _0024LfC()
	{
		return m_compGridCtx;
	}

	IBattleActorCompGridCtx IBattleActorCompOwner._0024ssC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LfC
		return this._0024LfC();
	}

	private IBattleActorCompPathFind _0024mfC()
	{
		return m_compPathFind;
	}

	IBattleActorCompPathFind IBattleActorCompOwner._0024SsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mfC
		return this._0024mfC();
	}

	private IBattleActorCompFightCtx _0024MfC()
	{
		return m_compFightCtx;
	}

	IBattleActorCompFightCtx IBattleActorCompOwner._0024tsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MfC
		return this._0024MfC();
	}

	private IBattleActorCompBufContainer _0024nfC()
	{
		return m_compBufContainer;
	}

	IBattleActorCompBufContainer IBattleActorCompOwner._0024TsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nfC
		return this._0024nfC();
	}

	private IBattleActorCompSkillEnv _0024NfC()
	{
		return m_compSkillEnv;
	}

	IBattleActorCompSkillEnv IBattleActorCompOwner._0024usC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NfC
		return this._0024NfC();
	}

	public ICommonActorCompStarCrystal _0024ofC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024OfC()
	{
		return m_compShieldCommon;
	}

	public virtual ICommonActorCompFaBao _0024pfC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024PfC()
	{
		return m_compExtraProperties;
	}

	public ICommonActorCompGodDemon _0024qfC()
	{
		return m_compGodDemonCommon;
	}

	private Fix64 _0024QfC()
	{
		return m_compPropertiesEntryCommon._0024WoC();
	}

	Fix64 ICommonActorPropertiesEntry._0024WoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QfC
		return this._0024QfC();
	}

	public bool _0024rfC()
	{
		return m_compFightCtx._0024rfC();
	}

	public Fix64 GetAttack()
	{
		return m_compPropertiesEntryCommon.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return m_compPropertiesEntryCommon.GetSpirit();
	}

	public Fix64 _0024RfC()
	{
		return m_compPropertiesEntryCommon._0024RfC();
	}

	public Fix64 _0024sfC()
	{
		return m_compPropertiesEntryCommon._0024sfC();
	}

	public Fix64 _0024SfC()
	{
		return m_compPropertiesEntryCommon._0024SfC();
	}

	public Fix64 _0024tfC()
	{
		return m_compPropertiesEntryCommon._0024tfC();
	}

	public Fix64 _0024TfC()
	{
		return m_compPropertiesEntryCommon._0024TfC();
	}

	public Fix64 _0024ufC()
	{
		return m_compPropertiesEntryCommon._0024ufC();
	}

	public Fix64 _0024UfC()
	{
		return m_compPropertiesEntryCommon._0024UfC();
	}

	public Fix64 _0024vfC()
	{
		return m_compPropertiesEntryCommon._0024vfC();
	}

	public Fix64 _0024VfC()
	{
		return m_compPropertiesEntryCommon._0024VfC();
	}

	public Fix64 _0024Gi()
	{
		if (m_compPropertiesEntryCommon is CommonActorCompPropertiesEntry commonActorCompPropertiesEntry)
		{
			return commonActorCompPropertiesEntry._0024zv();
		}
		return Fix64.Zero;
	}

	public Fix64 _0024wfC()
	{
		return m_compPropertiesEntryCommon._0024wfC();
	}

	public Fix64 _0024WfC()
	{
		return m_compPropertiesEntryCommon._0024WfC();
	}

	public Fix64 _0024xfC()
	{
		return m_compPropertiesEntryCommon._0024xfC();
	}

	public int _0024XfC()
	{
		return m_compPropertiesEntryCommon._0024XfC();
	}

	public int _0024yfC()
	{
		return m_compPropertiesEntryCommon._0024yfC();
	}

	public int _0024YfC()
	{
		return m_compPropertiesEntryCommon._0024YfC();
	}

	public void _0024zfC(int _1 = 1)
	{
		m_compBasicCtx._0024zfC(_1);
	}

	public BattleActorSourceType _0024ZfC()
	{
		return m_compBasicCtx._0024ZfC();
	}

	public BattleActorType _0024aFC()
	{
		return m_compBasicCtx._0024aFC();
	}

	public int _0024AFC()
	{
		return m_compBasicCtx._0024AFC();
	}

	public int _0024bFC()
	{
		return m_compBasicCommon._0024bFC();
	}

	public int _0024BFC()
	{
		return m_compBasicCommon._0024BFC();
	}

	public int? _0024hi()
	{
		return m_compBasicCommon._0024vMC();
	}

	public virtual ActorSign _0024cFC()
	{
		if (_0024aGC())
		{
			ActorBufSignChange actorBufSignChange = (ActorBufSignChange)_0024AGC().get_Item(0);
			if (actorBufSignChange != null)
			{
				return actorBufSignChange.ChangedSign;
			}
		}
		return m_compBasicCommon._0024cFC();
	}

	public EthnicType _0024CFC()
	{
		return m_compBasicCommon._0024CFC();
	}

	public List<CliqueType> _0024dFC()
	{
		return m_compBasicCommon._0024dFC();
	}

	public ActorGender _0024DFC()
	{
		return m_compBasicCommon._0024DFC();
	}

	public virtual CareerType _0024eFC()
	{
		return m_compBasicCommon._0024eFC();
	}

	public bool _0024Hi()
	{
		CareerType careerType = _0024eFC();
		if (careerType != CareerType.CareerType_Boss)
		{
			return careerType == CareerType.CareerType_Yulingshi;
		}
		return true;
	}

	public Rarity _0024EFC()
	{
		return m_compBasicCommon._0024EFC();
	}

	public void _0024fFC(BattleTeamBase _1)
	{
		m_compBasicCtx._0024fFC(_1);
		_0024DIC();
	}

	public int _0024FFC()
	{
		return m_compBasicCtx._0024FFC();
	}

	public BattleTeamType _0024gFC()
	{
		return m_compBasicCtx._0024gFC();
	}

	public BattleTeamBase _0024GFC()
	{
		return m_compBasicCtx._0024GFC();
	}

	public bool _0024ii(BattleTeamBase _1)
	{
		BattleTeamBase battleTeamBase = _0024GFC();
		if (_1 == battleTeamBase)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024NHA();
		BattleCamp battleCamp2 = _1._0024NHA();
		if (battleCamp != battleCamp2 && _0024Di())
		{
			_0024ogC();
		}
		battleTeamBase._0024HHA(this);
		_1._0024PuC(this);
		if (battleCamp != battleCamp2 && _0024Di())
		{
			_0024OgC();
		}
		_0024Ii();
		_0024mi(this, battleCamp2, battleCamp);
		return true;
	}

	private void _0024Ii()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024TgC(_0024fg))
		{
			m_compBufContainer._0024fGC(item);
		}
		BattleTeamBase battleTeamBase = _0024GFC();
		foreach (ActorBufBase item2 in m_compBufContainer._0024PgC())
		{
			if (item2.Config.ReplaceRule == ReplaceRule.ReplaceRule_TeammateAccumulate)
			{
				battleTeamBase._0024UiA(item2._0024wK(), item2._0024xK());
			}
		}
	}

	public virtual long _0024hFC()
	{
		if (!_0024zGC())
		{
			return 0L;
		}
		return _0024GFC()._0024GHA() + _0024AFC();
	}

	public bool _0024HFC()
	{
		return m_compBasicCtx._0024HFC();
	}

	public void _0024ji()
	{
		m_compBasicCtx._0024pOC();
	}

	public bool _0024iFC()
	{
		return m_compBasicCtx._0024iFC();
	}

	public bool _0024IFC()
	{
		return m_compBasicCtx._0024IFC();
	}

	public List<int> _0024jFC()
	{
		return m_compBasicCtx._0024jFC();
	}

	public void _0024JFC(Grid2D _1, BattleDir _1)
	{
		m_compBasicCtx._0024JFC(_1, _1);
	}

	public void _0024kFC(Grid2D _1)
	{
		m_compBasicCtx._0024kFC(_1);
	}

	public void _0024KFC(BattleDir _1)
	{
		m_compBasicCtx._0024KFC(_1);
	}

	public Grid2D _0024lFC()
	{
		return m_compBasicCtx._0024lFC();
	}

	public BattleDir _0024LFC()
	{
		return m_compBasicCtx._0024LFC();
	}

	public BattleDir _0024mFC(Grid2D _1)
	{
		return m_compBasicCtx._0024mFC(_1);
	}

	public bool _0024MFC()
	{
		return m_compBasicCtx._0024MFC();
	}

	public BattleActorBase _0024Ji()
	{
		return m_compBasicCtx._0024ROC();
	}

	public BattleActorBase _0024ki()
	{
		return m_compBasicCtx._0024SOC();
	}

	public bool _0024Ki()
	{
		return _0024kgC().ListActorRevived.Contains(this);
	}

	public void _0024li(int _1, int? _1 = null)
	{
		m_compBasicCtx._0024tOC();
		HealInfo healInfo = new HealInfo();
		healInfo.m_destActor = this as BattleActorChar;
		healInfo.m_srcActor = this as BattleActorChar;
		healInfo.m_heal = _1;
		healInfo.m_showHeal = _1;
		healInfo.m_isHealSelf = true;
		_0024egC(healInfo, _1: true);
		if (_1.HasValue)
		{
			m_actorEnv._0024eab(this as BattleActorChar, 8051, _1);
			ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024QZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
			actionProcessCastSkill.m_owner = this;
			actionProcessCastSkill.m_skillId = 8051;
			_0024YDC(actionProcessCastSkill);
			m_actorEnv._0024tZA(this, 0, 0);
			m_actorEnv._0024xZA(this, healInfo, 0, 0);
			m_actorEnv._0024Eab(actionProcessCastSkill.m_skillId, _1);
		}
		else
		{
			m_actorEnv._0024tZA(this, 0, 0);
			m_actorEnv._0024xZA(this, healInfo, 0, 0);
		}
		FightCtx fightCtx = m_actorEnv._0024Udd();
		if (fightCtx != null)
		{
			fightCtx.ActionInitiatorActiveSkill?._0024jeA(this);
			fightCtx._0024TyA(this);
		}
	}

	public bool _0024Li()
	{
		return m_isProcessedDead;
	}

	public bool _0024nFC()
	{
		return m_compBasicCtx._0024nFC();
	}

	public int _0024NFC()
	{
		return m_compBasicCtx._0024NFC();
	}

	public void _0024oFC(int _1)
	{
		m_compBasicCtx._0024oFC(_1);
	}

	public bool _0024OFC()
	{
		return m_compBasicCtx._0024OFC();
	}

	public void _0024pFC()
	{
		m_compBasicCtx._0024pFC();
	}

	public BattleActorSnapshotStatistics _0024PFC()
	{
		return m_compFightCtx._0024PFC();
	}

	public Fix64 _0024qFC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_compPropertiesCalc._0024qFC(_1, _1);
	}

	public virtual int _0024QFC()
	{
		return 0;
	}

	public void _0024rFC(ILogicEventListener _1)
	{
		m_compEventPipe._0024rFC(_1);
	}

	public void _0024RFC(ILogicEventListener _1)
	{
		m_compEventPipe._0024RFC(_1);
	}

	public void _0024sFC(LogicEvent _1)
	{
		m_compEventPipe._0024sFC(_1);
	}

	public void _0024YDC(ActionProcess _1)
	{
		m_actorEnv._0024YDC(_1);
	}

	private void _0024mi(BattleActorBase _1, BattleCamp _1, BattleCamp _1)
	{
		BattleEventOnActorChangeCamp battleEventOnActorChangeCamp = new BattleEventOnActorChangeCamp(_1, _1, _1);
		m_actorEnv._0024rfd(battleEventOnActorChangeCamp);
	}

	public BattleGrid _0024SFC()
	{
		return m_compGridCtx._0024SFC();
	}

	public BattleGrid _0024tFC()
	{
		return m_compGridCtx._0024tFC();
	}

	public BattleGrid _0024TFC()
	{
		return m_compGridCtx._0024TFC();
	}

	public void _0024uFC()
	{
		m_compGridCtx._0024uFC();
	}

	public void _0024UFC()
	{
		m_compGridCtx._0024UFC();
	}

	public void _0024vFC()
	{
		m_compGridCtx._0024vFC();
	}

	public virtual void _0024VFC(BattleGrid _1)
	{
		m_compGridCtx._0024VFC(_1);
	}

	public void _0024wFC(BattleGrid _1)
	{
		m_compGridCtx._0024wFC(_1);
	}

	public void _0024WFC(BattleGrid _1)
	{
		m_compGridCtx._0024WFC(_1);
	}

	public int _0024xFC(int _1)
	{
		return m_compGridCtx._0024xFC(_1);
	}

	public int _0024XFC(int _1)
	{
		return m_compGridCtx._0024XFC(_1);
	}

	public int _0024yFC(int _1)
	{
		return m_compGridCtx._0024yFC(_1);
	}

	public int _0024YFC(int _1)
	{
		return m_compGridCtx._0024YFC(_1);
	}

	public int _0024zFC()
	{
		return m_compFightCtx._0024zFC();
	}

	public int GetCurrHp()
	{
		return m_compFightCtx.GetCurrHp();
	}

	public int GetHpPercent()
	{
		try
		{
			return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024zFC() * Formula.Fix64_10000);
		}
		catch
		{
			return 10000;
		}
	}

	public void _0024ZFC(int _1)
	{
		m_compFightCtx._0024ZFC(_1);
	}

	public void _0024agC(int _1)
	{
		m_compFightCtx._0024agC(_1);
	}

	public int _0024AgC()
	{
		return m_compFightCtx._0024AgC();
	}

	public int _0024bgC()
	{
		return m_compFightCtx._0024bgC();
	}

	public BattleActorAttackState _0024BgC()
	{
		return m_compFightCtx._0024BgC();
	}

	public void _0024cgC(BattleActorAttackState _1)
	{
		m_compFightCtx._0024cgC(_1);
	}

	public IEnumerable<BattleActorBase> _0024Mi()
	{
		throw new Exception();
	}

	public bool _0024CgC()
	{
		return m_compFightCtx._0024CgC();
	}

	public void _0024dgC(bool _1)
	{
		m_compFightCtx._0024dgC(_1);
	}

	public virtual void _0024DgC(DamageInfo _1)
	{
		_0024ni(_1);
	}

	public void _0024ni(DamageInfo _1)
	{
		if (!_0024di())
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				_1.m_damage = 0;
				_1.m_shieldDamage = 0;
			}
			m_compFightCtx._0024DgC(_1);
			m_compPropertiesCalc._0024hpC(1);
			BattleEventOnActorOnHit battleEventOnActorOnHit = new BattleEventOnActorOnHit(_1.m_destActor as BattleActorChar, _1, m_actorEnv._0024izC());
			m_actorEnv._0024rfd(battleEventOnActorOnHit);
			_0024Ni(_1);
			if (_1.m_destActor != null && (_1.m_damageFlag & 2) == 0)
			{
				_1.m_destActor._0024sFC(new LogicEventOnHit(_1));
			}
			else if (_1.m_destActor != null && (_1.m_damageFlag & 2) != 0)
			{
				_1.m_destActor._0024sFC(new LogicEventDodge(_1));
			}
		}
	}

	private void _0024Ni(DamageInfo _1)
	{
		if (m_actorEnv._0024vfd() && (_1.m_sourceInfo == null || (_1.m_sourceInfo.m_srcType & DamageSourceType.ShareHp) == 0))
		{
			DamageInfo damageInfo = _1._0024JyA();
			if (damageInfo.m_sourceInfo == null)
			{
				damageInfo.m_sourceInfo = new DamageSourceInfo();
			}
			damageInfo.m_sourceInfo.m_srcType |= DamageSourceType.ShareHp;
			BattleEventActorShareHp battleEventActorShareHp = new BattleEventActorShareHp(damageInfo, null);
			m_actorEnv._0024rfd(battleEventActorShareHp);
		}
	}

	public void _0024oi(bool _1 = false)
	{
		if (!_0024Ki() || m_isProcessingRevive)
		{
			return;
		}
		m_isProcessingRevive = true;
		try
		{
			List<ActorBufBase> list = m_compBufContainer._0024vgC(1);
			bool flag = m_compBufTriggerProcess._0024grC(list, BufFuncType.BufFuncType_ReviveAfterDead);
			if (_1)
			{
				flag |= m_compBufTriggerProcess._0024grC(list, BufFuncType.BufFuncType_ReviveAfterDeadFinal);
			}
			flag |= m_compBufTriggerProcess._0024grC(list, BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver);
			if (flag | m_compBufTriggerProcess._0024grC(list, BufFuncType.BufFuncType_ReplaceOnMasterRevive))
			{
				m_compBufTriggerProcess._0024grC(list, BufFuncType.BufFuncType_AttachBufAfterRevive);
			}
		}
		finally
		{
			try
			{
				m_compBufContainer._0024rPC();
			}
			finally
			{
				m_isProcessingRevive = false;
			}
		}
	}

	public void _0024Oi()
	{
		m_compBufContainer._0024rPC();
	}

	public virtual void _0024CJC()
	{
	}

	public int _0024pi(BattleActorBase _1, DamageSourceInfo _1, bool _1 = true)
	{
		if (!_0024MFC())
		{
			return 0;
		}
		if (!m_isProcessedDead)
		{
			_0024CJC();
			if (!_0024MFC() || m_isProcessedDead)
			{
				return 0;
			}
			_0024fgC(_1, _1);
			bool flag = m_compBufTriggerProcess._0024HrC(_1: true);
			foreach (BattleActorChar item in m_actorEnv._0024PUC())
			{
				foreach (ActorBufAttachBuf4SelfOnOtherDead item2 in item._0024RgC<ActorBufAttachBuf4SelfOnOtherDead>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDead))
				{
					item2._0024SMC(this);
				}
				foreach (ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe item3 in item._0024RgC<ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe))
				{
					item3._0024SMC(this);
				}
			}
			if (_1)
			{
				BattleActorChar battleActorChar = _1 as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024AFC();
					num2 = battleActorChar._0024oIC();
				}
				this._0024SZA(this, DeadType.DeadType_Normal, _1: true, 0, 0, num, num2);
				this._0024Cab();
			}
			List<ActorBufBase> list = _0024TgC(_0024Fg);
			foreach (ActorBufBase item4 in list)
			{
				if (item4 is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024SMC(this);
				}
			}
			foreach (ActorBufBase item5 in list)
			{
				ActorBufReplaceOnDeath actorBufReplaceOnDeath = item5 as ActorBufReplaceOnDeath;
				if (_0024MFC() && actorBufReplaceOnDeath != null && actorBufReplaceOnDeath.StashedActor != null && actorBufReplaceOnDeath.StashedActor._0024di())
				{
					actorBufReplaceOnDeath.StashedActor._0024Ci();
				}
			}
			list = m_compBufContainer._0024TgC(_0024gg);
			foreach (ActorBufBase item6 in list)
			{
				m_compBufContainer._0024fGC(item6);
			}
			if (flag)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public int _0024egC(HealInfo _1, bool _1 = false)
	{
		if (_0024di() && !_1)
		{
			return 0;
		}
		int result = m_compFightCtx._0024egC(_1);
		BattleEventOnActorOnHeal battleEventOnActorOnHeal = new BattleEventOnActorOnHeal(_1.m_destActor, _1);
		m_actorEnv._0024rfd(battleEventOnActorOnHeal);
		_0024Pi(_1);
		_1.m_destActor._0024sFC(new LogicEventHeal(_1));
		return result;
	}

	private void _0024Pi(HealInfo _1)
	{
		if (m_actorEnv._0024vfd() && (_1.m_flag & HealInfo.HealFlag.ShareHp) == 0)
		{
			HealInfo healInfo = _1._0024KyA();
			healInfo.m_flag |= HealInfo.HealFlag.ShareHp;
			BattleEventActorShareHp battleEventActorShareHp = new BattleEventActorShareHp(null, healInfo);
			m_actorEnv._0024rfd(battleEventActorShareHp);
		}
	}

	public virtual int _0024EgC(HealInfo _1)
	{
		return m_compFightCtx._0024EgC(_1);
	}

	public virtual void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		int num = m_compBasicCommon._0024ZMC()?.ID ?? 0;
		DebugUtility._0024qdb("----------------ActorDead actorId:{0}, charId:{1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", m_actorId, num, m_actorEnv._0024Hed(), m_actorEnv._0024hed(), m_actorEnv._0024Ged());
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024fgC(_1, _1);
			_0024qi(_1, _1);
		}
	}

	public void _0024qi(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isPushedBattleEventOnActorDie)
		{
			m_isPushedBattleEventOnActorDie = true;
			BattleEventOnActorDie battleEventOnActorDie = new BattleEventOnActorDie(this as BattleActorChar, _1 as BattleActorChar, _1);
			m_actorEnv._0024rfd(battleEventOnActorDie);
			if (m_bodyActor != null)
			{
				battleEventOnActorDie = new BattleEventOnActorDie(m_bodyActor, _1 as BattleActorChar, _1);
				m_actorEnv._0024rfd(battleEventOnActorDie);
			}
		}
	}

	public bool _0024FgC()
	{
		return m_compFightCtx._0024FgC();
	}

	public BattleActorBase _0024ggC()
	{
		return m_compFightCtx._0024ggC();
	}

	public ActorSkillBase _0024GgC()
	{
		return m_compFightCtx._0024GgC();
	}

	public bool _0024hgC()
	{
		return m_compFightCtx._0024hgC();
	}

	public BattleActorBase _0024HgC()
	{
		return m_compFightCtx._0024HgC();
	}

	public void _0024igC(ActorSkillBase _1, BattleActorBase _1)
	{
		m_compFightCtx._0024igC(_1, _1);
		_1._0024IgC(_1, this);
	}

	public void _0024IgC(ActorSkillBase _1, BattleActorBase _1)
	{
		m_compFightCtx._0024IgC(_1, _1);
	}

	public void _0024jgC()
	{
		m_compFightCtx._0024jgC();
	}

	public void _0024JgC()
	{
		m_compFightCtx._0024JgC();
	}

	public FightCtx _0024kgC()
	{
		return m_compFightCtx._0024kgC();
	}

	public ActorFightState _0024KgC()
	{
		return m_compFightCtx._0024KgC();
	}

	public void _0024lgC()
	{
		m_compFightCtx._0024lgC();
	}

	public ActorSkillBase _0024LgC()
	{
		return m_compFightCtx._0024LgC();
	}

	public ActorBufBase _0024mgC(int _1)
	{
		return m_compBufContainer._0024mgC(_1);
	}

	public ActorBufBase _0024MgC(int _1, BattleActorChar _1)
	{
		return m_compBufContainer._0024MgC(_1, _1);
	}

	public void _0024ngC()
	{
		m_compBufContainer._0024ngC();
	}

	public void _0024NgC()
	{
		m_compBufContainer._0024NgC();
	}

	public void _0024ogC()
	{
		m_compBufContainer._0024ogC();
	}

	public void _0024OgC()
	{
		m_compBufContainer._0024OgC();
	}

	public ActorBufBase _0024pgC(int _1)
	{
		return m_compBufContainer._0024pgC(_1);
	}

	public List<ActorBufBase> _0024PgC()
	{
		return m_compBufContainer._0024PgC();
	}

	public List<ActorBufBase> _0024qgC()
	{
		return m_compBufContainer._0024qgC();
	}

	public List<ActorBufBase> _0024QgC()
	{
		return m_compBufContainer._0024QgC();
	}

	public IEnumerable<ActorBufBase> _0024rgC()
	{
		return m_compBufContainer._0024rgC();
	}

	public List<T> _0024RgC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return m_compBufContainer._0024RgC<T>(_1);
	}

	public IEnumerable<T> _0024sgC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return m_compBufContainer._0024sgC<T>(_1);
	}

	public int _0024SgC()
	{
		return m_compBufContainer._0024SgC();
	}

	public void _0024tgC(BufFuncType _1, bool _1 = false)
	{
		m_compBufContainer._0024tgC(_1, _1);
	}

	public List<ActorBufBase> _0024RgC(BufFuncType _1)
	{
		return m_compBufContainer._0024RgC(_1);
	}

	public List<ActorBufBase> _0024TgC(List<BufFuncType> _1)
	{
		return m_compBufContainer._0024TgC(_1);
	}

	public IEnumerable<ActorBufBase> _0024ugC(List<BufFuncType> _1)
	{
		return m_compBufContainer._0024ugC(_1);
	}

	public IEnumerable<ActorBufBase> _0024UgC(BufCategory _1)
	{
		return m_compBufContainer._0024UgC(_1);
	}

	public List<ActorBufBase> _0024vgC(int _1, List<ActorBufBase> _1 = null)
	{
		return m_compBufContainer._0024vgC(_1, _1);
	}

	public IEnumerable<ActorBufBase> _0024VgC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		return m_compBufContainer._0024VgC(_1, _1, _1);
	}

	public IEnumerable<ActorBufBase> _0024wgC()
	{
		return m_compBufContainer._0024wgC();
	}

	public IEnumerable<ActorBufBase> _0024WgC()
	{
		return m_compBufContainer._0024WgC();
	}

	public ActorBufBase _0024xgC(ActorBufCreateAreaBySelfLocation _1)
	{
		return m_compBufContainer._0024xgC(_1);
	}

	public void _0024XgC(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compBufContainer._0024XgC(_1);
	}

	public ActorBufBase _0024ygC(ActorBufAura _1)
	{
		return m_compBufContainer._0024ygC(_1);
	}

	public IEnumerable<ActorBufBase> _0024YgC()
	{
		return m_compBufContainer._0024YgC();
	}

	public bool _0024zgC()
	{
		return m_compBufContainer._0024zgC();
	}

	public void _0024ZgC(bool _1 = true)
	{
		m_compBufContainer._0024ZgC(_1);
	}

	public bool _0024aGC()
	{
		return m_compBufContainer._0024aGC();
	}

	public List<ActorBufBase> _0024AGC()
	{
		return m_compBufContainer._0024AGC();
	}

	public ActorBufBase _0024Qi(BattleActorFacilitie _1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024PgC())
		{
			if (item._0024bl() == _1 && item.SrcType == BufSrcType.FacilityApply)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024bGC(FightLogicFlag _1, bool _1 = true)
	{
		return m_compBufContainer._0024bGC(_1, _1);
	}

	public bool _0024BGC(bool _1, bool _1 = true)
	{
		return m_compBufContainer._0024BGC(_1, _1);
	}

	public bool _0024cGC(FightLogicFlag _1, List<int> _1, bool _1 = true)
	{
		return m_compBufContainer._0024cGC(_1, _1, _1);
	}

	public void _0024CGC(BufDetachPeriod _1)
	{
		m_compBufContainer._0024CGC(_1);
	}

	public bool _0024dGC(int _1, int _1, bool _1, bool _1 = false)
	{
		return m_compBufContainer._0024dGC(_1, _1, _1, _1);
	}

	public int _0024DGC(int _1, bool _1 = false)
	{
		return m_compBufContainer._0024DGC(_1, _1);
	}

	public ActorBufExtraMove _0024eGC()
	{
		return m_compBufContainer._0024eGC();
	}

	public void _0024EGC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true)
	{
		if (!(_0024MFC() & _1))
		{
			m_compBufContainer._0024EGC(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	public void _0024fGC(ActorBufBase _1)
	{
		m_compBufContainer._0024fGC(_1);
	}

	public void _0024FGC(int _1)
	{
		m_compBufContainer._0024FGC(_1);
	}

	public void _0024gGC(ActorBufBase _1, int _1)
	{
		m_compBufContainer._0024gGC(_1, _1);
	}

	public int _0024GGC(BufCategory _1, int _1, bool _1)
	{
		return m_compBufContainer._0024GGC(_1, _1, _1);
	}

	public int _0024hGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false)
	{
		return m_compBufContainer._0024hGC(_1, _1, _1, _1, _1);
	}

	public int _0024HGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false)
	{
		return m_compBufContainer._0024HGC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024iGC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		return m_compBufContainer._0024iGC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024IGC(IEnumerable<BufCategory> _1, int _1, int _1)
	{
		return m_compBufContainer._0024IGC(_1, _1, _1);
	}

	public void _0024jGC(int _1, int _1, int _1)
	{
		m_compBufContainer._0024jGC(_1, _1, _1);
	}

	public List<BufCategory> _0024JGC()
	{
		return m_compBufContainer._0024JGC();
	}

	public void _0024kGC(int _1)
	{
		int num = m_compTalentCommon._0024JOC();
		m_compBufContainer._0024kGC(_1);
		int num2 = m_compTalentCommon._0024JOC();
		if (num != num2)
		{
			m_compTalentCommon._0024kOC();
			m_compTalent._0024QQC();
		}
	}

	public void _0024KGC(BufSrcType _1, List<int> _1, List<int> _1)
	{
		m_compBufContainer._0024KGC(_1, _1, _1);
	}

	public void _0024lGC(ActorBufBase _1)
	{
		m_compBufContainer._0024lGC(_1);
	}

	public void _0024LGC(ActorBufBase _1)
	{
		m_compBufContainer._0024LGC(_1);
	}

	public void _0024mGC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new()
	{
		m_compBufContainer._0024mGC(ref _1, _1, _1, _1);
	}

	public bool _0024MGC(HealInfo _1)
	{
		return m_compBufContainer._0024MGC(_1);
	}

	public void _0024nGC(IBufProvider _1)
	{
		m_compBufContainer._0024nGC(_1);
	}

	public void _0024NGC(BufSrcType _1, int _1)
	{
		m_compBufContainer._0024NGC(_1, _1);
	}

	public void _0024oGC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1)
	{
		m_compBufContainer._0024oGC(_1, _1, _1, _1, _1);
	}

	public bool _0024OGC(ActorBufBase _1, bool _1)
	{
		return m_compBufContainer._0024OGC(_1, _1);
	}

	public void _0024pGC()
	{
		m_compBufContainer._0024pGC();
	}

	public void _0024PGC()
	{
		m_compBufContainer._0024PGC();
	}

	public int _0024qGC(int _1, int _1, bool _1)
	{
		return m_compBufContainer._0024qGC(_1, _1, _1);
	}

	public int _0024QGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		return m_compBufContainer._0024QGC(_1, _1, _1, _1);
	}

	public int _0024rGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null)
	{
		int result = 0;
		if (!_1._0024MFC())
		{
			result = m_compBufContainer._0024rGC(_1, _1, _1, _1);
		}
		return result;
	}

	public void _0024RGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		if (!_1._0024MFC())
		{
			m_compBufContainer._0024RGC(_1, _1, _1);
		}
	}

	public int _0024sGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		if (!_1._0024MFC())
		{
			return m_compBufContainer._0024sGC(_1, _1, _1);
		}
		return 0;
	}

	public void _0024SGC()
	{
		m_compBufContainer._0024SGC();
	}

	public void _0024tGC(IEnumerable<int> _1)
	{
		m_compBufContainer._0024tGC(_1);
	}

	public void _0024TGC()
	{
		m_compBufContainer._0024TGC();
	}

	public virtual bool _0024uGC()
	{
		return m_compBufContainer._0024VPC();
	}

	public bool _0024ri()
	{
		return m_compBufContainer._0024WPC();
	}

	public bool _0024UGC()
	{
		return m_compBufContainer._0024UGC();
	}

	public bool _0024Ri()
	{
		return m_compBufContainer._0024xPC();
	}

	public bool _0024si(bool _1 = true)
	{
		if (_1)
		{
			return m_compBufContainer._0024bGC(FightLogicFlag.FightLogicFlag_IgnoreZOCCostMorePoint, _1: true);
		}
		throw new NotImplementedException();
	}

	public bool _0024vGC()
	{
		return m_compBufContainer._0024vGC();
	}

	public bool _0024VGC()
	{
		return m_compBufContainer._0024VGC();
	}

	public bool _0024wGC(BattleActorBase _1)
	{
		return m_compBufContainer._0024wGC(_1);
	}

	public bool _0024WGC(BattleActorBase _1)
	{
		return m_compBufContainer._0024WGC(_1);
	}

	public bool _0024xGC(BattleActorBase _1, bool _1 = false)
	{
		return m_compBufContainer._0024xGC(_1, _1);
	}

	public bool _0024XGC(BattleActorBase _1)
	{
		return m_compBufContainer._0024XGC(_1);
	}

	public virtual bool _0024yGC()
	{
		return m_compBufContainer._0024yGC();
	}

	public bool _0024YGC()
	{
		return m_compBufContainer._0024YGC();
	}

	public virtual bool _0024zGC(bool _1 = true)
	{
		return false;
	}

	public virtual void _0024ZGC()
	{
		m_compBufContainer._0024ZGC();
	}

	public bool _0024ahC()
	{
		return m_compBufContainer._0024ahC();
	}

	public bool _0024AhC(BufCategory _1)
	{
		return m_compBufContainer._0024AhC(_1);
	}

	public bool _0024bhC(BufCategory _1)
	{
		return m_compBufContainer._0024bhC(_1);
	}

	public int _0024BhC(BufCategory _1)
	{
		return m_compBufContainer._0024BhC(_1);
	}

	public void _0024chC()
	{
		m_compBufContainer._0024chC();
	}

	public bool _0024ChC()
	{
		return m_compSkillCommon._0024ChC();
	}

	public bool _0024dhC(int _1, out int _1)
	{
		return m_compSkillCommon._0024dhC(_1, out _1);
	}

	public void _0024DhC(int _1)
	{
		m_compSkillCommon._0024DhC(_1);
	}

	public IEnumerable<int> _0024ehC()
	{
		return m_compSkillCommon._0024ehC();
	}

	public Dictionary<int, int> _0024EhC()
	{
		return m_compSkillCommon._0024EhC();
	}

	public IEnumerable<ActorSkillBase> _0024fhC()
	{
		return m_compSkill._0024fhC();
	}

	public IEnumerable<ActorSkillBase> _0024FhC()
	{
		return m_compSkill._0024FhC();
	}

	public int _0024ghC()
	{
		return m_compSkill._0024ghC();
	}

	public int _0024GhC(int _1)
	{
		return m_compSkill._0024GhC(_1);
	}

	public int _0024hhC()
	{
		return m_compSkill._0024hhC();
	}

	public int _0024HhC()
	{
		return m_compSkill._0024HhC();
	}

	public int _0024ihC()
	{
		return m_compSkill._0024ihC();
	}

	public IEnumerable<int> _0024Si()
	{
		return m_compSkillCommon._0024MhC();
	}

	public void _0024IhC(ISkill _1, int _1 = 0)
	{
		m_compSkill._0024IhC(_1, _1);
	}

	public int _0024jhC()
	{
		int num = m_compSkill._0024jhC();
		if (num == 0)
		{
			num = m_compSkillCommon._0024jhC();
		}
		return num;
	}

	private int _0024JhC()
	{
		return m_compSkillCommon._0024YoC();
	}

	int ICommonActorSkill._0024YoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JhC
		return this._0024JhC();
	}

	public IEnumerable<int> _0024khC()
	{
		return m_compSkillCommon._0024khC();
	}

	public void _0024KhC(int _1)
	{
		m_compSkillCommon._0024KhC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PositiveSkill, _1, _1: true);
	}

	public void _0024lhC(List<int> _1)
	{
		m_compSkillCommon._0024lhC(_1);
	}

	public void _0024LhC(int _1)
	{
		m_compSkillCommon._0024LhC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PositiveSkill, _1, _1: false);
	}

	public void _0024mhC(List<int> _1)
	{
		m_compSkillCommon._0024mhC(_1);
	}

	public IEnumerable<int> _0024MhC(bool _1 = false)
	{
		return m_compSkillCommon._0024MhC(_1);
	}

	public void _0024nhC(int _1, int _1)
	{
		m_compSkillCommon._0024nhC(_1, _1);
	}

	public IEnumerable<int> _0024NhC()
	{
		return m_compSkillCommon._0024NhC();
	}

	public void _0024ohC(int _1)
	{
		m_compSkillCommon._0024ohC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PassiveSkill, _1, _1: true);
	}

	public void _0024OhC(List<int> _1)
	{
		m_compSkillCommon._0024OhC(_1);
	}

	public void _0024phC(int _1)
	{
		m_compSkillCommon._0024phC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PassiveSkill, _1, _1: false);
	}

	public void _0024PhC(List<int> _1)
	{
		m_compSkillCommon._0024PhC(_1);
	}

	public void _0024qhC(int _1, int _1)
	{
		m_compSkillCommon._0024qhC(_1, _1);
	}

	public IEnumerable<int> _0024QhC(bool _1 = false)
	{
		return m_compSkillCommon._0024QhC(_1);
	}

	public bool _0024rhC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024rhC(_1, _1, out _1);
	}

	public int _0024RhC()
	{
		return m_compSkillCommon._0024RhC();
	}

	public bool _0024shC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024shC(_1, _1, out _1);
	}

	public bool _0024ShC()
	{
		return m_compSkillCommon._0024ShC();
	}

	public ActorSkillBase _0024thC(int _1)
	{
		return m_compSkill._0024thC(_1);
	}

	public ActorSkillBase _0024ThC(int _1)
	{
		return m_compSkill._0024ThC(_1);
	}

	public int _0024uhC(int _1)
	{
		return m_compSkill._0024uhC(_1);
	}

	public ActorPassiveSkill _0024UhC(int _1)
	{
		return m_compSkill._0024UhC(_1);
	}

	public int _0024vhC(int _1)
	{
		return m_compSkill._0024vhC(_1);
	}

	public ActorSkillBase _0024VhC(int _1)
	{
		return m_compSkill._0024VhC(_1);
	}

	public bool _0024whC(int _1, out int _1, List<int> _1 = null)
	{
		return m_compSkill._0024whC(_1, out _1, _1);
	}

	public bool _0024WhC(int _1, Grid2D _1, Grid2D _1, out int _1, bool _1 = false, bool _1 = false)
	{
		return m_compSkill._0024WhC(_1, _1, _1, out _1, _1, _1);
	}

	public virtual bool _0024xhC()
	{
		return false;
	}

	public bool _0024XhC(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		return m_compSkill._0024XhC(_1, _1, _1, out _1, _1, _1, _1);
	}

	public int _0024yhC(int _1)
	{
		return m_compSkill._0024yhC(_1);
	}

	public void _0024YhC(int _1, int _1, bool _1 = false, bool _1 = false)
	{
		m_compSkill._0024YhC(_1, _1, _1, _1);
	}

	public void _0024zhC(int _1, int _1, bool _1 = false)
	{
		m_compSkill._0024zhC(_1, _1, _1);
	}

	public bool _0024ti()
	{
		return m_compSkill._0024sqC();
	}

	public void _0024ZhC(int _1)
	{
		m_compSkill._0024ZhC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PositiveSkill, _1, _1: false);
	}

	public void _0024aHC(int _1)
	{
		m_compSkill._0024aHC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PositiveSkill, _1, _1: true);
	}

	public void _0024AHC(int _1)
	{
		m_compSkill._0024AHC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PassiveSkill, _1, _1: false);
	}

	public void _0024bHC(int _1)
	{
		m_compSkill._0024bHC(_1);
		m_actorEnv._0024jDd(this, SkillTypeEnum.PassiveSkill, _1, _1: true);
	}

	public ActorSkillBase _0024BHC(int _1)
	{
		return m_compSkill._0024BHC(_1);
	}

	public void _0024cHC(int _1)
	{
		m_compSkill._0024cHC(_1);
	}

	public void _0024CHC(int _1, int _1)
	{
		m_compSkill._0024CHC(_1, _1);
	}

	public void _0024dHC(int _1, int _1)
	{
		m_compSkill._0024dHC(_1, _1);
	}

	public ActorSkillBase _0024DHC(int _1)
	{
		return m_compSkill._0024DHC(_1);
	}

	public void _0024eHC(List<int> _1, List<int> _1)
	{
		m_compSkill._0024eHC(_1, _1);
	}

	public void _0024EHC(List<int> _1, List<int> _1)
	{
		m_compSkill._0024EHC(_1, _1);
	}

	public void _0024fHC(int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		m_compSkill._0024fHC(_1, _1, _1, _1, _1);
	}

	public bool _0024FHC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1)
	{
		return m_compSkill._0024FHC(out _1, out _1, out _1);
	}

	public bool _0024gHC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1, out bool _1)
	{
		return m_compSkill._0024gHC(out _1, out _1, out _1, out _1);
	}

	public void _0024GHC(bool _1)
	{
		m_compSkill._0024GHC(_1);
	}

	public void _0024hHC()
	{
		m_compSkill._0024hHC();
	}

	public void _0024HHC()
	{
		m_compSkill._0024HHC();
	}

	public bool _0024iHC()
	{
		return m_compSkill._0024iHC();
	}

	public void _0024IHC()
	{
		m_compSkill._0024IHC();
	}

	public void _0024jHC()
	{
		m_compSkill._0024jHC();
	}

	public void _0024JHC()
	{
		m_compSkill._0024JHC();
	}

	public void _0024kHC(int _1, int _1)
	{
		m_compSkill._0024kHC(_1, _1);
	}

	public void _0024Ti(CharacterEquipType _1, InstanceBagItem _1)
	{
		m_compEquipCommon._0024QnC(_1, _1);
		m_compEquipCommon._0024snC(_1, _1.m_itemId);
		m_actorEnv._0024JDd(this, _1, _1.m_itemId);
	}

	public void _0024ui(CharacterEquipType _1)
	{
		m_compEquipCommon._0024rnC(_1);
		m_compEquipCommon._0024tnC(_1);
		m_actorEnv._0024kDd(this, _1);
	}

	public bool _0024Ui(CharacterEquipType _1, InstanceBagItem _1)
	{
		return m_compEquipCommon._0024SnC(_1, _1);
	}

	public void _0024vi(SoulItemInfo _1, int _1)
	{
		m_compWeaponCommon._0024bNC(_1, _1);
		m_compWeaponCommon._0024ynC();
		m_actorEnv._0024KDd(this);
		_0024rfC();
		m_actorEnv._0024Qab(this, _0024zFC(), GetCurrHp());
	}

	public void _0024Vi(long _1)
	{
		m_compWeaponCommon._0024BNC(_1);
		m_compWeaponCommon._0024YnC();
		m_actorEnv._0024KDd(this);
		_0024rfC();
		m_actorEnv._0024Qab(this, _0024zFC(), GetCurrHp());
	}

	public SoulItemInfo _0024wi(long _1)
	{
		return m_compWeaponCommon._0024znC(_1);
	}

	public Fix64 _0024KHC()
	{
		return m_compPlainPropertiesEntry._0024KHC();
	}

	public Fix64 _0024lHC()
	{
		return m_compPlainPropertiesEntry._0024lHC();
	}

	public Fix64 _0024LHC()
	{
		return m_compPlainPropertiesEntry._0024LHC();
	}

	public Fix64 _0024mHC()
	{
		return m_compPlainPropertiesEntry._0024mHC();
	}

	public Fix64 _0024MHC()
	{
		return m_compPlainPropertiesEntry._0024MHC();
	}

	public Fix64 _0024nHC()
	{
		return m_compPlainPropertiesEntry._0024nHC();
	}

	public Fix64 _0024NHC()
	{
		return m_compPlainPropertiesEntry._0024NHC();
	}

	public Fix64 _0024oHC()
	{
		return m_compPlainPropertiesEntry._0024oHC();
	}

	public Fix64 _0024OHC()
	{
		return m_compPlainPropertiesEntry._0024OHC();
	}

	public Fix64 _0024pHC()
	{
		return m_compPlainPropertiesEntry._0024pHC();
	}

	public Fix64 _0024PHC()
	{
		return m_compPlainPropertiesEntry._0024PHC();
	}

	public Fix64 _0024qHC()
	{
		return m_compPlainPropertiesEntry._0024qHC();
	}

	public Fix64 _0024QHC()
	{
		return m_compPlainPropertiesEntry._0024QHC();
	}

	public Fix64 _0024rHC()
	{
		return m_compPlainPropertiesEntry._0024rHC();
	}

	public int _0024RHC()
	{
		return m_compPlainPropertiesEntry._0024RHC();
	}

	public int _0024sHC()
	{
		return m_compPlainPropertiesEntry._0024sHC();
	}

	public int _0024SHC()
	{
		return m_compPlainPropertiesEntry._0024SHC();
	}

	public Fix64 _0024tHC(PropertiesId _1)
	{
		return m_compPlainPropertiesEntry._0024tHC(_1);
	}

	public IEnumerable<ActorPassiveSkill> _0024THC(bool _1 = true)
	{
		return m_compSkill._0024THC(_1);
	}

	public IEnumerable<ActorPassiveSkill> _0024uHC()
	{
		return m_compSkill._0024uHC();
	}

	public void _0024UHC(IEnumerable<ActorSkillBase> _1, IEnumerable<ActorPassiveSkill> _1)
	{
		m_compSkill._0024UHC(_1, _1);
	}

	public ActorPassiveSkill _0024vHC(int _1)
	{
		return m_compSkill._0024vHC(_1);
	}

	public bool _0024VHC()
	{
		return m_compSkill._0024VHC();
	}

	public IEnumerable<ActorSkillBase> _0024wHC()
	{
		return m_compSkill._0024wHC();
	}

	public ActorSkillBase _0024WHC(int _1)
	{
		return m_compSkill._0024WHC(_1);
	}

	public void _0024xHC(int _1)
	{
		m_compSkill._0024xHC(_1);
	}

	public bool _0024XHC(ISkill _1)
	{
		return m_compSkill._0024XHC(_1);
	}

	public void _0024yHC()
	{
		m_compSkill._0024yHC();
	}

	public virtual void _0024YHC()
	{
		m_compAI._0024YHC();
	}

	public FightCmd _0024zHC()
	{
		_0024jHC();
		bool flag = _0024iHC();
		FightCmd fightCmd = m_compAI._0024zHC();
		if (flag)
		{
			fightCmd.m_extraInfo.m_isForce = true;
		}
		return fightCmd;
	}

	public void _0024ZHC(BtName _1)
	{
		m_compAI._0024ZHC(_1);
	}

	public bool _0024aiC()
	{
		return m_compAI._0024aiC();
	}

	public void _0024AiC()
	{
		m_compAI._0024AiC();
	}

	public bool _0024biC(int _1, int _1, int _1, int _1)
	{
		return m_compAI._0024biC(_1, _1, _1, _1);
	}

	public bool _0024BiC(int _1, int _1)
	{
		return m_compAI._0024BiC(_1, _1);
	}

	public bool _0024ciC(GridPosition _1, int _1, int _1)
	{
		return m_compAI._0024ciC(_1, _1, _1);
	}

	public bool _0024CiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024CiC(_1, _1, _1, _1, _1);
	}

	public bool _0024diC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024diC(_1, _1, _1, _1, _1);
	}

	public bool _0024DiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024DiC(_1, _1, _1, _1, _1);
	}

	public bool _0024eiC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024eiC(_1, _1, _1, _1, _1);
	}

	public bool _0024EiC(int _1, int _1)
	{
		return m_compAI._0024EiC(_1, _1);
	}

	public void _0024fiC(int _1, bool _1, int _1)
	{
		m_compAI._0024fiC(_1, _1, _1);
	}

	public void _0024FiC(int _1, bool _1, bool _1, bool _1)
	{
		m_compAI._0024FiC(_1, _1, _1, _1);
	}

	public void _0024giC(int _1)
	{
		m_compAI._0024giC(_1);
	}

	public int _0024GiC()
	{
		return m_compAI._0024GiC();
	}

	public void _0024hiC(int _1)
	{
		m_compAI._0024hiC(_1);
	}

	public int? _0024Wi()
	{
		throw new NotImplementedException();
	}

	public void _0024HiC(IBattleActorEventListener _1)
	{
		m_compEventDispatcher._0024HiC(_1);
	}

	public void _0024iiC(IBattleActorEventListener _1)
	{
		m_compEventDispatcher._0024iiC(_1);
	}

	public void _0024IiC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024IiC(_1);
	}

	public void _0024jiC(int _1)
	{
		m_compEventDispatcher._0024jiC(_1);
	}

	public void _0024JiC(int _1)
	{
		m_compEventDispatcher._0024JiC(_1);
	}

	public void _0024kiC(CooperateDefendEventInfo _1)
	{
		m_compEventDispatcher._0024kiC(_1);
	}

	public void _0024KiC(CooperateAttackEventInfo _1)
	{
		m_compEventDispatcher._0024KiC(_1);
	}

	public void _0024liC(BattleActorChar _1, int _1)
	{
		m_compEventDispatcher._0024liC(_1, _1);
	}

	public abstract void _0024LiC(BattleActorChar _1);

	public abstract void _0024miC(BattleActorChar _1);

	public void _0024MiC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024MiC(_1);
	}

	public void _0024niC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024niC(_1);
	}

	public Grid2D? _0024xi()
	{
		return m_compBufContainer._0024HqC();
	}

	public List<BattleGrid> _0024Xi()
	{
		return m_compBufContainer._0024iqC();
	}

	private void _0024NiC(int _1)
	{
		m_compFightCtx._0024CpC(_1);
	}

	void IBattleActorUnsfae._0024KsC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NiC
		this._0024NiC(_1);
	}

	private IBattleActorCompSkill _0024oiC()
	{
		return m_compSkill;
	}

	IBattleActorCompSkill IBattleActorCompOwner._0024UsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oiC
		return this._0024oiC();
	}

	private IBattleActorCompAI _0024OiC()
	{
		return m_compAI;
	}

	IBattleActorCompAI IBattleActorCompOwner._0024vsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OiC
		return this._0024OiC();
	}

	private IBattleActorCompEventDispatcher _0024piC()
	{
		return m_compEventDispatcher;
	}

	IBattleActorCompEventDispatcher IBattleActorCompOwner._0024VsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $piC
		return this._0024piC();
	}

	public void _0024PiC(SoulItemInfo _1)
	{
		m_compWeaponCommon._0024PiC(_1);
	}

	public void _0024qiC()
	{
		m_compWeaponCommon._0024qiC();
	}

	public int _0024QiC()
	{
		return m_compWeaponCommon._0024QiC();
	}

	public SoulItemInfo[] _0024riC()
	{
		return m_compWeaponCommon._0024riC();
	}

	public int _0024RiC()
	{
		return m_compWeaponCommon._0024RiC();
	}

	public ConfigDataWeaponGradeInfo _0024siC()
	{
		return m_compWeaponCommon._0024siC();
	}

	public ConfigDataWeaponGradeInfo _0024SiC(int _1)
	{
		return m_compWeaponCommon._0024SiC(_1);
	}

	public bool _0024tiC()
	{
		return m_compWeaponCommon._0024tiC();
	}

	public List<CommonPropertyInfo> _0024TiC()
	{
		return m_compExtraProperties._0024TiC();
	}

	public void _0024uiC(IEnumerable<CommonPropertyInfo> _1)
	{
		m_compExtraProperties._0024uiC(_1);
	}

	public bool _0024UiC()
	{
		return m_compGodDemonCommon._0024UiC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024viC()
	{
		return m_compGodDemonCommon._0024viC();
	}

	public bool _0024ViC(bool _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024ViC(_1, _1, out _1);
	}

	public int _0024wiC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024wiC(_1, _1);
	}

	public int _0024WiC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024WiC(_1, _1);
	}

	public bool _0024xiC(bool _1, out ActorSign _1)
	{
		return m_compGodDemonCommon._0024xiC(_1, out _1);
	}

	public int _0024XiC(bool _1, List<int> _1 = null)
	{
		return m_compGodDemonCommon._0024XiC(_1, _1);
	}

	public int _0024yiC(bool _1, List<int> _1, ActorSign _1)
	{
		return m_compGodDemonCommon._0024yiC(_1, _1, _1);
	}

	public List<int> _0024YiC(bool _1)
	{
		return m_compGodDemonCommon._0024YiC(_1);
	}

	public List<int> _0024ziC(bool _1)
	{
		return m_compGodDemonCommon._0024ziC(_1);
	}

	public void _0024ZiC(bool _1, ActorSign? _1, int? _1)
	{
		m_compGodDemonCommon._0024ZiC(_1, _1, _1);
		this._0024Sab(_0024AFC(), _0024cFC());
	}

	public bool _0024aIC(bool _1, int _1, int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024aIC(_1, _1, _1, _1, out _1);
	}

	public int _0024AIC(bool _1, int _1, int _1, int _1)
	{
		return m_compGodDemonCommon._0024AIC(_1, _1, _1, _1);
	}

	public void _0024bIC(int _1)
	{
		m_compGodDemonCommon._0024bIC(_1);
	}

	public IEnumerable<int> _0024BIC()
	{
		return m_compGodDemonCommon._0024BIC();
	}

	public int _0024cIC(int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024cIC(_1, _1, out _1);
	}

	public virtual void _0024CIC()
	{
	}

	public virtual void _0024dIC()
	{
	}

	public virtual void _0024DIC()
	{
	}

	public virtual void _0024eIC()
	{
		PropertiesId[] array = _0024Eg;
		foreach (PropertiesId propertiesId in array)
		{
			if (!_0024eg.ContainsKey(propertiesId))
			{
				Fix64 value = _0024qFC(propertiesId);
				_0024eg.Add(propertiesId, value);
			}
		}
	}

	public Fix64 _0024yi(PropertiesId _1)
	{
		Fix64 value = Fix64.Zero;
		_0024eg.TryGetValue(_1, out value);
		return value;
	}

	public Dictionary<PropertiesId, Fix64> _0024Yi()
	{
		return m_propertiesPreset;
	}

	public void _0024zi(BattleActorChar _1)
	{
		MasterID = _1._0024AFC();
		m_masterActor = _1;
	}

	public virtual bool _0024EIC()
	{
		return false;
	}

	public void _0024Zi(BattleActorChar _1)
	{
		m_bodyActor = _1;
	}

	public BattleActorChar _0024aI()
	{
		return m_bodyActor;
	}

	public void _0024AI(ActorSign? _1)
	{
		m_compBasicCommon._0024anC(_1);
	}

	public void _0024bI(CareerType? _1)
	{
		m_compBasicCommon._0024AnC(_1);
	}

	public void _0024BI(int _1)
	{
		m_compBasicCommon._0024cnC(_1);
	}

	public void _0024cI(int _1)
	{
		m_compBasicCommon._0024CnC(_1);
	}

	public bool _0024CI(BattleGrid _1)
	{
		if (_1 != _0024SFC())
		{
			if (_1._0024kH())
			{
				return _1._0024KH() == _0024SFC();
			}
			return false;
		}
		return true;
	}

	public List<int> _0024dI()
	{
		List<int> list = new List<int>();
		foreach (ActorBufBase item in m_compBufContainer._0024PgC())
		{
			if (item._0024Nl())
			{
				list.Add(item._0024WK());
			}
		}
		return list;
	}

	public void _0024DI(BattleActorChar _1)
	{
		if (!_1._0024UiC() || !_0024UiC())
		{
			return;
		}
		bool flag = true;
		List<int> list = _1._0024Ej();
		if (_1._0024xiC(flag, out var _2))
		{
			int num = _1._0024XiC(flag, list);
			if (num > 0)
			{
				_0024ZiC(flag, _2, num);
			}
		}
		flag = false;
		if (_1._0024xiC(flag, out _2))
		{
			int num2 = _1._0024XiC(flag, list);
			if (num2 > 0)
			{
				_0024ZiC(flag, _2, num2);
			}
		}
	}

	public ActorPassiveSkill _0024fIC()
	{
		return m_compTalent._0024fIC();
	}
}
