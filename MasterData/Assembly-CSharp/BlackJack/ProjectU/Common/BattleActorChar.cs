using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.BattlePower;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorChar : BattleActorBase, IBattleActorChar, ICommonActorBasic, ICommonActorBattlePower, IBattleActorBase, IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon, IBattleActorAttackableTarget, IBattleActorMoveable, IBattleActorSkill4Char, IBattleActorCharGridCtx, IBattleActorAI4Char, IBattleActorCmdExec, IBattleActorCompOpCtx, IBattleActorAction, IBattleActorPerform, IBattleActorShield, IBattleActorManualActionCtx, IBattleActorControl, ICommonActorInnerPower, IBattleActorCountlessTies, IBattleActorCharCtx, IBattleActorSBSectOrgan, IBattleActorExtraHpBar, IBattleActorRider, IBattleActorCharCompOwner, IBattleActorCompOwner, ICommonActorCompOwner
{
	private int? _0024Gg;

	protected ConfigDataCharacterInfo m_confInfo;

	protected BattleActorCompMoveable m_compMoveable;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected IBattleActorCompCmdExec m_compCmdExec;

	protected IBattleActorCompAI4Char m_compAI4Char;

	protected IBattleActorCompShield m_compShield;

	protected IBattleActorCompAction m_compAction;

	protected IBattleActorCompPerform m_compPerform;

	protected IBattleActorCharacterDataContainer m_dc;

	protected IBattleActorCompManualActionCtx m_compManualActionCtx;

	protected IBattleActorCompControl m_compControl;

	protected IBattleActorCompCountlessTies m_compCountlessTies;

	protected IBattleActorCompFaBaoEquip m_compFaBaoEquip;

	protected IBattleActorCompSBSectOrgan m_compOrgan;

	protected IBattleActorCompExtraHpBar m_compExtraHpBar;

	protected IBattleActorCompRider m_compRider;

	[CompilerGenerated]
	private Action<BattleActorBase> _0024hg;

	private static readonly List<BufFuncType> _0024Hg = new List<BufFuncType> { BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill };

	protected BattleActorCompSkill4Char m_compSkill4Char => (BattleActorCompSkill4Char)m_compSkill;

	protected BattleActorCompSkillEnv4Char m_compSkillEnv4Char => (BattleActorCompSkillEnv4Char)m_compSkillEnv;

	public IBattleActorBufContainer BattleActorBufContainer => m_compBufContainer;

	public event Action<BattleActorBase> EventOnActorRetreat
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase> action = _0024hg;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase> action = _0024hg;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleActorChar(ConfigDataCharacterInfo p1)
	{
		m_confInfo = p1;
	}

	public virtual bool _0024BJC(BattleActorSourceType p1, IBattleActorCharacterDataContainer p2, IBattleActorEnv p3, Dictionary<PropertiesId, Fix64> p4 = null)
	{
		m_dc = p2;
		m_actorId = p2._0024SsC();
		int p5 = m_dc._0024usC();
		int p6 = m_dc._0024VsC();
		int p7 = m_dc._0024ZsC();
		int p8 = m_dc._0024aSC();
		string p9 = m_dc._0024ASC();
		if (!_0024ai(m_actorId, p5, p6, p7, p8, p9, p1, p3, p4))
		{
			return false;
		}
		m_compBattlePowerCommon._0024SoE();
		return true;
	}

	protected override void _0024zfC()
	{
		base._0024zfC();
		m_compCharCtx = _0024cJC();
		m_compCmdExec = _0024CJC();
		m_compManualActionCtx = _0024fI();
		m_compControl = new BattleActorCompControl(this);
		m_compMoveable = _0024dJC();
		m_compAction = _0024DJC();
		m_compPerform = _0024FI();
		m_compShield = _0024gI();
		m_compCountlessTies = _0024GI();
		m_compFaBaoCommon = _0024VFC();
		m_compFaBaoEquip = _0024eJC();
		m_compOrgan = _0024hI();
		m_compExtraHpBar = _0024HI();
		m_compRider = _0024iI();
		m_compList.Add(m_compCharCtx);
		m_compList.Add(m_compCmdExec);
		m_compList.Add(m_compManualActionCtx);
		m_compList.Add(m_compControl);
		m_compList.Add(m_compMoveable);
		m_compList.Add(m_compAction);
		m_compList.Add(m_compPerform);
		m_compList.Add(m_compShield);
		m_compList.Add(m_compCountlessTies);
		m_compList.Add(m_compFaBaoCommon);
		m_compList.Add(m_compFaBaoEquip);
		m_compList.Add(m_compOrgan);
		m_compList.Add(m_compExtraHpBar);
		m_compList.Add(m_compRider);
	}

	public override void _0024CFC()
	{
		foreach (ActorBufBase item in _0024LhC())
		{
			item._0024Ql();
			item._0024Rl();
		}
		m_compAction._0024bsC();
	}

	public override void _0024dFC()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart);
		m_compEventPipe._0024NGC(p);
	}

	public override void _0024DFC(bool p1 = true)
	{
		m_compBasicCtx._0024UgC();
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
		m_compAction._0024DsC();
		m_compMoveable._0024xJC(null, "ResetAction");
		if (p1)
		{
			m_compBasicCtx._0024pPC();
			m_compBasicCtx._0024oPC();
		}
		m_compMoveable._0024cW();
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024HsC();
		}
	}

	public override void _0024eFC()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd);
		m_compEventPipe._0024NGC(p);
	}

	public override void _0024EFC()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_CampStart);
		m_compEventPipe._0024NGC(p);
	}

	public override void _0024fFC()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleStart);
		m_compEventPipe._0024NGC(p);
	}

	protected override ICommonActorCompTalent _0024HFC()
	{
		return new CommonActorCompTalent(this);
	}

	protected override ICommonActorCompSkill _0024iFC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, m_dc);
	}

	protected override ICommonActorCompPassiveSkill _0024IFC()
	{
		return new CommonActorCompPassiveSkill(this);
	}

	public override bool _0024tiC()
	{
		return true;
	}

	protected virtual BattleActorCompCharCtx _0024cJC()
	{
		return new BattleActorCompCharCtx(this, m_confInfo);
	}

	protected virtual IBattleActorCompCmdExec _0024CJC()
	{
		return new BattleActorCompCmdExec(this);
	}

	public override int _0024mGC()
	{
		return m_confInfo.ID;
	}

	public override void _0024zGC(DamageInfo p1)
	{
		if (_0024di())
		{
			return;
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = _0024ohC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal);
		List<ActorBufDamage2Heal> list = new List<ActorBufDamage2Heal>();
		foreach (ActorBufDamage2Heal item in enumerable)
		{
			if (item._0024nM(p1))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			_0024eI(p1, list, p3: false);
		}
		else
		{
			_0024ni(p1);
		}
	}

	public void _0024eI(DamageInfo p1, List<ActorBufDamage2Heal> p2, bool p3)
	{
		foreach (ActorBufDamage2Heal item in p2)
		{
			int num = (int)(long)((Fix64)p1.m_damage * ((Fix64)item._0024mM() / Formula.Fix64_10000));
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = this;
			healInfo.m_srcActor = item._0024bl();
			healInfo.m_heal = num;
			healInfo.m_showHeal = num;
			healInfo.m_isHealSelf = true;
			_0024IHC(healInfo);
			DebugUtility._0024VDb("ProcessDamageToHeal dest={0} damge={1} healValue={2} bufId={3} isFinal={4}", _0024wgC(), p1.m_damage, num, item._0024wK(), p3);
			if (p3)
			{
				ActorSkillNormalAttackBase._0024RhA(healInfo);
			}
			else
			{
				ActorSkillNormalAttackBase._0024rhA(healInfo, DeadType.DeadType_Normal, p3: false, 0, 0, p6: false);
			}
			p1.m_reverseDamageInfo.Add(healInfo);
		}
	}

	public ConfigDataCharacterInfo _0024EI()
	{
		return m_confInfo;
	}

	protected IBattleActorCompManualActionCtx _0024fI()
	{
		return new BattleActorCompManualActionCtx(this);
	}

	protected override IBattleActorCompGridCtx _0024KFC()
	{
		return new BattleActorCharCompGridCtx(this);
	}

	protected override IBattleActorCompAI _0024OFC(string p1)
	{
		return m_compAI4Char = new BattleActorCompAI4Char(this, p1);
	}

	protected override IBattleActorCompAttackableTarget _0024LFC()
	{
		return new BattleActorCompAttackableTarget4Char(this);
	}

	protected override IBattleActorCompSkill _0024NFC()
	{
		return new BattleActorCompSkill4Char(this);
	}

	protected override IBattleActorCompEquip _0024oFC()
	{
		return new BattleActorCompEquip(this);
	}

	protected override IBattleActorCompSkillEnv _0024nFC()
	{
		return new BattleActorCompSkillEnv4Char(this);
	}

	protected override IBattleActorCompTalent _0024MFC()
	{
		return new BattleActorCompTalent(this);
	}

	protected virtual BattleActorCompMoveable _0024dJC()
	{
		return new BattleActorCompMoveable(this);
	}

	protected virtual IBattleActorCompAction _0024DJC()
	{
		return new BattleActorCompAction(this);
	}

	protected IBattleActorCompPerform _0024FI()
	{
		return new BattleActorCompPerform(this);
	}

	protected IBattleActorCompShield _0024gI()
	{
		if (!m_compShieldCommon._0024VpC())
		{
			return new BattleActorCompFakeShield(this);
		}
		ConfigDataBattleActorShieldInfo configDataBattleActorShieldInfo = m_compShieldCommon._0024WpC();
		if (configDataBattleActorShieldInfo.ShieldType == ShieldType.ShieldType_HpShield)
		{
			return new BattleActorCompHpShield(this);
		}
		if (configDataBattleActorShieldInfo.ShieldType == ShieldType.ShieldType_SpecialShield)
		{
			return new BattleActorCompSpecialShield(this);
		}
		return new BattleActorCompFakeShield(this);
	}

	protected override IBattleActorCompFightCtx _0024mFC(int p1, int p2)
	{
		return new BattleActorCompFightCtx4Char(this, p1, p2);
	}

	protected override ICommonActorCompWeapon _0024QFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompWeapon(this, m_dc);
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024rFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompEquip(this, m_dc);
		}
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompBasic _0024RFC(bool p1 = false)
	{
		if (p1)
		{
			return new CommonActorCompBasicPreset(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic(this, m_dc);
	}

	protected override ICommonActorCompInnerPower _0024tFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompInnerPower(this, m_dc);
		}
		if (_0024Dj())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, m_dc);
		}
		if (_0024ej())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, m_dc, _0024IJC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompBattlePower _0024SFC()
	{
		return new CommonActorCompBattlePower(this, m_dc);
	}

	protected IBattleActorCompCountlessTies _0024GI()
	{
		return new BattleActorCompCountlessTies(this);
	}

	protected override ICommonActorCompFetterGroup _0024TFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompFetterGroup(this, m_dc);
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024uFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompDivineWeapon(this, m_dc);
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024sFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompStargazing(this, m_dc);
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompStarCrystal _0024UFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompStarCrystal(this, m_dc);
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	protected override ICommonActorCompShield _0024vFC()
	{
		return new CommonActorCompShield(this, m_dc);
	}

	protected override ICommonActorCompFaBao _0024VFC()
	{
		return new CommonActorCompFaBaoFake();
	}

	protected virtual IBattleActorCompFaBaoEquip _0024eJC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	protected IBattleActorCompSBSectOrgan _0024hI()
	{
		return new BattleActorCompSBSectOrgan(this);
	}

	protected IBattleActorCompExtraHpBar _0024HI()
	{
		int p = _0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(p) != null)
		{
			return new BattleActorCompExtraHpBar(this);
		}
		return new BattleActorCompExtraHpBarFake(this);
	}

	protected IBattleActorCompRider _0024iI()
	{
		int p = _0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p).Career == CareerType.CareerType_Rider)
		{
			ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(p);
			if (configDataCharacterRiderInfo != null)
			{
				return new BattleActorCompRider(this, configDataCharacterRiderInfo.RiderId);
			}
		}
		return new BattleActorCompFakeRider(this);
	}

	protected override ICommonActorCompGodDemon _0024wFC()
	{
		if (_0024AJC())
		{
			return new CommonActorCompGodDemon(this, m_dc);
		}
		if (m_confInfo.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(m_confInfo.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	public bool _0024EJC()
	{
		return m_compBasicCtx._0024VgC() == BattleActorType.Npc;
	}

	public bool _0024fJC()
	{
		return m_compBasicCtx._0024VgC() == BattleActorType.Player;
	}

	public bool _0024FJC()
	{
		return m_compBasicCtx._0024VgC() == BattleActorType.Facilitie;
	}

	public bool _0024gJC()
	{
		return m_compBasicCtx._0024VgC() == BattleActorType.FaBao;
	}

	public bool _0024GJC()
	{
		return m_compBasicCtx._0024VgC() == BattleActorType.HuanShou;
	}

	public bool _0024hJC()
	{
		if (!_0024fJC() && !_0024EJC() && !_0024GJC())
		{
			return _0024HJC();
		}
		return true;
	}

	public virtual bool _0024HJC()
	{
		return false;
	}

	public int _0024IJC()
	{
		return m_compBasicCommon._0024IJC();
	}

	public Rarity _0024jJC()
	{
		return m_compBasicCommon._0024jJC();
	}

	public int _0024JJC()
	{
		return m_compBasicCommon._0024JJC();
	}

	public int _0024kJC()
	{
		if (Master != null)
		{
			return Master._0024kJC();
		}
		return m_compBasicCommon._0024kJC();
	}

	public int _0024KJC()
	{
		if (Master != null)
		{
			return Master._0024KJC();
		}
		return m_compBasicCommon._0024KJC();
	}

	public int _0024lJC()
	{
		return m_compBasicCommon._0024lJC();
	}

	public void _0024II(List<int> p1)
	{
		m_compBasicCommon._0024ZNC(p1);
	}

	public MoveType _0024jI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024GW();
		}
		return MoveType.MoveType_Fly;
	}

	public bool _0024JI()
	{
		if (_0024jI() != MoveType.MoveType_Jump && _0024jI() != MoveType.MoveType_FlyJump)
		{
			return _0024Ri();
		}
		return true;
	}

	public bool _0024kI()
	{
		MoveType moveType = _0024jI();
		if (moveType != MoveType.MoveType_Fly)
		{
			return moveType == MoveType.MoveType_FlyJump;
		}
		return true;
	}

	public bool _0024KI()
	{
		if (!_0024kkC())
		{
			return !_0024iGC();
		}
		return false;
	}

	public bool _0024lI()
	{
		MoveType moveType = _0024jI();
		if (moveType != MoveType.MoveType_Walk && moveType != MoveType.MoveType_QingKuang)
		{
			return moveType == MoveType.MoveType_Jump;
		}
		return true;
	}

	public bool _0024LI()
	{
		return m_compCharCtx._0024yPC();
	}

	public CharInstanceInfo _0024mI()
	{
		if (m_dc == null)
		{
			return null;
		}
		return m_dc._0024ssC();
	}

	public virtual void _0024LJC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024cW();
		}
		m_compAction._0024CsC("OnPostActorActionExec");
		m_compSkill._0024uIC();
	}

	public void _0024mJC(DamageInfo p1)
	{
		m_compAttackableTarget._0024mJC(p1);
	}

	public ActorSkillNormalAttackBase _0024MJC()
	{
		return m_compSkill4Char._0024MJC();
	}

	public List<BattleGridInfo4Select> _0024nJC(Grid2D p1)
	{
		return m_compSkill4Char._0024nJC(p1);
	}

	public List<BattleGridInfo4Attack> _0024NJC(Grid2D p1)
	{
		return m_compCmdExec._0024ekC();
	}

	public List<BattleGridInfo4Select> _0024oJC(Grid2D p1, ActorSkillBase p2)
	{
		return m_compSkill4Char._0024oJC(p1, p2);
	}

	public List<BattleGridInfo4Attack> _0024OJC(Grid2D p1, ActorSkillBase p2)
	{
		return m_compCmdExec._0024EkC(p2);
	}

	public List<BattleGridInfo4Attack> _0024pJC()
	{
		return m_compCmdExec._0024pJC();
	}

	public List<BattleGridInfo4Attack> _0024PJC(ActorSkillBase p1)
	{
		return m_compCmdExec._0024PJC(p1);
	}

	public virtual BattleGrid _0024qJC(BattleGrid p1, Grid2D? p2)
	{
		return m_compCmdExec._0024qJC(p1, p2);
	}

	public virtual BattleGrid _0024QJC(BattleGrid p1, Grid2D? p2, ActorSkillBase p3)
	{
		return m_compCmdExec._0024QJC(p1, p2, p3);
	}

	public void _0024rJC(bool p1)
	{
		m_compCmdExec._0024rJC(p1);
	}

	public ActorSkillBase _0024RJC(int p1, ActorBufBase p2)
	{
		return m_compSkill4Char._0024RJC(p1, p2);
	}

	public BattleActorChar _0024sJC(BattleActorBase p1)
	{
		return m_compSkill4Char._0024sJC(p1);
	}

	public BattleActorChar _0024SJC(BattleActorBase p1, bool p2)
	{
		return m_compSkill4Char._0024SJC(p1, p2);
	}

	public BattleActorChar _0024MI(BattleActorBase p1)
	{
		return m_compSkill4Char._0024TX(p1);
	}

	public CooperateAttackInfo _0024tJC()
	{
		return m_compSkill4Char._0024tJC();
	}

	public BattleActorChar _0024TJC(BattleActorChar p1, ActorSkillBase p2, out ActorBufCooperateBase p3)
	{
		return m_compSkill4Char._0024TJC(p1, p2, out p3);
	}

	public void _0024uJC(int p1)
	{
		m_compSkill4Char._0024uJC(p1);
	}

	public override bool _0024AJC()
	{
		int p = _0024IJC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p) != null;
	}

	public bool _0024UJC(BattleGrid p1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024UJC(p1);
		}
		return false;
	}

	public int _0024vJC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024vJC();
		}
		return 0;
	}

	public int _0024VJC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024VJC();
		}
		return 0;
	}

	public int _0024wJC()
	{
		if (m_compMoveable != null)
		{
			return (int)(long)m_compPropertiesEntryCommon._0024sgC();
		}
		return 0;
	}

	public int _0024nI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024Uw();
		}
		return 0;
	}

	public virtual List<BattleGridInfo4Move> _0024WJC()
	{
		return m_compCmdExec._0024WJC();
	}

	public void _0024xJC(int? p1 = null, string p2 = "")
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024xJC(p1, p2);
		}
	}

	public void _0024XJC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024XJC();
		}
	}

	public bool _0024yJC(Grid2D p1, bool p2 = true)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024yJC(p1, p2);
		}
		return false;
	}

	public int _0024YJC()
	{
		return m_compMoveable._0024YJC();
	}

	public int _0024zJC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024zJC();
		}
		return 0;
	}

	public int _0024ZJC(BattleGrid p1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024ZJC(p1);
		}
		return 0;
	}

	public bool _0024akC(int p1)
	{
		return m_compMoveable._0024akC(p1);
	}

	public int _0024AkC()
	{
		return m_compMoveable._0024AkC();
	}

	public int _0024bkC()
	{
		return m_compMoveable._0024bkC();
	}

	public virtual List<BattleGridInfo4Move> _0024BkC()
	{
		return m_compMoveable._0024tqC();
	}

	public virtual List<BattleGridInfo4Select> _0024ckC()
	{
		return m_compCmdExec._0024ckC();
	}

	public virtual List<BattleGridInfo4Select> _0024CkC(ActorSkillBase p1)
	{
		return m_compCmdExec._0024CkC(p1);
	}

	public virtual List<BattleGridInfo4Select> _0024dkC()
	{
		return m_compCmdExec._0024dkC();
	}

	public virtual List<BattleGridInfo4Select> _0024DkC(ActorSkillBase p1)
	{
		return m_compCmdExec._0024DkC(p1);
	}

	public virtual List<BattleGridInfo4Attack> _0024ekC()
	{
		return m_compCmdExec._0024ekC();
	}

	public virtual List<BattleGridInfo4Attack> _0024EkC(ActorSkillBase p1)
	{
		return m_compCmdExec._0024EkC(p1);
	}

	public bool _0024fkC(FightCmd p1, bool p2 = false, bool p3 = false)
	{
		try
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				p2 = true;
			}
			if (!p2 && !_0024dGC())
			{
				DebugUtility._0024WDb("ExecFightCmd cmd:{0} Exception actor has no actionChance", p1);
				throw new Exception("ExecFightCmd cmd:{0} Exception actor has no actionChance");
			}
			bool result = m_compCmdExec._0024fkC(p1, p2, p3);
			_0024DIC();
			return result;
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb("ExecFightCmd cmd:{0} Exception:{1}", p1, ex);
			return false;
		}
	}

	public bool _0024FkC(int p1, Grid2D p2, Grid2D p3, out int p4)
	{
		return m_compCmdExec._0024FkC(p1, p2, p3, out p4);
	}

	public bool _0024gkC(BattleGrid p1)
	{
		ConfigDataBattleGridTypeInfo p2 = p1._0024dH();
		return _0024oI(p2);
	}

	public bool _0024NI(BattleGrid p1, List<Grid2D> p2 = null)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 != null && p2.Contains(p1._0024DH()))
		{
			return false;
		}
		if (!p1._0024FH(this))
		{
			return false;
		}
		if (_0024LI())
		{
			List<Grid2D> list = null;
			if (p2 != null)
			{
				list = new List<Grid2D>();
			}
			Grid2D grid2D = p1._0024DH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D p3 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_actorEnv._0024vFd(p3);
						if (battleGrid == null)
						{
							return false;
						}
						if (p2 != null && p2.Contains(battleGrid._0024DH()))
						{
							return false;
						}
						if (!battleGrid._0024FH(this))
						{
							return false;
						}
						if (p2 != null)
						{
							list.Add(battleGrid._0024DH());
						}
					}
				}
			}
			p2?.AddRange(list);
		}
		p2?.Add(p1._0024DH());
		return true;
	}

	public bool _0024oI(ConfigDataBattleGridTypeInfo p1)
	{
		if (_0024kI())
		{
			if ((p1.GridStayFlags & 2) != 0)
			{
				return true;
			}
		}
		else if (_0024lI() && (p1.GridStayFlags & 1) != 0)
		{
			return true;
		}
		return false;
	}

	public override bool _0024qHC()
	{
		return _0024jI() == MoveType.MoveType_QingKuang;
	}

	public override long _0024CGC()
	{
		return ((long)(_0024vHC() ? 1 : 0) << 62) | ((long)(9 - _0024BGC()) << 56) | ((long)_0024cGC()._0024vHA() << 24) | ((long)_0024OI() << 12) | _0024wgC();
	}

	public int _0024OI()
	{
		if (_0024Gg.HasValue)
		{
			return _0024Gg.Value;
		}
		return m_confInfo.InitActionValue;
	}

	public int _0024pI()
	{
		if (!_0024Gg.HasValue)
		{
			return 0;
		}
		return _0024Gg.Value;
	}

	public void _0024PI(int p1)
	{
		_0024Gg = p1;
	}

	public bool _0024Ibd()
	{
		return m_compAction._0024Ibd();
	}

	public void _0024qI(bool p1 = false, BattleActorBase p2 = null)
	{
		m_compAction._0024tRC(p1, p2);
		_0024FjC(_0024wgC());
	}

	public void _0024QI(bool p1 = false, BattleActorBase p2 = null)
	{
		m_compAction._0024TRC(p1, p2);
		_0024FjC(_0024wgC());
	}

	public void _0024rI(int p1, bool p2 = false)
	{
		m_compAction._0024uRC(p1, p2);
	}

	public void _0024RI(int p1, IEnumerable<int> p2)
	{
		m_compAction._0024wRC(p1, p2);
	}

	public void _0024sI(int p1, IEnumerable<int> p2, ActorBufBase p3)
	{
		m_compAction._0024vRC(p1, p2, p3);
	}

	public void _0024SI(int p1)
	{
		m_compAction._0024URC(p1);
	}

	public void _0024tI(int p1)
	{
		m_compAction._0024VRC(p1);
	}

	public bool _0024GkC()
	{
		return m_compAction._0024GkC();
	}

	public void _0024hkC(bool p1)
	{
		m_compAction._0024hkC(p1);
	}

	public bool _0024HkC()
	{
		return m_compAction._0024HkC();
	}

	public bool _0024ikC()
	{
		return m_compAction._0024ikC();
	}

	public bool _0024IkC()
	{
		return m_compAction._0024IkC();
	}

	public bool _0024jkC()
	{
		return m_compAction._0024jkC();
	}

	public override bool _0024vHC(bool p1 = true)
	{
		return m_compAction._0024vHC(p1);
	}

	public bool _0024JkC()
	{
		return m_compAction._0024JkC();
	}

	public bool _0024kkC()
	{
		return m_compAction._0024kkC();
	}

	public virtual void _0024KkC()
	{
		m_compAction._0024KkC();
		m_isEnterBattle = false;
		_0024Ei();
		if (_0024hg != null)
		{
			_0024hg(this);
		}
	}

	public void _0024lkC()
	{
		m_compAction._0024lkC();
	}

	public void _0024LkC()
	{
		m_compAction._0024LkC();
	}

	public void _0024mkC()
	{
		m_compAction._0024mkC();
	}

	public bool _0024MkC()
	{
		return m_compAction._0024MkC();
	}

	public void _0024nkC(bool p1 = true)
	{
		m_compAction._0024nkC(p1);
	}

	public void _0024NkC()
	{
		m_compAction._0024NkC();
	}

	public bool _0024okC()
	{
		return m_compAction._0024okC();
	}

	public void _0024OkC()
	{
		m_compAction._0024OkC();
	}

	public void _0024pkC()
	{
		m_compAction._0024pkC();
	}

	public void _0024PkC()
	{
		m_compAction._0024PkC();
	}

	public void _0024qkC(bool p1)
	{
		m_compAction._0024qkC(p1);
	}

	public bool _0024QkC()
	{
		return m_compAction._0024QkC();
	}

	public bool _0024rkC()
	{
		return m_compAction._0024rkC();
	}

	public void _0024RkC()
	{
		m_compAction._0024RkC();
	}

	public override void _0024aFC(int p1 = -1)
	{
		base._0024aFC(p1);
		_0024MgC();
		m_compAction._0024zRC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024xJC(null, "Init4EnterBattleFromStashed");
		}
		_0024uI();
		if (p1 >= 0)
		{
			_0024AHC(p1, 1, -1, BufSrcType.BuffApply, this, null, null, null);
		}
	}

	public override void _0024AFC()
	{
		base._0024AFC();
		_0024KkC();
	}

	public void _0024TI()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024LhC())
		{
			item._0024aLC(this);
		}
	}

	public void _0024uI()
	{
		foreach (ActorBufExtraSkillListActionEnd item in _0024NhC<ActorBufExtraSkillListActionEnd>(BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			if (item != null && item.Config.ActiveBattleStageType == BattleStageType.BattleStageType_BattleTurnStart && item._0024QNC())
			{
				item._0024QlC();
				break;
			}
		}
		foreach (ActorBufBase item2 in _0024qhC(_0024Hg))
		{
			if (item2 is IActorBuf4Stash actorBuf4Stash)
			{
				actorBuf4Stash._0024EmC();
			}
		}
	}

	protected override void _0024bFC()
	{
		base._0024bFC();
		_0024MgC();
		m_compFightCtx._0024cqC();
		m_actorEnv._0024vAb(this, _0024UGC(), GetCurrHp(), p5: true);
		m_compAction._0024zRC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024xJC(null, "Init4EnterBattleInternal");
		}
	}

	protected override void _0024BFC()
	{
		m_compEventDispatcher._0024HjC(this);
	}

	protected override void _0024cFC()
	{
		m_compEventDispatcher._0024ijC(this);
	}

	public void _0024skC(IEnumerable<GridPosition> p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		m_compPerform._0024skC(p1, p2, p3, p4);
	}

	public override void _0024UIC()
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024OKC();
		}
		base._0024UIC();
	}

	public virtual void _0024SkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024OKC();
		}
		m_compPerform._0024SkC(p1, p2, p3, p4);
	}

	public virtual void _0024tkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		m_compPerform._0024tkC(p1, p2, p3, p4);
	}

	public bool _0024TkC()
	{
		return m_compShield._0024TkC();
	}

	public bool _0024ukC()
	{
		return m_compShield._0024ukC();
	}

	public bool _0024UkC()
	{
		return m_compShield._0024UkC();
	}

	public int _0024vkC()
	{
		return m_compShield._0024vkC();
	}

	public int _0024VkC()
	{
		return m_compShield._0024VkC();
	}

	public int _0024wkC()
	{
		return m_compShield._0024wkC();
	}

	public void _0024WkC(int p1)
	{
		m_compShield._0024WkC(p1);
	}

	public int _0024xkC()
	{
		return m_compShield._0024xkC();
	}

	public void _0024XkC()
	{
		m_compShield._0024XkC();
	}

	public int _0024ykC(HealInfo p1)
	{
		return m_compShield._0024ykC(p1);
	}

	public int _0024YkC()
	{
		return m_compShield._0024YkC();
	}

	public void _0024zkC(int p1)
	{
		m_compShield._0024zkC(p1);
	}

	public void _0024ZkC(int p1)
	{
		m_compShield._0024ZkC(p1);
	}

	public void _0024aKC()
	{
		m_compShield._0024aKC();
	}

	public override void _0024ZGC()
	{
		m_compShield._0024ZGC();
	}

	public int _0024AKC()
	{
		return m_compBattlePowerCommon._0024AKC();
	}

	public void _0024bKC()
	{
		m_compBattlePowerCommon._0024bKC();
	}

	public List<UTuple<BattleActorChar, BattleActorChar>> _0024BKC()
	{
		return m_compCountlessTies._0024BKC();
	}

	public List<BattleGrid> _0024cKC()
	{
		return m_compCountlessTies._0024cKC();
	}

	public List<BattleActorChar> _0024CKC(BattleGrid p1)
	{
		return m_compCountlessTies._0024CKC(p1);
	}

	public bool _0024dKC()
	{
		return m_compCountlessTies._0024dKC();
	}

	public bool _0024DKC()
	{
		return m_compCountlessTies._0024DKC();
	}

	public List<BattleActorChar> _0024eKC()
	{
		return m_compCountlessTies._0024eKC();
	}

	public virtual bool _0024EKC()
	{
		return false;
	}

	protected bool _0024UI()
	{
		if (!((BattleBase)m_actorEnv)._0024SDd()._0024DfC())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024cGC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (_0024BGC()._0024cYA())
		{
			return true;
		}
		if (battleTeamBase._0024biA())
		{
			return true;
		}
		if (m_compBufContainer._0024orC())
		{
			return true;
		}
		return false;
	}

	public virtual IEnumerable<BattleGrid> _0024fKC(Grid2D? p1 = null)
	{
		return EnumerableEmptyRefs.EmptyGrids;
	}

	public bool _0024vI()
	{
		if (!((BattleBase)m_actorEnv)._0024SDd()._0024DfC())
		{
			return false;
		}
		if (this is BattleActorWeatherBuf || this is BattleActorEnclosureBuf)
		{
			return false;
		}
		if (_0024cGC() == null)
		{
			return false;
		}
		if (_0024BGC()._0024cYA())
		{
			return false;
		}
		return true;
	}

	public void _0024VI(BattleGrid p1, BattleGrid p2)
	{
		if (_0024EKC())
		{
			((IBattleCompOwner)m_actorEnv)._0024VDd()._0024AAd(p1, p2);
		}
	}

	public bool _0024wI()
	{
		return ((BattleBase)m_actorEnv)._0024SDd()._0024gfC(this);
	}

	public virtual bool _0024FKC(List<BattleGrid> p1)
	{
		if (_0024oGC() == null)
		{
			return false;
		}
		if (p1.Contains(_0024oGC()))
		{
			return true;
		}
		if (_0024oGC()._0024NH())
		{
			foreach (BattleGrid item in _0024oGC()._0024LH())
			{
				if (p1.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024WI(BattleGrid p1)
	{
		BattleGrid battleGrid = _0024oGC();
		if (battleGrid == null)
		{
			return false;
		}
		if (p1 == battleGrid)
		{
			return true;
		}
		if (battleGrid._0024NH())
		{
			foreach (BattleGrid item in battleGrid._0024LH())
			{
				if (p1 == item)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024xI(BattleGrid p1, IBattleCompMap p2 = null, bool p3 = true)
	{
		if (p3 && !_0024EKC())
		{
			return true;
		}
		if (p2 == null)
		{
			p2 = ((BattleBase)m_actorEnv)._0024SDd();
		}
		if (!p2._0024DfC())
		{
			return true;
		}
		return p2._0024FfC().Contains(p1);
	}

	public bool _0024XI()
	{
		IBattleCompMap battleCompMap = ((BattleBase)m_actorEnv)._0024SDd();
		if (!battleCompMap._0024DfC())
		{
			return false;
		}
		List<BattleGrid> list = battleCompMap._0024FfC();
		BattleGrid battleGrid = _0024oGC();
		if (list.Contains(battleGrid))
		{
			return false;
		}
		if (_0024LI())
		{
			foreach (BattleGrid item in battleGrid._0024LH())
			{
				if (list.Contains(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void _0024yI()
	{
		((IBattleCompOwner)m_actorEnv)._0024VDd()._0024BAd();
	}

	private IBattleActorCompAttackableTarget _0024gKC()
	{
		return m_compAttackableTarget;
	}

	IBattleActorCompAttackableTarget IBattleActorCharCompOwner._0024ktC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gKC
		return this._0024gKC();
	}

	private IBattleActorCompMoveable _0024GKC()
	{
		return m_compMoveable;
	}

	IBattleActorCompMoveable IBattleActorCharCompOwner._0024KtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GKC
		return this._0024GKC();
	}

	public IBattleActorCompShield _0024hKC()
	{
		return m_compShield;
	}

	private IBattleActorCompAction _0024HKC()
	{
		return m_compAction;
	}

	IBattleActorCompAction IBattleActorCharCompOwner._0024ntC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HKC
		return this._0024HKC();
	}

	public ICommonActorCompFaBao _0024iKC()
	{
		return m_compFaBaoCommon;
	}

	private IBattleActorCompCharCtx _0024IKC()
	{
		return m_compCharCtx;
	}

	IBattleActorCompCharCtx IBattleActorCharCompOwner._0024JtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IKC
		return this._0024IKC();
	}

	private IBattleActorCompSkill4Char _0024jKC()
	{
		return m_compSkill4Char;
	}

	IBattleActorCompSkill4Char IBattleActorCharCompOwner._0024ltC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jKC
		return this._0024jKC();
	}

	private IBattleActorCompSkillEnv4Char _0024JKC()
	{
		return m_compSkillEnv4Char;
	}

	IBattleActorCompSkillEnv4Char IBattleActorCharCompOwner._0024LtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JKC
		return this._0024JKC();
	}

	public IBattleActorCompBufTriggerProcess _0024kKC()
	{
		return m_compBufTriggerProcess;
	}

	private IBattleActorCompCmdExec _0024KKC()
	{
		return m_compCmdExec;
	}

	IBattleActorCompCmdExec IBattleActorCharCompOwner._0024mtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KKC
		return this._0024KKC();
	}

	private IBattleActorCompAI4Char _0024lKC()
	{
		return m_compAI4Char;
	}

	IBattleActorCompAI4Char IBattleActorCharCompOwner._0024MtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lKC
		return this._0024lKC();
	}

	private IBattleActorCompFaBaoEquip _0024LKC()
	{
		return m_compFaBaoEquip;
	}

	IBattleActorCompFaBaoEquip IBattleActorCharCompOwner._0024NtC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LKC
		return this._0024LKC();
	}

	private IBattleActorCompSBSectOrgan _0024mKC()
	{
		return m_compOrgan;
	}

	IBattleActorCompSBSectOrgan IBattleActorCharCompOwner._0024otC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mKC
		return this._0024mKC();
	}

	public IBattleActorCompExtraHpBar _0024MKC()
	{
		return m_compExtraHpBar;
	}

	public IBattleActorCompRider _0024nKC()
	{
		return m_compRider;
	}

	public TeamAIType _0024YI()
	{
		return m_compBasicCtx._0024cGC()._0024EiA();
	}

	public bool _0024NKC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024NKC();
	}

	public bool _0024oKC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024oKC();
	}

	public bool _0024OKC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024OKC();
	}

	public List<BattleGridInfo4Move> _0024zI()
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return m_compManualActionCtx._0024WJC();
	}

	public List<BattleGridInfo4Select> _0024ZI()
	{
		return _0024aj(_0024MJC());
	}

	public List<BattleGridInfo4Select> _0024aj(ActorSkillBase p1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return m_compManualActionCtx._0024CkC(p1);
	}

	public List<BattleGridInfo4Attack> _0024Aj()
	{
		return _0024bj(_0024MJC());
	}

	public List<BattleGridInfo4Attack> _0024bj(ActorSkillBase p1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		return m_compManualActionCtx._0024EkC(p1);
	}

	public bool _0024pKC(Grid2D p1)
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024pKC(p1);
	}

	public IEnumerable<BattleGrid> _0024Bj(Grid2D p1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024hsC(p1);
	}

	public bool _0024PKC(int p1, Grid2D p2, Grid2D p3, Grid2D p4, out int p5, List<int> p6 = null, bool p7 = false)
	{
		if (m_compManualActionCtx == null)
		{
			p5 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024PKC(p1, p2, p3, p4, out p5, p6, p7);
	}

	public bool _0024qKC(Grid2D p1, bool p2, out int p3)
	{
		if (m_compManualActionCtx == null)
		{
			p3 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024qKC(p1, p2, out p3);
	}

	public bool _0024QKC(int p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (m_compManualActionCtx == null)
		{
			p4 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024QKC(p1, p2, p3, out p4);
	}

	private IEnumerable<BattleGrid> _0024rKC(Grid2D p1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024hsC(p1);
	}

	IEnumerable<BattleGrid> IBattleActorManualActionCtx._0024hsC(Grid2D p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rKC
		return this._0024rKC(p1);
	}

	public bool _0024RKC(Grid2D p1, out int p2)
	{
		return m_compManualActionCtx._0024RKC(p1, out p2);
	}

	public ControllerId _0024sKC()
	{
		return m_compControl._0024sKC();
	}

	public void _0024SKC(ControllerId p1)
	{
		m_compControl._0024SKC(p1);
	}

	public int _0024tKC()
	{
		return m_compInnerPowerCommon._0024tKC();
	}

	public List<int> _0024TKC()
	{
		return m_compInnerPowerCommon._0024TKC();
	}

	public bool _0024uKC()
	{
		return m_compInnerPowerCommon._0024uKC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024UKC()
	{
		return m_compInnerPowerCommon._0024UKC();
	}

	public bool _0024vKC()
	{
		return m_compInnerPowerCommon._0024vKC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024VKC(int p1)
	{
		return m_compInnerPowerCommon._0024VKC(p1);
	}

	public bool _0024wKC()
	{
		return m_compInnerPowerCommon._0024wKC();
	}

	public void _0024WKC(int p1, int p2)
	{
		m_compOrgan._0024WKC(p1, p2);
	}

	public bool _0024xKC()
	{
		return m_compOrgan._0024xKC();
	}

	public int _0024XKC()
	{
		return m_compOrgan._0024XKC();
	}

	public int _0024yKC()
	{
		return m_compOrgan._0024yKC();
	}

	public SBSectOrganType _0024YKC()
	{
		return m_compOrgan._0024YKC();
	}

	public int _0024zKC()
	{
		return m_compExtraHpBar._0024zKC();
	}

	public int _0024ZKC()
	{
		return m_compExtraHpBar._0024ZKC();
	}

	public bool _0024alC()
	{
		return m_compRider._0024alC();
	}

	public int _0024AlC()
	{
		return m_compRider._0024AlC();
	}

	public override void _0024HjC(BattleActorChar p1)
	{
		m_actorEnv._0024tgd(new BattleEventOnActorEnterBattle(this));
	}

	public override void _0024ijC(BattleActorChar p1)
	{
		m_actorEnv._0024tgd(new BattleEventOnActorLeaveBattle(this));
	}

	public override void _0024YjC()
	{
		base._0024YjC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024cW();
		}
		m_actorEnv._0024hAb();
		m_actorEnv._0024mfd();
		foreach (ActorBufBase item in _0024MhC())
		{
			_0024bHC(item);
		}
		m_actorEnv._0024hAb();
		m_actorEnv._0024mfd();
	}

	public override void _0024GFC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorActionEnd:
		{
			BattleActorChar actor = (p1 as BattleEventOnActorActionEnd).Actor;
			if (actor == null || m_actorEnv._0024JEd() == null)
			{
				break;
			}
			if (_0024cGC()._0024ciA() == actor._0024cGC()._0024ciA() && m_actorEnv._0024JEd()._0024ciA() == actor._0024cGC()._0024ciA() && (m_masterActor == null || !m_masterActor._0024HJC()) && (MasterID == actor._0024wgC() || actor.MasterID == _0024wgC() || (MasterID != 0 && MasterID == actor.MasterID)) && !_0024HkC() && _0024dGC() && !_0024okC() && !actor._0024okC())
			{
				bool flag = false;
				bool p2 = true;
				if (MasterID == actor._0024wgC())
				{
					flag = _0024MkC();
				}
				else if (actor.MasterID == _0024wgC())
				{
					flag = actor._0024MkC();
				}
				else if (MasterID != 0 && MasterID == actor.MasterID)
				{
					flag = actor._0024MkC() || _0024MkC();
					p2 = false;
				}
				if (!flag)
				{
					m_compAction._0024nkC(p2);
				}
			}
			if (actor != this && m_compMoveable != null)
			{
				m_compMoveable._0024xJC(null, $"EventOnActorActionEnd actorId={actor._0024wgC()}");
			}
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024xJC(null, "EventTeamActive");
			}
			break;
		case BattleEventType.BattleEventType_ActorShareHp:
			m_compBufContainer._0024FrC(p1);
			break;
		case BattleEventType.BattleEventType_OnActorActionExec:
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = p1 as BattleEventOnActorActionExec;
			m_compRider._0024OsC(battleEventOnActorActionExec.Actor);
			break;
		}
		default:
			base._0024GFC(p1);
			break;
		}
	}

	public List<string> _0024cj()
	{
		return ((BattleActorCompAI)m_compAI)._0024OaA();
	}

	public void _0024Cj(MoveType? p1)
	{
		m_compCharCtx._0024YPC(p1);
	}

	public BattleGrid _0024dj(Grid2D p1)
	{
		BattleGrid result = null;
		GridUtility._0024ef(m_compSkillEnv4Char._0024JRC(), p1, 1, (BattleGrid battleGrid) =>
		{
			if (_0024NI(battleGrid))
			{
				result = battleGrid;
				return true;
			}
			return false;
		});
		return result;
	}

	public abstract bool _0024blC(FightCmdType p1, out int p2);

	public virtual bool _0024BlC()
	{
		return true;
	}

	private bool _0024Dj()
	{
		return m_actorEnv._0024HEC() == BattleType.BattleType_FengShen;
	}

	private bool _0024ej()
	{
		return m_actorEnv._0024HEC() == BattleType.BattleType_SkillEffectPreview;
	}

	public List<int> _0024Ej()
	{
		if (_0024vgC() != BattleActorSourceType.Formation)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_0024QjC() && _0024BGC()._0024CYA())
		{
			CharInstanceInfo charInstanceInfo = _0024mI();
			List<int> list = null;
			{
				foreach (BattleTeamBase item in m_actorEnv._0024KVC(_0024BGC()))
				{
					List<int> list2 = item._0024XiA(charInstanceInfo.SourceFrom);
					if (list == null)
					{
						list = new List<int>();
						list.AddRange(list2);
						continue;
					}
					foreach (int item2 in list2)
					{
						if (!list.Contains(item2))
						{
							list.Add(item2);
						}
					}
				}
				return list;
			}
		}
		CharInstanceInfo charInstanceInfo2 = _0024mI();
		return _0024cGC()._0024XiA(charInstanceInfo2.SourceFrom);
	}

	public bool _0024fj(BattleActorChar p1, out Grid2D p2, out Grid2D p3)
	{
		p2 = Grid2D.Null;
		p3 = Grid2D.Null;
		if (p1 == null)
		{
			return false;
		}
		if (!_0024LI() && !p1._0024LI())
		{
			p2 = _0024GGC();
			p3 = p1._0024GGC();
			return Grid2D._0024iFb(p2, p3);
		}
		List<Grid2D> list = new List<Grid2D>();
		if (_0024LI())
		{
			foreach (BattleGrid item in _0024oGC()._0024LH())
			{
				list.Add(item._0024DH());
			}
		}
		else
		{
			list.Add(_0024GGC());
		}
		List<Grid2D> list2 = new List<Grid2D>();
		if (p1._0024LI())
		{
			foreach (BattleGrid item2 in p1._0024oGC()._0024LH())
			{
				list2.Add(item2._0024DH());
			}
		}
		else
		{
			list2.Add(p1._0024GGC());
		}
		foreach (Grid2D item3 in list)
		{
			foreach (Grid2D item4 in list2)
			{
				if (Grid2D._0024iFb(item3, item4))
				{
					p2 = item3;
					p3 = item4;
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024Fj(Grid2D p1, out Grid2D p2)
	{
		p2 = Grid2D.Null;
		if (!_0024LI())
		{
			p2 = _0024GGC();
			return Grid2D._0024iFb(p2, p1);
		}
		foreach (BattleGrid item in _0024oGC()._0024LH())
		{
			p2 = item._0024DH();
			if (Grid2D._0024iFb(p2, p1))
			{
				return true;
			}
		}
		return false;
	}
}
