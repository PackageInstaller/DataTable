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

	public bool IsHpMaxRefreshPaused
	{
		get
		{
			return m_compFightCtx.IsHpMaxRefreshPaused;
		}
		set
		{
			m_compFightCtx.IsHpMaxRefreshPaused = value;
		}
	}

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

	public bool Equals(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.m_actorId == m_actorId;
	}

	public bool _0024ai(int p1, int p2, int p3, int p4, int p5, string p6, BattleActorSourceType p7, IBattleActorEnv p8, Dictionary<PropertiesId, Fix64> p9)
	{
		m_actorId = p1;
		m_masterId = 0;
		m_actorEnv = p8;
		m_level = p2;
		m_star = p3;
		_0024Cg = p4;
		_0024dg = p5;
		_0024Dg = p6;
		m_sourceType = p7;
		m_propertiesPreset = p9;
		_0024zfC();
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

	protected virtual void _0024zfC()
	{
		m_compPropertiesEntryCommon = new CommonActorCompPropertiesEntry(this);
		m_compBasicCommon = _0024RFC(m_propertiesPreset != null);
		m_compEquipCommon = _0024rFC();
		m_compWeaponCommon = _0024QFC();
		m_compTalentCommon = _0024HFC();
		m_compSkillCommon = _0024iFC();
		m_compPassiveSkillCommon = _0024IFC();
		m_compBattlePowerCommon = _0024SFC();
		m_compInnerPowerCommon = _0024tFC();
		m_compFetterGroupCommon = _0024TFC();
		m_compStargazingCommon = _0024sFC();
		m_compDivineWeaponCommon = _0024uFC();
		m_compStarCrystalCommon = _0024UFC();
		m_compShieldCommon = _0024vFC();
		m_compExtraProperties = _0024WFC();
		m_compGodDemonCommon = _0024wFC();
		m_compEventPipe = _0024jFC();
		m_compBasicCtx = _0024JFC();
		m_compPropertiesCalc = _0024fi();
		m_compPlainPropertiesCalcCommon = _0024kFC();
		m_compPlainPropertiesEntry = new BattleActorCompPlainPropertiesEntry(this);
		m_compGridCtx = _0024KFC();
		m_compPathFind = _0024lFC();
		m_compAttackableTarget = _0024LFC();
		m_compFightCtx = _0024mFC(_0024Cg, _0024dg);
		m_compBufContainer = _0024Fi();
		m_compBufTriggerProcess = _0024gi();
		m_compTalent = _0024MFC();
		m_compSkillEnv = _0024nFC();
		m_compSkill = _0024NFC();
		m_compBufProviderPostiveSkill = _0024PFC(m_compSkill);
		m_compBufProviderPassiveSkill = _0024qFC(m_compSkill);
		m_compEquip = _0024oFC();
		m_compAI = _0024OFC(_0024Dg);
		m_compEventDispatcher = _0024pFC();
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
			if (comp != null && !comp._0024BoC())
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
			if (comp != null && !comp._0024coC())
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

	public void _0024ZfC()
	{
		if (m_isEnterBattle)
		{
			_0024BFC();
			return;
		}
		_0024bFC();
		_0024BFC();
		m_isEnterBattle = true;
	}

	public virtual void _0024aFC(int p1 = -1)
	{
		_0024BFC();
		m_isEnterBattle = true;
		m_isStashed = false;
		m_actorEnv._0024Jgd(this);
	}

	public virtual void _0024AFC()
	{
		m_isStashed = true;
		m_actorEnv._0024jgd(this);
	}

	public void _0024Ci()
	{
		m_isStashed = false;
		m_actorEnv._0024Jgd(this);
	}

	public bool _0024di()
	{
		return m_isStashed;
	}

	public bool _0024Di()
	{
		return m_isEnterBattle;
	}

	protected virtual void _0024bFC()
	{
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
		_0024aJC();
		foreach (IBufProvider item in m_actorEnv._0024ofd(this as BattleActorChar))
		{
			m_compBufContainer._0024bOC(item);
		}
		m_compBufContainer._0024wQC();
		if (((IBattleCompOwner)m_actorEnv)._0024VDd()._0024iad())
		{
			_0024oGC()?._0024IH(this, p2: false);
		}
		m_actorEnv._0024bgd(this);
		_0024ei();
	}

	private void _0024ei()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle);
		m_compEventPipe._0024NGC(p);
	}

	protected abstract void _0024BFC();

	protected void _0024Ei()
	{
		_0024cFC();
	}

	protected abstract void _0024cFC();

	public abstract void _0024CFC();

	public abstract void _0024dFC();

	public virtual void _0024DFC(bool p1 = true)
	{
	}

	public virtual void _0024eFC()
	{
	}

	public virtual void _0024EFC()
	{
	}

	public virtual void _0024fFC()
	{
	}

	public virtual bool _0024FFC()
	{
		return true;
	}

	public virtual bool _0024gFC()
	{
		return false;
	}

	public virtual void _0024GFC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = p1 as BattleEventOnActorDie;
			LogicEventActorDead p3 = new LogicEventActorDead(battleEventOnActorDie.DeadActor, battleEventOnActorDie.AttackActor, battleEventOnActorDie.DamageSourceInfo);
			m_compEventPipe._0024NGC(p3);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
		{
			LogicEventActorLeaveBattle p2 = new LogicEventActorLeaveBattle((p1 as BattleEventOnActorLeaveBattle).Actor);
			m_compEventPipe._0024NGC(p2);
			break;
		}
		}
	}

	public virtual void _0024hFC(BattleGrid p1)
	{
		p1._0024hH(this);
	}

	protected abstract ICommonActorCompTalent _0024HFC();

	protected abstract ICommonActorCompSkill _0024iFC();

	protected abstract ICommonActorCompPassiveSkill _0024IFC();

	protected virtual IBattleActorCompEventPipe _0024jFC()
	{
		return new BattleActorCompEventPipe(this);
	}

	protected abstract IBattleActorCompBasicCtx _0024JFC();

	protected IBattleActorCompPropertiesCalc _0024fi()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompPropertiesCalc _0024kFC()
	{
		return new BattleActorCompPropertiesCalc(this);
	}

	protected virtual IBattleActorCompGridCtx _0024KFC()
	{
		return new BattleActorCompGridCtx(this);
	}

	protected virtual IBattleActorCompPathFind _0024lFC()
	{
		return new BattleActorCompPathFind(this);
	}

	protected abstract IBattleActorCompAttackableTarget _0024LFC();

	protected abstract IBattleActorCompFightCtx _0024mFC(int p1, int p2);

	protected IBattleActorCompBufContainer _0024Fi()
	{
		return new BattleActorCompBufContainer(this);
	}

	protected BattleActorCompBufTriggerProcess _0024gi()
	{
		return new BattleActorCompBufTriggerProcess(this);
	}

	protected abstract IBattleActorCompTalent _0024MFC();

	protected virtual IBattleActorCompSkillEnv _0024nFC()
	{
		return new BattleActorCompSkillEnv(this);
	}

	protected abstract IBattleActorCompSkill _0024NFC();

	protected abstract IBattleActorCompEquip _0024oFC();

	protected virtual IBattleActorCompAI _0024OFC(string p1)
	{
		return new BattleActorCompAI(this, p1);
	}

	protected virtual IBattleActorCompEventDispatcher _0024pFC()
	{
		return new BattleActorCompEventDispatcher(this);
	}

	protected virtual IBattleActorCompBufProviderPostiveSkill _0024PFC(IBattleActorCompSkill p1)
	{
		return new BattleActorCompBufProviderPostiveSkill(this, p1);
	}

	protected virtual IBattleActorCompBufProviderPassiveSkill _0024qFC(IBattleActorCompSkill p1)
	{
		return new BattleActorCompBufProviderPassiveSkill(this, p1);
	}

	protected abstract ICommonActorCompWeapon _0024QFC();

	protected abstract ICommonActorCompEquip _0024rFC();

	protected abstract ICommonActorCompBasic _0024RFC(bool p1 = false);

	protected abstract ICommonActorCompStargazing _0024sFC();

	protected abstract ICommonActorCompBattlePower _0024SFC();

	protected abstract ICommonActorCompInnerPower _0024tFC();

	protected abstract ICommonActorCompFetterGroup _0024TFC();

	protected abstract ICommonActorCompDivineWeapon _0024uFC();

	protected abstract ICommonActorCompStarCrystal _0024UFC();

	protected abstract ICommonActorCompShield _0024vFC();

	protected abstract ICommonActorCompFaBao _0024VFC();

	protected abstract ICommonActorCompGodDemon _0024wFC();

	protected ICommonActorCompExtraProperties _0024WFC()
	{
		return new CommonActorCompExtraProperties(this);
	}

	private ICommonActorCompPropertiesEntry _0024xFC()
	{
		return m_compPropertiesEntryCommon;
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024vHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xFC
		return this._0024xFC();
	}

	public ICommonActorTalent _0024XFC()
	{
		return m_compTalentCommon;
	}

	private ICommonActorCompSkill _0024yFC()
	{
		return m_compSkillCommon;
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024VHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yFC
		return this._0024yFC();
	}

	public ICommonActorCompPassiveSkill _0024YFC()
	{
		return m_compPassiveSkillCommon;
	}

	public ICommonActorCompStargazing _0024zFC()
	{
		return m_compStargazingCommon;
	}

	public ICommonActorCompBattlePower _0024ZFC()
	{
		return m_compBattlePowerCommon;
	}

	public ICommonActorCompInnerPower _0024agC()
	{
		return m_compInnerPowerCommon;
	}

	public ICommonActorCompFetterGroup _0024AgC()
	{
		return m_compFetterGroupCommon;
	}

	public IPropertiesCalculaterPool _0024bgC()
	{
		return m_actorEnv._0024qfd();
	}

	public ICommonActorCompDivineWeapon _0024BgC()
	{
		return m_compDivineWeaponCommon;
	}

	private IActorCompPropertiesCalc _0024cgC()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024SHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cgC
		return this._0024cgC();
	}

	public IActorCompPropertiesCalc _0024CgC()
	{
		return m_compPlainPropertiesCalcCommon;
	}

	private ICommonActorCompBufContainer _0024dgC()
	{
		return m_compBufContainer;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024tHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dgC
		return this._0024dgC();
	}

	private ICommonActorCompEquip _0024DgC()
	{
		return m_compEquipCommon;
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024THd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DgC
		return this._0024DgC();
	}

	private ICommonActorCompWeapon _0024egC()
	{
		return m_compWeaponCommon;
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024uHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $egC
		return this._0024egC();
	}

	private ICommonActorCompBasic _0024EgC()
	{
		return m_compBasicCommon;
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024UHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EgC
		return this._0024EgC();
	}

	private IBattleActorEnv _0024fgC()
	{
		return m_actorEnv;
	}

	IBattleActorEnv IBattleActorCompOwner._0024OtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fgC
		return this._0024fgC();
	}

	private IBattleActorCompEventPipe _0024FgC()
	{
		return m_compEventPipe;
	}

	IBattleActorCompEventPipe IBattleActorCompOwner._0024ptC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FgC
		return this._0024FgC();
	}

	private IBattleActorCompBasicCtx _0024ggC()
	{
		return m_compBasicCtx;
	}

	IBattleActorCompBasicCtx IBattleActorCompOwner._0024PtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ggC
		return this._0024ggC();
	}

	private IBattleActorCompPropertiesCalc _0024GgC()
	{
		return m_compPropertiesCalc;
	}

	IBattleActorCompPropertiesCalc IBattleActorCompOwner._0024qtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GgC
		return this._0024GgC();
	}

	private IBattleActorCompGridCtx _0024hgC()
	{
		return m_compGridCtx;
	}

	IBattleActorCompGridCtx IBattleActorCompOwner._0024QtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hgC
		return this._0024hgC();
	}

	private IBattleActorCompPathFind _0024HgC()
	{
		return m_compPathFind;
	}

	IBattleActorCompPathFind IBattleActorCompOwner._0024rtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HgC
		return this._0024HgC();
	}

	private IBattleActorCompFightCtx _0024igC()
	{
		return m_compFightCtx;
	}

	IBattleActorCompFightCtx IBattleActorCompOwner._0024RtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $igC
		return this._0024igC();
	}

	private IBattleActorCompBufContainer _0024IgC()
	{
		return m_compBufContainer;
	}

	IBattleActorCompBufContainer IBattleActorCompOwner._0024stC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IgC
		return this._0024IgC();
	}

	private IBattleActorCompSkillEnv _0024jgC()
	{
		return m_compSkillEnv;
	}

	IBattleActorCompSkillEnv IBattleActorCompOwner._0024StC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jgC
		return this._0024jgC();
	}

	public ICommonActorCompStarCrystal _0024JgC()
	{
		return m_compStarCrystalCommon;
	}

	public ICommonActorCompShield _0024kgC()
	{
		return m_compShieldCommon;
	}

	public virtual ICommonActorCompFaBao _0024KgC()
	{
		return m_compFaBaoCommon;
	}

	public ICommonActorCompExtraProperties _0024lgC()
	{
		return m_compExtraProperties;
	}

	public ICommonActorCompGodDemon _0024LgC()
	{
		return m_compGodDemonCommon;
	}

	private Fix64 _0024mgC()
	{
		return m_compPropertiesEntryCommon._0024vpC();
	}

	Fix64 ICommonActorPropertiesEntry._0024vpC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mgC
		return this._0024mgC();
	}

	public bool _0024MgC()
	{
		return m_compFightCtx._0024MgC();
	}

	public Fix64 GetAttack()
	{
		return m_compPropertiesEntryCommon.GetAttack();
	}

	public Fix64 GetSpirit()
	{
		return m_compPropertiesEntryCommon.GetSpirit();
	}

	public Fix64 _0024ngC()
	{
		return m_compPropertiesEntryCommon._0024ngC();
	}

	public Fix64 _0024NgC()
	{
		return m_compPropertiesEntryCommon._0024NgC();
	}

	public Fix64 _0024ogC()
	{
		return m_compPropertiesEntryCommon._0024ogC();
	}

	public Fix64 _0024OgC()
	{
		return m_compPropertiesEntryCommon._0024OgC();
	}

	public Fix64 _0024pgC()
	{
		return m_compPropertiesEntryCommon._0024pgC();
	}

	public Fix64 _0024PgC()
	{
		return m_compPropertiesEntryCommon._0024PgC();
	}

	public Fix64 _0024qgC()
	{
		return m_compPropertiesEntryCommon._0024qgC();
	}

	public Fix64 _0024QgC()
	{
		return m_compPropertiesEntryCommon._0024QgC();
	}

	public Fix64 _0024rgC()
	{
		return m_compPropertiesEntryCommon._0024rgC();
	}

	public Fix64 _0024Gi()
	{
		if (m_compPropertiesEntryCommon is CommonActorCompPropertiesEntry commonActorCompPropertiesEntry)
		{
			return commonActorCompPropertiesEntry._0024AV();
		}
		return Fix64.Zero;
	}

	public Fix64 _0024RgC()
	{
		return m_compPropertiesEntryCommon._0024RgC();
	}

	public Fix64 _0024sgC()
	{
		return m_compPropertiesEntryCommon._0024sgC();
	}

	public Fix64 _0024SgC()
	{
		return m_compPropertiesEntryCommon._0024SgC();
	}

	public int _0024tgC()
	{
		return m_compPropertiesEntryCommon._0024tgC();
	}

	public int _0024TgC()
	{
		return m_compPropertiesEntryCommon._0024TgC();
	}

	public int _0024ugC()
	{
		return m_compPropertiesEntryCommon._0024ugC();
	}

	public void _0024UgC(int p1 = 1)
	{
		m_compBasicCtx._0024UgC(p1);
	}

	public BattleActorSourceType _0024vgC()
	{
		return m_compBasicCtx._0024vgC();
	}

	public BattleActorType _0024VgC()
	{
		return m_compBasicCtx._0024VgC();
	}

	public int _0024wgC()
	{
		return m_compBasicCtx._0024wgC();
	}

	public int _0024WgC()
	{
		return m_compBasicCommon._0024WgC();
	}

	public int _0024xgC()
	{
		return m_compBasicCommon._0024xgC();
	}

	public int? _0024hi()
	{
		return m_compBasicCommon._0024TNC();
	}

	public virtual ActorSign _0024XgC()
	{
		if (_0024whC())
		{
			ActorBufSignChange actorBufSignChange = (ActorBufSignChange)_0024WhC().get_Item(0);
			if (actorBufSignChange != null)
			{
				return actorBufSignChange.ChangedSign;
			}
		}
		return m_compBasicCommon._0024XgC();
	}

	public EthnicType _0024ygC()
	{
		return m_compBasicCommon._0024ygC();
	}

	public List<CliqueType> _0024YgC()
	{
		return m_compBasicCommon._0024YgC();
	}

	public ActorGender _0024zgC()
	{
		return m_compBasicCommon._0024zgC();
	}

	public virtual CareerType _0024ZgC()
	{
		return m_compBasicCommon._0024ZgC();
	}

	public bool _0024Hi()
	{
		CareerType careerType = _0024ZgC();
		if (careerType != CareerType.CareerType_Boss)
		{
			return careerType == CareerType.CareerType_Yulingshi;
		}
		return true;
	}

	public Rarity _0024aGC()
	{
		return m_compBasicCommon._0024aGC();
	}

	public void _0024AGC(BattleTeamBase p1)
	{
		m_compBasicCtx._0024AGC(p1);
		_0024ZjC();
	}

	public int _0024bGC()
	{
		return m_compBasicCtx._0024bGC();
	}

	public BattleTeamType _0024BGC()
	{
		return m_compBasicCtx._0024BGC();
	}

	public BattleTeamBase _0024cGC()
	{
		return m_compBasicCtx._0024cGC();
	}

	public bool _0024ii(BattleTeamBase p1)
	{
		BattleTeamBase battleTeamBase = _0024cGC();
		if (p1 == battleTeamBase)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024ciA();
		BattleCamp battleCamp2 = p1._0024ciA();
		if (battleCamp != battleCamp2 && _0024Di())
		{
			_0024khC();
		}
		battleTeamBase._0024wHA(this);
		p1._0024qvC(this);
		if (battleCamp != battleCamp2 && _0024Di())
		{
			_0024KhC();
		}
		_0024Ii();
		_0024mi(this, battleCamp2, battleCamp);
		return true;
	}

	private void _0024Ii()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024PhC(_0024fg))
		{
			m_compBufContainer._0024bHC(item);
		}
		BattleTeamBase battleTeamBase = _0024cGC();
		foreach (ActorBufBase item2 in m_compBufContainer._0024LhC())
		{
			if (item2.Config.ReplaceRule == ReplaceRule.ReplaceRule_TeammateAccumulate)
			{
				battleTeamBase._0024JIA(item2._0024wK(), item2._0024xK());
			}
		}
	}

	public virtual long _0024CGC()
	{
		if (!_0024vHC())
		{
			return 0L;
		}
		return _0024cGC()._0024vHA() + _0024wgC();
	}

	public bool _0024dGC()
	{
		return m_compBasicCtx._0024dGC();
	}

	public void _0024ji()
	{
		m_compBasicCtx._0024NPC();
	}

	public bool _0024DGC()
	{
		return m_compBasicCtx._0024DGC();
	}

	public bool _0024eGC()
	{
		return m_compBasicCtx._0024eGC();
	}

	public List<int> _0024EGC()
	{
		return m_compBasicCtx._0024EGC();
	}

	public void _0024fGC(Grid2D p1, BattleDir p2)
	{
		m_compBasicCtx._0024fGC(p1, p2);
	}

	public void _0024FGC(Grid2D p1)
	{
		m_compBasicCtx._0024FGC(p1);
	}

	public void _0024gGC(BattleDir p1)
	{
		m_compBasicCtx._0024gGC(p1);
	}

	public Grid2D _0024GGC()
	{
		return m_compBasicCtx._0024GGC();
	}

	public BattleDir _0024hGC()
	{
		return m_compBasicCtx._0024hGC();
	}

	public BattleDir _0024HGC(Grid2D p1)
	{
		return m_compBasicCtx._0024HGC(p1);
	}

	public bool _0024iGC()
	{
		return m_compBasicCtx._0024iGC();
	}

	public BattleActorBase _0024Ji()
	{
		return m_compBasicCtx._0024qPC();
	}

	public BattleActorBase _0024ki()
	{
		return m_compBasicCtx._0024rPC();
	}

	public bool _0024Ki()
	{
		return _0024ghC().ListActorRevived.Contains(this);
	}

	public void _0024li(int p1, int? p2 = null)
	{
		m_compBasicCtx._0024RPC();
		HealInfo healInfo = new HealInfo();
		healInfo.m_destActor = this as BattleActorChar;
		healInfo.m_srcActor = this as BattleActorChar;
		healInfo.m_heal = p1;
		healInfo.m_showHeal = p1;
		healInfo.m_isHealSelf = true;
		_0024ahC(healInfo, p2: true);
		if (p2.HasValue)
		{
			m_actorEnv._0024IAb(this as BattleActorChar, 8051, p2);
			ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024vab<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
			actionProcessCastSkill.m_owner = this;
			actionProcessCastSkill.m_skillId = 8051;
			_0024uEC(actionProcessCastSkill);
			m_actorEnv._0024Xab(this, 0, 0);
			m_actorEnv._0024BAb(this, healInfo, 0, 0);
			m_actorEnv._0024jAb(actionProcessCastSkill.m_skillId, p2);
		}
		else
		{
			m_actorEnv._0024Xab(this, 0, 0);
			m_actorEnv._0024BAb(this, healInfo, 0, 0);
		}
		FightCtx fightCtx = m_actorEnv._0024Wed();
		if (fightCtx != null)
		{
			fightCtx.ActionInitiatorActiveSkill?._0024NeA(this);
			fightCtx._0024NYA(this);
		}
	}

	public bool _0024Li()
	{
		return m_isProcessedDead;
	}

	public bool _0024IGC()
	{
		return m_compBasicCtx._0024IGC();
	}

	public int _0024jGC()
	{
		return m_compBasicCtx._0024jGC();
	}

	public void _0024JGC(int p1)
	{
		m_compBasicCtx._0024JGC(p1);
	}

	public bool _0024kGC()
	{
		return m_compBasicCtx._0024kGC();
	}

	public void _0024KGC()
	{
		m_compBasicCtx._0024KGC();
	}

	public BattleActorSnapshotStatistics _0024lGC()
	{
		return m_compFightCtx._0024lGC();
	}

	public Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		return m_compPropertiesCalc._0024LGC(p1, p2);
	}

	public virtual int _0024mGC()
	{
		return 0;
	}

	public void _0024MGC(ILogicEventListener p1)
	{
		m_compEventPipe._0024MGC(p1);
	}

	public void _0024nGC(ILogicEventListener p1)
	{
		m_compEventPipe._0024nGC(p1);
	}

	public void _0024NGC(LogicEvent p1)
	{
		m_compEventPipe._0024NGC(p1);
	}

	public void _0024uEC(ActionProcess p1)
	{
		m_actorEnv._0024uEC(p1);
	}

	private void _0024mi(BattleActorBase p1, BattleCamp p2, BattleCamp p3)
	{
		BattleEventOnActorChangeCamp p4 = new BattleEventOnActorChangeCamp(p1, p2, p3);
		m_actorEnv._0024tgd(p4);
	}

	public BattleGrid _0024oGC()
	{
		return m_compGridCtx._0024oGC();
	}

	public BattleGrid _0024OGC()
	{
		return m_compGridCtx._0024OGC();
	}

	public BattleGrid _0024pGC()
	{
		return m_compGridCtx._0024pGC();
	}

	public void _0024PGC()
	{
		m_compGridCtx._0024PGC();
	}

	public void _0024qGC()
	{
		m_compGridCtx._0024qGC();
	}

	public void _0024QGC()
	{
		m_compGridCtx._0024QGC();
	}

	public virtual void _0024rGC(BattleGrid p1)
	{
		m_compGridCtx._0024rGC(p1);
	}

	public void _0024RGC(BattleGrid p1)
	{
		m_compGridCtx._0024RGC(p1);
	}

	public void _0024sGC(BattleGrid p1)
	{
		m_compGridCtx._0024sGC(p1);
	}

	public int _0024SGC(int p1)
	{
		return m_compGridCtx._0024SGC(p1);
	}

	public int _0024tGC(int p1)
	{
		return m_compGridCtx._0024tGC(p1);
	}

	public int _0024TGC(int p1)
	{
		return m_compGridCtx._0024TGC(p1);
	}

	public int _0024uGC(int p1)
	{
		return m_compGridCtx._0024uGC(p1);
	}

	public int _0024UGC()
	{
		return m_compFightCtx._0024UGC();
	}

	public int GetCurrHp()
	{
		return m_compFightCtx.GetCurrHp();
	}

	public int GetHpPercent()
	{
		try
		{
			return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024UGC() * Formula.Fix64_10000);
		}
		catch
		{
			return 10000;
		}
	}

	public void _0024vGC(int p1)
	{
		m_compFightCtx._0024vGC(p1);
	}

	public void _0024VGC(int p1)
	{
		m_compFightCtx._0024VGC(p1);
	}

	public int _0024wGC()
	{
		return m_compFightCtx._0024wGC();
	}

	public int _0024WGC()
	{
		return m_compFightCtx._0024WGC();
	}

	public BattleActorAttackState _0024xGC()
	{
		return m_compFightCtx._0024xGC();
	}

	public void _0024XGC(BattleActorAttackState p1)
	{
		m_compFightCtx._0024XGC(p1);
	}

	public IEnumerable<BattleActorBase> _0024Mi()
	{
		throw new Exception();
	}

	public bool _0024yGC()
	{
		return m_compFightCtx._0024yGC();
	}

	public void _0024YGC(bool p1)
	{
		m_compFightCtx._0024YGC(p1);
	}

	public virtual void _0024zGC(DamageInfo p1)
	{
		_0024ni(p1);
	}

	public void _0024ni(DamageInfo p1)
	{
		if (!_0024di())
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				p1.m_damage = 0;
				p1.m_shieldDamage = 0;
			}
			m_compFightCtx._0024zGC(p1);
			m_compPropertiesCalc._0024FqC(1);
			BattleEventOnActorOnHit p2 = new BattleEventOnActorOnHit(p1.m_destActor as BattleActorChar, p1, m_actorEnv._0024jad());
			m_actorEnv._0024tgd(p2);
			_0024Ni(p1);
			if (p1.m_destActor != null && (p1.m_damageFlag & 2) == 0)
			{
				p1.m_destActor._0024NGC(new LogicEventOnHit(p1));
			}
			else if (p1.m_destActor != null && (p1.m_damageFlag & 2) != 0)
			{
				p1.m_destActor._0024NGC(new LogicEventDodge(p1));
			}
		}
	}

	private void _0024Ni(DamageInfo p1)
	{
		if (m_actorEnv._0024xgd() && (p1.m_sourceInfo == null || (p1.m_sourceInfo.m_srcType & DamageSourceType.ShareHp) == 0))
		{
			DamageInfo damageInfo = p1._0024DYA();
			if (damageInfo.m_sourceInfo == null)
			{
				damageInfo.m_sourceInfo = new DamageSourceInfo();
			}
			damageInfo.m_sourceInfo.m_srcType |= DamageSourceType.ShareHp;
			BattleEventActorShareHp p2 = new BattleEventActorShareHp(damageInfo, null);
			m_actorEnv._0024tgd(p2);
		}
	}

	public void _0024oi(bool p1 = false)
	{
		if (!_0024Ki() || m_isProcessingRevive)
		{
			return;
		}
		m_isProcessingRevive = true;
		try
		{
			List<ActorBufBase> p2 = m_compBufContainer._0024rhC(1);
			bool flag = m_compBufTriggerProcess._0024EsC(p2, BufFuncType.BufFuncType_ReviveAfterDead);
			if (p1)
			{
				flag |= m_compBufTriggerProcess._0024EsC(p2, BufFuncType.BufFuncType_ReviveAfterDeadFinal);
			}
			flag |= m_compBufTriggerProcess._0024EsC(p2, BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver);
			if (flag | m_compBufTriggerProcess._0024EsC(p2, BufFuncType.BufFuncType_ReplaceOnMasterRevive))
			{
				m_compBufTriggerProcess._0024EsC(p2, BufFuncType.BufFuncType_AttachBufAfterRevive);
			}
		}
		finally
		{
			try
			{
				m_compBufContainer._0024PQC();
			}
			finally
			{
				m_isProcessingRevive = false;
			}
		}
	}

	public void _0024Oi()
	{
		m_compBufContainer._0024PQC();
	}

	public virtual void _0024ZGC()
	{
	}

	public int _0024pi(BattleActorBase p1, DamageSourceInfo p2, bool p3 = true)
	{
		if (!_0024iGC())
		{
			return 0;
		}
		if (!m_isProcessedDead)
		{
			_0024ZGC();
			if (!_0024iGC() || m_isProcessedDead)
			{
				return 0;
			}
			_0024bhC(p1, p2);
			bool flag = m_compBufTriggerProcess._0024gsC(p1: true);
			foreach (BattleActorChar item in m_actorEnv._0024qVC())
			{
				foreach (ActorBufAttachBuf4SelfOnOtherDead item2 in item._0024NhC<ActorBufAttachBuf4SelfOnOtherDead>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDead))
				{
					item2._0024rNC(this);
				}
				foreach (ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe item3 in item._0024NhC<ActorBufAttachBuf4SelfOnOtherDeadAndKillByMe>(BufFuncType.BufFuncType_AttachBuf4SelfOnOtherDeadAndKillByMe))
				{
					item3._0024rNC(this);
				}
			}
			if (p3)
			{
				BattleActorChar battleActorChar = p1 as BattleActorChar;
				int p4 = 0;
				int p5 = 0;
				if (battleActorChar != null)
				{
					p4 = battleActorChar._0024wgC();
					p5 = battleActorChar._0024kJC();
				}
				this._0024xab(this, DeadType.DeadType_Normal, p4: true, 0, 0, p4, p5);
				this._0024hAb();
			}
			List<ActorBufBase> list = _0024PhC(_0024Fg);
			foreach (ActorBufBase item4 in list)
			{
				if (item4 is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024rNC(this);
				}
			}
			foreach (ActorBufBase item5 in list)
			{
				ActorBufReplaceOnDeath actorBufReplaceOnDeath = item5 as ActorBufReplaceOnDeath;
				if (_0024iGC() && actorBufReplaceOnDeath != null && actorBufReplaceOnDeath.StashedActor != null && actorBufReplaceOnDeath.StashedActor._0024di())
				{
					actorBufReplaceOnDeath.StashedActor._0024Ci();
				}
			}
			list = m_compBufContainer._0024PhC(_0024gg);
			foreach (ActorBufBase item6 in list)
			{
				m_compBufContainer._0024bHC(item6);
			}
			if (flag)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public int _0024ahC(HealInfo p1, bool p2 = false)
	{
		if (_0024di() && !p2)
		{
			return 0;
		}
		int result = m_compFightCtx._0024ahC(p1);
		BattleEventOnActorOnHeal p3 = new BattleEventOnActorOnHeal(p1.m_destActor, p1);
		m_actorEnv._0024tgd(p3);
		_0024Pi(p1);
		p1.m_destActor._0024NGC(new LogicEventHeal(p1));
		return result;
	}

	private void _0024Pi(HealInfo p1)
	{
		if (m_actorEnv._0024xgd() && (p1.m_flag & HealInfo.HealFlag.ShareHp) == 0)
		{
			HealInfo healInfo = p1._0024EYA();
			healInfo.m_flag |= HealInfo.HealFlag.ShareHp;
			BattleEventActorShareHp p2 = new BattleEventActorShareHp(null, healInfo);
			m_actorEnv._0024tgd(p2);
		}
	}

	public virtual int _0024AhC(HealInfo p1)
	{
		return m_compFightCtx._0024AhC(p1);
	}

	public virtual void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		int num = m_compBasicCommon._0024yNC()?.ID ?? 0;
		DebugUtility._0024VDb("----------------ActorDead actorId:{0}, charId:{1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", m_actorId, num, m_actorEnv._0024Jfd(), m_actorEnv._0024jfd(), m_actorEnv._0024Ifd());
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024bhC(p1, p2);
			_0024qi(p1, p2);
		}
	}

	public void _0024qi(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (!m_isPushedBattleEventOnActorDie)
		{
			m_isPushedBattleEventOnActorDie = true;
			BattleEventOnActorDie p3 = new BattleEventOnActorDie(this as BattleActorChar, p1 as BattleActorChar, p2);
			m_actorEnv._0024tgd(p3);
			if (m_bodyActor != null)
			{
				p3 = new BattleEventOnActorDie(m_bodyActor, p1 as BattleActorChar, p2);
				m_actorEnv._0024tgd(p3);
			}
		}
	}

	public bool _0024BhC()
	{
		return m_compFightCtx._0024BhC();
	}

	public BattleActorBase _0024chC()
	{
		return m_compFightCtx._0024chC();
	}

	public ActorSkillBase _0024ChC()
	{
		return m_compFightCtx._0024ChC();
	}

	public bool _0024dhC()
	{
		return m_compFightCtx._0024dhC();
	}

	public BattleActorBase _0024DhC()
	{
		return m_compFightCtx._0024DhC();
	}

	public void _0024ehC(ActorSkillBase p1, BattleActorBase p2)
	{
		m_compFightCtx._0024ehC(p1, p2);
		p2._0024EhC(p1, this);
	}

	public void _0024EhC(ActorSkillBase p1, BattleActorBase p2)
	{
		m_compFightCtx._0024EhC(p1, p2);
	}

	public void _0024fhC()
	{
		m_compFightCtx._0024fhC();
	}

	public void _0024FhC()
	{
		m_compFightCtx._0024FhC();
	}

	public FightCtx _0024ghC()
	{
		return m_compFightCtx._0024ghC();
	}

	public ActorFightState _0024GhC()
	{
		return m_compFightCtx._0024GhC();
	}

	public void _0024hhC()
	{
		m_compFightCtx._0024hhC();
	}

	public ActorSkillBase _0024HhC()
	{
		return m_compFightCtx._0024HhC();
	}

	public ActorBufBase _0024ihC(int p1)
	{
		return m_compBufContainer._0024ihC(p1);
	}

	public ActorBufBase _0024IhC(int p1, BattleActorChar p2)
	{
		return m_compBufContainer._0024IhC(p1, p2);
	}

	public void _0024jhC()
	{
		m_compBufContainer._0024jhC();
	}

	public void _0024JhC()
	{
		m_compBufContainer._0024JhC();
	}

	public void _0024khC()
	{
		m_compBufContainer._0024khC();
	}

	public void _0024KhC()
	{
		m_compBufContainer._0024KhC();
	}

	public ActorBufBase _0024lhC(int p1)
	{
		return m_compBufContainer._0024lhC(p1);
	}

	public List<ActorBufBase> _0024LhC()
	{
		return m_compBufContainer._0024LhC();
	}

	public List<ActorBufBase> _0024mhC()
	{
		return m_compBufContainer._0024mhC();
	}

	public List<ActorBufBase> _0024MhC()
	{
		return m_compBufContainer._0024MhC();
	}

	public IEnumerable<ActorBufBase> _0024nhC()
	{
		return m_compBufContainer._0024nhC();
	}

	public List<T> _0024NhC<T>(BufFuncType p1) where T : ActorBufBase
	{
		return m_compBufContainer._0024NhC<T>(p1);
	}

	public IEnumerable<T> _0024ohC<T>(BufFuncType p1) where T : ActorBufBase
	{
		return m_compBufContainer._0024ohC<T>(p1);
	}

	public int _0024OhC()
	{
		return m_compBufContainer._0024OhC();
	}

	public void _0024phC(BufFuncType p1, bool p2 = false)
	{
		m_compBufContainer._0024phC(p1, p2);
	}

	public List<ActorBufBase> _0024NhC(BufFuncType p1)
	{
		return m_compBufContainer._0024NhC(p1);
	}

	public List<ActorBufBase> _0024PhC(List<BufFuncType> p1)
	{
		return m_compBufContainer._0024PhC(p1);
	}

	public IEnumerable<ActorBufBase> _0024qhC(List<BufFuncType> p1)
	{
		return m_compBufContainer._0024qhC(p1);
	}

	public IEnumerable<ActorBufBase> _0024QhC(BufCategory p1)
	{
		return m_compBufContainer._0024QhC(p1);
	}

	public List<ActorBufBase> _0024rhC(int p1, List<ActorBufBase> p2 = null)
	{
		return m_compBufContainer._0024rhC(p1, p2);
	}

	public IEnumerable<ActorBufBase> _0024RhC(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		return m_compBufContainer._0024RhC(p1, p2, p3);
	}

	public bool _0024gj(int p1, bool p2, out bool p3)
	{
		return m_compBufContainer._0024jbd(p1, p2, out p3);
	}

	public IEnumerable<ActorBufBase> _0024shC()
	{
		return m_compBufContainer._0024shC();
	}

	public IEnumerable<ActorBufBase> _0024ShC()
	{
		return m_compBufContainer._0024ShC();
	}

	public ActorBufBase _0024thC(ActorBufCreateAreaBySelfLocation p1)
	{
		return m_compBufContainer._0024thC(p1);
	}

	public void _0024ThC(ActorBufCreateAreaBySelfLocation p1)
	{
		m_compBufContainer._0024ThC(p1);
	}

	public ActorBufBase _0024uhC(ActorBufAura p1)
	{
		return m_compBufContainer._0024uhC(p1);
	}

	public IEnumerable<ActorBufBase> _0024UhC()
	{
		return m_compBufContainer._0024UhC();
	}

	public bool _0024vhC()
	{
		return m_compBufContainer._0024vhC();
	}

	public void _0024VhC(bool p1 = true)
	{
		m_compBufContainer._0024VhC(p1);
	}

	public bool _0024whC()
	{
		return m_compBufContainer._0024whC();
	}

	public List<ActorBufBase> _0024WhC()
	{
		return m_compBufContainer._0024WhC();
	}

	public ActorBufBase _0024Qi(BattleActorFacilitie p1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024LhC())
		{
			if (item._0024bl() == p1 && item.SrcType == BufSrcType.FacilityApply)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024xhC(FightLogicFlag p1, bool p2 = true)
	{
		return m_compBufContainer._0024xhC(p1, p2);
	}

	public bool _0024XhC(bool p1, bool p2 = true)
	{
		return m_compBufContainer._0024XhC(p1, p2);
	}

	public bool _0024yhC(FightLogicFlag p1, List<int> p2, bool p3 = true)
	{
		return m_compBufContainer._0024yhC(p1, p2, p3);
	}

	public void _0024YhC(BufDetachPeriod p1)
	{
		m_compBufContainer._0024YhC(p1);
	}

	public bool _0024zhC(int p1, int p2, bool p3, bool p4 = false)
	{
		return m_compBufContainer._0024zhC(p1, p2, p3, p4);
	}

	public int _0024ZhC(int p1, bool p2 = false)
	{
		return m_compBufContainer._0024ZhC(p1, p2);
	}

	public ActorBufExtraMove _0024aHC()
	{
		return m_compBufContainer._0024aHC();
	}

	public void _0024AHC(int p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true, bool p12 = true)
	{
		if (!(_0024iGC() & p12))
		{
			m_compBufContainer._0024AHC(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11);
		}
	}

	public void _0024bHC(ActorBufBase p1)
	{
		m_compBufContainer._0024bHC(p1);
	}

	public void _0024BHC(int p1)
	{
		m_compBufContainer._0024BHC(p1);
	}

	public void _0024cHC(ActorBufBase p1, int p2)
	{
		m_compBufContainer._0024cHC(p1, p2);
	}

	public int _0024CHC(BufCategory p1, int p2, bool p3)
	{
		return m_compBufContainer._0024CHC(p1, p2, p3);
	}

	public int _0024dHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null, bool p5 = false)
	{
		return m_compBufContainer._0024dHC(p1, p2, p3, p4, p5);
	}

	public int _0024DHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4, bool p5, Func<ActorBufBase, bool> p6, bool p7 = false)
	{
		return m_compBufContainer._0024DHC(p1, p2, p3, p4, p5, p6, p7);
	}

	public int _0024eHC(IEnumerable<BufCategory> p1, int p2, int p3, int p4, int p5, int p6, int p7)
	{
		return m_compBufContainer._0024eHC(p1, p2, p3, p4, p5, p6, p7);
	}

	public int _0024EHC(IEnumerable<BufCategory> p1, int p2, int p3)
	{
		return m_compBufContainer._0024EHC(p1, p2, p3);
	}

	public void _0024fHC(int p1, int p2, int p3)
	{
		m_compBufContainer._0024fHC(p1, p2, p3);
	}

	public List<BufCategory> _0024FHC()
	{
		return m_compBufContainer._0024FHC();
	}

	public void _0024gHC(int p1)
	{
		int num = m_compTalentCommon._0024iPC();
		m_compBufContainer._0024gHC(p1);
		int num2 = m_compTalentCommon._0024iPC();
		if (num != num2)
		{
			m_compTalentCommon._0024IPC();
			m_compTalent._0024pRC();
		}
	}

	public void _0024GHC(BufSrcType p1, List<int> p2, List<int> p3)
	{
		m_compBufContainer._0024GHC(p1, p2, p3);
	}

	public void _0024hHC(ActorBufBase p1)
	{
		m_compBufContainer._0024hHC(p1);
	}

	public void _0024HHC(ActorBufBase p1)
	{
		m_compBufContainer._0024HHC(p1);
	}

	public void _0024iHC<T>(ref List<T> p1, Func<BattleGrid, BattleActorChar, bool> p2, bool p3, int p4) where T : IBattleGridWrapper, new()
	{
		m_compBufContainer._0024iHC(ref p1, p2, p3, p4);
	}

	public bool _0024IHC(HealInfo p1)
	{
		return m_compBufContainer._0024IHC(p1);
	}

	public void _0024jHC(IBufProvider p1)
	{
		m_compBufContainer._0024jHC(p1);
	}

	public void _0024JHC(BufSrcType p1, int p2)
	{
		m_compBufContainer._0024JHC(p1, p2);
	}

	public void _0024kHC(IEnumerable<BufCategory> p1, int p2, int p3, bool p4, bool p5)
	{
		m_compBufContainer._0024kHC(p1, p2, p3, p4, p5);
	}

	public bool _0024KHC(ActorBufBase p1, bool p2)
	{
		return m_compBufContainer._0024KHC(p1, p2);
	}

	public void _0024lHC()
	{
		m_compBufContainer._0024lHC();
	}

	public void _0024LHC()
	{
		m_compBufContainer._0024LHC();
	}

	public int _0024mHC(int p1, int p2, bool p3)
	{
		return m_compBufContainer._0024mHC(p1, p2, p3);
	}

	public int _0024MHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null)
	{
		return m_compBufContainer._0024MHC(p1, p2, p3, p4);
	}

	public int _0024nHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, List<BattleActorBase> p4 = null)
	{
		int result = 0;
		if (!p1._0024iGC())
		{
			result = m_compBufContainer._0024nHC(p1, p2, p3, p4);
		}
		return result;
	}

	public void _0024NHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3)
	{
		if (!p1._0024iGC())
		{
			m_compBufContainer._0024NHC(p1, p2, p3);
		}
	}

	public int _0024cIe(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4 = false)
	{
		if (!p1._0024iGC())
		{
			return m_compBufContainer._0024cIe(p1, p2, p3, p4);
		}
		return 0;
	}

	public void _0024OHC()
	{
		m_compBufContainer._0024OHC();
	}

	public void _0024pHC(IEnumerable<int> p1)
	{
		m_compBufContainer._0024pHC(p1);
	}

	public void _0024PHC()
	{
		m_compBufContainer._0024PHC();
	}

	public virtual bool _0024qHC()
	{
		return m_compBufContainer._0024uQC();
	}

	public bool _0024ri()
	{
		return m_compBufContainer._0024vQC();
	}

	public bool _0024QHC()
	{
		return m_compBufContainer._0024QHC();
	}

	public bool _0024Ri()
	{
		return m_compBufContainer._0024VQC();
	}

	public bool _0024si(bool p1 = true)
	{
		if (p1)
		{
			return m_compBufContainer._0024xhC(FightLogicFlag.FightLogicFlag_IgnoreZOCCostMorePoint, p2: true);
		}
		throw new NotImplementedException();
	}

	public bool _0024rHC()
	{
		return m_compBufContainer._0024rHC();
	}

	public bool _0024RHC()
	{
		return m_compBufContainer._0024RHC();
	}

	public bool _0024sHC(BattleActorBase p1)
	{
		return m_compBufContainer._0024sHC(p1);
	}

	public bool _0024SHC(BattleActorBase p1)
	{
		return m_compBufContainer._0024SHC(p1);
	}

	public bool _0024tHC(BattleActorBase p1, bool p2 = false)
	{
		return m_compBufContainer._0024tHC(p1, p2);
	}

	public bool _0024THC(BattleActorBase p1)
	{
		return m_compBufContainer._0024THC(p1);
	}

	public virtual bool _0024uHC()
	{
		return m_compBufContainer._0024uHC();
	}

	public bool _0024UHC()
	{
		return m_compBufContainer._0024UHC();
	}

	public virtual bool _0024vHC(bool p1 = true)
	{
		return false;
	}

	public virtual void _0024VHC()
	{
		m_compBufContainer._0024VHC();
	}

	public bool _0024wHC()
	{
		return m_compBufContainer._0024wHC();
	}

	public bool _0024WHC(BufCategory p1)
	{
		return m_compBufContainer._0024WHC(p1);
	}

	public bool _0024WT()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024LhC())
		{
			if (item.SrcType == BufSrcType.DivineWeapon)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024xHC(BufCategory p1)
	{
		return m_compBufContainer._0024xHC(p1);
	}

	public int _0024XHC(BufCategory p1)
	{
		return m_compBufContainer._0024XHC(p1);
	}

	public void _0024yHC()
	{
		m_compBufContainer._0024yHC();
	}

	public bool _0024YHC()
	{
		return m_compSkillCommon._0024YHC();
	}

	public bool _0024zHC(int p1, out int p2)
	{
		return m_compSkillCommon._0024zHC(p1, out p2);
	}

	public void _0024ZHC(int p1)
	{
		m_compSkillCommon._0024ZHC(p1);
	}

	public IEnumerable<int> _0024aiC()
	{
		return m_compSkillCommon._0024aiC();
	}

	public Dictionary<int, int> _0024AiC()
	{
		return m_compSkillCommon._0024AiC();
	}

	public IEnumerable<ActorSkillBase> _0024biC()
	{
		return m_compSkill._0024biC();
	}

	public IEnumerable<ActorSkillBase> _0024BiC()
	{
		return m_compSkill._0024BiC();
	}

	public int _0024ciC()
	{
		return m_compSkill._0024ciC();
	}

	public int _0024CiC(int p1)
	{
		return m_compSkill._0024CiC(p1);
	}

	public int _0024diC()
	{
		return m_compSkill._0024diC();
	}

	public int _0024DiC()
	{
		return m_compSkill._0024DiC();
	}

	public int _0024eiC()
	{
		return m_compSkill._0024eiC();
	}

	public IEnumerable<int> _0024Si()
	{
		return m_compSkillCommon._0024IiC();
	}

	public void _0024EiC(ISkill p1, int p2 = 0)
	{
		m_compSkill._0024EiC(p1, p2);
	}

	public int _0024fiC()
	{
		int num = m_compSkill._0024fiC();
		if (num == 0)
		{
			num = m_compSkillCommon._0024fiC();
		}
		return num;
	}

	private int _0024FiC()
	{
		return m_compSkillCommon._0024xpC();
	}

	int ICommonActorSkill._0024xpC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FiC
		return this._0024FiC();
	}

	public IEnumerable<int> _0024giC()
	{
		return m_compSkillCommon._0024giC();
	}

	public void _0024GiC(int p1)
	{
		m_compSkillCommon._0024GiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PositiveSkill, p1, p4: true);
	}

	public void _0024hiC(List<int> p1)
	{
		m_compSkillCommon._0024hiC(p1);
	}

	public void _0024HiC(int p1)
	{
		m_compSkillCommon._0024HiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PositiveSkill, p1, p4: false);
	}

	public void _0024iiC(List<int> p1)
	{
		m_compSkillCommon._0024iiC(p1);
	}

	public IEnumerable<int> _0024IiC(bool p1 = false)
	{
		return m_compSkillCommon._0024IiC(p1);
	}

	public void _0024jiC(int p1, int p2)
	{
		m_compSkillCommon._0024jiC(p1, p2);
	}

	public IEnumerable<int> _0024JiC()
	{
		return m_compSkillCommon._0024JiC();
	}

	public void _0024kiC(int p1)
	{
		m_compSkillCommon._0024kiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PassiveSkill, p1, p4: true);
	}

	public void _0024KiC(List<int> p1)
	{
		m_compSkillCommon._0024KiC(p1);
	}

	public void _0024liC(int p1)
	{
		m_compSkillCommon._0024liC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PassiveSkill, p1, p4: false);
	}

	public void _0024LiC(List<int> p1)
	{
		m_compSkillCommon._0024LiC(p1);
	}

	public void _0024miC(int p1, int p2)
	{
		m_compSkillCommon._0024miC(p1, p2);
	}

	public IEnumerable<int> _0024MiC(bool p1 = false)
	{
		return m_compSkillCommon._0024MiC(p1);
	}

	public bool _0024niC(bool p1, int p2, out int p3)
	{
		return m_compSkillCommon._0024niC(p1, p2, out p3);
	}

	public int _0024NiC()
	{
		return m_compSkillCommon._0024NiC();
	}

	public bool _0024oiC(bool p1, int p2, out int p3)
	{
		return m_compSkillCommon._0024oiC(p1, p2, out p3);
	}

	public bool _0024OiC()
	{
		return m_compSkillCommon._0024OiC();
	}

	public ActorSkillBase _0024piC(int p1)
	{
		return m_compSkill._0024piC(p1);
	}

	public ActorSkillBase _0024PiC(int p1)
	{
		return m_compSkill._0024PiC(p1);
	}

	public int _0024qiC(int p1)
	{
		return m_compSkill._0024qiC(p1);
	}

	public ActorPassiveSkill _0024QiC(int p1)
	{
		return m_compSkill._0024QiC(p1);
	}

	public int _0024riC(int p1)
	{
		return m_compSkill._0024riC(p1);
	}

	public ActorSkillBase _0024RiC(int p1)
	{
		return m_compSkill._0024RiC(p1);
	}

	public bool _0024siC(int p1, out int p2, List<int> p3 = null)
	{
		return m_compSkill._0024siC(p1, out p2, p3);
	}

	public bool _0024SiC(int p1, Grid2D p2, Grid2D p3, out int p4, bool p5 = false, bool p6 = false)
	{
		return m_compSkill._0024SiC(p1, p2, p3, out p4, p5, p6);
	}

	public virtual bool _0024tiC()
	{
		return false;
	}

	public bool _0024TiC(int p1, Grid2D p2, Grid2D p3, out int p4, Action<bool> p5 = null, bool p6 = false, List<int> p7 = null)
	{
		return m_compSkill._0024TiC(p1, p2, p3, out p4, p5, p6, p7);
	}

	public int _0024uiC(int p1)
	{
		return m_compSkill._0024uiC(p1);
	}

	public void _0024UiC(int p1, int p2, bool p3 = false, bool p4 = false)
	{
		m_compSkill._0024UiC(p1, p2, p3, p4);
	}

	public void _0024viC(int p1, int p2, bool p3 = false)
	{
		m_compSkill._0024viC(p1, p2, p3);
	}

	public bool _0024ti()
	{
		return m_compSkill._0024QrC();
	}

	public void _0024ViC(int p1)
	{
		m_compSkill._0024ViC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PositiveSkill, p1, p4: false);
	}

	public void _0024wiC(int p1)
	{
		m_compSkill._0024wiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PositiveSkill, p1, p4: true);
	}

	public void _0024WiC(int p1)
	{
		m_compSkill._0024WiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PassiveSkill, p1, p4: false);
	}

	public void _0024xiC(int p1)
	{
		m_compSkill._0024xiC(p1);
		m_actorEnv._0024lEd(this, SkillTypeEnum.PassiveSkill, p1, p4: true);
	}

	public ActorSkillBase _0024XiC(int p1)
	{
		return m_compSkill._0024XiC(p1);
	}

	public void _0024yiC(int p1)
	{
		m_compSkill._0024yiC(p1);
	}

	public void _0024YiC(int p1, int p2)
	{
		m_compSkill._0024YiC(p1, p2);
	}

	public void _0024ziC(int p1, int p2)
	{
		m_compSkill._0024ziC(p1, p2);
	}

	public ActorSkillBase _0024ZiC(int p1)
	{
		return m_compSkill._0024ZiC(p1);
	}

	public void _0024aIC(List<int> p1, List<int> p2)
	{
		m_compSkill._0024aIC(p1, p2);
	}

	public void _0024AIC(List<int> p1, List<int> p2)
	{
		m_compSkill._0024AIC(p1, p2);
	}

	public void _0024bIC(int p1, int p2, bool p3, bool p4, bool p5 = true)
	{
		m_compSkill._0024bIC(p1, p2, p3, p4, p5);
	}

	public bool _0024BIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3)
	{
		return m_compSkill._0024BIC(out p1, out p2, out p3);
	}

	public bool _0024cIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3, out bool p4)
	{
		return m_compSkill._0024cIC(out p1, out p2, out p3, out p4);
	}

	public void _0024CIC(bool p1)
	{
		m_compSkill._0024CIC(p1);
	}

	public void _0024dIC()
	{
		m_compSkill._0024dIC();
	}

	public void _0024DIC()
	{
		m_compSkill._0024DIC();
	}

	public bool _0024eIC()
	{
		return m_compSkill._0024eIC();
	}

	public void _0024EIC()
	{
		m_compSkill._0024EIC();
	}

	public void _0024fIC()
	{
		m_compSkill._0024fIC();
	}

	public void _0024FIC()
	{
		m_compSkill._0024FIC();
	}

	public void _0024gIC(int p1, int p2)
	{
		m_compSkill._0024gIC(p1, p2);
	}

	public void _0024Ti(CharacterEquipType p1, InstanceBagItem p2)
	{
		m_compEquipCommon._0024poC(p1, p2);
		m_compEquipCommon._0024QoC(p1, p2.m_itemId);
		m_actorEnv._0024LEd(this, p1, p2.m_itemId);
	}

	public void _0024ui(CharacterEquipType p1)
	{
		m_compEquipCommon._0024PoC(p1);
		m_compEquipCommon._0024RoC(p1);
		m_actorEnv._0024mEd(this, p1);
	}

	public bool _0024Ui(CharacterEquipType p1, InstanceBagItem p2)
	{
		return m_compEquipCommon._0024roC(p1, p2);
	}

	public void _0024vi(SoulItemInfo p1, int p2)
	{
		m_compWeaponCommon._0024ZoC(p1, p2);
		m_compWeaponCommon._0024WoC();
		m_actorEnv._0024MEd(this);
		_0024MgC();
		m_actorEnv._0024vAb(this, _0024UGC(), GetCurrHp());
	}

	public void _0024Vi(long p1)
	{
		m_compWeaponCommon._0024aOC(p1);
		m_compWeaponCommon._0024xoC();
		m_actorEnv._0024MEd(this);
		_0024MgC();
		m_actorEnv._0024vAb(this, _0024UGC(), GetCurrHp());
	}

	public SoulItemInfo _0024wi(long p1)
	{
		return m_compWeaponCommon._0024XoC(p1);
	}

	public Fix64 _0024GIC()
	{
		return m_compPlainPropertiesEntry._0024GIC();
	}

	public Fix64 _0024hIC()
	{
		return m_compPlainPropertiesEntry._0024hIC();
	}

	public Fix64 _0024HIC()
	{
		return m_compPlainPropertiesEntry._0024HIC();
	}

	public Fix64 _0024iIC()
	{
		return m_compPlainPropertiesEntry._0024iIC();
	}

	public Fix64 _0024IIC()
	{
		return m_compPlainPropertiesEntry._0024IIC();
	}

	public Fix64 _0024jIC()
	{
		return m_compPlainPropertiesEntry._0024jIC();
	}

	public Fix64 _0024JIC()
	{
		return m_compPlainPropertiesEntry._0024JIC();
	}

	public Fix64 _0024kIC()
	{
		return m_compPlainPropertiesEntry._0024kIC();
	}

	public Fix64 _0024KIC()
	{
		return m_compPlainPropertiesEntry._0024KIC();
	}

	public Fix64 _0024lIC()
	{
		return m_compPlainPropertiesEntry._0024lIC();
	}

	public Fix64 _0024LIC()
	{
		return m_compPlainPropertiesEntry._0024LIC();
	}

	public Fix64 _0024mIC()
	{
		return m_compPlainPropertiesEntry._0024mIC();
	}

	public Fix64 _0024MIC()
	{
		return m_compPlainPropertiesEntry._0024MIC();
	}

	public Fix64 _0024nIC()
	{
		return m_compPlainPropertiesEntry._0024nIC();
	}

	public int _0024NIC()
	{
		return m_compPlainPropertiesEntry._0024NIC();
	}

	public int _0024oIC()
	{
		return m_compPlainPropertiesEntry._0024oIC();
	}

	public int _0024OIC()
	{
		return m_compPlainPropertiesEntry._0024OIC();
	}

	public Fix64 _0024pIC(PropertiesId p1)
	{
		return m_compPlainPropertiesEntry._0024pIC(p1);
	}

	public IEnumerable<ActorPassiveSkill> _0024PIC(bool p1 = true)
	{
		return m_compSkill._0024PIC(p1);
	}

	public IEnumerable<ActorPassiveSkill> _0024qIC()
	{
		return m_compSkill._0024qIC();
	}

	public void _0024QIC(IEnumerable<ActorSkillBase> p1, IEnumerable<ActorPassiveSkill> p2)
	{
		m_compSkill._0024QIC(p1, p2);
	}

	public ActorPassiveSkill _0024rIC(int p1)
	{
		return m_compSkill._0024rIC(p1);
	}

	public bool _0024RIC()
	{
		return m_compSkill._0024RIC();
	}

	public IEnumerable<ActorSkillBase> _0024sIC()
	{
		return m_compSkill._0024sIC();
	}

	public ActorSkillBase _0024SIC(int p1)
	{
		return m_compSkill._0024SIC(p1);
	}

	public void _0024tIC(int p1)
	{
		m_compSkill._0024tIC(p1);
	}

	public bool _0024TIC(ISkill p1)
	{
		return m_compSkill._0024TIC(p1);
	}

	public void _0024uIC()
	{
		m_compSkill._0024uIC();
	}

	public virtual void _0024UIC()
	{
		m_compAI._0024UIC();
	}

	public FightCmd _0024vIC()
	{
		_0024fIC();
		bool flag = _0024eIC();
		FightCmd fightCmd = m_compAI._0024vIC();
		if (flag)
		{
			fightCmd.m_extraInfo.m_isForce = true;
		}
		return fightCmd;
	}

	public void _0024VIC(BtName p1)
	{
		m_compAI._0024VIC(p1);
	}

	public bool _0024wIC()
	{
		return m_compAI._0024wIC();
	}

	public void _0024WIC()
	{
		m_compAI._0024WIC();
	}

	public bool _0024xIC(int p1, int p2, int p3, int p4)
	{
		return m_compAI._0024xIC(p1, p2, p3, p4);
	}

	public bool _0024XIC(int p1, int p2)
	{
		return m_compAI._0024XIC(p1, p2);
	}

	public bool _0024yIC(GridPosition p1, int p2, int p3)
	{
		return m_compAI._0024yIC(p1, p2, p3);
	}

	public bool _0024YIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return m_compAI._0024YIC(p1, p2, p3, p4, p5);
	}

	public bool _0024zIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return m_compAI._0024zIC(p1, p2, p3, p4, p5);
	}

	public bool _0024ZIC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return m_compAI._0024ZIC(p1, p2, p3, p4, p5);
	}

	public bool _0024ajC(int p1, bool p2, bool p3, int p4, int p5)
	{
		return m_compAI._0024ajC(p1, p2, p3, p4, p5);
	}

	public bool _0024AjC(int p1, int p2)
	{
		return m_compAI._0024AjC(p1, p2);
	}

	public void _0024bjC(int p1, bool p2, int p3)
	{
		m_compAI._0024bjC(p1, p2, p3);
	}

	public void _0024BjC(int p1, bool p2, bool p3, bool p4)
	{
		m_compAI._0024BjC(p1, p2, p3, p4);
	}

	public void _0024cjC(int p1)
	{
		m_compAI._0024cjC(p1);
	}

	public int _0024CjC()
	{
		return m_compAI._0024CjC();
	}

	public void _0024djC(int p1)
	{
		m_compAI._0024djC(p1);
	}

	public int? _0024Wi()
	{
		throw new NotImplementedException();
	}

	public void _0024DjC(IBattleActorEventListener p1)
	{
		m_compEventDispatcher._0024DjC(p1);
	}

	public void _0024ejC(IBattleActorEventListener p1)
	{
		m_compEventDispatcher._0024ejC(p1);
	}

	public void _0024EjC(BattleActorChar p1)
	{
		m_compEventDispatcher._0024EjC(p1);
	}

	public void _0024fjC(int p1)
	{
		m_compEventDispatcher._0024fjC(p1);
	}

	public void _0024FjC(int p1)
	{
		m_compEventDispatcher._0024FjC(p1);
	}

	public void _0024gjC(CooperateDefendEventInfo p1)
	{
		m_compEventDispatcher._0024gjC(p1);
	}

	public void _0024GjC(CooperateAttackEventInfo p1)
	{
		m_compEventDispatcher._0024GjC(p1);
	}

	public void _0024hjC(BattleActorChar p1, int p2)
	{
		m_compEventDispatcher._0024hjC(p1, p2);
	}

	public abstract void _0024HjC(BattleActorChar p1);

	public abstract void _0024ijC(BattleActorChar p1);

	public void _0024IjC(BattleActorChar p1)
	{
		m_compEventDispatcher._0024IjC(p1);
	}

	public void _0024jjC(BattleActorChar p1)
	{
		m_compEventDispatcher._0024jjC(p1);
	}

	public Grid2D? _0024xi()
	{
		return m_compBufContainer._0024grC();
	}

	public List<BattleGrid> _0024Xi()
	{
		return m_compBufContainer._0024GrC();
	}

	private void _0024JjC(int p1)
	{
		m_compFightCtx._0024bqC(p1);
	}

	void IBattleActorUnsfae._0024jtC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JjC
		this._0024JjC(p1);
	}

	private IBattleActorCompSkill _0024kjC()
	{
		return m_compSkill;
	}

	IBattleActorCompSkill IBattleActorCompOwner._0024ttC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kjC
		return this._0024kjC();
	}

	private IBattleActorCompAI _0024KjC()
	{
		return m_compAI;
	}

	IBattleActorCompAI IBattleActorCompOwner._0024TtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KjC
		return this._0024KjC();
	}

	private IBattleActorCompEventDispatcher _0024ljC()
	{
		return m_compEventDispatcher;
	}

	IBattleActorCompEventDispatcher IBattleActorCompOwner._0024utC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ljC
		return this._0024ljC();
	}

	public void _0024LjC(SoulItemInfo p1)
	{
		m_compWeaponCommon._0024LjC(p1);
	}

	public void _0024mjC()
	{
		m_compWeaponCommon._0024mjC();
	}

	public int _0024MjC()
	{
		return m_compWeaponCommon._0024MjC();
	}

	public SoulItemInfo[] _0024njC()
	{
		return m_compWeaponCommon._0024njC();
	}

	public int _0024NjC()
	{
		return m_compWeaponCommon._0024NjC();
	}

	public ConfigDataWeaponGradeInfo _0024ojC()
	{
		return m_compWeaponCommon._0024ojC();
	}

	public ConfigDataWeaponGradeInfo _0024OjC(int p1)
	{
		return m_compWeaponCommon._0024OjC(p1);
	}

	public bool _0024pjC()
	{
		return m_compWeaponCommon._0024pjC();
	}

	public List<CommonPropertyInfo> _0024PjC()
	{
		return m_compExtraProperties._0024PjC();
	}

	public void _0024qjC(IEnumerable<CommonPropertyInfo> p1)
	{
		m_compExtraProperties._0024qjC(p1);
	}

	public bool _0024QjC()
	{
		return m_compGodDemonCommon._0024QjC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024rjC()
	{
		return m_compGodDemonCommon._0024rjC();
	}

	public bool _0024RjC(bool p1, int p2, out int p3)
	{
		return m_compGodDemonCommon._0024RjC(p1, p2, out p3);
	}

	public int _0024sjC(bool p1, int p2)
	{
		return m_compGodDemonCommon._0024sjC(p1, p2);
	}

	public int _0024SjC(bool p1, int p2)
	{
		return m_compGodDemonCommon._0024SjC(p1, p2);
	}

	public bool _0024tjC(bool p1, out ActorSign p2)
	{
		return m_compGodDemonCommon._0024tjC(p1, out p2);
	}

	public int _0024TjC(bool p1, List<int> p2 = null)
	{
		return m_compGodDemonCommon._0024TjC(p1, p2);
	}

	public int _0024ujC(bool p1, List<int> p2, ActorSign p3)
	{
		return m_compGodDemonCommon._0024ujC(p1, p2, p3);
	}

	public List<int> _0024UjC(bool p1)
	{
		return m_compGodDemonCommon._0024UjC(p1);
	}

	public List<int> _0024vjC(bool p1)
	{
		return m_compGodDemonCommon._0024vjC(p1);
	}

	public void _0024CIe(bool p1, ActorSign? p2, int? p3, Dictionary<ActorSign, int> p4 = null, int? p5 = null)
	{
		m_compGodDemonCommon._0024CIe(p1, p2, p3, p4, p5);
		this._0024xAb(_0024wgC(), _0024XgC());
	}

	public bool _0024wjC(bool p1, int p2, int p3, int p4, out int p5)
	{
		return m_compGodDemonCommon._0024wjC(p1, p2, p3, p4, out p5);
	}

	public int _0024WjC(bool p1, int p2, int p3, int p4)
	{
		return m_compGodDemonCommon._0024WjC(p1, p2, p3, p4);
	}

	public void _0024xjC(int p1)
	{
		m_compGodDemonCommon._0024xjC(p1);
	}

	public IEnumerable<int> _0024XjC()
	{
		return m_compGodDemonCommon._0024XjC();
	}

	public int _0024yjC(int p1, int p2, out int p3)
	{
		return m_compGodDemonCommon._0024yjC(p1, p2, out p3);
	}

	public virtual void _0024YjC()
	{
	}

	public virtual void _0024zjC()
	{
	}

	public virtual void _0024ZjC()
	{
	}

	public virtual void _0024aJC()
	{
		PropertiesId[] array = _0024Eg;
		foreach (PropertiesId propertiesId in array)
		{
			if (!_0024eg.ContainsKey(propertiesId))
			{
				Fix64 value = _0024LGC(propertiesId);
				_0024eg.Add(propertiesId, value);
			}
		}
	}

	public Fix64 _0024yi(PropertiesId p1)
	{
		Fix64 value = Fix64.Zero;
		_0024eg.TryGetValue(p1, out value);
		return value;
	}

	public Dictionary<PropertiesId, Fix64> _0024Yi()
	{
		return m_propertiesPreset;
	}

	public void _0024zi(BattleActorChar p1)
	{
		MasterID = p1._0024wgC();
		m_masterActor = p1;
	}

	public virtual bool _0024AJC()
	{
		return false;
	}

	public void _0024Zi(BattleActorChar p1)
	{
		m_bodyActor = p1;
	}

	public BattleActorChar _0024aI()
	{
		return m_bodyActor;
	}

	public void _0024AI(ActorSign? p1)
	{
		m_compBasicCommon._0024YNC(p1);
	}

	public void _0024bI(CareerType? p1)
	{
		m_compBasicCommon._0024zNC(p1);
	}

	public void _0024BI(int p1)
	{
		m_compBasicCommon._0024AoC(p1);
	}

	public void _0024cI(int p1)
	{
		m_compBasicCommon._0024boC(p1);
	}

	public bool _0024CI(BattleGrid p1)
	{
		if (p1 != _0024oGC())
		{
			if (p1._0024kH())
			{
				return p1._0024KH() == _0024oGC();
			}
			return false;
		}
		return true;
	}

	public List<int> _0024dI()
	{
		List<int> list = new List<int>();
		foreach (ActorBufBase item in m_compBufContainer._0024LhC())
		{
			if (item._0024Nl())
			{
				list.Add(item._0024WK());
			}
		}
		return list;
	}

	public void _0024DI(BattleActorChar p1)
	{
		if (!p1._0024QjC() || !_0024QjC())
		{
			return;
		}
		List<int> p2 = p1._0024Ej();
		ICommonActorCompGodDemon commonActorCompGodDemon = p1._0024LgC();
		for (int i = 0; i < 2; i++)
		{
			bool p3 = i == 0;
			if (!p1._0024tjC(p3, out var p4))
			{
				p4 = ActorSign.ActorSign_None;
			}
			int value = p1._0024TjC(p3, p2);
			Dictionary<ActorSign, int> p5 = commonActorCompGodDemon._0024FpC(p3, p2);
			bool flag = commonActorCompGodDemon._0024gpC(p3, p2, out var p6);
			_0024CIe(p3, p4, value, p5, flag ? new int?(p6) : ((int?)null));
		}
	}

	public ActorPassiveSkill _0024bJC()
	{
		return m_compTalent._0024bJC();
	}
}
