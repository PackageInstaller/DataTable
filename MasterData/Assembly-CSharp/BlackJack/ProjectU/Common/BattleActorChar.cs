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

	public virtual bool _0024keC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		m_dc = _1;
		m_actorId = _1._0024XMC();
		int num = m_dc._0024YMC();
		int num2 = m_dc._0024anC();
		int num3 = m_dc._0024enC();
		int num4 = m_dc._0024EnC();
		string text = m_dc._0024fnC();
		if (!_0024ZH(m_actorId, num, num2, num3, num4, text, _1, _1, _1))
		{
			return false;
		}
		m_compBattlePowerCommon._0024KFE();
		return true;
	}

	protected override void _0024iaC()
	{
		base._0024iaC();
		m_compCharCtx = _0024KeC();
		m_compCmdExec = _0024leC();
		m_compManualActionCtx = _0024fI();
		m_compControl = new BattleActorCompControl(this);
		m_compMoveable = _0024LeC();
		m_compAction = _0024meC();
		m_compPerform = _0024FI();
		m_compShield = _0024gI();
		m_compCountlessTies = _0024GI();
		m_compFaBaoCommon = _0024EAC();
		m_compFaBaoEquip = _0024MeC();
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

	public override void _0024LaC()
	{
		foreach (ActorBufBase item in _0024uBC())
		{
			item._0024Ql();
			item._0024Rl();
		}
		m_compAction._0024gMC();
	}

	public override void _0024maC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	public override void _0024MaC(bool _1 = true)
	{
		m_compBasicCtx._0024dbC();
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
		m_compAction._0024IMC();
		m_compMoveable._0024fEC(null, "ResetAction");
		if (_1)
		{
			m_compBasicCtx._0024ukC();
			m_compBasicCtx._0024tkC();
		}
		m_compMoveable._0024bW();
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024MMC();
		}
	}

	public override void _0024naC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	public override void _0024NaC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_CampStart);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	public override void _0024oaC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Battle, LogicEventIDDefine.LogicEventIDDefine_BattleStart);
		m_compEventPipe._0024wbC(logicEventDefault);
	}

	protected override ICommonActorCompTalent _0024QaC()
	{
		return new CommonActorCompTalent(this);
	}

	protected override ICommonActorCompSkill _0024raC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, m_dc);
	}

	protected override ICommonActorCompPassiveSkill _0024RaC()
	{
		return new CommonActorCompPassiveSkill(this);
	}

	public override bool _0024BdC()
	{
		return true;
	}

	protected virtual BattleActorCompCharCtx _0024KeC()
	{
		return new BattleActorCompCharCtx(this, m_confInfo);
	}

	protected virtual IBattleActorCompCmdExec _0024leC()
	{
		return new BattleActorCompCmdExec(this);
	}

	public override int _0024UbC()
	{
		return m_confInfo.ID;
	}

	public override void _0024HBC(DamageInfo _1)
	{
		if (_0024Ci())
		{
			return;
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = _0024WBC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal);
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
			_0024rcC(healInfo);
			DebugUtility._0024Odb("ProcessDamageToHeal dest={0} damge={1} healValue={2} bufId={3} isFinal={4}", _0024EbC(), _1.m_damage, num, item._0024wK(), _1);
			if (_1)
			{
				ActorSkillNormalAttackBase._0024ghA(healInfo);
			}
			else
			{
				ActorSkillNormalAttackBase._0024FhA(healInfo, DeadType.DeadType_Normal, _1: false, 0, 0, _1: false);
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

	protected override IBattleActorCompGridCtx _0024TaC()
	{
		return new BattleActorCharCompGridCtx(this);
	}

	protected override IBattleActorCompAI _0024XaC(string _1)
	{
		return m_compAI4Char = new BattleActorCompAI4Char(this, _1);
	}

	protected override IBattleActorCompAttackableTarget _0024UaC()
	{
		return new BattleActorCompAttackableTarget4Char(this);
	}

	protected override IBattleActorCompSkill _0024WaC()
	{
		return new BattleActorCompSkill4Char(this);
	}

	protected override IBattleActorCompEquip _0024xaC()
	{
		return new BattleActorCompEquip(this);
	}

	protected override IBattleActorCompSkillEnv _0024waC()
	{
		return new BattleActorCompSkillEnv4Char(this);
	}

	protected override IBattleActorCompTalent _0024VaC()
	{
		return new BattleActorCompTalent(this);
	}

	protected virtual BattleActorCompMoveable _0024LeC()
	{
		return new BattleActorCompMoveable(this);
	}

	protected virtual IBattleActorCompAction _0024meC()
	{
		return new BattleActorCompAction(this);
	}

	protected IBattleActorCompPerform _0024FI()
	{
		return new BattleActorCompPerform(this);
	}

	protected IBattleActorCompShield _0024gI()
	{
		if (!m_compShieldCommon._0024AkC())
		{
			return new BattleActorCompFakeShield(this);
		}
		ConfigDataBattleActorShieldInfo configDataBattleActorShieldInfo = m_compShieldCommon._0024BkC();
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

	protected override IBattleActorCompFightCtx _0024vaC(int _1, int _1)
	{
		return new BattleActorCompFightCtx4Char(this, _1, _1);
	}

	protected override ICommonActorCompWeapon _0024ZaC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompWeapon(this, m_dc);
		}
		return new CommonActorCompWeaponFake(this);
	}

	protected override ICommonActorCompEquip _0024aAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompEquip(this, m_dc);
		}
		return new CommonActorCompEquipFake(this);
	}

	protected override ICommonActorCompBasic _0024AAC(bool _1 = false)
	{
		if (_1)
		{
			return new CommonActorCompBasicPreset(this, m_dc, m_propertiesPreset);
		}
		return new CommonActorCompBasic(this, m_dc);
	}

	protected override ICommonActorCompInnerPower _0024cAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompInnerPower(this, m_dc);
		}
		if (_0024Dj())
		{
			return new CommonActorCompInnerPowerFakeForSixSkillPoint(this, m_dc);
		}
		if (_0024ej())
		{
			return new CommonActorCompInnerPower4SkillEffectPreview(this, m_dc, _0024QeC());
		}
		return new CommonActorCompInnerPowerFake(this);
	}

	protected override ICommonActorCompBattlePower _0024BAC()
	{
		return new CommonActorCompBattlePower(this, m_dc);
	}

	protected IBattleActorCompCountlessTies _0024GI()
	{
		return new BattleActorCompCountlessTies(this);
	}

	protected override ICommonActorCompFetterGroup _0024CAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompFetterGroup(this, m_dc);
		}
		return new CommonActorCompFetterGroupFake(this);
	}

	protected override ICommonActorCompDivineWeapon _0024dAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompDivineWeapon(this, m_dc);
		}
		return new CommonActorCompDivineWeaponFake(this);
	}

	protected override ICommonActorCompStargazing _0024bAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompStargazing(this, m_dc);
		}
		return new CommonActorCompStargazingFake(this);
	}

	protected override ICommonActorCompStarCrystal _0024DAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompStarCrystal(this, m_dc);
		}
		return new CommonActorCompStarCrystalFake(this);
	}

	protected override ICommonActorCompShield _0024eAC()
	{
		return new CommonActorCompShield(this, m_dc);
	}

	protected override ICommonActorCompFaBao _0024EAC()
	{
		return new CommonActorCompFaBaoFake();
	}

	protected virtual IBattleActorCompFaBaoEquip _0024MeC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	protected IBattleActorCompSBSectOrgan _0024hI()
	{
		return new BattleActorCompSBSectOrgan(this);
	}

	protected IBattleActorCompExtraHpBar _0024HI()
	{
		int num = _0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(num) != null)
		{
			return new BattleActorCompExtraHpBar(this);
		}
		return new BattleActorCompExtraHpBarFake(this);
	}

	protected IBattleActorCompRider _0024iI()
	{
		int num = _0024QeC();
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

	protected override ICommonActorCompGodDemon _0024fAC()
	{
		if (_0024jeC())
		{
			return new CommonActorCompGodDemon(this, m_dc);
		}
		if (m_confInfo.GodDemonSlotInfoID != 0 && ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(m_confInfo.GodDemonSlotInfoID) != null)
		{
			return new CommonActorCompGodDemonNpc(this);
		}
		return new CommonActorCompGodDemonFake();
	}

	public bool _0024neC()
	{
		return m_compBasicCtx._0024ebC() == BattleActorType.Npc;
	}

	public bool _0024NeC()
	{
		return m_compBasicCtx._0024ebC() == BattleActorType.Player;
	}

	public bool _0024oeC()
	{
		return m_compBasicCtx._0024ebC() == BattleActorType.Facilitie;
	}

	public bool _0024OeC()
	{
		return m_compBasicCtx._0024ebC() == BattleActorType.FaBao;
	}

	public bool _0024peC()
	{
		return m_compBasicCtx._0024ebC() == BattleActorType.HuanShou;
	}

	public bool _0024PeC()
	{
		if (!_0024NeC() && !_0024neC() && !_0024peC())
		{
			return _0024qeC();
		}
		return true;
	}

	public virtual bool _0024qeC()
	{
		return false;
	}

	public int _0024QeC()
	{
		return m_compBasicCommon._0024QeC();
	}

	public Rarity _0024reC()
	{
		return m_compBasicCommon._0024reC();
	}

	public int _0024ReC()
	{
		return m_compBasicCommon._0024ReC();
	}

	public int _0024seC()
	{
		if (Master != null)
		{
			return Master._0024seC();
		}
		return m_compBasicCommon._0024seC();
	}

	public int _0024SeC()
	{
		if (Master != null)
		{
			return Master._0024SeC();
		}
		return m_compBasicCommon._0024SeC();
	}

	public int _0024teC()
	{
		return m_compBasicCommon._0024teC();
	}

	public void _0024II(List<int> _1)
	{
		m_compBasicCommon._0024EIC(_1);
	}

	public MoveType _0024jI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024FW();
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
		if (!_0024sEC())
		{
			return !_0024QbC();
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
		return m_compCharCtx._0024dKC();
	}

	public CharInstanceInfo _0024mI()
	{
		if (m_dc == null)
		{
			return null;
		}
		return m_dc._0024xMC();
	}

	public virtual void _0024TeC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024bW();
		}
		m_compAction._0024HMC("OnPostActorActionExec");
		m_compSkill._0024CDC();
	}

	public void _0024ueC(DamageInfo _1)
	{
		m_compAttackableTarget._0024ueC(_1);
	}

	public ActorSkillNormalAttackBase _0024UeC()
	{
		return m_compSkill4Char._0024UeC();
	}

	public List<BattleGridInfo4Select> _0024veC(Grid2D _1)
	{
		return m_compSkill4Char._0024veC(_1);
	}

	public List<BattleGridInfo4Attack> _0024VeC(Grid2D _1)
	{
		return m_compCmdExec._0024mEC();
	}

	public List<BattleGridInfo4Select> _0024weC(Grid2D _1, ActorSkillBase _1)
	{
		return m_compSkill4Char._0024weC(_1, _1);
	}

	public List<BattleGridInfo4Attack> _0024WeC(Grid2D _1, ActorSkillBase _1)
	{
		return m_compCmdExec._0024MEC(_1);
	}

	public List<BattleGridInfo4Attack> _0024xeC()
	{
		return m_compCmdExec._0024xeC();
	}

	public List<BattleGridInfo4Attack> _0024XeC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024XeC(_1);
	}

	public virtual BattleGrid _0024yeC(BattleGrid _1, Grid2D? _1)
	{
		return m_compCmdExec._0024yeC(_1, _1);
	}

	public virtual BattleGrid _0024YeC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1)
	{
		return m_compCmdExec._0024YeC(_1, _1, _1);
	}

	public void _0024zeC(bool _1)
	{
		m_compCmdExec._0024zeC(_1);
	}

	public ActorSkillBase _0024ZeC(int _1, ActorBufBase _1)
	{
		return m_compSkill4Char._0024ZeC(_1, _1);
	}

	public BattleActorChar _0024aEC(BattleActorBase _1)
	{
		return m_compSkill4Char._0024aEC(_1);
	}

	public BattleActorChar _0024AEC(BattleActorBase _1, bool _1)
	{
		return m_compSkill4Char._0024AEC(_1, _1);
	}

	public BattleActorChar _0024MI(BattleActorBase _1)
	{
		return m_compSkill4Char._0024RX(_1);
	}

	public CooperateAttackInfo _0024bEC()
	{
		return m_compSkill4Char._0024bEC();
	}

	public BattleActorChar _0024BEC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		return m_compSkill4Char._0024BEC(_1, _1, out _1);
	}

	public void _0024cEC(int _1)
	{
		m_compSkill4Char._0024cEC(_1);
	}

	public override bool _0024jeC()
	{
		int num = _0024QeC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num) != null;
	}

	public bool _0024CEC(BattleGrid _1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024CEC(_1);
		}
		return false;
	}

	public int _0024dEC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024dEC();
		}
		return 0;
	}

	public int _0024DEC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024DEC();
		}
		return 0;
	}

	public int _0024eEC()
	{
		if (m_compMoveable != null)
		{
			return (int)(long)m_compPropertiesEntryCommon._0024AbC();
		}
		return 0;
	}

	public int _0024nI()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024Tw();
		}
		return 0;
	}

	public virtual List<BattleGridInfo4Move> _0024EEC()
	{
		return m_compCmdExec._0024EEC();
	}

	public void _0024fEC(int? _1 = null, string _1 = "")
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024fEC(_1, _1);
		}
	}

	public void _0024FEC()
	{
		if (m_compMoveable != null)
		{
			m_compMoveable._0024FEC();
		}
	}

	public bool _0024gEC(Grid2D _1, bool _1 = true)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024gEC(_1, _1);
		}
		return false;
	}

	public int _0024GEC()
	{
		return m_compMoveable._0024GEC();
	}

	public int _0024hEC()
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024hEC();
		}
		return 0;
	}

	public int _0024HEC(BattleGrid _1)
	{
		if (m_compMoveable != null)
		{
			return m_compMoveable._0024HEC(_1);
		}
		return 0;
	}

	public bool _0024iEC(int _1)
	{
		return m_compMoveable._0024iEC(_1);
	}

	public int _0024IEC()
	{
		return m_compMoveable._0024IEC();
	}

	public int _0024jEC()
	{
		return m_compMoveable._0024jEC();
	}

	public virtual List<BattleGridInfo4Move> _0024JEC()
	{
		return m_compMoveable._0024yKC();
	}

	public virtual List<BattleGridInfo4Select> _0024kEC()
	{
		return m_compCmdExec._0024kEC();
	}

	public virtual List<BattleGridInfo4Select> _0024KEC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024KEC(_1);
	}

	public virtual List<BattleGridInfo4Select> _0024lEC()
	{
		return m_compCmdExec._0024lEC();
	}

	public virtual List<BattleGridInfo4Select> _0024LEC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024LEC(_1);
	}

	public virtual List<BattleGridInfo4Attack> _0024mEC()
	{
		return m_compCmdExec._0024mEC();
	}

	public virtual List<BattleGridInfo4Attack> _0024MEC(ActorSkillBase _1)
	{
		return m_compCmdExec._0024MEC(_1);
	}

	public bool _0024nEC(FightCmd _1, bool _1 = false, bool _1 = false)
	{
		try
		{
			if (BattleAutoCastSkillManager.IsInAutoPlaying())
			{
				_1 = true;
			}
			if (!_1 && !_0024LbC())
			{
				DebugUtility._0024Pdb("ExecFightCmd cmd:{0} Exception actor has no actionChance", _1);
				throw new Exception("ExecFightCmd cmd:{0} Exception actor has no actionChance");
			}
			bool result = m_compCmdExec._0024nEC(_1, _1, _1);
			_0024mdC();
			return result;
		}
		catch (Exception ex)
		{
			DebugUtility._0024Pdb("ExecFightCmd cmd:{0} Exception:{1}", _1, ex);
			return false;
		}
	}

	public bool _0024NEC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compCmdExec._0024NEC(_1, _1, _1, out _1);
	}

	public bool _0024oEC(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = _1._0024CH();
		return _0024oI(configDataBattleGridTypeInfo);
	}

	public bool _0024NI(BattleGrid _1, List<Grid2D> _1 = null)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null && _1.Contains(_1._0024dH()))
		{
			return false;
		}
		if (!_1._0024fH(this))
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
			Grid2D grid2D = _1._0024dH();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i != 0 || j != 0)
					{
						Grid2D grid2D2 = new Grid2D(grid2D.X + i, grid2D.Y + j);
						BattleGrid battleGrid = m_actorEnv._0024rad(grid2D2);
						if (battleGrid == null)
						{
							return false;
						}
						if (_1 != null && _1.Contains(battleGrid._0024dH()))
						{
							return false;
						}
						if (!battleGrid._0024fH(this))
						{
							return false;
						}
						if (_1 != null)
						{
							list.Add(battleGrid._0024dH());
						}
					}
				}
			}
			_1?.AddRange(list);
		}
		_1?.Add(_1._0024dH());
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

	public override bool _0024YcC()
	{
		return _0024jI() == MoveType.MoveType_QingKuang;
	}

	public override long _0024lbC()
	{
		return ((long)(_0024DCC() ? 1 : 0) << 62) | ((long)(9 - _0024kbC()) << 56) | ((long)_0024KbC()._0024JHA() << 24) | ((long)_0024OI() << 12) | _0024EbC();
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
		m_compAction._0024ymC(_1, _1);
		_0024oDC(_0024EbC());
	}

	public void _0024QI(bool _1 = false, BattleActorBase _1 = null)
	{
		m_compAction._0024YmC(_1, _1);
		_0024oDC(_0024EbC());
	}

	public void _0024rI(int _1, bool _1 = false)
	{
		m_compAction._0024zmC(_1, _1);
	}

	public void _0024RI(int _1, IEnumerable<int> _1)
	{
		m_compAction._0024bMC(_1, _1);
	}

	public void _0024sI(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
		m_compAction._0024aMC(_1, _1, _1);
	}

	public void _0024SI(int _1)
	{
		m_compAction._0024ZmC(_1);
	}

	public void _0024tI(int _1)
	{
		m_compAction._0024AMC(_1);
	}

	public bool _0024OEC()
	{
		return m_compAction._0024OEC();
	}

	public void _0024pEC(bool _1)
	{
		m_compAction._0024pEC(_1);
	}

	public bool _0024PEC()
	{
		return m_compAction._0024PEC();
	}

	public bool _0024qEC()
	{
		return m_compAction._0024qEC();
	}

	public bool _0024QEC()
	{
		return m_compAction._0024QEC();
	}

	public bool _0024rEC()
	{
		return m_compAction._0024rEC();
	}

	public override bool _0024DCC(bool _1 = true)
	{
		return m_compAction._0024DCC(_1);
	}

	public bool _0024REC()
	{
		return m_compAction._0024REC();
	}

	public bool _0024sEC()
	{
		return m_compAction._0024sEC();
	}

	public virtual void _0024SEC()
	{
		m_compAction._0024SEC();
		m_isEnterBattle = false;
		_0024ei();
		if (_0024hg != null)
		{
			_0024hg(this);
		}
	}

	public void _0024tEC()
	{
		m_compAction._0024tEC();
	}

	public void _0024TEC()
	{
		m_compAction._0024TEC();
	}

	public void _0024uEC()
	{
		m_compAction._0024uEC();
	}

	public bool _0024UEC()
	{
		return m_compAction._0024UEC();
	}

	public void _0024vEC(bool _1 = true)
	{
		m_compAction._0024vEC(_1);
	}

	public void _0024VEC()
	{
		m_compAction._0024VEC();
	}

	public void _0024wEC(bool _1)
	{
		m_compAction._0024wEC(_1);
	}

	public bool _0024WEC()
	{
		return m_compAction._0024WEC();
	}

	public bool _0024xEC()
	{
		return m_compAction._0024xEC();
	}

	public void _0024XEC()
	{
		m_compAction._0024XEC();
	}

	public override void _0024jaC(int _1 = -1)
	{
		base._0024jaC(_1);
		_0024vAC();
		m_compAction._0024eMC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024fEC(null, "Init4EnterBattleFromStashed");
		}
		_0024uI();
		if (_1 >= 0)
		{
			_0024jcC(_1, 1, -1, BufSrcType.BuffApply, this, null, null, null);
		}
	}

	public override void _0024JaC()
	{
		base._0024JaC();
		_0024SEC();
	}

	public void _0024TI()
	{
		foreach (ActorBufBase item in m_compBufContainer._0024uBC())
		{
			item._0024ggC(this);
		}
	}

	public void _0024uI()
	{
		foreach (ActorBufExtraSkillListActionEnd item in _0024wBC<ActorBufExtraSkillListActionEnd>(BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			if (item != null && item.Config.ActiveBattleStageType == BattleStageType.BattleStageType_BattleTurnStart && item._0024ViC())
			{
				item._0024WFC();
				break;
			}
		}
		foreach (ActorBufBase item2 in _0024YBC(_0024Hg))
		{
			if (item2 is IActorBuf4Stash actorBuf4Stash)
			{
				actorBuf4Stash._0024KGC();
			}
		}
	}

	protected override void _0024kaC()
	{
		base._0024kaC();
		_0024vAC();
		m_compFightCtx._0024hKC();
		m_actorEnv._0024pab(this, _0024dBC(), GetCurrHp(), _1: true);
		m_compAction._0024eMC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024fEC(null, "Init4EnterBattleInternal");
		}
	}

	protected override void _0024KaC()
	{
		m_compEventDispatcher._0024qDC(this);
	}

	protected override void _0024laC()
	{
		m_compEventDispatcher._0024QDC(this);
	}

	public void _0024yEC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		m_compPerform._0024yEC(_1, _1, _1, _1);
	}

	public override void _0024dDC()
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024UfC();
		}
		base._0024dDC();
	}

	public virtual void _0024YEC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		if (m_compManualActionCtx != null)
		{
			m_compManualActionCtx._0024UfC();
		}
		m_compPerform._0024YEC(_1, _1, _1, _1);
	}

	public virtual void _0024zEC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		m_compPerform._0024zEC(_1, _1, _1, _1);
	}

	public bool _0024ZEC()
	{
		return m_compShield._0024ZEC();
	}

	public bool _0024afC()
	{
		return m_compShield._0024afC();
	}

	public bool _0024AfC()
	{
		return m_compShield._0024AfC();
	}

	public int _0024bfC()
	{
		return m_compShield._0024bfC();
	}

	public int _0024BfC()
	{
		return m_compShield._0024BfC();
	}

	public int _0024cfC()
	{
		return m_compShield._0024cfC();
	}

	public void _0024CfC(int _1)
	{
		m_compShield._0024CfC(_1);
	}

	public int _0024dfC()
	{
		return m_compShield._0024dfC();
	}

	public void _0024DfC()
	{
		m_compShield._0024DfC();
	}

	public int _0024efC(HealInfo _1)
	{
		return m_compShield._0024efC(_1);
	}

	public int _0024EfC()
	{
		return m_compShield._0024EfC();
	}

	public void _0024ffC(int _1)
	{
		m_compShield._0024ffC(_1);
	}

	public void _0024FfC(int _1)
	{
		m_compShield._0024FfC(_1);
	}

	public void _0024gfC()
	{
		m_compShield._0024gfC();
	}

	public override void _0024iBC()
	{
		m_compShield._0024iBC();
	}

	public int _0024GfC()
	{
		return m_compBattlePowerCommon._0024GfC();
	}

	public void _0024hfC()
	{
		m_compBattlePowerCommon._0024hfC();
	}

	public List<UTuple<BattleActorChar, BattleActorChar>> _0024HfC()
	{
		return m_compCountlessTies._0024HfC();
	}

	public List<BattleGrid> _0024ifC()
	{
		return m_compCountlessTies._0024ifC();
	}

	public List<BattleActorChar> _0024IfC(BattleGrid _1)
	{
		return m_compCountlessTies._0024IfC(_1);
	}

	public bool _0024jfC()
	{
		return m_compCountlessTies._0024jfC();
	}

	public bool _0024JfC()
	{
		return m_compCountlessTies._0024JfC();
	}

	public List<BattleActorChar> _0024kfC()
	{
		return m_compCountlessTies._0024kfC();
	}

	public virtual bool _0024KfC()
	{
		return false;
	}

	protected bool _0024UI()
	{
		if (!((BattleBase)m_actorEnv)._0024OyC()._0024MZc())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024KbC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (_0024kbC()._0024GyA())
		{
			return true;
		}
		if (battleTeamBase._0024PHA())
		{
			return true;
		}
		if (m_compBufContainer._0024tLC())
		{
			return true;
		}
		return false;
	}

	public virtual IEnumerable<BattleGrid> _0024lfC(Grid2D? _1 = null)
	{
		return EnumerableEmptyRefs.EmptyGrids;
	}

	public bool _0024vI()
	{
		if (!((BattleBase)m_actorEnv)._0024OyC()._0024MZc())
		{
			return false;
		}
		if (this is BattleActorWeatherBuf || this is BattleActorEnclosureBuf)
		{
			return false;
		}
		if (_0024KbC() == null)
		{
			return false;
		}
		if (_0024kbC()._0024GyA())
		{
			return false;
		}
		return true;
	}

	public void _0024VI(BattleGrid _1, BattleGrid _1)
	{
		if (_0024KfC())
		{
			((IBattleCompOwner)m_actorEnv)._0024RyC()._0024XUC(_1, _1);
		}
	}

	public bool _0024wI()
	{
		return ((BattleBase)m_actorEnv)._0024OyC()._0024pZc(this);
	}

	public virtual bool _0024LfC(List<BattleGrid> _1)
	{
		if (_0024WbC() == null)
		{
			return false;
		}
		if (_1.Contains(_0024WbC()))
		{
			return true;
		}
		if (_0024WbC()._0024nH())
		{
			foreach (BattleGrid item in _0024WbC()._0024lH())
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
		BattleGrid battleGrid = _0024WbC();
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 == battleGrid)
		{
			return true;
		}
		if (battleGrid._0024nH())
		{
			foreach (BattleGrid item in battleGrid._0024lH())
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
		if (_1 && !_0024KfC())
		{
			return true;
		}
		if (_1 == null)
		{
			_1 = ((BattleBase)m_actorEnv)._0024OyC();
		}
		if (!_1._0024MZc())
		{
			return true;
		}
		return _1._0024OZc().Contains(_1);
	}

	public bool _0024XI()
	{
		IBattleCompMap battleCompMap = ((BattleBase)m_actorEnv)._0024OyC();
		if (!battleCompMap._0024MZc())
		{
			return false;
		}
		List<BattleGrid> list = battleCompMap._0024OZc();
		BattleGrid battleGrid = _0024WbC();
		if (list.Contains(battleGrid))
		{
			return false;
		}
		if (_0024LI())
		{
			foreach (BattleGrid item in battleGrid._0024lH())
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
		((IBattleCompOwner)m_actorEnv)._0024RyC()._0024YUC();
	}

	private IBattleActorCompAttackableTarget _0024mfC()
	{
		return m_compAttackableTarget;
	}

	IBattleActorCompAttackableTarget IBattleActorCharCompOwner._0024ONC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mfC
		return this._0024mfC();
	}

	private IBattleActorCompMoveable _0024MfC()
	{
		return m_compMoveable;
	}

	IBattleActorCompMoveable IBattleActorCharCompOwner._0024pNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MfC
		return this._0024MfC();
	}

	public IBattleActorCompShield _0024nfC()
	{
		return m_compShield;
	}

	private IBattleActorCompAction _0024NfC()
	{
		return m_compAction;
	}

	IBattleActorCompAction IBattleActorCharCompOwner._0024RNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NfC
		return this._0024NfC();
	}

	public ICommonActorCompFaBao _0024ofC()
	{
		return m_compFaBaoCommon;
	}

	private IBattleActorCompCharCtx _0024OfC()
	{
		return m_compCharCtx;
	}

	IBattleActorCompCharCtx IBattleActorCharCompOwner._0024oNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OfC
		return this._0024OfC();
	}

	private IBattleActorCompSkill4Char _0024pfC()
	{
		return m_compSkill4Char;
	}

	IBattleActorCompSkill4Char IBattleActorCharCompOwner._0024PNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pfC
		return this._0024pfC();
	}

	private IBattleActorCompSkillEnv4Char _0024PfC()
	{
		return m_compSkillEnv4Char;
	}

	IBattleActorCompSkillEnv4Char IBattleActorCharCompOwner._0024qNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PfC
		return this._0024PfC();
	}

	public IBattleActorCompBufTriggerProcess _0024qfC()
	{
		return m_compBufTriggerProcess;
	}

	private IBattleActorCompCmdExec _0024QfC()
	{
		return m_compCmdExec;
	}

	IBattleActorCompCmdExec IBattleActorCharCompOwner._0024QNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QfC
		return this._0024QfC();
	}

	private IBattleActorCompAI4Char _0024rfC()
	{
		return m_compAI4Char;
	}

	IBattleActorCompAI4Char IBattleActorCharCompOwner._0024rNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rfC
		return this._0024rfC();
	}

	private IBattleActorCompFaBaoEquip _0024RfC()
	{
		return m_compFaBaoEquip;
	}

	IBattleActorCompFaBaoEquip IBattleActorCharCompOwner._0024sNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RfC
		return this._0024RfC();
	}

	private IBattleActorCompSBSectOrgan _0024sfC()
	{
		return m_compOrgan;
	}

	IBattleActorCompSBSectOrgan IBattleActorCharCompOwner._0024SNC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sfC
		return this._0024sfC();
	}

	public IBattleActorCompExtraHpBar _0024SfC()
	{
		return m_compExtraHpBar;
	}

	public IBattleActorCompRider _0024tfC()
	{
		return m_compRider;
	}

	public TeamAIType _0024YI()
	{
		return m_compBasicCtx._0024KbC()._0024tHA();
	}

	public bool _0024TfC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024TfC();
	}

	public bool _0024ufC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024ufC();
	}

	public bool _0024UfC()
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024UfC();
	}

	public List<BattleGridInfo4Move> _0024zI()
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return m_compManualActionCtx._0024EEC();
	}

	public List<BattleGridInfo4Select> _0024ZI()
	{
		return _0024aj(_0024UeC());
	}

	public List<BattleGridInfo4Select> _0024aj(ActorSkillBase _1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return m_compManualActionCtx._0024KEC(_1);
	}

	public List<BattleGridInfo4Attack> _0024Aj()
	{
		return _0024bj(_0024UeC());
	}

	public List<BattleGridInfo4Attack> _0024bj(ActorSkillBase _1)
	{
		if (m_compManualActionCtx == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		return m_compManualActionCtx._0024MEC(_1);
	}

	public bool _0024vfC(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return false;
		}
		return m_compManualActionCtx._0024vfC(_1);
	}

	public IEnumerable<BattleGrid> _0024Bj(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024mMC(_1);
	}

	public bool _0024VfC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024VfC(_1, _1, _1, _1, out _1, _1, _1);
	}

	public bool _0024wfC(Grid2D _1, bool _1, out int _1)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024wfC(_1, _1, out _1);
	}

	public bool _0024WfC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (m_compManualActionCtx == null)
		{
			_1 = 1009;
			return false;
		}
		return m_compManualActionCtx._0024WfC(_1, _1, _1, out _1);
	}

	private IEnumerable<BattleGrid> _0024xfC(Grid2D _1)
	{
		if (m_compManualActionCtx == null)
		{
			return Enumerable.Empty<BattleGrid>();
		}
		return m_compManualActionCtx._0024mMC(_1);
	}

	IEnumerable<BattleGrid> IBattleActorManualActionCtx._0024mMC(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xfC
		return this._0024xfC(_1);
	}

	public bool _0024XfC(Grid2D _1, out int _1)
	{
		return m_compManualActionCtx._0024XfC(_1, out _1);
	}

	public ControllerId _0024yfC()
	{
		return m_compControl._0024yfC();
	}

	public void _0024YfC(ControllerId _1)
	{
		m_compControl._0024YfC(_1);
	}

	public int _0024zfC()
	{
		return m_compInnerPowerCommon._0024zfC();
	}

	public List<int> _0024ZfC()
	{
		return m_compInnerPowerCommon._0024ZfC();
	}

	public bool _0024aFC()
	{
		return m_compInnerPowerCommon._0024aFC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024AFC()
	{
		return m_compInnerPowerCommon._0024AFC();
	}

	public bool _0024bFC()
	{
		return m_compInnerPowerCommon._0024bFC();
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024BFC(int _1)
	{
		return m_compInnerPowerCommon._0024BFC(_1);
	}

	public bool _0024cFC()
	{
		return m_compInnerPowerCommon._0024cFC();
	}

	public void _0024CFC(int _1, int _1)
	{
		m_compOrgan._0024CFC(_1, _1);
	}

	public bool _0024dFC()
	{
		return m_compOrgan._0024dFC();
	}

	public int _0024DFC()
	{
		return m_compOrgan._0024DFC();
	}

	public int _0024eFC()
	{
		return m_compOrgan._0024eFC();
	}

	public SBSectOrganType _0024EFC()
	{
		return m_compOrgan._0024EFC();
	}

	public int _0024fFC()
	{
		return m_compExtraHpBar._0024fFC();
	}

	public int _0024FFC()
	{
		return m_compExtraHpBar._0024FFC();
	}

	public bool _0024gFC()
	{
		return m_compRider._0024gFC();
	}

	public int _0024GFC()
	{
		return m_compRider._0024GFC();
	}

	public override void _0024qDC(BattleActorChar _1)
	{
		m_actorEnv._0024pAd(new BattleEventOnActorEnterBattle(this));
	}

	public override void _0024QDC(BattleActorChar _1)
	{
		m_actorEnv._0024pAd(new BattleEventOnActorLeaveBattle(this));
	}

	public override void _0024heC()
	{
		base._0024heC();
		if (m_compMoveable != null)
		{
			m_compMoveable._0024bW();
		}
		m_actorEnv._0024bab();
		m_actorEnv._0024iZC();
		foreach (ActorBufBase item in _0024vBC())
		{
			_0024JcC(item);
		}
		m_actorEnv._0024bab();
		m_actorEnv._0024iZC();
	}

	public override void _0024PaC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorActionEnd:
		{
			BattleActorChar actor = (_1 as BattleEventOnActorActionEnd).Actor;
			if (actor == null || m_actorEnv._0024FzC() == null)
			{
				break;
			}
			if (_0024KbC()._0024QHA() == actor._0024KbC()._0024QHA() && m_actorEnv._0024FzC()._0024QHA() == actor._0024KbC()._0024QHA() && (m_masterActor == null || !m_masterActor._0024qeC()) && (MasterID == actor._0024EbC() || actor.MasterID == _0024EbC() || (MasterID != 0 && MasterID == actor.MasterID)) && !_0024PEC() && _0024LbC())
			{
				bool flag = false;
				bool flag2 = true;
				if (MasterID == actor._0024EbC())
				{
					flag = _0024UEC();
				}
				else if (actor.MasterID == _0024EbC())
				{
					flag = actor._0024UEC();
				}
				else if (MasterID != 0 && MasterID == actor.MasterID)
				{
					flag = actor._0024UEC() || _0024UEC();
					flag2 = false;
				}
				if (!flag)
				{
					m_compAction._0024vEC(flag2);
				}
			}
			if (actor != this && m_compMoveable != null)
			{
				m_compMoveable._0024fEC(null, $"EventOnActorActionEnd actorId={actor._0024EbC()}");
			}
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024fEC(null, "EventTeamActive");
			}
			break;
		case BattleEventType.BattleEventType_ActorShareHp:
			m_compBufContainer._0024KLC(_1);
			break;
		case BattleEventType.BattleEventType_OnActorActionExec:
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = _1 as BattleEventOnActorActionExec;
			m_compRider._0024TMC(battleEventOnActorActionExec.Actor);
			break;
		}
		default:
			base._0024PaC(_1);
			break;
		}
	}

	public List<string> _0024cj()
	{
		return ((BattleActorCompAI)m_compAI)._0024maA();
	}

	public void _0024Cj(MoveType? _1)
	{
		m_compCharCtx._0024DKC(_1);
	}

	public BattleGrid _0024dj(Grid2D _1)
	{
		BattleGrid result = null;
		GridUtility._0024Df(m_compSkillEnv4Char._0024OmC(), _1, 1, (BattleGrid battleGrid) =>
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

	public abstract bool _0024hFC(FightCmdType _1, out int _1);

	public virtual bool _0024HFC()
	{
		return true;
	}

	private bool _0024Dj()
	{
		return m_actorEnv._0024Qzc() == BattleType.BattleType_FengShen;
	}

	private bool _0024ej()
	{
		return m_actorEnv._0024Qzc() == BattleType.BattleType_SkillEffectPreview;
	}

	public List<int> _0024Ej()
	{
		if (_0024DbC() != BattleActorSourceType.Formation)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_0024zDC() && _0024kbC()._0024hyA())
		{
			CharInstanceInfo charInstanceInfo = _0024mI();
			List<int> list = null;
			{
				foreach (BattleTeamBase item in m_actorEnv._0024HqC(_0024kbC()))
				{
					List<int> list2 = item._0024miA(charInstanceInfo.SourceFrom);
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
		return _0024KbC()._0024miA(charInstanceInfo2.SourceFrom);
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
			_1 = _0024pbC();
			_1 = _1._0024pbC();
			return Grid2D._0024Afb(_1, _1);
		}
		List<Grid2D> list = new List<Grid2D>();
		if (_0024LI())
		{
			foreach (BattleGrid item in _0024WbC()._0024lH())
			{
				list.Add(item._0024dH());
			}
		}
		else
		{
			list.Add(_0024pbC());
		}
		List<Grid2D> list2 = new List<Grid2D>();
		if (_1._0024LI())
		{
			foreach (BattleGrid item2 in _1._0024WbC()._0024lH())
			{
				list2.Add(item2._0024dH());
			}
		}
		else
		{
			list2.Add(_1._0024pbC());
		}
		foreach (Grid2D item3 in list)
		{
			foreach (Grid2D item4 in list2)
			{
				if (Grid2D._0024Afb(item3, item4))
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
			_1 = _0024pbC();
			return Grid2D._0024Afb(_1, _1);
		}
		foreach (BattleGrid item in _0024WbC()._0024lH())
		{
			_1 = item._0024dH();
			if (Grid2D._0024Afb(_1, _1))
			{
				return true;
			}
		}
		return false;
	}
}
