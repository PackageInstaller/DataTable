using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Lens.Gameplay.Tools;
using Lens.Gameplay.World;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBattlePetSkillMobile : UIModule, ISkillCdTimerListener
{
	private enum JointStrikeSkillBtnStatusEnum
	{
		Idle,
		AnimPlaying,
		ReleaseSkill
	}

	protected const string IMG_PET_BREAK_SKILL = "img_petBreakSkill";

	protected const string TXT_SKILL_CD_PET = "txt_skillCdPet";

	protected const string FILL_MASK_SKILL_PET = "fill_maskSkillPet";

	protected const string GO_SKILL_PET_CD = "go_skillPetCd";

	protected const string TOGGLE_IS_PET_PUZZLE = "toggle_isPetPuzzle";

	protected const string GO_PET = "go_pet";

	protected const string IMG_PET = "img_pet";

	protected const string FILL_AMOUNT_LONG_PRESS = "fillAmount_longPress";

	protected const string GO_PET_DEAD = "go_petDead";

	protected const string GO_PET_BREAK = "go_petBreak";

	protected const string ANIM_BREAK_PLAY_ANIMATION = "anim_break_playAnimation";

	protected const string GO_PET_SKILL_CAN_USE_EFT = "go_PetSkillCanUseEft";

	protected const string ON_CLICK_PET_BREAK_SKILL = "onClick_petBreakSkill";

	protected const string ANIM_BREAK_END = "anim_break_end";

	protected const string ON_DOWN_PET_SKILL = "onDown_petSkill";

	protected const string ON_UP_PET_SKILL = "onUp_petSkill";

	protected const string FILL_SKILL_ULTIMATE = "fill_skillUltimate";

	protected const string GO_SKILL_FILL = "go_skill_fill";

	protected const string GO_BREAK_COUNTDOWN = "go_breakCountdown";

	protected const string FILL_BREAK_COUNTDOWN = "fill_breakCountdown";

	protected const string COLOR_BREAK_FILL = "color_breakFill";

	protected const string GO_TUNING = "go_tuning";

	protected const string GO_TUNINGLOOP = "go_tuningloop";

	protected LImageBinderWrap<string> m_imgPetBreakSkill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillCdPet;

	protected LImageBinderWrapFloat m_fillMaskSkillPet;

	protected GameObjectBinderWrapBool m_goSkillPetCd;

	protected LToggleBinderWrapBool m_toggleIsPetPuzzle;

	protected GameObjectBinderWrapBool m_goPet;

	protected LImageBinderWrap<string> m_imgPet;

	protected LImageBinderWrapFloat m_fillAmountLongPress;

	protected GameObjectBinderWrapBool m_goPetDead;

	protected GameObjectBinderWrapBool m_goPetBreak;

	protected LAnimationBinderWrap<string> m_animBreakPlayAnimation;

	protected GameObjectBinderWrapBool m_goPetSkillCanUseEft;

	protected LButtonBinderWrap<UnityAction> m_onClickPetBreakSkill;

	protected LAnimationBinderWrap<UnityAction<string>> m_animBreakEnd;

	protected LButtonBinderWrap<UnityAction> m_onDownPetSkill;

	protected LButtonBinderWrap<UnityAction> m_onUpPetSkill;

	protected LImageBinderWrapFloat m_fillSkillUltimate;

	protected GameObjectBinderWrapBool m_goSkillFill;

	protected GameObjectBinderWrapBool m_goBreakCountdown;

	protected LImageBinderWrapFloat m_fillBreakCountdown;

	protected LImageBinderWrapColor m_colorBreakFill;

	protected GameObjectBinderWrapBool m_goTuning;

	protected GameObjectBinderWrapBool m_goTuningloop;

	protected const string BG_KEY = "BgKey";

	protected const string ULTIMATE_SKILL_ANIM = "ultimateSkillAnim";

	protected const string ULTIMATE_SKILL_BTN = "ultimateSkillBtn";

	protected const string PET_BREAK_SKILL_BTN = "petBreakSkillBtn";

	protected const string ICON_CANVAS_GROUP = "iconCanvasGroup";

	protected const string ANIM_TUNING = "anim_tuning";

	protected const string ANIM_TUNINGLOOP = "anim_tuningloop";

	protected Animator m_ultimateSkillAnim;

	protected LButton m_ultimateSkillBtn;

	protected LButton m_petBreakBtn;

	protected CanvasGroup m_iconCanvasGroup;

	protected Animation m_animTuning;

	protected Animation m_animTuningloop;

	protected RectTransform m_bgKey;

	private SkillProperty.Skill m_BoundPetUltraSkill;

	private SkillProperty.Skill m_BoundPetJointSkill;

	private int m_BoundPetEntityId = -1;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private Lens.Gameplay.Modules.BigWorld.PetData m_BoundPetData;

	private const string ANIM_BREAK_COUNTDOWN = "anim_breakCountdown";

	private static readonly Color BreakFillColorRed = new Color(246f / 255f, 111f / 255f, 111f / 255f);

	private static readonly Color BreakFillColorYellow = new Color(243f / 255f, 226f / 255f, 41f / 255f);

	private static readonly Color BreakFillColorGreen = new Color(45f / 255f, 234f / 255f, 156f / 255f);

	private TimerComponent _timer;

	private JointStrikeSkillBtnStatusEnum _jointStrikeSkillBtnStatus;

	private bool _bShowGoPetDead;

	private bool _bShowGoSkillPetCd;

	private bool _bShowGoPetBreak;

	private bool _bShowGoTuning;

	private bool _bShowGoTuningloop;

	private float _fillMaskSkillPet;

	private float _fillSkillUltimate;

	private bool _bInited;

	private bool _skillUltimate;

	private bool _skillPlayAnim;

	private bool _isPetPuzzle;

	private float _breakCountdownTotal;

	private float _breakCountdownRemain;

	private int _breakCountdownPhase;

	private bool _breakCountdownExpired;

	private bool b_isShortPressing;

	private const float NoAudioDurationAfterShow = 0.5f;

	private float _lastOnShowUnscaledTime = -999f;

	private EHeroUltimateOverLimitState _overLimitState;

	private int heroUltraSkillId;

	private int m_petSafeLongPressFingerId = -1;

	private bool m_petSafeLongPressActive;

	private SkillCdTimer m_skillCdTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgKey = bind.GetComponent<RectTransform>("BgKey");
		m_ultimateSkillAnim = bind.GetComponent<Animator>("ultimateSkillAnim");
		m_ultimateSkillBtn = bind.GetComponent<LButton>("ultimateSkillBtn");
		m_petBreakBtn = bind.GetComponent<LButton>("petBreakSkillBtn");
		m_iconCanvasGroup = bind.GetComponent<CanvasGroup>("iconCanvasGroup");
		m_animTuning = bind.GetComponent<Animation>("anim_tuning");
		m_animTuningloop = bind.GetComponent<Animation>("anim_tuningloop");
		m_imgPetBreakSkill = new LImageBinderWrap<string>("img_petBreakSkill", bind);
		m_txtSkillCdPet = new LTextMeshProUGUIBinderWrap<string>("txt_skillCdPet", bind);
		m_fillMaskSkillPet = new LImageBinderWrapFloat("fill_maskSkillPet", bind);
		m_goSkillPetCd = new GameObjectBinderWrapBool("go_skillPetCd", bind);
		m_toggleIsPetPuzzle = new LToggleBinderWrapBool("toggle_isPetPuzzle", bind);
		m_goPet = new GameObjectBinderWrapBool("go_pet", bind);
		m_imgPet = new LImageBinderWrap<string>("img_pet", bind);
		m_fillAmountLongPress = new LImageBinderWrapFloat("fillAmount_longPress", bind);
		m_goPetDead = new GameObjectBinderWrapBool("go_petDead", bind);
		m_goPetBreak = new GameObjectBinderWrapBool("go_petBreak", bind);
		m_animBreakPlayAnimation = new LAnimationBinderWrap<string>("anim_break_playAnimation", bind);
		m_goPetSkillCanUseEft = new GameObjectBinderWrapBool("go_PetSkillCanUseEft", bind);
		m_onClickPetBreakSkill = new LButtonBinderWrap<UnityAction>("onClick_petBreakSkill", bind);
		m_animBreakEnd = new LAnimationBinderWrap<UnityAction<string>>("anim_break_end", bind);
		m_onDownPetSkill = new LButtonBinderWrap<UnityAction>("onDown_petSkill", bind);
		m_onUpPetSkill = new LButtonBinderWrap<UnityAction>("onUp_petSkill", bind);
		m_fillSkillUltimate = new LImageBinderWrapFloat("fill_skillUltimate", bind);
		m_goSkillFill = new GameObjectBinderWrapBool("go_skill_fill", bind);
		m_goBreakCountdown = new GameObjectBinderWrapBool("go_breakCountdown", bind);
		m_fillBreakCountdown = new LImageBinderWrapFloat("fill_breakCountdown", bind);
		m_colorBreakFill = new LImageBinderWrapColor("color_breakFill", bind);
		m_goTuning = new GameObjectBinderWrapBool("go_tuning", bind);
		m_goTuningloop = new GameObjectBinderWrapBool("go_tuningloop", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_onDownPetSkill.Add = OnDown_PetSkill;
		m_onUpPetSkill.Add = OnUp_PetSkill;
		m_onClickPetBreakSkill.Add = OnClick_PetBreakSkill;
		m_animBreakEnd.Add = OnAnimationEnd_PetBreak;
		m_goPetDead.Value = false;
		_bShowGoPetDead = false;
		m_goSkillPetCd.Value = false;
		_bShowGoSkillPetCd = false;
		m_goPetBreak.Value = false;
		_bShowGoPetBreak = false;
		m_goBreakCountdown.Value = false;
		m_fillBreakCountdown.Value = 1f;
		m_colorBreakFill.Value = BreakFillColorGreen;
		TDGame data = TDGameTable.GetData("PET_BREAKSKILL_TIMER");
		_breakCountdownTotal = ((data != null) ? (float.Parse(data.value) / 1000f) : 5f);
		_breakCountdownRemain = 0f;
		_breakCountdownPhase = 0;
		_breakCountdownExpired = false;
		m_fillMaskSkillPet.Value = 0f;
		_fillMaskSkillPet = 0f;
		m_fillSkillUltimate.Value = 0f;
		_fillSkillUltimate = 0f;
		_skillUltimate = false;
		_skillPlayAnim = false;
		bind.SetBool("go_tuning", val: false);
		bind.SetBool("go_tuningloop", val: false);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 24, 5, gameObject.transform as RectTransform, new Vector3(0f, -65f, 0f), 1f, LuaCallMode.Self);
		if (m_bgKey != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainPetBreakSkill", 5, m_bgKey, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	public override void OnOpen()
	{
		RegisterListeners();
		_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
		RefreshSkillIcon();
		ConfigTouch(operate: true);
		OnMainControlSet(EPlayerEvent.ESetMainControl, null);
	}

	public override void OnShow()
	{
		ResetEffect();
		_lastOnShowUnscaledTime = Time.unscaledTime;
		RefreshSkillIcon(needAudio: false);
	}

	private void ConfigTouch(bool operate)
	{
		if (operate)
		{
			ScreenTouch.OnUI_SafeLongTapStart += OnUILongTap;
			ScreenTouch.OnUI_SafeLongTapEnd += OnUISafeLongTapEnd;
			return;
		}
		ScreenTouch.OnUI_SafeLongTapStart -= OnUILongTap;
		ScreenTouch.OnUI_SafeLongTapEnd -= OnUISafeLongTapEnd;
		m_petSafeLongPressFingerId = -1;
		m_petSafeLongPressActive = false;
	}

	private void OnUILongTap(Gesture gesture)
	{
		if (gesture == null || gesture.go == null || !gesture.go.transform.IsChildOf(gameObject.transform))
		{
			return;
		}
		b_isShortPressing = false;
		m_petSafeLongPressFingerId = gesture.fingerId;
		m_petSafeLongPressActive = true;
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.2f, () =>
		{
			m_petSafeLongPressActive = false;
			if (!BattleManager.IsInBattle(EntityManager.MainPlayer) && !AzurWorld.IntegrateMgr.SystemUnlockModule.CheckIsDisableSystem(155, noTip: true) && !AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Pet) && !SkillInputUtil.CheckSkillInAirShip(Lens.Gameplay.World.ESkillType.Skill1))
			{
				UIManager.Open("pagePetDecryptRoulette");
			}
		});
	}

	private void OnUISafeLongTapEnd(Gesture gesture)
	{
		if (m_petSafeLongPressActive && gesture != null && gesture.fingerId == m_petSafeLongPressFingerId)
		{
			m_petSafeLongPressActive = false;
			m_petSafeLongPressFingerId = -1;
			AzurWorld.FlymsgManager.StopLongPress();
		}
	}

	private Lens.Gameplay.Modules.BigWorld.HeroData GetHeroData()
	{
		return (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data;
	}

	private Lens.Gameplay.Modules.BigWorld.PetData GetPetData()
	{
		return GetHeroData()?.petEntity?.GetEntity<PetEntity>()?.data;
	}

	private void OnPetAddOrRemove(EEventType type, BaseEventArgs args)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		if (heroData == null)
		{
			MarkDirty();
		}
		else if (heroData.entityId != (args as TriggerElementTargetUpdateArgs)?.heroEntityId)
		{
			MarkDirty();
		}
		else
		{
			TryRefreshPet();
		}
	}

	private void TryRefreshPet(bool needAudio = true)
	{
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		if (m_BoundPetEntityId != (petData?.entityId ?? (-1)))
		{
			RemovePetEvent(m_BoundPetData);
			m_BoundPetData = petData;
			m_BoundPetEntityId = petData?.entityId ?? (-1);
			_bInited = false;
			CancelPetLongPress();
			ClearPetLinkTimer();
			ResetUltimateSkillTimer();
			ResetJointStrikeState();
			RegisterPetEvent(petData);
		}
		SkillProperty.Skill skill = petData?.skillProperty.GetSkillBySlot(206);
		SkillProperty.Skill skill2 = petData?.skillProperty.GetSkillBySlot(601);
		if (m_BoundPetUltraSkill != skill || m_BoundPetJointSkill != skill2)
		{
			_bInited = false;
			m_BoundPetUltraSkill = skill;
			m_BoundPetJointSkill = skill2;
		}
		if (petData == null)
		{
			RefreshSkillIcon(needAudio);
			MarkDirty();
			return;
		}
		OnPetAliveStateChanged(EEntityAliveState.Alive, petData.aliveState);
		if (petData.aliveState != EEntityAliveState.Reborn)
		{
			OnPetSpHpChanged(EAliveSpHpChangeType.SpChange, 0);
		}
		RefreshSkillIcon(needAudio);
	}

	private void OnSkillRefresh(EBattleEvents battleEvent, VarList args)
	{
		if (battleEvent == EBattleEvents.SkillUIRefreshEvent && args.GetObject(0) is SkillUIEventProcess.SkillUIEventInfo { eventType: SkillUIEventProcess.ESkillUIEventType.OnStopSkill } skillUIEventInfo)
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data;
			if (heroData != null && skillUIEventInfo.intArg == heroUltraSkillId && skillUIEventInfo.entityId == heroData.entityId)
			{
				MarkDirty();
			}
		}
	}

	private void RegisterPetEvent(Lens.Gameplay.Modules.BigWorld.PetData petData)
	{
		if (petData != null)
		{
			petData.RegisterAliveStateChangeEvent(OnPetAliveStateChanged);
			petData.RegisterPetBreakTargetChangeEvent(OnBreakTargetChanged);
			petData.RegisterJointStrikeTypeChangeEvent(OnStrikeTypeChanged);
			petData.aliveProperty.RegisterSpHpChangeEvent(OnPetSpHpChanged);
		}
	}

	private void RemovePetEvent(Lens.Gameplay.Modules.BigWorld.PetData petData)
	{
		if (petData != null)
		{
			petData.RemoveAliveStateChangeEvent(OnPetAliveStateChanged);
			petData.RemovePetBreakTargetChangeEvent(OnBreakTargetChanged);
			petData.RemoveJointStrikeTypeChangeEvent(OnStrikeTypeChanged);
			petData.aliveProperty.RemoveSpHpChangeEvent(OnPetSpHpChanged);
		}
	}

	private void OnPetAliveStateChanged(EEntityAliveState oldState, EEntityAliveState newState)
	{
		OnPetSpHpChanged(EAliveSpHpChangeType.SpChange, 0);
		MarkDirty();
	}

	private void OnPetSpHpChanged(EAliveSpHpChangeType changeType, int _)
	{
		if (changeType != EAliveSpHpChangeType.SpChange)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		if (petData != null)
		{
			AliveProperty aliveProperty = petData.aliveProperty;
			float maxSp = aliveProperty.maxSp;
			float num = aliveProperty.sp / (maxSp * 1f);
			if (math.abs(_fillSkillUltimate - num) > 0.01f)
			{
				m_fillSkillUltimate.Value = num;
				_fillSkillUltimate = num;
			}
			MarkDirty();
		}
	}

	private void OnBreakTargetChanged(bool hasTarget)
	{
		MarkDirty();
	}

	private void OnStrikeTypeChanged(EPetJoinStrikeType oldType, EPetJoinStrikeType newType)
	{
		if (oldType == EPetJoinStrikeType.KinsAtk && newType == EPetJoinStrikeType.Break && _bShowGoPetBreak && _jointStrikeSkillBtnStatus == JointStrikeSkillBtnStatusEnum.Idle)
		{
			ResetJointStrikeState();
		}
		MarkDirty();
	}

	private void MarkDirty()
	{
		if (!_timer.FindTimer("ModuleBattlePetSkillMobile.Refresh"))
		{
			_timer.AddTimerOnce("ModuleBattlePetSkillMobile.Refresh", Refresh, 0f);
		}
	}

	private void Refresh(float deltaTime)
	{
		EntityHandle entityHandle = GetHeroData()?.petEntity;
		PetEntity petEntity = entityHandle?.GetEntity<PetEntity>();
		Lens.Gameplay.Modules.BigWorld.PetData petData = petEntity?.data;
		bool flag = false;
		if (entityHandle != null && petData != null)
		{
			if (petData.aliveState == EEntityAliveState.Reborn)
			{
				if (!_bShowGoPetDead)
				{
					_bShowGoPetDead = true;
					PlayCostAnim();
					m_goPetDead.Value = true;
				}
				if (_bShowGoSkillPetCd)
				{
					_bShowGoSkillPetCd = false;
					m_goSkillPetCd.Value = false;
				}
				if (_bShowGoPetBreak)
				{
					_bShowGoPetBreak = false;
					m_goPetBreak.Value = false;
					StopBreakCountdown();
				}
			}
			else
			{
				AliveProperty aliveProperty = petData.aliveProperty;
				bool flag2 = false;
				if (aliveProperty != null)
				{
					float maxSp = aliveProperty.maxSp;
					if (aliveProperty.sp >= maxSp)
					{
						m_fillSkillUltimate.Value = 1f;
						_fillSkillUltimate = 1f;
						flag2 = true;
					}
					if (_bShowGoPetDead)
					{
						_bShowGoPetDead = false;
						m_goPetDead.Value = false;
					}
					m_iconCanvasGroup.alpha = ((!flag2 && !_isPetPuzzle) ? 0.3f : 1f);
					DoEffectSkillUltimate(flag2);
				}
				flag = petData.existPetBreakTarget && BattleManager.IsInBattle(entityHandle);
			}
		}
		else
		{
			DoEffectSkillUltimate(flag: false);
			m_fillSkillUltimate.Value = 0f;
			_fillSkillUltimate = 0f;
			_fillMaskSkillPet = 0f;
			m_fillMaskSkillPet.Value = 0f;
			if (_bShowGoSkillPetCd)
			{
				_bShowGoSkillPetCd = false;
				m_goSkillPetCd.Value = false;
			}
		}
		if ((!_bShowGoPetBreak && !_bShowGoPetDead) & flag)
		{
			_bShowGoPetBreak = true;
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
			m_goPetBreak.Value = true;
			if (petEntity != null && petData != null)
			{
				SkillUtility.PetBreakReadyFx(entityHandle);
			}
			StartBreakCountdown();
		}
		else if (_bShowGoPetBreak & flag)
		{
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
			StartBreakCountdown();
		}
		else if (_bShowGoPetBreak && !flag && _jointStrikeSkillBtnStatus == JointStrikeSkillBtnStatusEnum.Idle)
		{
			m_animBreakPlayAnimation.Value = "anim_battle_petlink_cost_N";
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.AnimPlaying;
			StopBreakCountdown();
		}
		_bInited = true;
	}

	private void OnSkillCdTimer(float deltaTime)
	{
		if (!_skillUltimate)
		{
			HideCdTimer();
			return;
		}
		PetEntity petEntity = (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data?.petEntity)?.GetEntity<PetEntity>();
		if (petEntity == null)
		{
			HideCdTimer();
			return;
		}
		float num = petEntity.PetUltimateCdTime(out var totalTime);
		if (num <= 0f || PuzzleManager.HaveCanTriggerPuzzle())
		{
			if (_bShowGoSkillPetCd)
			{
				_bShowGoSkillPetCd = false;
				m_goSkillPetCd.Value = false;
				if (_bInited)
				{
					m_goPetSkillCanUseEft.Value = false;
					m_goPetSkillCanUseEft.Value = true;
				}
			}
			if (_fillMaskSkillPet > 0.001f)
			{
				_fillMaskSkillPet = 0f;
				m_fillMaskSkillPet.Value = 0f;
			}
			if (_skillPlayAnim)
			{
				_skillPlayAnim = false;
				m_ultimateSkillAnim.SetBool("UltReady", value: true);
			}
		}
		else
		{
			if (!_bShowGoSkillPetCd)
			{
				_bShowGoSkillPetCd = true;
				m_goSkillPetCd.Value = true;
			}
			m_txtSkillCdPet.Value = math.round(num).ToString();
			float num2 = num / totalTime;
			if (math.abs(_fillMaskSkillPet - num2) > 0.001f)
			{
				_fillMaskSkillPet = num2;
				m_fillMaskSkillPet.Value = num2;
			}
		}
	}

	private void HideCdTimer()
	{
		if (_bShowGoSkillPetCd)
		{
			_bShowGoSkillPetCd = false;
			m_goSkillPetCd.Value = false;
			if (_bInited)
			{
				m_goPetSkillCanUseEft.Value = false;
				m_goPetSkillCanUseEft.Value = true;
			}
		}
		if (_fillMaskSkillPet > 0.001f)
		{
			_fillMaskSkillPet = 0f;
			m_fillMaskSkillPet.Value = 0f;
		}
	}

	private void OnSwitchPuzzleIconTimer(float deltaTime)
	{
		_isPetPuzzle = PuzzleManager.HaveCanTriggerPuzzle();
		m_toggleIsPetPuzzle.Value = _isPetPuzzle;
		MarkDirty();
	}

	private void RefreshSkillIcon(bool needAudio = true)
	{
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		if (petData == null)
		{
			m_imgPet.Value = string.Empty;
			m_imgPetBreakSkill.Value = string.Empty;
			m_goPet.Value = false;
			ClearSwitchPuzzleIconTimer();
			return;
		}
		SkillProperty.Skill skillBySlot = petData.skillProperty.GetSkillBySlot(601);
		m_imgPetBreakSkill.Value = ((skillBySlot != null) ? TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id).battleSkillIcon[0] : string.Empty);
		SkillProperty.Skill skillBySlot2 = petData.skillProperty.GetSkillBySlot(206);
		if (skillBySlot2 == null)
		{
			m_imgPet.Value = string.Empty;
			m_goPet.Value = false;
			ClearSwitchPuzzleIconTimer();
			return;
		}
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot2.id);
		m_goPet.Value = true;
		m_imgPet.Value = data.battleSkillIcon[0];
		ClearSwitchPuzzleIconTimer();
		if (PuzzleManager.HaveCanTriggerPuzzle())
		{
			if (needAudio)
			{
				AudioManager.Play("Play_SFX_System_UI_Puzzle_Hint_Appear");
			}
			m_ultimateSkillAnim.SetBool("PetPuzzleActive", value: true);
			m_goSkillFill.Value = false;
		}
		else
		{
			m_ultimateSkillAnim.SetBool("PetPuzzleActive", value: false);
			m_goSkillFill.Value = true;
		}
		_timer.AddTimerOnce("SwitchPuzzleIconTimer", OnSwitchPuzzleIconTimer, 0.1f);
	}

	private bool CheckGoPetSkillShow()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.Check(155))
		{
			return !BattleManager.IsInBattle(EntityManager.MainPlayer);
		}
		return false;
	}

	private void ClearPetLinkTimer()
	{
		if (_timer.FindTimer("PetLinkTimer"))
		{
			_timer.RemoveTimer("PetLinkTimer");
		}
	}

	private void ClearSwitchPuzzleIconTimer()
	{
		if (_timer.FindTimer("SwitchPuzzleIconTimer"))
		{
			_timer.RemoveTimer("SwitchPuzzleIconTimer");
		}
	}

	private bool IsBreakPointTriggered()
	{
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		if (petData == null)
		{
			return false;
		}
		return petData.jointStrikeType == EPetJoinStrikeType.Break;
	}

	private void StartBreakCountdown()
	{
		_timer.RemoveTimer("ModuleBattlePetSkillMobile.StopBreakCountdown");
		if (IsBreakPointTriggered())
		{
			_breakCountdownPhase = 0;
			m_goBreakCountdown.Value = false;
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		_breakCountdownRemain = ((petData != null && petData.jointStrikeType == EPetJoinStrikeType.KinsAtk && petData.jointStrikeCoolDownTime > 0f) ? petData.jointStrikeCoolDownTime : _breakCountdownTotal);
		if (_breakCountdownRemain > 0.01f)
		{
			_timer.AddTimer("ModuleBattlePetSkillMobile.StopBreakCountdown", UpdateBreakCountdown);
		}
		_breakCountdownPhase = 0;
		m_goBreakCountdown.Value = true;
		float breakCountdownRatio = GetBreakCountdownRatio();
		m_fillBreakCountdown.Value = breakCountdownRatio;
		UpdateBreakCountdownPhase(breakCountdownRatio);
	}

	private void StopBreakCountdown()
	{
		_breakCountdownRemain = 0f;
		_breakCountdownPhase = 0;
		m_goBreakCountdown.Value = false;
		_timer.RemoveTimer("ModuleBattlePetSkillMobile.StopBreakCountdown");
	}

	private void ResetJointStrikeState()
	{
		_bShowGoPetBreak = false;
		m_goPetBreak.Value = false;
		_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
		StopBreakCountdown();
	}

	private void UpdateBreakCountdown(float deltaTime)
	{
		if (_breakCountdownPhase != 0 && !(_breakCountdownRemain <= 0f))
		{
			Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
			if (petData != null && petData.jointStrikeType == EPetJoinStrikeType.KinsAtk)
			{
				_breakCountdownRemain = petData.jointStrikeCoolDownTime;
			}
			else
			{
				_breakCountdownRemain -= deltaTime;
			}
			float breakCountdownRatio = GetBreakCountdownRatio();
			m_fillBreakCountdown.Value = breakCountdownRatio;
			UpdateBreakCountdownPhase(breakCountdownRatio);
			if (_breakCountdownRemain <= 0f && _jointStrikeSkillBtnStatus == JointStrikeSkillBtnStatusEnum.Idle)
			{
				_bShowGoPetBreak = false;
				m_goPetBreak.Value = false;
				_breakCountdownExpired = true;
				StopBreakCountdown();
			}
		}
	}

	private float GetBreakCountdownRatio()
	{
		if (_breakCountdownTotal <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(_breakCountdownRemain / _breakCountdownTotal);
	}

	private void UpdateBreakCountdownPhase(float ratio)
	{
		if (ratio <= 0.25f)
		{
			if (_breakCountdownPhase != 3)
			{
				_breakCountdownPhase = 3;
				m_colorBreakFill.Value = BreakFillColorRed;
				bind.SetString("anim_breakCountdown", "anim_battle_petlink_countdown_red");
			}
		}
		else if (ratio <= 0.5f)
		{
			if (_breakCountdownPhase != 2)
			{
				_breakCountdownPhase = 2;
				m_colorBreakFill.Value = BreakFillColorYellow;
				bind.SetString("anim_breakCountdown", "anim_battle_petlink_countdown_yellow");
			}
		}
		else if (_breakCountdownPhase != 1)
		{
			_breakCountdownPhase = 1;
			m_colorBreakFill.Value = BreakFillColorGreen;
			bind.SetString("anim_breakCountdown", "anim_battle_petlink_countdown_green");
		}
	}

	private void ResetEffect()
	{
		m_ultimateSkillAnim.SetTrigger("InitSkill");
		_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
	}

	private void OnPetEntityLoadFinish()
	{
		RefreshForControllingEntity(needAudio: true);
	}

	private void OnJointStrikeSkill(BaseEventArgs arg)
	{
		JointStrikeSkillArgs jointStrikeSkillArgs = arg as JointStrikeSkillArgs;
		if (!jointStrikeSkillArgs.succeed && _jointStrikeSkillBtnStatus != JointStrikeSkillBtnStatusEnum.AnimPlaying)
		{
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.GetEntity<HeroEntity>() == null || controllingHeroEntity?.GetEntity<HeroEntity>()?.data == null)
		{
			return;
		}
		EntityHandle entityHandle = GetHeroData()?.petEntity;
		if (entityHandle?.GetEntity<PetEntity>() != null)
		{
			SkillProperty.Skill skill = entityHandle?.GetEntity<PetEntity>().data.skillProperty.GetSkillBySlot(601);
			if (skill != null && skill.id == jointStrikeSkillArgs.skillId)
			{
				ClearPetLinkTimer();
				m_animBreakPlayAnimation.Value = "anim_battle_petlink_cost";
				_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.AnimPlaying;
			}
		}
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshForControllingEntity();
	}

	private void RefreshForControllingEntity(bool needAudio = false)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		SkillProperty.Skill skill = petData?.skillProperty.GetSkillBySlot(206);
		SkillProperty.Skill skill2 = petData?.skillProperty.GetSkillBySlot(601);
		bool flag = m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData);
		if (!flag && m_BoundPetEntityId == (petData?.entityId ?? (-1)) && m_BoundPetUltraSkill == skill && m_BoundPetJointSkill == skill2)
		{
			if (needAudio)
			{
				RefreshSkillIcon();
			}
			return;
		}
		if (flag)
		{
			_bInited = false;
			CancelPetLongPress();
		}
		heroUltraSkillId = (heroData?.skillProperty.GetSkillBySlot(4)?.id).GetValueOrDefault();
		TryRefreshPet(needAudio);
	}

	private void CancelPetLongPress()
	{
		if (m_petSafeLongPressActive)
		{
			AzurWorld.FlymsgManager.StopLongPress();
		}
		m_petSafeLongPressActive = false;
		m_petSafeLongPressFingerId = -1;
		b_isShortPressing = false;
	}

	private void OnCurrentPetEntityChange(EModuleBattleEvents id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		if (m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData))
		{
			CancelPetLongPress();
		}
		heroUltraSkillId = (heroData?.skillProperty?.GetSkillBySlot(4)?.id).GetValueOrDefault();
		TryRefreshPet();
		_bInited = false;
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		MarkDirty();
		RefreshSkillIcon();
	}

	private void OnEHaveCanTriggerPuzzleStateChange(EWorldEvent id, VarList args)
	{
		if (Time.unscaledTime - _lastOnShowUnscaledTime <= 0.5f)
		{
			RefreshSkillIcon(needAudio: false);
		}
		else
		{
			RefreshSkillIcon();
		}
	}

	private void OnRefreshPetSkill(BaseEventArgs arg)
	{
		RefreshForControllingEntity(needAudio: true);
	}

	private void DoEffectSkillUltimate(bool flag)
	{
		if (_skillUltimate && !flag)
		{
			PlayCostAnim();
			_skillUltimate = flag;
			return;
		}
		_skillUltimate = flag;
		if (flag)
		{
			_skillPlayAnim = true;
		}
		else
		{
			m_ultimateSkillAnim.SetBool("UltReady", value: false);
		}
	}

	private void ResetUltimateSkillTimer()
	{
		if (_timer.FindTimer("UltimateCostTimer"))
		{
			_timer.RemoveTimer("UltimateCostTimer");
		}
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.PetEntityChange, OnCurrentPetEntityChange);
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("petEntityLoadFinish", OnPetEntityLoadFinish);
		ExternalManager.AddEvent(EExternalEventType.JointStrikeSkill, OnJointStrikeSkill);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.AddEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		EventManager.AddEvent(EEventType.TriggerElementPetAdd, OnPetAddOrRemove);
		EventManager.AddEvent(EEventType.TriggerElementPetRemove, OnPetAddOrRemove);
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillRefresh);
		m_ultimateSkillBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetSkill);
		m_ultimateSkillBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetSkillWithoutBattle);
		m_petBreakBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetBreakSkill);
	}

	private void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.PetEntityChange, OnCurrentPetEntityChange);
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("petEntityLoadFinish", OnPetEntityLoadFinish);
		ExternalManager.RemoveEvent(EExternalEventType.JointStrikeSkill, OnJointStrikeSkill);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		EventManager.RemoveEvent(EEventType.TriggerElementPetAdd, OnPetAddOrRemove);
		EventManager.RemoveEvent(EEventType.TriggerElementPetRemove, OnPetAddOrRemove);
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillRefresh);
		m_ultimateSkillBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetSkill);
		m_ultimateSkillBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetSkillWithoutBattle);
		m_petBreakBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetBreakSkill);
		RemovePetEvent(m_BoundPetData);
		m_BoundPetData = null;
		m_BoundPetUltraSkill = null;
		m_BoundPetJointSkill = null;
		m_BoundPetEntityId = -1;
	}

	public override void OnHide()
	{
		m_goPetSkillCanUseEft.Value = false;
		ResetJointStrikeState();
	}

	private void OnHeroUltimateOverLimitChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) == 206)
		{
			EHeroUltimateOverLimitState eHeroUltimateOverLimitState = (EHeroUltimateOverLimitState)args.GetInt(1);
			if (_overLimitState != eHeroUltimateOverLimitState)
			{
				_overLimitState = eHeroUltimateOverLimitState;
				RefreshOverLimitTuningVisual();
			}
		}
	}

	private void RefreshOverLimitTuningVisual()
	{
		bool flag = (_overLimitState & EHeroUltimateOverLimitState.ClickOverLimit) != 0;
		bool flag2 = (_overLimitState & EHeroUltimateOverLimitState.LongPressOverLimit) != 0;
		if (_bShowGoTuning != flag)
		{
			_bShowGoTuning = flag;
			if (flag)
			{
				bind.SetBool("go_tuning", val: true);
			}
			m_animTuning.Stop();
			m_animTuning.Play(flag ? "anim_TuningBtnloop01" : "anim_TuningBtnout");
		}
		if (_bShowGoTuningloop != flag2)
		{
			_bShowGoTuningloop = flag2;
			if (flag2)
			{
				bind.SetBool("go_tuningloop", val: true);
			}
			m_animTuningloop.Stop();
			m_animTuningloop.Play(flag2 ? "anim_TuningBtnloop01" : "anim_TuningBtnout2");
		}
	}

	public override void OnClose()
	{
		CancelPetLongPress();
		heroUltraSkillId = 0;
		ConfigTouch(operate: false);
		RemoveListeners();
		ClearPetLinkTimer();
		ClearSwitchPuzzleIconTimer();
		m_skillCdTimer.UnRegisterTimerCallback(OnSkillCdTimer);
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnDown_PetSkill()
	{
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			b_isShortPressing = true;
			return;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetSkill, isPress: true);
	}

	private void OnUp_PetSkill()
	{
		if (b_isShortPressing)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
			if (BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				InputManager.OnUITriggerKey(EInputKeyType.EMainPetSkill, isPress: true);
			}
			else
			{
				InputManager.OnUITriggerKey(EInputKeyType.EMainPetSkillWithoutBattle, isPress: true);
			}
		}
		b_isShortPressing = false;
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetSkill, isPress: false);
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetSkillWithoutBattle, isPress: false);
	}

	private void OnClick_PetBreakSkill()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		if (_jointStrikeSkillBtnStatus == JointStrikeSkillBtnStatusEnum.Idle)
		{
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.ReleaseSkill;
			InputManager.OnUITriggerKey(EInputKeyType.EMainPetBreakSkill, isPress: true);
		}
	}

	private void OnAnimationEnd_PetBreak(string animName)
	{
		if (animName == "anim_battle_petlink_cost_N" || animName == "anim_battle_petlink_cost")
		{
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
			_bShowGoPetBreak = false;
			m_goPetBreak.Value = false;
			StopBreakCountdown();
			MarkDirty();
		}
	}

	private void PlayCostAnim()
	{
		ResetUltimateSkillTimer();
		if (_bShowGoPetDead)
		{
			m_ultimateSkillAnim.SetBool("UltReady", value: false);
			return;
		}
		m_ultimateSkillAnim.SetTrigger("UltSkillcost");
		m_ultimateSkillAnim.SetBool("UltReady", value: false);
	}

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(OnSkillCdTimer);
	}
}
