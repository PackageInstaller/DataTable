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

	protected BattleActorChar(ConfigDataCharacterInfo _1)
	{
		m_confInfo = _1;
	}

	public virtual bool _0024FIC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		m_dc = _1;
		m_actorId = _1._0024urC();
		int num = m_dc._0024VrC();
		int num2 = m_dc._0024xrC();
		int num3 = m_dc._0024bRC();
		int num4 = m_dc._0024BRC();
		string text = m_dc._0024cRC();
		if (!_0024ai(m_actorId, num, num2, num3, num4, text, _1, _1, _1))
		{
			return false;
		}
		m_compBattlePowerCommon._0024bnE();
		return true;
	}

	protected override void _0024DEC()
	{
		base._0024DEC();
		m_compCharCtx = _0024gIC();
		m_compCmdExec = _0024GIC();
		m_compManualActionCtx = _0024fI();
		m_compControl = new BattleActorCompControl(this);
		m_compMoveable = _0024hIC();
		m_compAction = _0024HIC();
		m_compPerform = _0024FI();
		m_compShield = _0024gI();
		m_compCountlessTies = _0024GI();
		m_compFaBaoCommon = _0024afC();
		m_compFaBaoEquip = _0024iIC();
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

	public override void _0024hEC()
	{
		foreach (ActorBufBase item in _0024PgC())
		{
			item._0024Ql();
			item._0024Rl();
		}
		m_compAction._0024CrC();
	}

	public override void _0024HEC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	public override void _0024iEC(bool _1 = true)
	{
		m_compBasicCtx._0024zfC();
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
		m_compAction._0024frC();
		m_compMoveable._0024bjC(null, "ResetAction");
		if (_1)
		{
			m_compBasicCtx._0024QOC();
			m_compBasicCtx._0024POC();
		}
		m_compMoveable._0024AW();
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024jrC();
		}
	}

	public override void _0024IEC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	public override void _0024jEC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_CampStart);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	public override void _0024JEC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleStart);
		m_compEventPipe._0024sFC(logicEventDefault);
	}

	protected override ICommonActorCompTalent _0024mEC()
	{
		return new CommonActorCompTalent(this);
	}

	protected override ICommonActorCompSkill _0024MEC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, m_dc);
	}

	protected override ICommonActorCompPassiveSkill _0024nEC()
	{
		return new CommonActorCompPassiveSkill(this);
	}

	public override bool _0024xhC()
	{
		return true;
	}

	protected virtual BattleActorCompCharCtx _0024gIC()
	{
		return new BattleActorCompCharCtx(this, m_confInfo);
	}

	protected virtual IBattleActorCompCmdExec _0024GIC()
	{
		return new BattleActorCompCmdExec(this);
	}

	public override int _0024QFC()
	{
		return m_confInfo.ID;
	}

	public override void _0024DgC(DamageInfo _1)
	{
		if (_0024di())
		{
			return;
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = _0024sgC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal);
		List<ActorBufDamage2Heal> list = new List<ActorBufDamage2Heal>();
		foreach (ActorBufDamage2Heal item in enumerable)
		{
			if (item._0024nM(_1))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			_0024eI(_1, list, _1: false);
		}
		else
		{
			_0024ni(_1);
		}
	}

	public void _0024eI(DamageInfo _1, List<ActorBufDamage2Heal> _1, bool _1)
	{
		foreach (ActorBufDamage2Heal item in _1)
		{
			int num = (int)(long)((Fix64)_1.m_damage * ((Fix64)item._0024mM() / Formula.Fix64_10000));
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = this;
			healInfo.m_srcActor = item._0024bl();
			healInfo.m_heal = num;
			healInfo.m_showHeal = num;
			healInfo.m_isHealSelf = true;
			_0024MGC(healInfo);
			DebugUtility._0024qdb("ProcessDamageToHeal dest={0} damge={1} healValue={2} bufId={3} isFinal={4}", _0024AFC(), _1.m_damage, num, item._0024wK(), _1);
			if (_1)
			{
				ActorSkillNormalAttackBase._0024dhA(healInfo);
			}
			else
			{
				ActorSkillNormalAttackBase._0024ChA(healInfo, DeadType.DeadType_Normal, _1: false, 0, 0, _1: false);
			}
			_1.m_reverseDamageInfo.Add(healInfo);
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

	protected override IBattleActorCompGridCtx _0024pEC()
	{
		return new BattleActorCharCompGridCtx(this);
	}

	protected override IBattleActorCompAI _0024tEC(string _1)
	{
		return m_compAI4Char = new BattleActorCompAI4Char(this, _1);
	}

	protected override IBattleActorCompAttackableTarget _0024qEC()
	{
		return new BattleActorCompAttackableTarget4Char(this);
	}

	protected override IBattleActorCompSkill _0024sEC()
	{
		return new BattleActorCompSkill4Char(this);
	}

	protected override IBattleActorCompEquip _0024SEC()
	{
		return new BattleActorCompEquip(this);
	}

	protected override IBattleActorCompSkillEnv _0024REC()
	{
		return new BattleActorCompSkillEnv4Char(this);
	}

	protected override IBattleActorCompTalent _0024rEC()
	{
		return new BattleActorCompTalent(this);
	}

	protected virtual BattleActorCompMoveable _0024hIC()
	{
		return new BattleActorCompMoveable(this);
	}

	protected virtual IBattleActorCompAction _0024HIC()
	{
		return new BattleActorCompAction(this);
	}

	protected IBattleActorCompPerform _0024FI()
	{
		return new BattleActorCompPerform(this);
	}

	protected IBattleActorCompShield _0024gI()
	{
		if (!m_compShieldCommon._0024xoC())
		{
			return new BattleActorCompFakeShield(this);
		}
		ConfigDataBattleActorShieldInfo configDataBattleActorShieldInfo = m_compShieldCommon._0024yoC();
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

	protected override IBattleActorCompFightCtx _0024QEC(int _1, int _1)
	{
		return new BattleActorCompFightCtx4Char(this, _1, _1);
	}

	protected override ICommonActorCompWeapon _0024vEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompWeapon(this, m_dc);
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024VEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompEquip(this, m_dc);
		}
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompBasic _0024wEC(bool _1 = false)
	{
		if (_1)
		{
			return new CommonActorCompBasicPreset(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic(this, m_dc);
	}

	protected override ICommonActorCompInnerPower _0024XEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompInnerPower(this, m_dc);
		}
		if (_0024Dj())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, m_dc);
		}
		if (_0024ej())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, m_dc, _0024MIC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompBattlePower _0024xEC()
	{
		return new CommonActorCompBattlePower(this, m_dc);
	}

	protected IBattleActorCompCountlessTies _0024GI()
	{
		return new BattleActorCompCountlessTies(this);
	}

	protected override ICommonActorCompFetterGroup _0024yEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompFetterGroup(this, m_dc);
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024YEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompDivineWeapon(this, m_dc);
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024WEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompStargazing(this, m_dc);
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompStarCrystal _0024zEC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompStarCrystal(this, m_dc);
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	protected override ICommonActorCompShield _0024ZEC()
	{
		return new CommonActorCompShield(this, m_dc);
	}

	protected override ICommonActorCompFaBao _0024afC()
	{
		return new CommonActorCompFaBaoFake();
	}

	protected virtual IBattleActorCompFaBaoEquip _0024iIC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	protected IBattleActorCompSBSectOrgan _0024hI()
	{
		return new BattleActorCompSBSectOrgan(this);
	}

	protected IBattleActorCompExtraHpBar _0024HI()
	{
		int num = _0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(num) != null)
		{
			return new BattleActorCompExtraHpBar(this);
		}
		return new BattleActorCompExtraHpBarFake(this);
	}

	protected IBattleActorCompRider _0024iI()
	{
		int num = _0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Career == CareerType.CareerType_Rider)
		{
			ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(num);
			if (configDataCharacterRiderInfo != null)
			{
				return new BattleActorCompRider(this, configDataCharacterRiderInfo.RiderId);
			}
		}
		return new BattleActorCompFakeRider(this);
	}

	protected override ICommonActorCompGodDemon _0024AfC()
	{
		if (_0024EIC())
		{
			return new CommonActorCompGodDemon(this, m_dc);
		}
		if (m_confInfo.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(m_confInfo.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	public bool _0024IIC()
	{
		return m_compBasicCtx._0024aFC() == BattleActorType.Npc;
	}

	public bool _0024jIC()
	{
		return m_compBasicCtx._0024aFC() == BattleActorType.Player;
	}

	public bool _0024JIC()
	{
		return m_compBasicCtx._0024aFC() == BattleActorType.Facilitie;
	}

	public bool _0024kIC()
	{
		return m_compBasicCtx._0024aFC() == BattleActorType.FaBao;
	}

	public bool _0024KIC()
	{
		return m_compBasicCtx._0024aFC() == BattleActorType.HuanShou;
	}

	public bool _0024lIC()
	{
		if (!_0024jIC() && !_0024IIC() && !_0024KIC())
		{
			return _0024LIC();
		}
		return true;
	}

	public virtual bool _0024LIC()
	{
		return false;
	}

	public int _0024MIC()
	{
		return m_compBasicCommon._0024MIC();
	}

	public Rarity _0024nIC()
	{
		return m_compBasicCommon._0024nIC();
	}

	public int _0024NIC()
	{
		return m_compBasicCommon._0024NIC();
	}

	public int _0024oIC()
	{
		if (Master != null)
		{
			return Master._0024oIC();
		}
		return m_compBasicCommon._0024oIC();
	}

	public int _0024OIC()
	{
		if (Master != null)
		{
			return Master._0024OIC();
		}
		return m_compBasicCommon._0024OIC();
	}

	public int _0024pIC()
	{
		return m_compBasicCommon._0024pIC();
	}

	public void _0024II(List<int> _1)
	{
		m_compBasicCommon._0024bnC(_1);
	}

	public MoveType _0024jI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024fW();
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
		if (!_0024ojC())
		{
			return !_0024MFC();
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
		return m_compCharCtx._0024ZOC();
	}

	public CharInstanceInfo _0024mI()
	{
		if (m_dc == null)
		{
			return null;
		}
		return m_dc._0024TrC();
	}

	public virtual void _0024PIC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024AW();
		}
		m_compAction._0024erC("OnPostActorActionExec");
		m_compSkill._0024yHC();
	}

	public void _0024qIC(DamageInfo _1)
	{
		m_compAttackableTarget._0024qIC(_1);
	}

	public ActorSkillNormalAttackBase _0024QIC()
	{
		return m_compSkill4Char._0024QIC();
	}

	public List<BattleGridInfo4Select> _0024rIC(Grid2D _1)
	{
		return m_compSkill4Char._0024rIC(_1);
	}

	public List<BattleGridInfo4Attack> _0024RIC(Grid2D _1)
	{
		return m_compCmdExec._0024ijC();
	}

	public List<BattleGridInfo4Select> _0024sIC(Grid2D _1, ActorSkillBase _1)
	{
		return m_compSkill4Char._0024sIC(_1, _1);
	}

	public List<BattleGridInfo4Attack> _0024SIC(Grid2D _1, ActorSkillBase _1)
	{
		return m_compCmdExec._0024IjC(_1);
	}

	public List<BattleGridInfo4Attack> _0024tIC()
	{
		return m_compCmdExec._0024tIC();
	}

	public List<BattleGridInfo4Attack> _0024TIC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024TIC(_1);
	}

	public virtual BattleGrid _0024uIC(BattleGrid _1, Grid2D? _1)
	{
		return m_compCmdExec._0024uIC(_1, _1);
	}

	public virtual BattleGrid _0024UIC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1)
	{
		return m_compCmdExec._0024UIC(_1, _1, _1);
	}

	public void _0024vIC(bool _1)
	{
		m_compCmdExec._0024vIC(_1);
	}

	public ActorSkillBase _0024VIC(int _1, ActorBufBase _1)
	{
		return m_compSkill4Char._0024VIC(_1, _1);
	}

	public BattleActorChar _0024wIC(BattleActorBase _1)
	{
		return m_compSkill4Char._0024wIC(_1);
	}

	public BattleActorChar _0024WIC(BattleActorBase _1, bool _1)
	{
		return m_compSkill4Char._0024WIC(_1, _1);
	}

	public BattleActorChar _0024MI(BattleActorBase _1)
	{
		return m_compSkill4Char._0024rX(_1);
	}

	public CooperateAttackInfo _0024xIC()
	{
		return m_compSkill4Char._0024xIC();
	}

	public BattleActorChar _0024XIC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		return m_compSkill4Char._0024XIC(_1, _1, out _1);
	}

	public void _0024yIC(int _1)
	{
		m_compSkill4Char._0024yIC(_1);
	}

	public override bool _0024EIC()
	{
		int num = _0024MIC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num) != null;
	}

	public bool _0024YIC(BattleGrid _1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024YIC(_1);
		}
		return false;
	}

	public int _0024zIC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024zIC();
		}
		return 0;
	}

	public int _0024ZIC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024ZIC();
		}
		return 0;
	}

	public int _0024ajC()
	{
		if (m_compMoveable != null)
		{
			return (int)(long)m_compPropertiesEntryCommon._0024WfC();
		}
		return 0;
	}

	public int _0024nI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024tw();
		}
		return 0;
	}

	public virtual List<BattleGridInfo4Move> _0024AjC()
	{
		return m_compCmdExec._0024AjC();
	}

	public void _0024bjC(int? _1 = null, string _1 = "")
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024bjC(_1, _1);
		}
	}

	public void _0024BjC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024BjC();
		}
	}

	public bool _0024cjC(Grid2D _1, bool _1 = true)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024cjC(_1, _1);
		}
		return false;
	}

	public int _0024CjC()
	{
		return m_compMoveable._0024CjC();
	}

	public int _0024djC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024djC();
		}
		return 0;
	}

	public int _0024DjC(BattleGrid _1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024DjC(_1);
		}
		return 0;
	}

	public bool _0024ejC(int _1)
	{
		return m_compMoveable._0024ejC(_1);
	}

	public int _0024EjC()
	{
		return m_compMoveable._0024EjC();
	}

	public int _0024fjC()
	{
		return m_compMoveable._0024fjC();
	}

	public virtual List<BattleGridInfo4Move> _0024FjC()
	{
		return m_compMoveable._0024UpC();
	}

	public virtual List<BattleGridInfo4Select> _0024gjC()
	{
		return m_compCmdExec._0024gjC();
	}

	public virtual List<BattleGridInfo4Select> _0024GjC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024GjC(_1);
	}

	public virtual List<BattleGridInfo4Select> _0024hjC()
	{
		return m_compCmdExec._0024hjC();
	}

	public virtual List<BattleGridInfo4Select> _0024HjC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024HjC(_1);
	}

	public virtual List<BattleGridInfo4Attack> _0024ijC()
	{
		return m_compCmdExec._0024ijC();
	}

	public virtual List<BattleGridInfo4Attack> _0024IjC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024IjC(_1);
	}

	public bool _0024jjC(FightCmd _1, bool _1 = false, bool _1 = false)
	{
		try
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				_1 = true;
			}
			if (!_1 && !_0024HFC())
			{
				DebugUtility._0024rdb("ExecFightCmd cmd:{0} Exception actor has no actionChance", _1);
				throw new Exception("ExecFightCmd cmd:{0} Exception actor has no actionChance");
			}
			bool result = m_compCmdExec._0024jjC(_1, _1, _1);
			_0024HHC();
			return result;
		}
		catch (Exception ex)
		{
			DebugUtility._0024rdb("ExecFightCmd cmd:{0} Exception:{1}", _1, ex);
			return false;
		}
	}

	public bool _0024JjC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compCmdExec._0024JjC(_1, _1, _1, out _1);
	}

	public bool _0024kjC(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = _1._0024dH();
		return _0024oI(configDataBattleGridTypeInfo);
	}

	public bool _0024NI(BattleGrid _1, List<Grid2D> _1 = null)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null && _1.Contains(_1._0024DH()))
		{
			return false;
		}
		if (!_1._0024FH(this))
		{
			return false;
		}
		if (_0024LI())
		{
			List<Grid2D> list = null;
			if (_1 != null)
			{
				list = new List<Grid2D>();
			}
			Grid2D grid2D = _1._0024DH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D grid2D2 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_actorEnv._0024tEd(grid2D2);
						if (battleGrid == null)
						{
							return false;
						}
						if (_1 != null && _1.Contains(battleGrid._0024DH()))
						{
							return false;
						}
						if (!battleGrid._0024FH(this))
						{
							return false;
						}
						if (_1 != null)
						{
							list.Add(battleGrid._0024DH());
						}
					}
				}
			}
			_1?.AddRange(list);
		}
		_1?.Add(_1._0024DH());
		return true;
	}

	public bool _0024oI(ConfigDataBattleGridTypeInfo _1)
	{
		if (_0024kI())
		{
			if ((_1.GridStayFlags & 2) != 0)
			{
				return true;
			}
		}
		else if (_0024lI() && (_1.GridStayFlags & 1) != 0)
		{
			return true;
		}
		return false;
	}

	public override bool _0024uGC()
	{
		return _0024jI() == MoveType.MoveType_QingKuang;
	}

	public override long _0024hFC()
	{
		return ((long)(_0024zGC() ? 1 : 0) << 62) | ((long)(9 - _0024gFC()) << 56) | ((long)_0024GFC()._0024GHA() << 24) | ((long)_0024OI() << 12) | _0024AFC();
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

	public void _0024PI(int _1)
	{
		_0024Gg = _1;
	}

	public void _0024qI(bool _1 = false, BattleActorBase _1 = null)
	{
		m_compAction._0024UQC(_1, _1);
		_0024JiC(_0024AFC());
	}

	public void _0024QI(bool _1 = false, BattleActorBase _1 = null)
	{
		m_compAction._0024vQC(_1, _1);
		_0024JiC(_0024AFC());
	}

	public void _0024rI(int _1, bool _1 = false)
	{
		m_compAction._0024VQC(_1, _1);
	}

	public void _0024RI(int _1, IEnumerable<int> _1)
	{
		m_compAction._0024XQC(_1, _1);
	}

	public void _0024sI(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
		m_compAction._0024WQC(_1, _1, _1);
	}

	public void _0024SI(int _1)
	{
		m_compAction._0024wQC(_1);
	}

	public void _0024tI(int _1)
	{
		m_compAction._0024xQC(_1);
	}

	public bool _0024KjC()
	{
		return m_compAction._0024KjC();
	}

	public void _0024ljC(bool _1)
	{
		m_compAction._0024ljC(_1);
	}

	public bool _0024LjC()
	{
		return m_compAction._0024LjC();
	}

	public bool _0024mjC()
	{
		return m_compAction._0024mjC();
	}

	public bool _0024MjC()
	{
		return m_compAction._0024MjC();
	}

	public bool _0024njC()
	{
		return m_compAction._0024njC();
	}

	public override bool _0024zGC(bool _1 = true)
	{
		return m_compAction._0024zGC(_1);
	}

	public bool _0024NjC()
	{
		return m_compAction._0024NjC();
	}

	public bool _0024ojC()
	{
		return m_compAction._0024ojC();
	}

	public virtual void _0024OjC()
	{
		m_compAction._0024OjC();
		m_isEnterBattle = false;
		_0024Ei();
		if (_0024hg != null)
		{
			_0024hg(this);
		}
	}

	public void _0024pjC()
	{
		m_compAction._0024pjC();
	}

	public void _0024PjC()
	{
		m_compAction._0024PjC();
	}

	public void _0024qjC()
	{
		m_compAction._0024qjC();
	}

	public bool _0024QjC()
	{
		return m_compAction._0024QjC();
	}

	public void _0024rjC(bool _1 = true)
	{
		m_compAction._0024rjC(_1);
	}

	public void _0024RjC()
	{
		m_compAction._0024RjC();
	}

	public void _0024sjC(bool _1)
	{
		m_compAction._0024sjC(_1);
	}

	public bool _0024SjC()
	{
		return m_compAction._0024SjC();
	}

	public bool _0024tjC()
	{
		return m_compAction._0024tjC();
	}

	public void _0024TjC()
	{
		m_compAction._0024TjC();
	}

	public override void _0024EEC(int _1 = -1)
	{
		base._0024EEC(_1);
		_0024rfC();
		m_compAction._0024ArC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024bjC(null, "Init4EnterBattleFromStashed");
		}
		_0024uI();
		if (_1 >= 0)
		{
			_0024EGC(_1, 1, -1, BufSrcType.BuffApply, this, null, null, null);
		}
	}

	public override void _0024fEC()
	{
		base._0024fEC();
		_0024OjC();
	}

	public void _0024TI()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024PgC())
		{
			item._0024CKC(this);
		}
	}

	public void _0024uI()
	{
		foreach (ActorBufExtraSkillListActionEnd item in _0024RgC<ActorBufExtraSkillListActionEnd>(BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			if (item != null && item.Config.ActiveBattleStageType == BattleStageType.BattleStageType_BattleTurnStart && item._0024sMC())
			{
				item._0024tkC();
				break;
			}
		}
		foreach (ActorBufBase item2 in _0024ugC(_0024Hg))
		{
			if (item2 is IActorBuf4Stash actorBuf4Stash)
			{
				actorBuf4Stash._0024hlC();
			}
		}
	}

	protected override void _0024FEC()
	{
		base._0024FEC();
		_0024rfC();
		m_compFightCtx._0024DpC();
		m_actorEnv._0024Qab(this, _0024zFC(), GetCurrHp(), _1: true);
		m_compAction._0024ArC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024bjC(null, "Init4EnterBattleInternal");
		}
	}

	protected override void _0024gEC()
	{
		m_compEventDispatcher._0024LiC(this);
	}

	protected override void _0024GEC()
	{
		m_compEventDispatcher._0024miC(this);
	}

	public void _0024ujC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		m_compPerform._0024ujC(_1, _1, _1, _1);
	}

	public override void _0024YHC()
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024rJC();
		}
		base._0024YHC();
	}

	public virtual void _0024UjC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024rJC();
		}
		m_compPerform._0024UjC(_1, _1, _1, _1);
	}

	public virtual void _0024vjC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		m_compPerform._0024vjC(_1, _1, _1, _1);
	}

	public bool _0024VjC()
	{
		return m_compShield._0024VjC();
	}

	public bool _0024wjC()
	{
		return m_compShield._0024wjC();
	}

	public bool _0024WjC()
	{
		return m_compShield._0024WjC();
	}

	public int _0024xjC()
	{
		return m_compShield._0024xjC();
	}

	public int _0024XjC()
	{
		return m_compShield._0024XjC();
	}

	public int _0024yjC()
	{
		return m_compShield._0024yjC();
	}

	public void _0024YjC(int _1)
	{
		m_compShield._0024YjC(_1);
	}

	public int _0024zjC()
	{
		return m_compShield._0024zjC();
	}

	public void _0024ZjC()
	{
		m_compShield._0024ZjC();
	}

	public int _0024aJC(HealInfo _1)
	{
		return m_compShield._0024aJC(_1);
	}

	public int _0024AJC()
	{
		return m_compShield._0024AJC();
	}

	public void _0024bJC(int _1)
	{
		m_compShield._0024bJC(_1);
	}

	public void _0024BJC(int _1)
	{
		m_compShield._0024BJC(_1);
	}

	public void _0024cJC()
	{
		m_compShield._0024cJC();
	}

	public override void _0024CJC()
	{
		m_compShield._0024CJC();
	}

	public int _0024dJC()
	{
		return m_compBattlePowerCommon._0024dJC();
	}

	public void _0024DJC()
	{
		m_compBattlePowerCommon._0024DJC();
	}

	public List<UTuple<BattleActorChar, BattleActorChar>> _0024eJC()
	{
		return m_compCountlessTies._0024eJC();
	}

	public List<BattleGrid> _0024EJC()
	{
		return m_compCountlessTies._0024EJC();
	}

	public List<BattleActorChar> _0024fJC(BattleGrid _1)
	{
		return m_compCountlessTies._0024fJC(_1);
	}

	public bool _0024FJC()
	{
		return m_compCountlessTies._0024FJC();
	}

	public bool _0024gJC()
	{
		return m_compCountlessTies._0024gJC();
	}

	public List<BattleActorChar> _0024GJC()
	{
		return m_compCountlessTies._0024GJC();
	}

	public virtual bool _0024hJC()
	{
		return false;
	}

	protected bool _0024UI()
	{
		if (!((BattleBase)m_actorEnv)._0024QCd()._0024ieC())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024GFC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (_0024gFC()._0024iyA())
		{
			return true;
		}
		if (battleTeamBase._0024MHA())
		{
			return true;
		}
		if (m_compBufContainer._0024PqC())
		{
			return true;
		}
		return false;
	}

	public virtual IEnumerable<BattleGrid> _0024HJC(Grid2D? _1 = null)
	{
		return EnumerableEmptyRefs.EmptyGrids;
	}

	public bool _0024vI()
	{
		if (!((BattleBase)m_actorEnv)._0024QCd()._0024ieC())
		{
			return false;
		}
		if (this is BattleActorWeatherBuf || this is BattleActorEnclosureBuf)
		{
			return false;
		}
		if (_0024GFC() == null)
		{
			return false;
		}
		if (_0024gFC()._0024iyA())
		{
			return false;
		}
		return true;
	}

	public void _0024VI(BattleGrid _1, BattleGrid _1)
	{
		if (_0024hJC())
		{
			((IBattleCompOwner)m_actorEnv)._0024TCd()._0024ZzC(_1, _1);
		}
	}

	public bool _0024wI()
	{
		return ((BattleBase)m_actorEnv)._0024QCd()._0024KeC(this);
	}

	public virtual bool _0024iJC(List<BattleGrid> _1)
	{
		if (_0024SFC() == null)
		{
			return false;
		}
		if (_1.Contains(_0024SFC()))
		{
			return true;
		}
		if (_0024SFC()._0024NH())
		{
			foreach (BattleGrid item in _0024SFC()._0024LH())
			{
				if (_1.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024WI(BattleGrid _1)
	{
		BattleGrid battleGrid = _0024SFC();
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 == battleGrid)
		{
			return true;
		}
		if (battleGrid._0024NH())
		{
			foreach (BattleGrid item in battleGrid._0024LH())
			{
				if (_1 == item)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024xI(BattleGrid _1, IBattleCompMap _1 = null, bool _1 = true)
	{
		if (_1 && !_0024hJC())
		{
			return true;
		}
		if (_1 == null)
		{
			_1 = ((BattleBase)m_actorEnv)._0024QCd();
		}
		if (!_1._0024ieC())
		{
			return true;
		}
		return _1._0024keC().Contains(_1);
	}

	public bool _0024XI()
	{
		IBattleCompMap battleCompMap = ((BattleBase)m_actorEnv)._0024QCd();
		if (!battleCompMap._0024ieC())
		{
			return false;
		}
		List<BattleGrid> list = battleCompMap._0024keC();
		BattleGrid battleGrid = _0024SFC();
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
		((IBattleCompOwner)m_actorEnv)._0024TCd()._0024AZC();
	}

	private IBattleActorCompAttackableTarget _0024IJC()
	{
		return m_compAttackableTarget;
	}

	IBattleActorCompAttackableTarget IBattleActorCharCompOwner._0024LsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IJC
		return this._0024IJC();
	}

	private IBattleActorCompMoveable _0024jJC()
	{
		return m_compMoveable;
	}

	IBattleActorCompMoveable IBattleActorCharCompOwner._0024msC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jJC
		return this._0024jJC();
	}

	public IBattleActorCompShield _0024JJC()
	{
		return m_compShield;
	}

	private IBattleActorCompAction _0024kJC()
	{
		return m_compAction;
	}

	IBattleActorCompAction IBattleActorCharCompOwner._0024OsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kJC
		return this._0024kJC();
	}

	public ICommonActorCompFaBao _0024KJC()
	{
		return m_compFaBaoCommon;
	}

	private IBattleActorCompCharCtx _0024lJC()
	{
		return m_compCharCtx;
	}

	IBattleActorCompCharCtx IBattleActorCharCompOwner._0024lsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lJC
		return this._0024lJC();
	}

	private IBattleActorCompSkill4Char _0024LJC()
	{
		return m_compSkill4Char;
	}

	IBattleActorCompSkill4Char IBattleActorCharCompOwner._0024MsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LJC
		return this._0024LJC();
	}

	private IBattleActorCompSkillEnv4Char _0024mJC()
	{
		return m_compSkillEnv4Char;
	}

	IBattleActorCompSkillEnv4Char IBattleActorCharCompOwner._0024nsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mJC
		return this._0024mJC();
	}

	public IBattleActorCompBufTriggerProcess _0024MJC()
	{
		return m_compBufTriggerProcess;
	}

	private IBattleActorCompCmdExec _0024nJC()
	{
		return m_compCmdExec;
	}

	IBattleActorCompCmdExec IBattleActorCharCompOwner._0024NsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nJC
		return this._0024nJC();
	}

	private IBattleActorCompAI4Char _0024NJC()
	{
		return m_compAI4Char;
	}

	IBattleActorCompAI4Char IBattleActorCharCompOwner._0024osC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NJC
		return this._0024NJC();
	}

	private IBattleActorCompFaBaoEquip _0024oJC()
	{
		return m_compFaBaoEquip;
	}

	IBattleActorCompFaBaoEquip IBattleActorCharCompOwner._0024psC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oJC
		return this._0024oJC();
	}

	private IBattleActorCompSBSectOrgan _0024OJC()
	{
		return m_compOrgan;
	}

	IBattleActorCompSBSectOrgan IBattleActorCharCompOwner._0024PsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OJC
		return this._0024OJC();
	}

	public IBattleActorCompExtraHpBar _0024pJC()
	{
		return m_compExtraHpBar;
	}

	public IBattleActorCompRider _0024PJC()
	{
		return m_compRider;
	}

	public TeamAIType _0024YI()
	{
		return m_compBasicCtx._0024GFC()._0024qHA();
	}

	public bool _0024qJC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024qJC();
	}

	public bool _0024QJC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024QJC();
	}

	public bool _0024rJC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024rJC();
	}

	public List<BattleGridInfo4Move> _0024zI()
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return m_compManualActionCtx._0024AjC();
	}

	public List<BattleGridInfo4Select> _0024ZI()
	{
		return _0024aj(_0024QIC());
	}

	public List<BattleGridInfo4Select> _0024aj(ActorSkillBase _1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return m_compManualActionCtx._0024GjC(_1);
	}

	public List<BattleGridInfo4Attack> _0024Aj()
	{
		return _0024bj(_0024QIC());
	}

	public List<BattleGridInfo4Attack> _0024bj(ActorSkillBase _1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		return m_compManualActionCtx._0024IjC(_1);
	}

	public bool _0024RJC(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024RJC(_1);
	}

	public IEnumerable<BattleGrid> _0024Bj(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024IrC(_1);
	}

	public bool _0024sJC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024sJC(_1, _1, _1, _1, out _1, _1, _1);
	}

	public bool _0024SJC(Grid2D _1, bool _1, out int _1)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024SJC(_1, _1, out _1);
	}

	public bool _0024tJC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024tJC(_1, _1, _1, out _1);
	}

	private IEnumerable<BattleGrid> _0024TJC(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024IrC(_1);
	}

	IEnumerable<BattleGrid> IBattleActorManualActionCtx._0024IrC(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TJC
		return this._0024TJC(_1);
	}

	public bool _0024uJC(Grid2D _1, out int _1)
	{
		return m_compManualActionCtx._0024uJC(_1, out _1);
	}

	public ControllerId _0024UJC()
	{
		return m_compControl._0024UJC();
	}

	public void _0024vJC(ControllerId _1)
	{
		m_compControl._0024vJC(_1);
	}

	public int _0024VJC()
	{
		return m_compInnerPowerCommon._0024VJC();
	}

	public List<int> _0024wJC()
	{
		return m_compInnerPowerCommon._0024wJC();
	}

	public bool _0024WJC()
	{
		return m_compInnerPowerCommon._0024WJC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024xJC()
	{
		return m_compInnerPowerCommon._0024xJC();
	}

	public bool _0024XJC()
	{
		return m_compInnerPowerCommon._0024XJC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024yJC(int _1)
	{
		return m_compInnerPowerCommon._0024yJC(_1);
	}

	public bool _0024YJC()
	{
		return m_compInnerPowerCommon._0024YJC();
	}

	public void _0024zJC(int _1, int _1)
	{
		m_compOrgan._0024zJC(_1, _1);
	}

	public bool _0024ZJC()
	{
		return m_compOrgan._0024ZJC();
	}

	public int _0024akC()
	{
		return m_compOrgan._0024akC();
	}

	public int _0024AkC()
	{
		return m_compOrgan._0024AkC();
	}

	public SBSectOrganType _0024bkC()
	{
		return m_compOrgan._0024bkC();
	}

	public int _0024BkC()
	{
		return m_compExtraHpBar._0024BkC();
	}

	public int _0024ckC()
	{
		return m_compExtraHpBar._0024ckC();
	}

	public bool _0024CkC()
	{
		return m_compRider._0024CkC();
	}

	public int _0024dkC()
	{
		return m_compRider._0024dkC();
	}

	public override void _0024LiC(BattleActorChar _1)
	{
		m_actorEnv._0024rfd(new BattleEventOnActorEnterBattle(this));
	}

	public override void _0024miC(BattleActorChar _1)
	{
		m_actorEnv._0024rfd(new BattleEventOnActorLeaveBattle(this));
	}

	public override void _0024CIC()
	{
		base._0024CIC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024AW();
		}
		m_actorEnv._0024Cab();
		m_actorEnv._0024ked();
		foreach (ActorBufBase item in _0024QgC())
		{
			_0024fGC(item);
		}
		m_actorEnv._0024Cab();
		m_actorEnv._0024ked();
	}

	public override void _0024lEC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorActionEnd:
		{
			BattleActorChar actor = (_1 as BattleEventOnActorActionEnd).Actor;
			if (actor == null || m_actorEnv._0024HDd() == null)
			{
				break;
			}
			if (_0024GFC()._0024NHA() == actor._0024GFC()._0024NHA() && m_actorEnv._0024HDd()._0024NHA() == actor._0024GFC()._0024NHA() && (m_masterActor == null || !m_masterActor._0024LIC()) && (MasterID == actor._0024AFC() || actor.MasterID == _0024AFC() || (MasterID != 0 && MasterID == actor.MasterID)) && !_0024LjC() && _0024HFC())
			{
				bool flag = false;
				bool flag2 = true;
				if (MasterID == actor._0024AFC())
				{
					flag = _0024QjC();
				}
				else if (actor.MasterID == _0024AFC())
				{
					flag = actor._0024QjC();
				}
				else if (MasterID != 0 && MasterID == actor.MasterID)
				{
					flag = actor._0024QjC() || _0024QjC();
					flag2 = false;
				}
				if (!flag)
				{
					m_compAction._0024rjC(flag2);
				}
			}
			if (actor != this && m_compMoveable != null)
			{
				m_compMoveable._0024bjC(null, $"EventOnActorActionEnd actorId={actor._0024AFC()}");
			}
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024bjC(null, "EventTeamActive");
			}
			break;
		case BattleEventType.BattleEventType_ActorShareHp:
			m_compBufContainer._0024hqC(_1);
			break;
		case BattleEventType.BattleEventType_OnActorActionExec:
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = _1 as BattleEventOnActorActionExec;
			m_compRider._0024qrC(battleEventOnActorActionExec.Actor);
			break;
		}
		default:
			base._0024lEC(_1);
			break;
		}
	}

	public List<string> _0024cj()
	{
		return ((BattleActorCompAI)m_compAI)._0024KaA();
	}

	public void _0024Cj(MoveType? _1)
	{
		m_compCharCtx._0024apC(_1);
	}

	public BattleGrid _0024dj(Grid2D _1)
	{
		BattleGrid result = null;
		GridUtility._0024ef(m_compSkillEnv4Char._0024lQC(), _1, 1, (BattleGrid battleGrid) =>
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

	public abstract bool _0024DkC(FightCmdType _1, out int _1);

	public virtual bool _0024ekC()
	{
		return true;
	}

	private bool _0024Dj()
	{
		return m_actorEnv._0024MDC() == BattleType.BattleType_FengShen;
	}

	private bool _0024ej()
	{
		return m_actorEnv._0024MDC() == BattleType.BattleType_SkillEffectPreview;
	}

	public List<int> _0024Ej()
	{
		if (_0024ZfC() != BattleActorSourceType.Formation)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_0024UiC() && _0024gFC()._0024IyA())
		{
			CharInstanceInfo charInstanceInfo = _0024mI();
			List<int> list = null;
			{
				foreach (BattleTeamBase item in m_actorEnv._0024kUC(_0024gFC()))
				{
					List<int> list2 = item._0024IiA(charInstanceInfo.SourceFrom);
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
		return _0024GFC()._0024IiA(charInstanceInfo2.SourceFrom);
	}

	public bool _0024fj(BattleActorChar _1, out Grid2D _1, out Grid2D _1)
	{
		_1 = Grid2D.Null;
		_1 = Grid2D.Null;
		if (_1 == null)
		{
			return false;
		}
		if (!_0024LI() && !_1._0024LI())
		{
			_1 = _0024lFC();
			_1 = _1._0024lFC();
			return Grid2D._0024cfb(_1, _1);
		}
		List<Grid2D> list = new List<Grid2D>();
		if (_0024LI())
		{
			foreach (BattleGrid item in _0024SFC()._0024LH())
			{
				list.Add(item._0024DH());
			}
		}
		else
		{
			list.Add(_0024lFC());
		}
		List<Grid2D> list2 = new List<Grid2D>();
		if (_1._0024LI())
		{
			foreach (BattleGrid item2 in _1._0024SFC()._0024LH())
			{
				list2.Add(item2._0024DH());
			}
		}
		else
		{
			list2.Add(_1._0024lFC());
		}
		foreach (Grid2D item3 in list)
		{
			foreach (Grid2D item4 in list2)
			{
				if (Grid2D._0024cfb(item3, item4))
				{
					_1 = item3;
					_1 = item4;
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024Fj(Grid2D _1, out Grid2D _1)
	{
		_1 = Grid2D.Null;
		if (!_0024LI())
		{
			_1 = _0024lFC();
			return Grid2D._0024cfb(_1, _1);
		}
		foreach (BattleGrid item in _0024SFC()._0024LH())
		{
			_1 = item._0024DH();
			if (Grid2D._0024cfb(_1, _1))
			{
				return true;
			}
		}
		return false;
	}
}
