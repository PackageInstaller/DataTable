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

	public bool _0024ZH(int _1, int _1, int _1, int _1, int _1, string _1, BattleActorSourceType _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1)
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
		_0024iaC();
		if (!_0024ai())
		{
			return false;
		}
		if (!_0024Bi())
		{
			return false;
		}
		return true;
	}

	protected bool _0024ai()
	{
		return _0024Ai();
	}

	protected virtual void _0024iaC()
	{
		m_compPropertiesEntryCommon = new CommonActorCompPropertiesEntry(this);
		m_compBasicCommon = _0024AAC(m_propertiesPreset != null);
		m_compEquipCommon = _0024aAC();
		m_compWeaponCommon = _0024ZaC();
		m_compTalentCommon = _0024QaC();
		m_compSkillCommon = _0024raC();
		m_compPassiveSkillCommon = _0024RaC();
		m_compBattlePowerCommon = _0024BAC();
		m_compInnerPowerCommon = _0024cAC();
		m_compFetterGroupCommon = _0024CAC();
		m_compStargazingCommon = _0024bAC();
		m_compDivineWeaponCommon = _0024dAC();
		m_compStarCrystalCommon = _0024DAC();
		m_compShieldCommon = _0024eAC();
		m_compExtraProperties = _0024gi();
		m_compGodDemonCommon = _0024fAC();
		m_compEventPipe = _0024saC();
		m_compBasicCtx = _0024SaC();
		m_compPropertiesCalc = _0024Ei();
		m_compPlainPropertiesCalcCommon = _0024taC();
		m_compPlainPropertiesEntry = new BattleActorCompPlainPropertiesEntry(this);
		m_compGridCtx = _0024TaC();
		m_compPathFind = _0024uaC();
		m_compAttackableTarget = _0024UaC();
		m_compFightCtx = _0024vaC(_0024Cg, _0024dg);
		m_compBufContainer = _0024fi();
		m_compBufTriggerProcess = _0024Fi();
		m_compTalent = _0024VaC();
		m_compSkillEnv = _0024waC();
		m_compSkill = _0024WaC();
		m_compBufProviderPostiveSkill = _0024YaC(m_compSkill);
		m_compBufProviderPassiveSkill = _0024zaC(m_compSkill);
		m_compEquip = _0024xaC();
		m_compAI = _0024XaC(_0024Dg);
		m_compEventDispatcher = _0024yaC();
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

	protected bool _0024Ai()
	{
		foreach (ICommonActorComp comp in m_compList)
		{
			if (comp != null && !comp._0024GIC())
			{
				throw new Exception(comp?.ToString() + "init fail");
			}
		}
		return true;
	}

	protected bool _0024bi()
	{
		foreach (ICommonActorComp comp in m_compList)
		{
			if (comp != null && !comp._0024hIC())
			{
				throw new Exception(comp?.ToString() + "post init fail");
			}
		}
		return true;
	}

	public bool _0024Bi()
	{
		return _0024bi();
	}

	public void _0024IaC()
	{
		if (m_isEnterBattle)
		{
			_0024KaC();
			return;
		}
		_0024kaC();
		_0024KaC();
		m_isEnterBattle = true;
	}

	public virtual void _0024jaC(int _1 = -1)
	{
		_0024KaC();
		m_isEnterBattle = true;
		m_isStashed = false;
		m_actorEnv._0024FAd(this);
	}

	public virtual void _0024JaC()
	{
		m_isStashed = true;
		m_actorEnv._0024fAd(this);
	}

	public void _0024ci()
	{
		m_isStashed = false;
		m_actorEnv._0024FAd(this);
	}

	public bool _0024Ci()
	{
		return m_isStashed;
	}

	public bool _0024di()
	{
		return m_isEnterBattle;
	}

	protected virtual void _0024kaC()
	{
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
		_0024IeC();
		foreach (IBufProvider item in m_actorEnv._0024kZC(this as BattleActorChar))
		{
			m_compBufContainer._0024gjC(item);
		}
		m_compBufContainer._0024bLC();
		if (((IBattleCompOwner)m_actorEnv)._0024RyC()._0024fUC())
		{
			_0024WbC()?._0024iH(this, _1: false);
		}
		m_actorEnv._0024xad(this);
		_0024Di();
	}

	private void _0024Di()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	protected abstract void _0024KaC();

	protected void _0024ei()
	{
		_0024laC();
	}

	protected abstract void _0024laC();

	public abstract void _0024LaC();

	public abstract void _0024maC();

	public virtual void _0024MaC(bool _1 = true)
	{
	}

	public virtual void _0024naC()
	{
	}

	public virtual void _0024NaC()
	{
	}

	public virtual void _0024oaC()
	{
	}

	public virtual bool _0024OaC()
	{
		return true;
	}

	public virtual bool _0024paC()
	{
		return false;
	}

	public virtual void _0024PaC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			LogicEventActorDead logicEventActorDead = new LogicEventActorDead(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor, battleEventOnActorDie.DamageSourceInfo);
			m_compEventPipe._0024wbC(logicEventActorDead);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
		{
			LogicEventActorLeaveBattle logicEventActorLeaveBattle = new LogicEventActorLeaveBattle((_1 as BattleEventOnActorLeaveBattle).Actor);
			m_compEventPipe._0024wbC(logicEventActorLeaveBattle);
			break;
		}
		}
	}

	public virtual void _0024qaC(BattleGrid _1)
	{
		_1._0024GH(this);
	}

	protected abstract ICommonActorCompTalent _0024QaC();

	protected abstract ICommonActorCompSkill _0024raC();

	protected abstract ICommonActorCompPassiveSkill _0024RaC();

	protected virtual IBattleActorCompEventPipe _0024saC()
	{
		return new BattleActorCompEventPipe(this);
	}

	protected abstract IBattleActorCompBasicCtx _0024SaC();

	protected IBattleActorCompPropertiesCalc _0024Ei()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompPropertiesCalc _0024taC()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompGridCtx _0024TaC()
	{
		return new BattleActorCompGridCtx(this);
	}

	protected virtual IBattleActorCompPathFind _0024uaC()
	{
		return new BattleActorCompPathFind(this);
	}

	protected abstract IBattleActorCompAttackableTarget _0024UaC();

	protected abstract IBattleActorCompFightCtx _0024vaC(int _1, int _1);

	protected IBattleActorCompBufContainer _0024fi()
	{
		return new BattleActorCompBufContainer(this);
	}

	protected BattleActorCompBufTriggerProcess _0024Fi()
	{
		return new BattleActorCompBufTriggerProcess(this);
	}

	protected abstract IBattleActorCompTalent _0024VaC();

	protected virtual IBattleActorCompSkillEnv _0024waC()
	{
		return new BattleActorCompSkillEnv(this);
	}

	protected abstract IBattleActorCompSkill _0024WaC();

	protected abstract IBattleActorCompEquip _0024xaC();

	protected virtual IBattleActorCompAI _0024XaC(string _1)
	{
		return new BattleActorCompAI(this, _1);
	}

	protected virtual IBattleActorCompEventDispatcher _0024yaC()
	{
		return new BattleActorCompEventDispatcher(this);
	}

	protected virtual IBattleActorCompBufProviderPostiveSkill _0024YaC(IBattleActorCompSkill _1)
	{
		return new BattleActorCompBufProviderPostiveSkill(this, _1);
	}

	protected virtual IBattleActorCompBufProviderPassiveSkill _0024zaC(IBattleActorCompSkill _1)
	{
		return new BattleActorCompBufProviderPassiveSkill(this, _1);
	}

	protected abstract ICommonActorCompWeapon _0024ZaC();

	protected abstract ICommonActorCompEquip _0024aAC();

	protected abstract ICommonActorCompBasic _0024AAC(bool _1 = false);

	protected abstract ICommonActorCompStargazing _0024bAC();

	protected abstract ICommonActorCompBattlePower _0024BAC();

	protected abstract ICommonActorCompInnerPower _0024cAC();

	protected abstract ICommonActorCompFetterGroup _0024CAC();

	protected abstract ICommonActorCompDivineWeapon _0024dAC();

	protected abstract ICommonActorCompStarCrystal _0024DAC();

	protected abstract ICommonActorCompShield _0024eAC();

	protected abstract ICommonActorCompFaBao _0024EAC();

	protected abstract ICommonActorCompGodDemon _0024fAC();

	protected ICommonActorCompExtraProperties _0024gi()
	{
		return new CommonActorCompExtraProperties(this);
	}

	private ICommonActorCompPropertiesEntry _0024FAC()
	{
		return m_compPropertiesEntryCommon;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FAC
		return this._0024FAC();
	}

	public ICommonActorTalent _0024gAC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompSkill _0024GAC()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024Rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GAC
		return this._0024GAC();
	}

	public ICommonActorCompPassiveSkill _0024hAC()
	{
		return m_compPassiveSkillCommon;
	}

	public ICommonActorCompStargazing _0024HAC()
	{
		return m_compStargazingCommon;
	}

	public ICommonActorCompBattlePower _0024iAC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024IAC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024jAC()
	{
		return m_compFetterGroupCommon;
	}

	public IPropertiesCalculaterPool _0024JAC()
	{
		return m_actorEnv._0024mZC();
	}

	public ICommonActorCompDivineWeapon _0024kAC()
	{
		return m_compDivineWeaponCommon;
	}

	private IActorCompPropertiesCalc _0024KAC()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024Ocd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KAC
		return this._0024KAC();
	}

	public IActorCompPropertiesCalc _0024lAC()
	{
		return m_compPlainPropertiesCalcCommon;
	}

	private ICommonActorCompBufContainer _0024LAC()
	{
		return m_compBufContainer;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LAC
		return this._0024LAC();
	}

	private ICommonActorCompEquip _0024mAC()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024Pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mAC
		return this._0024mAC();
	}

	private ICommonActorCompWeapon _0024MAC()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MAC
		return this._0024MAC();
	}

	private ICommonActorCompBasic _0024nAC()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024Qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nAC
		return this._0024nAC();
	}

	private IBattleActorEnv _0024NAC()
	{
		return m_actorEnv;
	}

	IBattleActorEnv IBattleActorCompOwner._0024tNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NAC
		return this._0024NAC();
	}

	private IBattleActorCompEventPipe _0024oAC()
	{
		return m_compEventPipe;
	}

	IBattleActorCompEventPipe IBattleActorCompOwner._0024TNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oAC
		return this._0024oAC();
	}

	private IBattleActorCompBasicCtx _0024OAC()
	{
		return m_compBasicCtx;
	}

	IBattleActorCompBasicCtx IBattleActorCompOwner._0024uNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OAC
		return this._0024OAC();
	}

	private IBattleActorCompPropertiesCalc _0024pAC()
	{
		return m_compPropertiesCalc;
	}

	IBattleActorCompPropertiesCalc IBattleActorCompOwner._0024UNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pAC
		return this._0024pAC();
	}

	private IBattleActorCompGridCtx _0024PAC()
	{
		return m_compGridCtx;
	}

	IBattleActorCompGridCtx IBattleActorCompOwner._0024vNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PAC
		return this._0024PAC();
	}

	private IBattleActorCompPathFind _0024qAC()
	{
		return m_compPathFind;
	}

	IBattleActorCompPathFind IBattleActorCompOwner._0024VNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qAC
		return this._0024qAC();
	}

	private IBattleActorCompFightCtx _0024QAC()
	{
		return m_compFightCtx;
	}

	IBattleActorCompFightCtx IBattleActorCompOwner._0024wNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QAC
		return this._0024QAC();
	}

	private IBattleActorCompBufContainer _0024rAC()
	{
		return m_compBufContainer;
	}

	IBattleActorCompBufContainer IBattleActorCompOwner._0024WNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rAC
		return this._0024rAC();
	}

	private IBattleActorCompSkillEnv _0024RAC()
	{
		return m_compSkillEnv;
	}

	IBattleActorCompSkillEnv IBattleActorCompOwner._0024xNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RAC
		return this._0024RAC();
	}

	public ICommonActorCompStarCrystal _0024sAC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024SAC()
	{
		return m_compShieldCommon;
	}

	public virtual ICommonActorCompFaBao _0024tAC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024TAC()
	{
		return m_compExtraProperties;
	}

	public ICommonActorCompGodDemon _0024uAC()
	{
		return m_compGodDemonCommon;
	}

	private Fix64 _0024UAC()
	{
		return m_compPropertiesEntryCommon._0024akC();
	}

	Fix64 ICommonActorPropertiesEntry._0024akC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UAC
		return this._0024UAC();
	}

	public bool _0024vAC()
	{
		return m_compFightCtx._0024vAC();
	}

	public Fix64 GetAttack()
	{
		return m_compPropertiesEntryCommon.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return m_compPropertiesEntryCommon.GetSpirit();
	}

	public Fix64 _0024VAC()
	{
		return m_compPropertiesEntryCommon._0024VAC();
	}

	public Fix64 _0024wAC()
	{
		return m_compPropertiesEntryCommon._0024wAC();
	}

	public Fix64 _0024WAC()
	{
		return m_compPropertiesEntryCommon._0024WAC();
	}

	public Fix64 _0024xAC()
	{
		return m_compPropertiesEntryCommon._0024xAC();
	}

	public Fix64 _0024XAC()
	{
		return m_compPropertiesEntryCommon._0024XAC();
	}

	public Fix64 _0024yAC()
	{
		return m_compPropertiesEntryCommon._0024yAC();
	}

	public Fix64 _0024YAC()
	{
		return m_compPropertiesEntryCommon._0024YAC();
	}

	public Fix64 _0024zAC()
	{
		return m_compPropertiesEntryCommon._0024zAC();
	}

	public Fix64 _0024ZAC()
	{
		return m_compPropertiesEntryCommon._0024ZAC();
	}

	public Fix64 _0024Gi()
	{
		if (m_compPropertiesEntryCommon is CommonActorCompPropertiesEntry commonActorCompPropertiesEntry)
		{
			return commonActorCompPropertiesEntry._0024Zv();
		}
		return Fix64.Zero;
	}

	public Fix64 _0024abC()
	{
		return m_compPropertiesEntryCommon._0024abC();
	}

	public Fix64 _0024AbC()
	{
		return m_compPropertiesEntryCommon._0024AbC();
	}

	public Fix64 _0024bbC()
	{
		return m_compPropertiesEntryCommon._0024bbC();
	}

	public int _0024BbC()
	{
		return m_compPropertiesEntryCommon._0024BbC();
	}

	public int _0024cbC()
	{
		return m_compPropertiesEntryCommon._0024cbC();
	}

	public int _0024CbC()
	{
		return m_compPropertiesEntryCommon._0024CbC();
	}

	public void _0024dbC(int _1 = 1)
	{
		m_compBasicCtx._0024dbC(_1);
	}

	public BattleActorSourceType _0024DbC()
	{
		return m_compBasicCtx._0024DbC();
	}

	public BattleActorType _0024ebC()
	{
		return m_compBasicCtx._0024ebC();
	}

	public int _0024EbC()
	{
		return m_compBasicCtx._0024EbC();
	}

	public int _0024fbC()
	{
		return m_compBasicCommon._0024fbC();
	}

	public int _0024FbC()
	{
		return m_compBasicCommon._0024FbC();
	}

	public int? _0024hi()
	{
		return m_compBasicCommon._0024YiC();
	}

	public virtual ActorSign _0024gbC()
	{
		if (_0024EcC())
		{
			ActorBufSignChange actorBufSignChange = (ActorBufSignChange)_0024fcC().get_Item(0);
			if (actorBufSignChange != null)
			{
				return actorBufSignChange.ChangedSign;
			}
		}
		return m_compBasicCommon._0024gbC();
	}

	public EthnicType _0024GbC()
	{
		return m_compBasicCommon._0024GbC();
	}

	public List<CliqueType> _0024hbC()
	{
		return m_compBasicCommon._0024hbC();
	}

	public ActorGender _0024HbC()
	{
		return m_compBasicCommon._0024HbC();
	}

	public virtual CareerType _0024ibC()
	{
		return m_compBasicCommon._0024ibC();
	}

	public bool _0024Hi()
	{
		CareerType careerType = _0024ibC();
		if (careerType != CareerType.CareerType_Boss)
		{
			return careerType == CareerType.CareerType_Yulingshi;
		}
		return true;
	}

	public Rarity _0024IbC()
	{
		return m_compBasicCommon._0024IbC();
	}

	public void _0024jbC(BattleTeamBase _1)
	{
		m_compBasicCtx._0024jbC(_1);
		_0024ieC();
	}

	public int _0024JbC()
	{
		return m_compBasicCtx._0024JbC();
	}

	public BattleTeamType _0024kbC()
	{
		return m_compBasicCtx._0024kbC();
	}

	public BattleTeamBase _0024KbC()
	{
		return m_compBasicCtx._0024KbC();
	}

	public bool _0024ii(BattleTeamBase _1)
	{
		BattleTeamBase battleTeamBase = _0024KbC();
		if (_1 == battleTeamBase)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024QHA();
		BattleCamp battleCamp2 = _1._0024QHA();
		if (battleCamp != battleCamp2 && _0024di())
		{
			_0024SBC();
		}
		battleTeamBase._0024KHA(this);
		_1._0024sPC(this);
		if (battleCamp != battleCamp2 && _0024di())
		{
			_0024tBC();
		}
		_0024Ii();
		_0024mi(this, battleCamp2, battleCamp);
		return true;
	}

	private void _0024Ii()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024yBC(_0024fg))
		{
			m_compBufContainer._0024JcC(item);
		}
		BattleTeamBase battleTeamBase = _0024KbC();
		foreach (ActorBufBase item2 in m_compBufContainer._0024uBC())
		{
			if (item2.Config.ReplaceRule == ReplaceRule.ReplaceRule_TeammateAccumulate)
			{
				battleTeamBase._0024yiA(item2._0024wK(), item2._0024xK());
			}
		}
	}

	public virtual long _0024lbC()
	{
		if (!_0024DCC())
		{
			return 0L;
		}
		return _0024KbC()._0024JHA() + _0024EbC();
	}

	public bool _0024LbC()
	{
		return m_compBasicCtx._0024LbC();
	}

	public void _0024ji()
	{
		m_compBasicCtx._0024SkC();
	}

	public bool _0024mbC()
	{
		return m_compBasicCtx._0024mbC();
	}

	public bool _0024MbC()
	{
		return m_compBasicCtx._0024MbC();
	}

	public List<int> _0024nbC()
	{
		return m_compBasicCtx._0024nbC();
	}

	public void _0024NbC(Grid2D _1, BattleDir _1)
	{
		m_compBasicCtx._0024NbC(_1, _1);
	}

	public void _0024obC(Grid2D _1)
	{
		m_compBasicCtx._0024obC(_1);
	}

	public void _0024ObC(BattleDir _1)
	{
		m_compBasicCtx._0024ObC(_1);
	}

	public Grid2D _0024pbC()
	{
		return m_compBasicCtx._0024pbC();
	}

	public BattleDir _0024PbC()
	{
		return m_compBasicCtx._0024PbC();
	}

	public BattleDir _0024qbC(Grid2D _1)
	{
		return m_compBasicCtx._0024qbC(_1);
	}

	public bool _0024QbC()
	{
		return m_compBasicCtx._0024QbC();
	}

	public BattleActorBase _0024Ji()
	{
		return m_compBasicCtx._0024vkC();
	}

	public BattleActorBase _0024ki()
	{
		return m_compBasicCtx._0024wkC();
	}

	public bool _0024Ki()
	{
		return _0024OBC().ListActorRevived.Contains(this);
	}

	public void _0024li(int _1, int? _1 = null)
	{
		m_compBasicCtx._0024WkC();
		HealInfo healInfo = new HealInfo();
		healInfo.m_destActor = this as BattleActorChar;
		healInfo.m_srcActor = this as BattleActorChar;
		healInfo.m_heal = _1;
		healInfo.m_showHeal = _1;
		healInfo.m_isHealSelf = true;
		_0024IBC(healInfo, _1: true);
		if (_1.HasValue)
		{
			m_actorEnv._0024Cab(this as BattleActorChar, 8051, _1);
			ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024pZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
			actionProcessCastSkill.m_owner = this;
			actionProcessCastSkill.m_skillId = 8051;
			_0024dZc(actionProcessCastSkill);
			m_actorEnv._0024RZA(this, 0, 0);
			m_actorEnv._0024VZA(this, healInfo, 0, 0);
			m_actorEnv._0024dab(actionProcessCastSkill.m_skillId, _1);
		}
		else
		{
			m_actorEnv._0024RZA(this, 0, 0);
			m_actorEnv._0024VZA(this, healInfo, 0, 0);
		}
		FightCtx fightCtx = m_actorEnv._0024SYC();
		if (fightCtx != null)
		{
			fightCtx.ActionInitiatorActiveSkill?._0024leA(this);
			fightCtx._0024syA(this);
		}
	}

	public bool _0024Li()
	{
		return m_isProcessedDead;
	}

	public bool _0024rbC()
	{
		return m_compBasicCtx._0024rbC();
	}

	public int _0024RbC()
	{
		return m_compBasicCtx._0024RbC();
	}

	public void _0024sbC(int _1)
	{
		m_compBasicCtx._0024sbC(_1);
	}

	public bool _0024SbC()
	{
		return m_compBasicCtx._0024SbC();
	}

	public void _0024tbC()
	{
		m_compBasicCtx._0024tbC();
	}

	public BattleActorSnapshotStatistics _0024TbC()
	{
		return m_compFightCtx._0024TbC();
	}

	public Fix64 _0024ubC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_compPropertiesCalc._0024ubC(_1, _1);
	}

	public virtual int _0024UbC()
	{
		return 0;
	}

	public void _0024vbC(ILogicEventListener _1)
	{
		m_compEventPipe._0024vbC(_1);
	}

	public void _0024VbC(ILogicEventListener _1)
	{
		m_compEventPipe._0024VbC(_1);
	}

	public void _0024wbC(LogicEvent _1)
	{
		m_compEventPipe._0024wbC(_1);
	}

	public void _0024dZc(ActionProcess _1)
	{
		m_actorEnv._0024dZc(_1);
	}

	private void _0024mi(BattleActorBase _1, BattleCamp _1, BattleCamp _1)
	{
		BattleEventOnActorChangeCamp battleEventOnActorChangeCamp = new BattleEventOnActorChangeCamp(_1, _1, _1);
		m_actorEnv._0024pAd(battleEventOnActorChangeCamp);
	}

	public BattleGrid _0024WbC()
	{
		return m_compGridCtx._0024WbC();
	}

	public BattleGrid _0024xbC()
	{
		return m_compGridCtx._0024xbC();
	}

	public BattleGrid _0024XbC()
	{
		return m_compGridCtx._0024XbC();
	}

	public void _0024ybC()
	{
		m_compGridCtx._0024ybC();
	}

	public void _0024YbC()
	{
		m_compGridCtx._0024YbC();
	}

	public void _0024zbC()
	{
		m_compGridCtx._0024zbC();
	}

	public virtual void _0024ZbC(BattleGrid _1)
	{
		m_compGridCtx._0024ZbC(_1);
	}

	public void _0024aBC(BattleGrid _1)
	{
		m_compGridCtx._0024aBC(_1);
	}

	public void _0024ABC(BattleGrid _1)
	{
		m_compGridCtx._0024ABC(_1);
	}

	public int _0024bBC(int _1)
	{
		return m_compGridCtx._0024bBC(_1);
	}

	public int _0024BBC(int _1)
	{
		return m_compGridCtx._0024BBC(_1);
	}

	public int _0024cBC(int _1)
	{
		return m_compGridCtx._0024cBC(_1);
	}

	public int _0024CBC(int _1)
	{
		return m_compGridCtx._0024CBC(_1);
	}

	public int _0024dBC()
	{
		return m_compFightCtx._0024dBC();
	}

	public int GetCurrHp()
	{
		return m_compFightCtx.GetCurrHp();
	}

	public int GetHpPercent()
	{
		try
		{
			return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024dBC() * Formula.Fix64_10000);
		}
		catch
		{
			return 10000;
		}
	}

	public void _0024DBC(int _1)
	{
		m_compFightCtx._0024DBC(_1);
	}

	public void _0024eBC(int _1)
	{
		m_compFightCtx._0024eBC(_1);
	}

	public int _0024EBC()
	{
		return m_compFightCtx._0024EBC();
	}

	public int _0024fBC()
	{
		return m_compFightCtx._0024fBC();
	}

	public BattleActorAttackState _0024FBC()
	{
		return m_compFightCtx._0024FBC();
	}

	public void _0024gBC(BattleActorAttackState _1)
	{
		m_compFightCtx._0024gBC(_1);
	}

	public IEnumerable<BattleActorBase> _0024Mi()
	{
		throw new Exception();
	}

	public bool _0024GBC()
	{
		return m_compFightCtx._0024GBC();
	}

	public void _0024hBC(bool _1)
	{
		m_compFightCtx._0024hBC(_1);
	}

	public virtual void _0024HBC(DamageInfo _1)
	{
		_0024ni(_1);
	}

	public void _0024ni(DamageInfo _1)
	{
		if (!_0024Ci())
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				_1.m_damage = 0;
				_1.m_shieldDamage = 0;
			}
			m_compFightCtx._0024HBC(_1);
			m_compPropertiesCalc._0024KKC(1);
			BattleEventOnActorOnHit battleEventOnActorOnHit = new BattleEventOnActorOnHit(_1.m_destActor as BattleActorChar, _1, m_actorEnv._0024gUC());
			m_actorEnv._0024pAd(battleEventOnActorOnHit);
			_0024Ni(_1);
			if (_1.m_destActor != null && (_1.m_damageFlag & 2) == 0)
			{
				_1.m_destActor._0024wbC(new LogicEventOnHit(_1));
			}
			else if (_1.m_destActor != null && (_1.m_damageFlag & 2) != 0)
			{
				_1.m_destActor._0024wbC(new LogicEventDodge(_1));
			}
		}
	}

	private void _0024Ni(DamageInfo _1)
	{
		if (m_actorEnv._0024tAd() && (_1.m_sourceInfo == null || (_1.m_sourceInfo.m_srcType & DamageSourceType.ShareHp) == 0))
		{
			DamageInfo damageInfo = _1._0024iyA();
			if (damageInfo.m_sourceInfo == null)
			{
				damageInfo.m_sourceInfo = new DamageSourceInfo();
			}
			damageInfo.m_sourceInfo.m_srcType |= DamageSourceType.ShareHp;
			BattleEventActorShareHp battleEventActorShareHp = new BattleEventActorShareHp(damageInfo, null);
			m_actorEnv._0024pAd(battleEventActorShareHp);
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
			List<ActorBufBase> list = m_compBufContainer._0024ZBC(1);
			bool flag = m_compBufTriggerProcess._0024JMC(list, BufFuncType.BufFuncType_ReviveAfterDead);
			if (_1)
			{
				flag |= m_compBufTriggerProcess._0024JMC(list, BufFuncType.BufFuncType_ReviveAfterDeadFinal);
			}
			flag |= m_compBufTriggerProcess._0024JMC(list, BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver);
			if (flag | m_compBufTriggerProcess._0024JMC(list, BufFuncType.BufFuncType_ReplaceOnMasterRevive))
			{
				m_compBufTriggerProcess._0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterRevive);
			}
		}
		finally
		{
			try
			{
				m_compBufContainer._0024UlC();
			}
			finally
			{
				m_isProcessingRevive = false;
			}
		}
	}

	public void _0024Oi()
	{
		m_compBufContainer._0024UlC();
	}

	public virtual void _0024iBC()
	{
	}

	public int _0024pi(BattleActorBase _1, DamageSourceInfo _1, bool _1 = true)
	{
		if (!_0024QbC())
		{
			return 0;
		}
		if (!m_isProcessedDead)
		{
			_0024iBC();
			if (!_0024QbC() || m_isProcessedDead)
			{
				return 0;
			}
			_0024JBC(_1, _1);
			bool flag = m_compBufTriggerProcess._0024lMC(_1: true);
			foreach (BattleActorChar item in m_actorEnv._0024nqC())
			{
				foreach (ActorBufAttachBuf4SelfOnOtherDead item2 in item._0024wBC<ActorBufAttachBuf4SelfOnOtherDead>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDead))
				{
					item2._0024wiC(this);
				}
				foreach (ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe item3 in item._0024wBC<ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe))
				{
					item3._0024wiC(this);
				}
			}
			if (_1)
			{
				BattleActorChar battleActorChar = _1 as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024EbC();
					num2 = battleActorChar._0024seC();
				}
				this._0024rZA(this, DeadType.DeadType_Normal, _1: true, 0, 0, num, num2);
				this._0024bab();
			}
			List<ActorBufBase> list = _0024yBC(_0024Fg);
			foreach (ActorBufBase item4 in list)
			{
				if (item4 is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024wiC(this);
				}
			}
			foreach (ActorBufBase item5 in list)
			{
				ActorBufReplaceOnDeath actorBufReplaceOnDeath = item5 as ActorBufReplaceOnDeath;
				if (_0024QbC() && actorBufReplaceOnDeath != null && actorBufReplaceOnDeath.StashedActor != null && actorBufReplaceOnDeath.StashedActor._0024Ci())
				{
					actorBufReplaceOnDeath.StashedActor._0024ci();
				}
			}
			list = m_compBufContainer._0024yBC(_0024gg);
			foreach (ActorBufBase item6 in list)
			{
				m_compBufContainer._0024JcC(item6);
			}
			if (flag)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public int _0024IBC(HealInfo _1, bool _1 = false)
	{
		if (_0024Ci() && !_1)
		{
			return 0;
		}
		int result = m_compFightCtx._0024IBC(_1);
		BattleEventOnActorOnHeal battleEventOnActorOnHeal = new BattleEventOnActorOnHeal(_1.m_destActor, _1);
		m_actorEnv._0024pAd(battleEventOnActorOnHeal);
		_0024Pi(_1);
		_1.m_destActor._0024wbC(new LogicEventHeal(_1));
		return result;
	}

	private void _0024Pi(HealInfo _1)
	{
		if (m_actorEnv._0024tAd() && (_1.m_flag & HealInfo.HealFlag.ShareHp) == 0)
		{
			HealInfo healInfo = _1._0024jyA();
			healInfo.m_flag |= HealInfo.HealFlag.ShareHp;
			BattleEventActorShareHp battleEventActorShareHp = new BattleEventActorShareHp(null, healInfo);
			m_actorEnv._0024pAd(battleEventActorShareHp);
		}
	}

	public virtual int _0024jBC(HealInfo _1)
	{
		return m_compFightCtx._0024jBC(_1);
	}

	public virtual void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		int num = m_compBasicCommon._0024dIC()?.ID ?? 0;
		DebugUtility._0024Odb("----------------ActorDead actorId:{0}, charId:{1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", m_actorId, num, m_actorEnv._0024FZC(), m_actorEnv._0024fZC(), m_actorEnv._0024EZC());
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024JBC(_1, _1);
			_0024qi(_1, _1);
		}
	}

	public void _0024qi(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isPushedBattleEventOnActorDie)
		{
			m_isPushedBattleEventOnActorDie = true;
			BattleEventOnActorDie battleEventOnActorDie = new BattleEventOnActorDie(this as BattleActorChar, _1 as BattleActorChar, _1);
			m_actorEnv._0024pAd(battleEventOnActorDie);
			if (m_bodyActor != null)
			{
				battleEventOnActorDie = new BattleEventOnActorDie(m_bodyActor, _1 as BattleActorChar, _1);
				m_actorEnv._0024pAd(battleEventOnActorDie);
			}
		}
	}

	public bool _0024kBC()
	{
		return m_compFightCtx._0024kBC();
	}

	public BattleActorBase _0024KBC()
	{
		return m_compFightCtx._0024KBC();
	}

	public ActorSkillBase _0024lBC()
	{
		return m_compFightCtx._0024lBC();
	}

	public bool _0024LBC()
	{
		return m_compFightCtx._0024LBC();
	}

	public BattleActorBase _0024mBC()
	{
		return m_compFightCtx._0024mBC();
	}

	public void _0024MBC(ActorSkillBase _1, BattleActorBase _1)
	{
		m_compFightCtx._0024MBC(_1, _1);
		_1._0024nBC(_1, this);
	}

	public void _0024nBC(ActorSkillBase _1, BattleActorBase _1)
	{
		m_compFightCtx._0024nBC(_1, _1);
	}

	public void _0024NBC()
	{
		m_compFightCtx._0024NBC();
	}

	public void _0024oBC()
	{
		m_compFightCtx._0024oBC();
	}

	public FightCtx _0024OBC()
	{
		return m_compFightCtx._0024OBC();
	}

	public ActorFightState _0024pBC()
	{
		return m_compFightCtx._0024pBC();
	}

	public void _0024PBC()
	{
		m_compFightCtx._0024PBC();
	}

	public ActorSkillBase _0024qBC()
	{
		return m_compFightCtx._0024qBC();
	}

	public ActorBufBase _0024QBC(int _1)
	{
		return m_compBufContainer._0024QBC(_1);
	}

	public ActorBufBase _0024rBC(int _1, BattleActorChar _1)
	{
		return m_compBufContainer._0024rBC(_1, _1);
	}

	public void _0024RBC()
	{
		m_compBufContainer._0024RBC();
	}

	public void _0024sBC()
	{
		m_compBufContainer._0024sBC();
	}

	public void _0024SBC()
	{
		m_compBufContainer._0024SBC();
	}

	public void _0024tBC()
	{
		m_compBufContainer._0024tBC();
	}

	public ActorBufBase _0024TBC(int _1)
	{
		return m_compBufContainer._0024TBC(_1);
	}

	public List<ActorBufBase> _0024uBC()
	{
		return m_compBufContainer._0024uBC();
	}

	public List<ActorBufBase> _0024UBC()
	{
		return m_compBufContainer._0024UBC();
	}

	public List<ActorBufBase> _0024vBC()
	{
		return m_compBufContainer._0024vBC();
	}

	public IEnumerable<ActorBufBase> _0024VBC()
	{
		return m_compBufContainer._0024VBC();
	}

	public List<T> _0024wBC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return m_compBufContainer._0024wBC<T>(_1);
	}

	public IEnumerable<T> _0024WBC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return m_compBufContainer._0024WBC<T>(_1);
	}

	public int _0024xBC()
	{
		return m_compBufContainer._0024xBC();
	}

	public void _0024XBC(BufFuncType _1, bool _1 = false)
	{
		m_compBufContainer._0024XBC(_1, _1);
	}

	public List<ActorBufBase> _0024wBC(BufFuncType _1)
	{
		return m_compBufContainer._0024wBC(_1);
	}

	public List<ActorBufBase> _0024yBC(List<BufFuncType> _1)
	{
		return m_compBufContainer._0024yBC(_1);
	}

	public IEnumerable<ActorBufBase> _0024YBC(List<BufFuncType> _1)
	{
		return m_compBufContainer._0024YBC(_1);
	}

	public IEnumerable<ActorBufBase> _0024zBC(BufCategory _1)
	{
		return m_compBufContainer._0024zBC(_1);
	}

	public List<ActorBufBase> _0024ZBC(int _1, List<ActorBufBase> _1 = null)
	{
		return m_compBufContainer._0024ZBC(_1, _1);
	}

	public IEnumerable<ActorBufBase> _0024acC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		return m_compBufContainer._0024acC(_1, _1, _1);
	}

	public IEnumerable<ActorBufBase> _0024AcC()
	{
		return m_compBufContainer._0024AcC();
	}

	public IEnumerable<ActorBufBase> _0024bcC()
	{
		return m_compBufContainer._0024bcC();
	}

	public ActorBufBase _0024BcC(ActorBufCreateAreaBySelfLocation _1)
	{
		return m_compBufContainer._0024BcC(_1);
	}

	public void _0024ccC(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compBufContainer._0024ccC(_1);
	}

	public ActorBufBase _0024CcC(ActorBufAura _1)
	{
		return m_compBufContainer._0024CcC(_1);
	}

	public IEnumerable<ActorBufBase> _0024dcC()
	{
		return m_compBufContainer._0024dcC();
	}

	public bool _0024DcC()
	{
		return m_compBufContainer._0024DcC();
	}

	public void _0024ecC(bool _1 = true)
	{
		m_compBufContainer._0024ecC(_1);
	}

	public bool _0024EcC()
	{
		return m_compBufContainer._0024EcC();
	}

	public List<ActorBufBase> _0024fcC()
	{
		return m_compBufContainer._0024fcC();
	}

	public ActorBufBase _0024Qi(BattleActorFacilitie _1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024uBC())
		{
			if (item._0024bl() == _1 && item.SrcType == BufSrcType.FacilityApply)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024FcC(FightLogicFlag _1, bool _1 = true)
	{
		return m_compBufContainer._0024FcC(_1, _1);
	}

	public bool _0024gcC(bool _1, bool _1 = true)
	{
		return m_compBufContainer._0024gcC(_1, _1);
	}

	public bool _0024GcC(FightLogicFlag _1, List<int> _1, bool _1 = true)
	{
		return m_compBufContainer._0024GcC(_1, _1, _1);
	}

	public void _0024hcC(BufDetachPeriod _1)
	{
		m_compBufContainer._0024hcC(_1);
	}

	public bool _0024HcC(int _1, int _1, bool _1, bool _1 = false)
	{
		return m_compBufContainer._0024HcC(_1, _1, _1, _1);
	}

	public int _0024icC(int _1, bool _1 = false)
	{
		return m_compBufContainer._0024icC(_1, _1);
	}

	public ActorBufExtraMove _0024IcC()
	{
		return m_compBufContainer._0024IcC();
	}

	public void _0024jcC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true)
	{
		if (!(_0024QbC() & _1))
		{
			m_compBufContainer._0024jcC(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	public void _0024JcC(ActorBufBase _1)
	{
		m_compBufContainer._0024JcC(_1);
	}

	public void _0024kcC(int _1)
	{
		m_compBufContainer._0024kcC(_1);
	}

	public void _0024KcC(ActorBufBase _1, int _1)
	{
		m_compBufContainer._0024KcC(_1, _1);
	}

	public int _0024lcC(BufCategory _1, int _1, bool _1)
	{
		return m_compBufContainer._0024lcC(_1, _1, _1);
	}

	public int _0024LcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false)
	{
		return m_compBufContainer._0024LcC(_1, _1, _1, _1, _1);
	}

	public int _0024mcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false)
	{
		return m_compBufContainer._0024mcC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024McC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		return m_compBufContainer._0024McC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024ncC(IEnumerable<BufCategory> _1, int _1, int _1)
	{
		return m_compBufContainer._0024ncC(_1, _1, _1);
	}

	public void _0024NcC(int _1, int _1, int _1)
	{
		m_compBufContainer._0024NcC(_1, _1, _1);
	}

	public List<BufCategory> _0024ocC()
	{
		return m_compBufContainer._0024ocC();
	}

	public void _0024OcC(int _1)
	{
		int num = m_compTalentCommon._0024nkC();
		m_compBufContainer._0024OcC(_1);
		int num2 = m_compTalentCommon._0024nkC();
		if (num != num2)
		{
			m_compTalentCommon._0024NkC();
			m_compTalent._0024umC();
		}
	}

	public void _0024pcC(BufSrcType _1, List<int> _1, List<int> _1)
	{
		m_compBufContainer._0024pcC(_1, _1, _1);
	}

	public void _0024PcC(ActorBufBase _1)
	{
		m_compBufContainer._0024PcC(_1);
	}

	public void _0024qcC(ActorBufBase _1)
	{
		m_compBufContainer._0024qcC(_1);
	}

	public void _0024QcC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new()
	{
		m_compBufContainer._0024QcC(ref _1, _1, _1, _1);
	}

	public bool _0024rcC(HealInfo _1)
	{
		return m_compBufContainer._0024rcC(_1);
	}

	public void _0024RcC(IBufProvider _1)
	{
		m_compBufContainer._0024RcC(_1);
	}

	public void _0024scC(BufSrcType _1, int _1)
	{
		m_compBufContainer._0024scC(_1, _1);
	}

	public void _0024ScC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1)
	{
		m_compBufContainer._0024ScC(_1, _1, _1, _1, _1);
	}

	public bool _0024tcC(ActorBufBase _1, bool _1)
	{
		return m_compBufContainer._0024tcC(_1, _1);
	}

	public void _0024TcC()
	{
		m_compBufContainer._0024TcC();
	}

	public void _0024ucC()
	{
		m_compBufContainer._0024ucC();
	}

	public int _0024UcC(int _1, int _1, bool _1)
	{
		return m_compBufContainer._0024UcC(_1, _1, _1);
	}

	public int _0024vcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		return m_compBufContainer._0024vcC(_1, _1, _1, _1);
	}

	public int _0024VcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null)
	{
		int result = 0;
		if (!_1._0024QbC())
		{
			result = m_compBufContainer._0024VcC(_1, _1, _1, _1);
		}
		return result;
	}

	public void _0024wcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		if (!_1._0024QbC())
		{
			m_compBufContainer._0024wcC(_1, _1, _1);
		}
	}

	public int _0024WcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		if (!_1._0024QbC())
		{
			return m_compBufContainer._0024WcC(_1, _1, _1);
		}
		return 0;
	}

	public void _0024xcC()
	{
		m_compBufContainer._0024xcC();
	}

	public void _0024XcC(IEnumerable<int> _1)
	{
		m_compBufContainer._0024XcC(_1);
	}

	public void _0024ycC()
	{
		m_compBufContainer._0024ycC();
	}

	public virtual bool _0024YcC()
	{
		return m_compBufContainer._0024zlC();
	}

	public bool _0024ri()
	{
		return m_compBufContainer._0024aLC();
	}

	public bool _0024zcC()
	{
		return m_compBufContainer._0024zcC();
	}

	public bool _0024Ri()
	{
		return m_compBufContainer._0024ALC();
	}

	public bool _0024si(bool _1 = true)
	{
		if (_1)
		{
			return m_compBufContainer._0024FcC(FightLogicFlag.FightLogicFlag_IgnoreZOCCostMorePoint, _1: true);
		}
		throw new NotImplementedException();
	}

	public bool _0024ZcC()
	{
		return m_compBufContainer._0024ZcC();
	}

	public bool _0024aCC()
	{
		return m_compBufContainer._0024aCC();
	}

	public bool _0024ACC(BattleActorBase _1)
	{
		return m_compBufContainer._0024ACC(_1);
	}

	public bool _0024bCC(BattleActorBase _1)
	{
		return m_compBufContainer._0024bCC(_1);
	}

	public bool _0024BCC(BattleActorBase _1, bool _1 = false)
	{
		return m_compBufContainer._0024BCC(_1, _1);
	}

	public bool _0024cCC(BattleActorBase _1)
	{
		return m_compBufContainer._0024cCC(_1);
	}

	public virtual bool _0024CCC()
	{
		return m_compBufContainer._0024CCC();
	}

	public bool _0024dCC()
	{
		return m_compBufContainer._0024dCC();
	}

	public virtual bool _0024DCC(bool _1 = true)
	{
		return false;
	}

	public virtual void _0024eCC()
	{
		m_compBufContainer._0024eCC();
	}

	public bool _0024ECC()
	{
		return m_compBufContainer._0024ECC();
	}

	public bool _0024fCC(BufCategory _1)
	{
		return m_compBufContainer._0024fCC(_1);
	}

	public bool _0024FCC(BufCategory _1)
	{
		return m_compBufContainer._0024FCC(_1);
	}

	public int _0024gCC(BufCategory _1)
	{
		return m_compBufContainer._0024gCC(_1);
	}

	public void _0024GCC()
	{
		m_compBufContainer._0024GCC();
	}

	public bool _0024hCC()
	{
		return m_compSkillCommon._0024hCC();
	}

	public bool _0024HCC(int _1, out int _1)
	{
		return m_compSkillCommon._0024HCC(_1, out _1);
	}

	public void _0024iCC(int _1)
	{
		m_compSkillCommon._0024iCC(_1);
	}

	public IEnumerable<int> _0024ICC()
	{
		return m_compSkillCommon._0024ICC();
	}

	public Dictionary<int, int> _0024jCC()
	{
		return m_compSkillCommon._0024jCC();
	}

	public IEnumerable<ActorSkillBase> _0024JCC()
	{
		return m_compSkill._0024JCC();
	}

	public IEnumerable<ActorSkillBase> _0024kCC()
	{
		return m_compSkill._0024kCC();
	}

	public int _0024KCC()
	{
		return m_compSkill._0024KCC();
	}

	public int _0024lCC(int _1)
	{
		return m_compSkill._0024lCC(_1);
	}

	public int _0024LCC()
	{
		return m_compSkill._0024LCC();
	}

	public int _0024mCC()
	{
		return m_compSkill._0024mCC();
	}

	public int _0024MCC()
	{
		return m_compSkill._0024MCC();
	}

	public IEnumerable<int> _0024Si()
	{
		return m_compSkillCommon._0024rCC();
	}

	public void _0024nCC(ISkill _1, int _1 = 0)
	{
		m_compSkill._0024nCC(_1, _1);
	}

	public int _0024NCC()
	{
		int num = m_compSkill._0024NCC();
		if (num == 0)
		{
			num = m_compSkillCommon._0024NCC();
		}
		return num;
	}

	private int _0024oCC()
	{
		return m_compSkillCommon._0024ckC();
	}

	int ICommonActorSkill._0024ckC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oCC
		return this._0024oCC();
	}

	public IEnumerable<int> _0024OCC()
	{
		return m_compSkillCommon._0024OCC();
	}

	public void _0024pCC(int _1)
	{
		m_compSkillCommon._0024pCC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PositiveSkill, _1, _1: true);
	}

	public void _0024PCC(List<int> _1)
	{
		m_compSkillCommon._0024PCC(_1);
	}

	public void _0024qCC(int _1)
	{
		m_compSkillCommon._0024qCC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PositiveSkill, _1, _1: false);
	}

	public void _0024QCC(List<int> _1)
	{
		m_compSkillCommon._0024QCC(_1);
	}

	public IEnumerable<int> _0024rCC(bool _1 = false)
	{
		return m_compSkillCommon._0024rCC(_1);
	}

	public void _0024RCC(int _1, int _1)
	{
		m_compSkillCommon._0024RCC(_1, _1);
	}

	public IEnumerable<int> _0024sCC()
	{
		return m_compSkillCommon._0024sCC();
	}

	public void _0024SCC(int _1)
	{
		m_compSkillCommon._0024SCC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PassiveSkill, _1, _1: true);
	}

	public void _0024tCC(List<int> _1)
	{
		m_compSkillCommon._0024tCC(_1);
	}

	public void _0024TCC(int _1)
	{
		m_compSkillCommon._0024TCC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PassiveSkill, _1, _1: false);
	}

	public void _0024uCC(List<int> _1)
	{
		m_compSkillCommon._0024uCC(_1);
	}

	public void _0024UCC(int _1, int _1)
	{
		m_compSkillCommon._0024UCC(_1, _1);
	}

	public IEnumerable<int> _0024vCC(bool _1 = false)
	{
		return m_compSkillCommon._0024vCC(_1);
	}

	public bool _0024VCC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024VCC(_1, _1, out _1);
	}

	public int _0024wCC()
	{
		return m_compSkillCommon._0024wCC();
	}

	public bool _0024WCC(bool _1, int _1, out int _1)
	{
		return m_compSkillCommon._0024WCC(_1, _1, out _1);
	}

	public bool _0024xCC()
	{
		return m_compSkillCommon._0024xCC();
	}

	public ActorSkillBase _0024XCC(int _1)
	{
		return m_compSkill._0024XCC(_1);
	}

	public ActorSkillBase _0024yCC(int _1)
	{
		return m_compSkill._0024yCC(_1);
	}

	public int _0024YCC(int _1)
	{
		return m_compSkill._0024YCC(_1);
	}

	public ActorPassiveSkill _0024zCC(int _1)
	{
		return m_compSkill._0024zCC(_1);
	}

	public int _0024ZCC(int _1)
	{
		return m_compSkill._0024ZCC(_1);
	}

	public ActorSkillBase _0024adC(int _1)
	{
		return m_compSkill._0024adC(_1);
	}

	public bool _0024AdC(int _1, out int _1, List<int> _1 = null)
	{
		return m_compSkill._0024AdC(_1, out _1, _1);
	}

	public bool _0024bdC(int _1, Grid2D _1, Grid2D _1, out int _1, bool _1 = false, bool _1 = false)
	{
		return m_compSkill._0024bdC(_1, _1, _1, out _1, _1, _1);
	}

	public virtual bool _0024BdC()
	{
		return false;
	}

	public bool _0024cdC(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		return m_compSkill._0024cdC(_1, _1, _1, out _1, _1, _1, _1);
	}

	public int _0024CdC(int _1)
	{
		return m_compSkill._0024CdC(_1);
	}

	public void _0024ddC(int _1, int _1, bool _1 = false, bool _1 = false)
	{
		m_compSkill._0024ddC(_1, _1, _1, _1);
	}

	public void _0024DdC(int _1, int _1, bool _1 = false)
	{
		m_compSkill._0024DdC(_1, _1, _1);
	}

	public bool _0024ti()
	{
		return m_compSkill._0024VLC();
	}

	public void _0024edC(int _1)
	{
		m_compSkill._0024edC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PositiveSkill, _1, _1: false);
	}

	public void _0024EdC(int _1)
	{
		m_compSkill._0024EdC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PositiveSkill, _1, _1: true);
	}

	public void _0024fdC(int _1)
	{
		m_compSkill._0024fdC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PassiveSkill, _1, _1: false);
	}

	public void _0024FdC(int _1)
	{
		m_compSkill._0024FdC(_1);
		m_actorEnv._0024hzC(this, SkillTypeEnum.PassiveSkill, _1, _1: true);
	}

	public ActorSkillBase _0024gdC(int _1)
	{
		return m_compSkill._0024gdC(_1);
	}

	public void _0024GdC(int _1)
	{
		m_compSkill._0024GdC(_1);
	}

	public void _0024hdC(int _1, int _1)
	{
		m_compSkill._0024hdC(_1, _1);
	}

	public void _0024HdC(int _1, int _1)
	{
		m_compSkill._0024HdC(_1, _1);
	}

	public ActorSkillBase _0024idC(int _1)
	{
		return m_compSkill._0024idC(_1);
	}

	public void _0024IdC(List<int> _1, List<int> _1)
	{
		m_compSkill._0024IdC(_1, _1);
	}

	public void _0024jdC(List<int> _1, List<int> _1)
	{
		m_compSkill._0024jdC(_1, _1);
	}

	public void _0024JdC(int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		m_compSkill._0024JdC(_1, _1, _1, _1, _1);
	}

	public bool _0024kdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1)
	{
		return m_compSkill._0024kdC(out _1, out _1, out _1);
	}

	public bool _0024KdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1, out bool _1)
	{
		return m_compSkill._0024KdC(out _1, out _1, out _1, out _1);
	}

	public void _0024ldC(bool _1)
	{
		m_compSkill._0024ldC(_1);
	}

	public void _0024LdC()
	{
		m_compSkill._0024LdC();
	}

	public void _0024mdC()
	{
		m_compSkill._0024mdC();
	}

	public bool _0024MdC()
	{
		return m_compSkill._0024MdC();
	}

	public void _0024ndC()
	{
		m_compSkill._0024ndC();
	}

	public void _0024NdC()
	{
		m_compSkill._0024NdC();
	}

	public void _0024odC()
	{
		m_compSkill._0024odC();
	}

	public void _0024OdC(int _1, int _1)
	{
		m_compSkill._0024OdC(_1, _1);
	}

	public void _0024Ti(CharacterEquipType _1, InstanceBagItem _1)
	{
		m_compEquipCommon._0024uIC(_1, _1);
		m_compEquipCommon._0024VIC(_1, _1.m_itemId);
		m_actorEnv._0024HzC(this, _1, _1.m_itemId);
	}

	public void _0024ui(CharacterEquipType _1)
	{
		m_compEquipCommon._0024UIC(_1);
		m_compEquipCommon._0024WIC(_1);
		m_actorEnv._0024izC(this, _1);
	}

	public bool _0024Ui(CharacterEquipType _1, InstanceBagItem _1)
	{
		return m_compEquipCommon._0024wIC(_1, _1);
	}

	public void _0024vi(SoulItemInfo _1, int _1)
	{
		m_compWeaponCommon._0024EjC(_1, _1);
		m_compWeaponCommon._0024BjC();
		m_actorEnv._0024IzC(this);
		_0024vAC();
		m_actorEnv._0024pab(this, _0024dBC(), GetCurrHp());
	}

	public void _0024Vi(long _1)
	{
		m_compWeaponCommon._0024fjC(_1);
		m_compWeaponCommon._0024cjC();
		m_actorEnv._0024IzC(this);
		_0024vAC();
		m_actorEnv._0024pab(this, _0024dBC(), GetCurrHp());
	}

	public SoulItemInfo _0024wi(long _1)
	{
		return m_compWeaponCommon._0024CjC(_1);
	}

	public Fix64 _0024pdC()
	{
		return m_compPlainPropertiesEntry._0024pdC();
	}

	public Fix64 _0024PdC()
	{
		return m_compPlainPropertiesEntry._0024PdC();
	}

	public Fix64 _0024qdC()
	{
		return m_compPlainPropertiesEntry._0024qdC();
	}

	public Fix64 _0024QdC()
	{
		return m_compPlainPropertiesEntry._0024QdC();
	}

	public Fix64 _0024rdC()
	{
		return m_compPlainPropertiesEntry._0024rdC();
	}

	public Fix64 _0024RdC()
	{
		return m_compPlainPropertiesEntry._0024RdC();
	}

	public Fix64 _0024sdC()
	{
		return m_compPlainPropertiesEntry._0024sdC();
	}

	public Fix64 _0024SdC()
	{
		return m_compPlainPropertiesEntry._0024SdC();
	}

	public Fix64 _0024tdC()
	{
		return m_compPlainPropertiesEntry._0024tdC();
	}

	public Fix64 _0024TdC()
	{
		return m_compPlainPropertiesEntry._0024TdC();
	}

	public Fix64 _0024udC()
	{
		return m_compPlainPropertiesEntry._0024udC();
	}

	public Fix64 _0024UdC()
	{
		return m_compPlainPropertiesEntry._0024UdC();
	}

	public Fix64 _0024vdC()
	{
		return m_compPlainPropertiesEntry._0024vdC();
	}

	public Fix64 _0024VdC()
	{
		return m_compPlainPropertiesEntry._0024VdC();
	}

	public int _0024wdC()
	{
		return m_compPlainPropertiesEntry._0024wdC();
	}

	public int _0024WdC()
	{
		return m_compPlainPropertiesEntry._0024WdC();
	}

	public int _0024xdC()
	{
		return m_compPlainPropertiesEntry._0024xdC();
	}

	public Fix64 _0024XdC(PropertiesId _1)
	{
		return m_compPlainPropertiesEntry._0024XdC(_1);
	}

	public IEnumerable<ActorPassiveSkill> _0024ydC(bool _1 = true)
	{
		return m_compSkill._0024ydC(_1);
	}

	public IEnumerable<ActorPassiveSkill> _0024YdC()
	{
		return m_compSkill._0024YdC();
	}

	public void _0024zdC(IEnumerable<ActorSkillBase> _1, IEnumerable<ActorPassiveSkill> _1)
	{
		m_compSkill._0024zdC(_1, _1);
	}

	public ActorPassiveSkill _0024ZdC(int _1)
	{
		return m_compSkill._0024ZdC(_1);
	}

	public bool _0024aDC()
	{
		return m_compSkill._0024aDC();
	}

	public IEnumerable<ActorSkillBase> _0024ADC()
	{
		return m_compSkill._0024ADC();
	}

	public ActorSkillBase _0024bDC(int _1)
	{
		return m_compSkill._0024bDC(_1);
	}

	public void _0024BDC(int _1)
	{
		m_compSkill._0024BDC(_1);
	}

	public bool _0024cDC(ISkill _1)
	{
		return m_compSkill._0024cDC(_1);
	}

	public void _0024CDC()
	{
		m_compSkill._0024CDC();
	}

	public virtual void _0024dDC()
	{
		m_compAI._0024dDC();
	}

	public FightCmd _0024DDC()
	{
		_0024NdC();
		bool flag = _0024MdC();
		FightCmd fightCmd = m_compAI._0024DDC();
		if (flag)
		{
			fightCmd.m_extraInfo.m_isForce = true;
		}
		return fightCmd;
	}

	public void _0024eDC(BtName _1)
	{
		m_compAI._0024eDC(_1);
	}

	public bool _0024EDC()
	{
		return m_compAI._0024EDC();
	}

	public void _0024fDC()
	{
		m_compAI._0024fDC();
	}

	public bool _0024FDC(int _1, int _1, int _1, int _1)
	{
		return m_compAI._0024FDC(_1, _1, _1, _1);
	}

	public bool _0024gDC(int _1, int _1)
	{
		return m_compAI._0024gDC(_1, _1);
	}

	public bool _0024GDC(GridPosition _1, int _1, int _1)
	{
		return m_compAI._0024GDC(_1, _1, _1);
	}

	public bool _0024hDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024hDC(_1, _1, _1, _1, _1);
	}

	public bool _0024HDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024HDC(_1, _1, _1, _1, _1);
	}

	public bool _0024iDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024iDC(_1, _1, _1, _1, _1);
	}

	public bool _0024IDC(int _1, bool _1, bool _1, int _1, int _1)
	{
		return m_compAI._0024IDC(_1, _1, _1, _1, _1);
	}

	public bool _0024jDC(int _1, int _1)
	{
		return m_compAI._0024jDC(_1, _1);
	}

	public void _0024JDC(int _1, bool _1, int _1)
	{
		m_compAI._0024JDC(_1, _1, _1);
	}

	public void _0024kDC(int _1, bool _1, bool _1, bool _1)
	{
		m_compAI._0024kDC(_1, _1, _1, _1);
	}

	public void _0024KDC(int _1)
	{
		m_compAI._0024KDC(_1);
	}

	public int _0024lDC()
	{
		return m_compAI._0024lDC();
	}

	public void _0024LDC(int _1)
	{
		m_compAI._0024LDC(_1);
	}

	public int? _0024Wi()
	{
		throw new NotImplementedException();
	}

	public void _0024mDC(IBattleActorEventListener _1)
	{
		m_compEventDispatcher._0024mDC(_1);
	}

	public void _0024MDC(IBattleActorEventListener _1)
	{
		m_compEventDispatcher._0024MDC(_1);
	}

	public void _0024nDC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024nDC(_1);
	}

	public void _0024NDC(int _1)
	{
		m_compEventDispatcher._0024NDC(_1);
	}

	public void _0024oDC(int _1)
	{
		m_compEventDispatcher._0024oDC(_1);
	}

	public void _0024ODC(CooperateDefendEventInfo _1)
	{
		m_compEventDispatcher._0024ODC(_1);
	}

	public void _0024pDC(CooperateAttackEventInfo _1)
	{
		m_compEventDispatcher._0024pDC(_1);
	}

	public void _0024PDC(BattleActorChar _1, int _1)
	{
		m_compEventDispatcher._0024PDC(_1, _1);
	}

	public abstract void _0024qDC(BattleActorChar _1);

	public abstract void _0024QDC(BattleActorChar _1);

	public void _0024rDC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024rDC(_1);
	}

	public void _0024RDC(BattleActorChar _1)
	{
		m_compEventDispatcher._0024RDC(_1);
	}

	public Grid2D? _0024xi()
	{
		return m_compBufContainer._0024lLC();
	}

	public List<BattleGrid> _0024Xi()
	{
		return m_compBufContainer._0024LLC();
	}

	private void _0024sDC(int _1)
	{
		m_compFightCtx._0024gKC(_1);
	}

	void IBattleActorUnsfae._0024NNC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sDC
		this._0024sDC(_1);
	}

	private IBattleActorCompSkill _0024SDC()
	{
		return m_compSkill;
	}

	IBattleActorCompSkill IBattleActorCompOwner._0024XNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SDC
		return this._0024SDC();
	}

	private IBattleActorCompAI _0024tDC()
	{
		return m_compAI;
	}

	IBattleActorCompAI IBattleActorCompOwner._0024yNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tDC
		return this._0024tDC();
	}

	private IBattleActorCompEventDispatcher _0024TDC()
	{
		return m_compEventDispatcher;
	}

	IBattleActorCompEventDispatcher IBattleActorCompOwner._0024YNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TDC
		return this._0024TDC();
	}

	public void _0024uDC(SoulItemInfo _1)
	{
		m_compWeaponCommon._0024uDC(_1);
	}

	public void _0024UDC()
	{
		m_compWeaponCommon._0024UDC();
	}

	public int _0024vDC()
	{
		return m_compWeaponCommon._0024vDC();
	}

	public SoulItemInfo[] _0024VDC()
	{
		return m_compWeaponCommon._0024VDC();
	}

	public int _0024wDC()
	{
		return m_compWeaponCommon._0024wDC();
	}

	public ConfigDataWeaponGradeInfo _0024WDC()
	{
		return m_compWeaponCommon._0024WDC();
	}

	public ConfigDataWeaponGradeInfo _0024xDC(int _1)
	{
		return m_compWeaponCommon._0024xDC(_1);
	}

	public bool _0024XDC()
	{
		return m_compWeaponCommon._0024XDC();
	}

	public List<CommonPropertyInfo> _0024yDC()
	{
		return m_compExtraProperties._0024yDC();
	}

	public void _0024YDC(IEnumerable<CommonPropertyInfo> _1)
	{
		m_compExtraProperties._0024YDC(_1);
	}

	public bool _0024zDC()
	{
		return m_compGodDemonCommon._0024zDC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024ZDC()
	{
		return m_compGodDemonCommon._0024ZDC();
	}

	public bool _0024aeC(bool _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024aeC(_1, _1, out _1);
	}

	public int _0024AeC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024AeC(_1, _1);
	}

	public int _0024beC(bool _1, int _1)
	{
		return m_compGodDemonCommon._0024beC(_1, _1);
	}

	public bool _0024BeC(bool _1, out ActorSign _1)
	{
		return m_compGodDemonCommon._0024BeC(_1, out _1);
	}

	public int _0024ceC(bool _1, List<int> _1 = null)
	{
		return m_compGodDemonCommon._0024ceC(_1, _1);
	}

	public int _0024CeC(bool _1, List<int> _1, ActorSign _1)
	{
		return m_compGodDemonCommon._0024CeC(_1, _1, _1);
	}

	public List<int> _0024deC(bool _1)
	{
		return m_compGodDemonCommon._0024deC(_1);
	}

	public List<int> _0024DeC(bool _1)
	{
		return m_compGodDemonCommon._0024DeC(_1);
	}

	public void _0024eeC(bool _1, ActorSign? _1, int? _1)
	{
		m_compGodDemonCommon._0024eeC(_1, _1, _1);
		this._0024rab(_0024EbC(), _0024gbC());
	}

	public bool _0024EeC(bool _1, int _1, int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024EeC(_1, _1, _1, _1, out _1);
	}

	public int _0024feC(bool _1, int _1, int _1, int _1)
	{
		return m_compGodDemonCommon._0024feC(_1, _1, _1, _1);
	}

	public void _0024FeC(int _1)
	{
		m_compGodDemonCommon._0024FeC(_1);
	}

	public IEnumerable<int> _0024geC()
	{
		return m_compGodDemonCommon._0024geC();
	}

	public int _0024GeC(int _1, int _1, out int _1)
	{
		return m_compGodDemonCommon._0024GeC(_1, _1, out _1);
	}

	public virtual void _0024heC()
	{
	}

	public virtual void _0024HeC()
	{
	}

	public virtual void _0024ieC()
	{
	}

	public virtual void _0024IeC()
	{
		PropertiesId[] array = _0024Eg;
		foreach (PropertiesId propertiesId in array)
		{
			if (!_0024eg.ContainsKey(propertiesId))
			{
				Fix64 value = _0024ubC(propertiesId);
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
		MasterID = _1._0024EbC();
		m_masterActor = _1;
	}

	public virtual bool _0024jeC()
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
		m_compBasicCommon._0024DIC(_1);
	}

	public void _0024bI(CareerType? _1)
	{
		m_compBasicCommon._0024eIC(_1);
	}

	public void _0024BI(int _1)
	{
		m_compBasicCommon._0024FIC(_1);
	}

	public void _0024cI(int _1)
	{
		m_compBasicCommon._0024gIC(_1);
	}

	public bool _0024CI(BattleGrid _1)
	{
		if (_1 != _0024WbC())
		{
			if (_1._0024JH())
			{
				return _1._0024kH() == _0024WbC();
			}
			return false;
		}
		return true;
	}

	public List<int> _0024dI()
	{
		List<int> list = new List<int>();
		foreach (ActorBufBase item in m_compBufContainer._0024uBC())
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
		if (!_1._0024zDC() || !_0024zDC())
		{
			return;
		}
		bool flag = true;
		List<int> list = _1._0024Ej();
		if (_1._0024BeC(flag, out var _2))
		{
			int num = _1._0024ceC(flag, list);
			if (num > 0)
			{
				_0024eeC(flag, _2, num);
			}
		}
		flag = false;
		if (_1._0024BeC(flag, out _2))
		{
			int num2 = _1._0024ceC(flag, list);
			if (num2 > 0)
			{
				_0024eeC(flag, _2, num2);
			}
		}
	}

	public ActorPassiveSkill _0024JeC()
	{
		return m_compTalent._0024JeC();
	}
}
