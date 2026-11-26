using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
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

public class ModuleBattlePetSkill : UIModule, ISkillCdTimerListener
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

	protected const string ANIM_BREAK_PLAY_FILL = "anim_break_playFill";

	protected const string ANIM_TUNING = "anim_tuning";

	protected const string ANIM_TUNINGLOOP = "anim_tuningloop";

	protected const string PET_BTN = "petBtn";

	protected const string PET_BREAK_BTN = "petBreakBtn";

	protected RectTransform m_bgKey;

	protected Animator m_ultimateSkillAnim;

	protected Animation m_animBreakPlayFill;

	protected Animation m_animTuning;

	protected Animation m_animTuningloop;

	protected LButton m_petBtn;

	protected LButton m_petBreakBtn;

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

	private const string TIMER_TUNING_STOP = "TuningStop";

	private const string TIMER_TUNINGLOOP_STOP = "TuningLoopStop";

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

	private bool b_isShortPressing;

	private float _breakCountdownTotal;

	private float _breakCountdownRemain;

	private int _breakCountdownPhase;

	private bool _breakCountdownExpired;

	private Tween _longPressTween;

	private const float NoAudioDurationAfterShow = 0.5f;

	private float _lastOnShowUnscaledTime = -999f;

	private EHeroUltimateOverLimitState _overLimitState;

	private int heroUltraSkillId;

	private bool isSwitchToggleDirectly;

	private SkillCdTimer m_skillCdTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgKey = bind.GetComponent<RectTransform>("BgKey");
		m_ultimateSkillAnim = bind.GetComponent<Animator>("ultimateSkillAnim");
		m_animBreakPlayFill = bind.GetComponent<Animation>("anim_break_playFill");
		m_animTuning = bind.GetComponent<Animation>("anim_tuning");
		m_animTuningloop = bind.GetComponent<Animation>("anim_tuningloop");
		m_petBtn = bind.GetComponent<LButton>("petBtn");
		m_petBreakBtn = bind.GetComponent<LButton>("petBreakBtn");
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
		m_fillAmountLongPress.Value = 0f;
		m_fillSkillUltimate.Value = 0f;
		_fillSkillUltimate = 0f;
		_skillUltimate = false;
		_skillPlayAnim = false;
		bind.SetBool("go_tuning", val: false);
		bind.SetBool("go_tuningloop", val: false);
		if (!GamepadUtility.CheckShowGamepadHud())
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 24, 5, gameObject.transform as RectTransform, new Vector3(6.3f, -87f, 0f), 1.2f, LuaCallMode.Self);
		}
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
		_lastOnShowUnscaledTime = Time.unscaledTime;
		ResetJointStrikeState();
		RefreshSkillIcon(needAudio: false);
		SyncUltimateChargeFromPet();
		if (_skillUltimate && !_bShowGoPetDead)
		{
			RestorePetSkillCanUseVisual();
		}
		else
		{
			ResetEffect();
		}
		MarkDirty();
	}

	private void SyncUltimateChargeFromPet()
	{
		Lens.Gameplay.Modules.BigWorld.PetData petData = GetPetData();
		if (petData?.aliveProperty != null && petData.aliveState != EEntityAliveState.Reborn)
		{
			AliveProperty aliveProperty = petData.aliveProperty;
			float maxSp = aliveProperty.maxSp;
			float sp = aliveProperty.sp;
			float num = ((maxSp > 0f) ? (sp / (maxSp * 1f)) : 0f);
			num = ((num > 0.999f) ? 1f : num);
			if (math.abs(_fillSkillUltimate - num) > 0.01f || num >= 1f)
			{
				m_fillSkillUltimate.Value = num;
				_fillSkillUltimate = num;
			}
			DoEffectSkillUltimate(maxSp > 0f && sp >= maxSp);
		}
	}

	private void RestorePetSkillCanUseVisual()
	{
		if (!_bShowGoSkillPetCd)
		{
			_skillPlayAnim = false;
			m_ultimateSkillAnim.SetBool("UltReady", value: true);
			m_goPetSkillCanUseEft.Value = false;
			m_goPetSkillCanUseEft.Value = true;
		}
	}

	private void ConfigTouch(bool operate)
	{
		if (operate)
		{
			ScreenTouch.OnUI_LongTapStart += OnUILongTap;
		}
		else
		{
			ScreenTouch.OnUI_LongTapStart -= OnUILongTap;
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
			return;
		}
		if (heroData.entityId != (args as TriggerElementTargetUpdateArgs)?.heroEntityId)
		{
			MarkDirty();
			return;
		}
		if (type == EEventType.TriggerElementPetRemove)
		{
			MJLog.LogImportant("[UI][BattlePetSkill] 宠物移除匹配角色，开始刷新 hero:{0} objectId:{1} open:{2} animatorNull:{3} timerNull:{4}", heroData.entityId, (gameObject != null) ? gameObject.GetInstanceID() : 0, bOpen, m_ultimateSkillAnim == null, _timer == null, ELogModule.UIMgr);
		}
		TryRefreshPet();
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
			CloseLongPressAnim();
			ResetUltimateSkillTimer();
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
		ResetJointStrikeState();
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
			num = ((num > 0.999f) ? 1f : num);
			if (math.abs(_fillSkillUltimate - num) > 0.01f || num >= 1f)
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

	private void OnUILongTap(Gesture gesture)
	{
		if (gesture.go == null || !gesture.go.transform.IsChildOf(gameObject.transform))
		{
			return;
		}
		b_isShortPressing = false;
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			AzurWorld.FlymsgManager.StartLongPress(gesture, 0.2f, () =>
			{
				UIManager.Open("pagePetDecryptRoulette");
			});
		}
	}

	private void MarkDirty()
	{
		if (!_timer.FindTimer("ModuleBattlePetSkill.Refresh"))
		{
			_timer.AddTimerOnce("ModuleBattlePetSkill.Refresh", Refresh, 0f);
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
						flag2 = true;
					}
					if (_bShowGoPetDead)
					{
						_bShowGoPetDead = false;
						if (_skillUltimate & flag2)
						{
							_skillPlayAnim = true;
						}
						m_goPetDead.Value = false;
					}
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
			if (m_goBreakCountdown.Value && m_animBreakPlayFill != null)
			{
				m_animBreakPlayFill.Play("anim_petlink_cost_N");
			}
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.AnimPlaying;
			StopBreakCountdown();
		}
		_bInited = true;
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
		_timer.RemoveTimer("ModuleBattlePetSkill.StopBreakCountdown");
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
			_timer.AddTimer("ModuleBattlePetSkill.StopBreakCountdown", UpdateBreakCountdown);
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
		_timer.RemoveTimer("ModuleBattlePetSkill.StopBreakCountdown");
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

	private void OnSwitchPuzzleIconTimer(float deltaTime)
	{
		m_toggleIsPetPuzzle.Value = PuzzleManager.HaveCanTriggerPuzzle();
	}

	private void RefreshSkillIcon(bool needAudio = true)
	{
		if (m_ultimateSkillAnim == null || _timer == null || bind == null)
		{
			MJLog.LogImportant("[UI][BattlePetSkill] RefreshSkillIcon对象异常 animatorNull:{0} timerNull:{1} bindNull:{2} open:{3} objectId:{4}", m_ultimateSkillAnim == null, _timer == null, bind == null, bOpen, (gameObject != null) ? gameObject.GetInstanceID() : 0, ELogModule.UIMgr);
		}
		if (m_imgPet.bindData.obj == null || m_imgPetBreakSkill.bindData.obj == null || m_goSkillFill.bindData.obj == null || m_goPet.bindData.obj == null || m_toggleIsPetPuzzle.bindData.obj == null)
		{
			MJLog.LogImportant("[UI][BattlePetSkill] RefreshSkillIcon绑定异常 petIconNull:{0} jointIconNull:{1} skillFillNull:{2} petNull:{3} puzzleToggleNull:{4}", m_imgPet.bindData.obj == null, m_imgPetBreakSkill.bindData.obj == null, m_goSkillFill.bindData.obj == null, m_goPet.bindData.obj == null, m_toggleIsPetPuzzle.bindData.obj == null, ELogModule.UIMgr);
		}
		if (m_goPetBreak.bindData.obj == null || m_goSkillPetCd.bindData.obj == null || m_fillAmountLongPress.bindData.obj == null || m_goBreakCountdown.bindData.obj == null)
		{
			MJLog.LogImportant("[UI][BattlePetSkill] RefreshSkillIcon绑定异常 petBreakNull:{0} petCdNull:{1} longPressNull:{2} countdownNull:{3}", m_goPetBreak.bindData.obj == null, m_goSkillPetCd.bindData.obj == null, m_fillAmountLongPress.bindData.obj == null, m_goBreakCountdown.bindData.obj == null, ELogModule.UIMgr);
		}
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		if (heroData != null && PuzzleManager.HaveCanTriggerPuzzle())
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
		Lens.Gameplay.Modules.BigWorld.PetData petData = (heroData?.petEntity)?.GetEntity<PetEntity>()?.data;
		if (petData != null)
		{
			SkillProperty.Skill skillBySlot = petData.skillProperty.GetSkillBySlot(601);
			if (skillBySlot != null)
			{
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
				m_imgPetBreakSkill.Value = data.battleSkillIcon[0];
			}
			else
			{
				m_imgPetBreakSkill.Value = string.Empty;
			}
			SkillProperty.Skill skillBySlot2 = petData.skillProperty.GetSkillBySlot(206);
			if (skillBySlot2 != null)
			{
				TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot2.id);
				m_goPet.Value = true;
				m_imgPet.Value = data2.battleSkillIcon[0];
				if (isSwitchToggleDirectly)
				{
					m_toggleIsPetPuzzle.Value = PuzzleManager.HaveCanTriggerPuzzle();
				}
				else
				{
					ClearSwitchPuzzleIconTimer();
					_timer.AddTimerOnce("SwitchPuzzleIconTimer", OnSwitchPuzzleIconTimer, 0.1f);
				}
				CloseLongPressAnim();
			}
			else
			{
				m_imgPet.Value = string.Empty;
				m_goPet.Value = false;
				ClearSwitchPuzzleIconTimer();
			}
			return;
		}
		m_imgPet.Value = string.Empty;
		m_imgPetBreakSkill.Value = string.Empty;
		ClearSwitchPuzzleIconTimer();
		m_toggleIsPetPuzzle.Value = true;
		bool flag = heroData != null && CheckGoPetSkillShow();
		m_goPet.Value = flag;
		if (flag)
		{
			m_toggleIsPetPuzzle.Value = true;
			if (_bShowGoSkillPetCd)
			{
				_bShowGoSkillPetCd = false;
				m_goSkillPetCd.Value = false;
			}
		}
		else
		{
			CloseLongPressAnim();
		}
		_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
		_bShowGoPetBreak = false;
		m_goPetBreak.Value = false;
		StopBreakCountdown();
	}

	public void SetIsSwitchToggleDirectly(bool value)
	{
		isSwitchToggleDirectly = value;
	}

	private bool CheckGoPetSkillShow()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.Check(155))
		{
			return !BattleManager.IsInBattle(EntityManager.MainPlayer);
		}
		return false;
	}

	private void ClearSwitchPuzzleIconTimer()
	{
		if (_timer.FindTimer("SwitchPuzzleIconTimer"))
		{
			_timer.RemoveTimer("SwitchPuzzleIconTimer");
		}
	}

	private void ResetEffect()
	{
		m_ultimateSkillAnim.SetTrigger("InitSkill");
		_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.Idle;
	}

	private void PlayLongPressAnim()
	{
		if (InputManager.IsEnableGamePad)
		{
			_longPressTween = DOTween.To(() => 0f, (float mount) =>
			{
				m_fillAmountLongPress.Value = mount;
			}, 1f, 0f);
		}
		else
		{
			_longPressTween = DOTween.To(() => 0f, (float mount) =>
			{
				m_fillAmountLongPress.Value = mount;
			}, 1f, 0.3f);
		}
		_longPressTween.onComplete = () =>
		{
			Entity entity = EntityManager.ControllingEntity?.entity;
			if (entity != null && (entity is HeroEntity || entity is MountEntity))
			{
				Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
				if (topPage != null && (topPage.name == "pageMainCity" || topPage.name == "pagePlayableMain") && !SkillInputUtil.CheckSkillInAirShip(Lens.Gameplay.World.ESkillType.Skill1))
				{
					UIManager.Open("pagePetDecryptRoulette");
				}
			}
			m_fillAmountLongPress.Value = 0f;
		};
		_longPressTween.SetEase(Ease.Linear);
	}

	private void CloseLongPressAnim()
	{
		if (_longPressTween != null)
		{
			_longPressTween.Kill();
			_longPressTween = null;
		}
		m_fillAmountLongPress.Value = 0f;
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
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		Lens.Gameplay.Modules.BigWorld.PetData petData = (heroData?.petEntity)?.GetEntity<PetEntity>()?.data;
		if (heroData == null || petData == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = petData.skillProperty.GetSkillBySlot(601);
		if (skillBySlot != null && skillBySlot.id == jointStrikeSkillArgs.skillId)
		{
			m_animBreakPlayAnimation.Value = "anim_battle_petlink_cost";
			if (m_goBreakCountdown.Value && m_animBreakPlayFill != null)
			{
				m_animBreakPlayFill.Play("anim_petlink_cost");
			}
			_jointStrikeSkillBtnStatus = JointStrikeSkillBtnStatusEnum.AnimPlaying;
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
			CloseLongPressAnim();
		}
		heroUltraSkillId = (heroData?.skillProperty.GetSkillBySlot(4)?.id).GetValueOrDefault();
		TryRefreshPet(needAudio);
	}

	private void OnCurrentPetEntityChange(EModuleBattleEvents id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = GetHeroData();
		if (heroData != null)
		{
			if (m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData))
			{
				CloseLongPressAnim();
			}
			heroUltraSkillId = (heroData?.skillProperty?.GetSkillBySlot(4)?.id).GetValueOrDefault();
			TryRefreshPet();
			_bInited = false;
		}
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		MarkDirty();
		RefreshSkillIcon();
	}

	private void OnLongPress(bool bPress)
	{
		if (bPress)
		{
			b_isShortPressing = false;
			PlayLongPressAnim();
		}
		else
		{
			CloseLongPressAnim();
		}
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
			return;
		}
		_skillPlayAnim = false;
		m_ultimateSkillAnim.SetBool("UltReady", value: false);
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
		LuaShitManager.ShortCutManager.DoMgrAddListenerFunc<bool>("ShortCutManager_LongPressPetSkill", OnLongPress);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.AddEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		EventManager.AddEvent(EEventType.TriggerElementPetAdd, OnPetAddOrRemove);
		EventManager.AddEvent(EEventType.TriggerElementPetRemove, OnPetAddOrRemove);
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillRefresh);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		m_petBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetSkill);
		m_petBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetSkillWithoutBattle);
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
		LuaShitManager.ShortCutManager.DoMgrRemoveListenerFunc<bool>("ShortCutManager_LongPressPetSkill", OnLongPress);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		EventManager.RemoveEvent(EEventType.TriggerElementPetAdd, OnPetAddOrRemove);
		EventManager.RemoveEvent(EEventType.TriggerElementPetRemove, OnPetAddOrRemove);
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillRefresh);
		RemovePetEvent(m_BoundPetData);
		m_BoundPetData = null;
		m_BoundPetUltraSkill = null;
		m_BoundPetJointSkill = null;
		m_BoundPetEntityId = -1;
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		m_petBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetSkill);
		m_petBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetSkillWithoutBattle);
		m_petBreakBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetBreakSkill);
	}

	public override void OnHide()
	{
		CloseLongPressAnim();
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
			ResetTuningStopTimer("TuningStop");
			if (flag)
			{
				bind.SetBool("go_tuning", val: true);
				m_animTuning.Stop();
				m_animTuning.Play("anim_TuningBtnloop01");
			}
			else
			{
				m_animTuning.Stop();
				m_animTuning.Play("anim_TuningBtnout");
				float length = m_animTuning.get_Item("anim_TuningBtnout").length;
				_timer.AddTimerOnce("TuningStop", (float _) =>
				{
					m_animTuning.Stop();
					bind.SetBool("go_tuning", val: false);
				}, length);
			}
		}
		if (_bShowGoTuningloop == flag2)
		{
			return;
		}
		_bShowGoTuningloop = flag2;
		ResetTuningStopTimer("TuningLoopStop");
		if (flag2)
		{
			bind.SetBool("go_tuningloop", val: true);
			m_animTuningloop.Stop();
			m_animTuningloop.Play("anim_TuningBtnloop01");
			return;
		}
		m_animTuningloop.Stop();
		m_animTuningloop.Play("anim_TuningBtnout2");
		float length2 = m_animTuningloop.get_Item("anim_TuningBtnout2").length;
		_timer.AddTimerOnce("TuningLoopStop", (float _) =>
		{
			m_animTuningloop.Stop();
			bind.SetBool("go_tuningloop", val: false);
		}, length2);
	}

	private void ResetTuningStopTimer(string timerName)
	{
		if (_timer.FindTimer(timerName))
		{
			_timer.RemoveTimer(timerName);
		}
	}

	public override void OnClose()
	{
		MJLog.LogImportant("[UI][BattlePetSkill] OnClose开始 open:{0} animatorNull:{1} timerNull:{2} boundPetNull:{3} objectId:{4}", bOpen, m_ultimateSkillAnim == null, _timer == null, m_BoundPetData == null, (gameObject != null) ? gameObject.GetInstanceID() : 0, ELogModule.UIMgr);
		heroUltraSkillId = 0;
		_timer.ClearTimer();
		ConfigTouch(operate: false);
		RemoveListeners();
		MJLog.LogImportant("[UI][BattlePetSkill] OnClose已注销事件 objectId:{0}", (gameObject != null) ? gameObject.GetInstanceID() : 0, ELogModule.UIMgr);
		CloseLongPressAnim();
		m_skillCdTimer?.UnRegisterTimerCallback(OnSkillCdTimer);
	}

	public override void Destroy()
	{
		if (bOpen)
		{
			OnClose();
		}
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
			if (!_bShowGoSkillPetCd && num > 0f && num < totalTime && _fillSkillUltimate >= 1f)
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
}
