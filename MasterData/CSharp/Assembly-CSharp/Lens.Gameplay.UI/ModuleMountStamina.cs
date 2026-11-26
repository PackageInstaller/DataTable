using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMountStamina : UIModule
{
	private enum ColorType
	{
		None,
		Red,
		Yellow,
		Green,
		ExRed
	}

	private class AnimState
	{
		public const string ANIM_IN = "anim_pet_stamina_in";

		public const string ANIM_OUT = "anim_pet_stamina_out";
	}

	protected const string TXT_SPEED = "txt_speed";

	protected const string FILL_STAMINA_BAR = "fill_staminaBar";

	protected const string GO_BOARD = "go_board";

	protected const string COLOR_ICON_SPEED = "color_iconSpeed";

	protected const string COLOR_TXT_SPEED = "color_txtSpeed";

	protected const string COLOR_STAMINA_ICON = "color_staminaIcon";

	protected const string COLOR_STAMINA_BAR = "color_staminaBar";

	protected const string GO_ENDURANCE = "go_endurance";

	protected const string COLOR_ENDURANCE_ICON = "color_enduranceIcon";

	protected const string COLOR_ENDURANCE_BAR = "color_enduranceBar";

	protected const string FILL_ENDURANCE_BAR = "fill_enduranceBar";

	protected const string IMG_SPEED_ICON_BG = "img_speedIconBg";

	protected const string IMG_STAMINA_ICON_BG = "img_staminaIconBg";

	protected const string IMG_MOUNT_STATE_ICON = "img_mountStateIcon";

	protected const string IMG_ENDURANCE_ICON_BG = "img_enduranceIconBg";

	protected const string GO_SPEED = "go_speed";

	protected const string GO_SATIETY = "go_satiety";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpeed;

	protected LImageBinderWrapFloat m_fillStaminaBar;

	protected GameObjectBinderWrapBool m_goBoard;

	protected LImageBinderWrapColor m_colorIconSpeed;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtSpeed;

	protected LImageBinderWrapColor m_colorStaminaIcon;

	protected LImageBinderWrapColor m_colorStaminaBar;

	protected GameObjectBinderWrapBool m_goEndurance;

	protected LImageBinderWrapColor m_colorEnduranceIcon;

	protected LImageBinderWrapColor m_colorEnduranceBar;

	protected LImageBinderWrapFloat m_fillEnduranceBar;

	protected LImageBinderWrap<string> m_imgSpeedIconBg;

	protected LImageBinderWrap<string> m_imgStaminaIconBg;

	protected LImageBinderWrap<string> m_imgMountStateIcon;

	protected LImageBinderWrap<string> m_imgEnduranceIconBg;

	protected GameObjectBinderWrapBool m_goSpeed;

	protected GameObjectBinderWrapBool m_goSatiety;

	protected const string ROOT_ANIM = "root_anim";

	protected const string ANI_CURVE = "ani_curve";

	protected const string HP_EFFECT_SHOW_SATIETY = "hpEffectShow_satiety";

	protected const string HP_EFFECT_SHOW_ENDURANCE = "hpEffectShow_endurance";

	protected Animation m_rootAnim;

	protected LAnimationCurveHolder m_aniCurve;

	protected HpEffectShow m_hpEffectShowSatiety;

	protected HpEffectShow m_hpEffectShowEndurance;

	private EMountType mMountType;

	private int m_MaxSatiety;

	private int m_CurSatiety;

	private float m_Speed;

	private float m_lastSpeed;

	private int mShowSpeedFactor = 100;

	private ColorType m_currentColor;

	private ColorType m_lastColor;

	private ColorType m_enduranceCurrentColor;

	private ColorType m_enduranceLastColor;

	private readonly List<int> m_rankList = new List<int>();

	private readonly List<int> m_idList = new List<int> { 2, 3 };

	private WorldMapPlayerMountStatusType m_mountState;

	private const string UPDATE_TIMER = "MountStamina";

	private const string ANIM_OUT_TIMER = "AnimOut";

	private float m_maxLimitSpeedParam = 1f;

	private readonly Dictionary<ColorType, string> m_colorDict = new Dictionary<ColorType, string>
	{
		{
			ColorType.ExRed,
			"#f77572"
		},
		{
			ColorType.Yellow,
			"#ffeba7"
		},
		{
			ColorType.Green,
			"#49d19f"
		}
	};

	private readonly Dictionary<ColorType, string> m_iconDict = new Dictionary<ColorType, string>
	{
		{
			ColorType.ExRed,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_decobg_red.png"
		},
		{
			ColorType.Yellow,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_decobg_yellow.png"
		},
		{
			ColorType.Green,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_decobg_green.png"
		}
	};

	private readonly Dictionary<WorldMapPlayerMountStatusType, string> m_stateDict = new Dictionary<WorldMapPlayerMountStatusType, string>
	{
		{
			WorldMapPlayerMountStatusType.WmpmstDefault,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_icon_speed.png"
		},
		{
			WorldMapPlayerMountStatusType.WmpmstGround,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_icon_lu.png"
		},
		{
			WorldMapPlayerMountStatusType.WmpmstWaterSurface,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_icon_shui.png"
		},
		{
			WorldMapPlayerMountStatusType.WmpmstGlide,
			"Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mount_icon_huaxiang.png"
		}
	};

	private readonly Dictionary<ColorType, string> m_animClipNameDict = new Dictionary<ColorType, string>
	{
		{
			ColorType.ExRed,
			"anim_pet_stamina_loop_red"
		},
		{
			ColorType.Yellow,
			"anim_pet_stamina_loop_yellow"
		},
		{
			ColorType.Green,
			"anim_pet_stamina_loop_green"
		}
	};

	protected TimerComponent _timer;

	private bool isInitAnim = true;

	private Tweener m_intoTweener;

	private Tweener m_speedTxtTweener;

	private int m_doSpeed;

	private const string TWEEN_ID_SPEED_TXT = "ModuleMountStamina.SpeedTxt";

	private const string TWEEN_ID_INTO = "ModuleMountStamina.Into";

	private float m_lastRealStaminaValue;

	private float m_lastRealEnduranceValue;

	private AnimationCurve m_txtTweenCurve;

	private bool m_onQuit;

	private bool m_satietyLowTipShown;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootAnim = bind.GetComponent<Animation>("root_anim");
		m_aniCurve = bind.GetComponent<LAnimationCurveHolder>("ani_curve");
		m_hpEffectShowSatiety = bind.GetComponent<HpEffectShow>("hpEffectShow_satiety");
		m_hpEffectShowEndurance = bind.GetComponent<HpEffectShow>("hpEffectShow_endurance");
		m_txtSpeed = new LTextMeshProUGUIBinderWrap<string>("txt_speed", bind);
		m_fillStaminaBar = new LImageBinderWrapFloat("fill_staminaBar", bind);
		m_goBoard = new GameObjectBinderWrapBool("go_board", bind);
		m_colorIconSpeed = new LImageBinderWrapColor("color_iconSpeed", bind);
		m_colorTxtSpeed = new LTextMeshProUGUIBinderWrapColor("color_txtSpeed", bind);
		m_colorStaminaIcon = new LImageBinderWrapColor("color_staminaIcon", bind);
		m_colorStaminaBar = new LImageBinderWrapColor("color_staminaBar", bind);
		m_goEndurance = new GameObjectBinderWrapBool("go_endurance", bind);
		m_colorEnduranceIcon = new LImageBinderWrapColor("color_enduranceIcon", bind);
		m_colorEnduranceBar = new LImageBinderWrapColor("color_enduranceBar", bind);
		m_fillEnduranceBar = new LImageBinderWrapFloat("fill_enduranceBar", bind);
		m_imgSpeedIconBg = new LImageBinderWrap<string>("img_speedIconBg", bind);
		m_imgStaminaIconBg = new LImageBinderWrap<string>("img_staminaIconBg", bind);
		m_imgMountStateIcon = new LImageBinderWrap<string>("img_mountStateIcon", bind);
		m_imgEnduranceIconBg = new LImageBinderWrap<string>("img_enduranceIconBg", bind);
		m_goSpeed = new GameObjectBinderWrapBool("go_speed", bind);
		m_goSatiety = new GameObjectBinderWrapBool("go_satiety", bind);
	}

	public override void Created()
	{
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		mMountType = AzurWorld.mountMgr.GetRideMountType();
		if (mMountType == EMountType.Kibo)
		{
			float num;
			float num2;
			if (MountUtil.IsRidingLocalMount())
			{
				num = (num2 = 1f);
			}
			else
			{
				num = LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetSatiety", rideMountId);
				num2 = LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetMaxSatiety", rideMountId);
			}
			int num3 = (Macro.IgnoreMountSatiety ? 1 : (-1));
			if (Macro.IgnoreMountSatiety)
			{
				num = num2;
			}
			float num4 = LuaShitManager.MountManager.DoFunc<ulong, float, float>("getMountSpeed", rideMountId, num3);
			m_lastSpeed = -1f;
			Init((int)num, (int)num2, (int)num4);
		}
		else if (mMountType == EMountType.Vehicle)
		{
			float num5 = LuaShitManager.MountManager.DoFunc<ulong, float>("getVehicleSpeed", rideMountId);
			Init(0, 0, (int)num5);
		}
		TDGame data = TDGameTable.GetData("PET_RIDERSPEEDMULT");
		mShowSpeedFactor = TDGameExtend.intVal(data);
		_timer = AddComponent<TimerComponent>();
		TryInitTxtTweenCurve();
		m_maxLimitSpeedParam = TDGameTable.GetData("MOUNT_MAX_SPEED_LIMIT").floatVal;
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogEnd);
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, OnEventChangeMount);
		if (AzurWorld.mountMgr.GetRideMountId() == 0L && !MountUtil.IsRidingLocalMount())
		{
			OnModuleHide();
		}
		else
		{
			OnModuleShow();
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (AzurWorld.mountMgr.GetRideMountId() == 0L && !MountUtil.IsRidingLocalMount())
		{
			SetActive(isActive: false);
			return;
		}
		RefreshCurMountType();
		JudgeRegisterTimer();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_mountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		CloseTween();
		ClearAllTimer();
	}

	public override void Destroy()
	{
		m_currentColor = ColorType.None;
		m_enduranceCurrentColor = ColorType.None;
		ClearAllTimer();
		CloseTween();
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogEnd);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, OnEventChangeMount);
		m_mountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		base.Destroy();
	}

	private void CloseTween()
	{
		DOTween.Kill("ModuleMountStamina.Into");
		DOTween.Kill("ModuleMountStamina.SpeedTxt");
		m_intoTweener = null;
		m_speedTxtTweener = null;
	}

	private void RefreshCurMountType()
	{
		mMountType = AzurWorld.mountMgr.GetRideMountType();
	}

	private void OnEventChangeMount(EMountEvent id = EMountEvent.EMountChangeMount, VarList args = null)
	{
		RefreshCurMountType();
		JudgeRegisterTimer();
	}

	private void Init(int curSatiety, int maxSatiety, int speed)
	{
		UpdateSatiety(curSatiety);
		m_MaxSatiety = maxSatiety;
		UpdateSpeed(speed);
		m_rankList.Clear();
		m_rankList.Add(0);
		foreach (int id in m_idList)
		{
			TDCommonPetSatiety data = TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetData(id);
			int item = 0;
			using (Dictionary<int, int>.Enumerator enumerator2 = data.satiety.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					item = enumerator2.Current.Key;
				}
			}
			m_rankList.Add(item);
		}
		if (mMountType == EMountType.Kibo)
		{
			m_currentColor = GetRankBySatiety(m_CurSatiety);
		}
		RefreshUI();
	}

	public void OnModuleShow()
	{
		RefreshCurMountType();
		m_onQuit = false;
		JudgeRegisterTimer();
		switch (mMountType)
		{
		case EMountType.Kibo:
			RefreshSatiety(0f);
			break;
		case EMountType.Vehicle:
			RefreshVehicleContent(0f);
			break;
		}
		if (_timer.FindTimer("AnimOut"))
		{
			_timer.RemoveTimer("AnimOut");
		}
		PlayAnimation("anim_pet_stamina_in");
		SetActive(isActive: true);
	}

	public void JudgeRegisterTimer()
	{
		if (_timer.FindTimer("MountStamina"))
		{
			_timer.RemoveTimer("MountStamina");
		}
		switch (mMountType)
		{
		case EMountType.Kibo:
			_timer.AddTimer("MountStamina", RefreshSatiety, 0.34f);
			break;
		case EMountType.Vehicle:
			_timer.AddTimer("MountStamina", RefreshVehicleContent, 0.34f);
			break;
		}
	}

	public void ClearAllTimer()
	{
		_timer.ClearTimer();
	}

	public void OnModuleHide()
	{
		CloseTween();
		m_onQuit = true;
		if (_timer.FindTimer("AnimOut"))
		{
			_timer.RemoveTimer("AnimOut");
		}
		PlayAnimation("anim_pet_stamina_out");
		_timer.AddTimerOnce("AnimOut", OnOutAnimEnd, 1f);
	}

	private void OnOutAnimEnd(float deltaTime)
	{
		m_mountState = WorldMapPlayerMountStatusType.WmpmstDefault;
		ClearAllTimer();
		SetActive(isActive: false);
	}

	private float GetRealRate(float rate)
	{
		return Mathf.Lerp(0.035f, 0.922f, rate);
	}

	private void UpdateSatiety(int stamina)
	{
		m_CurSatiety = stamina;
	}

	private void UpdateSpeed(int speed)
	{
		m_Speed = speed;
		AzurWorld.mountMgr.GetRideMountId();
	}

	private void RefreshSatiety(float deltaTime)
	{
		if (mMountType != EMountType.Vehicle && !m_onQuit)
		{
			m_goSatiety.Value = !Macro.IgnoreMountSatiety;
			m_goEndurance.Value = !Macro.IgnoreMountSatiety;
			ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
			float num;
			float num2;
			if (MountUtil.IsRidingLocalMount())
			{
				num = (num2 = 1f);
			}
			else
			{
				num = LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetSatiety", rideMountId);
				num2 = LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetMaxSatiety", rideMountId);
			}
			UpdateSatiety((int)num);
			CheckSnackBagSatietyLow(num);
			m_MaxSatiety = (int)num2;
			m_currentColor = GetRankBySatiety(m_CurSatiety);
			AzurWorld.playerMgr.myPlayerData.TryGetMountSpeed(out var speed);
			int speed2 = (int)(speed * 100f);
			UpdateSpeed(speed2);
			RefreshUI();
		}
	}

	private void RefreshVehicleContent(float deltaTime)
	{
		if (mMountType != EMountType.Kibo && !m_onQuit)
		{
			m_goSatiety.Value = false;
			m_goEndurance.Value = !Macro.IgnoreMountSatiety;
			m_currentColor = ColorType.Green;
			AzurWorld.playerMgr.myPlayerData.TryGetMountSpeed(out var speed);
			int speed2 = (int)(speed * 100f);
			UpdateSpeed(speed2);
			RefreshUI();
		}
	}

	private void CheckSnackBagSatietyLow(float stamina)
	{
		if (!AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount() || MountUtil.IsRidingLocalMount() || mMountType == EMountType.Vehicle)
		{
			return;
		}
		int num = 1;
		SnackBag snackBag = AzurWorld.BagMgr.GetSnackBag(num);
		if (snackBag != null && snackBag.items != null && snackBag.items.Count > 0)
		{
			bool flag = false;
			foreach (SnackSlot item in snackBag.items)
			{
				if (item != null && item.itemId != 0 && item.itemNum != 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				m_satietyLowTipShown = false;
				return;
			}
		}
		int snackBagThreshold = AzurWorld.BagMgr.getSnackBagThreshold(num);
		if (snackBagThreshold <= 0)
		{
			m_satietyLowTipShown = false;
		}
		else if (stamina < (float)snackBagThreshold)
		{
			if (!m_satietyLowTipShown)
			{
				m_satietyLowTipShown = true;
				LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "ui_kibo_snackbag_tips2_empty");
			}
		}
		else
		{
			m_satietyLowTipShown = false;
		}
	}

	private void RefreshUI()
	{
		SetTitle((int)m_Speed);
		RefreshBar();
		SetSatietyBar(m_CurSatiety, m_MaxSatiety);
		SetSatietyColor();
		SetMountStateIcon();
	}

	private void SetSatietyBar(float value, float maxValue)
	{
		if (mMountType != EMountType.Vehicle && !(maxValue <= 0f))
		{
			float num = value / maxValue;
			float lastRealStaminaValue = m_lastRealStaminaValue;
			m_hpEffectShowSatiety.InitHp(lastRealStaminaValue);
			m_hpEffectShowSatiety.SetHp(num);
			m_lastRealStaminaValue = num;
		}
	}

	private void SetSatietyColor()
	{
		if (m_currentColor == m_lastColor)
		{
			return;
		}
		m_lastColor = m_currentColor;
		if (m_colorDict.TryGetValue(m_currentColor, out var value))
		{
			bool flag = ColorUtility.TryParseHtmlString(value, out var color);
			SetStaminaIcon(m_currentColor);
			if (flag)
			{
				SetIconColor(color);
				SetTxtColor(color);
				SetImgFillColor(color);
			}
		}
	}

	private void SetMountStateIcon()
	{
		WorldMapPlayerMountStatusType worldMapPlayerMountStatusType = WorldMapPlayerMountStatusType.WmpmstDefault;
		if (mMountType == EMountType.Kibo)
		{
			worldMapPlayerMountStatusType = (EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.mountEntity?.GetEntity<MountEntity>())?.data.mountStatus ?? AzurWorld.mountMgr.GetRideMountStatus();
		}
		else if (mMountType == EMountType.Vehicle)
		{
			worldMapPlayerMountStatusType = AzurWorld.mountMgr.GetRideMountStatus();
		}
		if (m_mountState != worldMapPlayerMountStatusType)
		{
			m_mountState = worldMapPlayerMountStatusType;
			if (m_stateDict.TryGetValue(worldMapPlayerMountStatusType, out var value))
			{
				m_imgMountStateIcon.Value = value;
			}
			else
			{
				m_imgMountStateIcon.Value = m_stateDict.get_Item(WorldMapPlayerMountStatusType.WmpmstDefault);
			}
		}
	}

	private void PlaySwitchColorTypeAnimation()
	{
		if (m_animClipNameDict.TryGetValue(m_currentColor, out var value))
		{
			m_rootAnim.Stop();
			m_rootAnim.Play(value);
		}
	}

	private ColorType GetRankBySatiety(int satiety)
	{
		if (m_rankList.Count < 3)
		{
			return ColorType.None;
		}
		if (MountUtil.IsRidingLocalMount())
		{
			return ColorType.Green;
		}
		m_rankList.get_Item(0);
		int num = m_rankList.get_Item(1);
		int num2 = m_rankList.get_Item(2);
		int num3 = 0;
		if (m_MaxSatiety > 0)
		{
			num3 = satiety * 10000 / m_MaxSatiety;
		}
		ColorType result = ColorType.None;
		if (num3 < num)
		{
			result = ColorType.ExRed;
		}
		else if (num3 >= num && num3 < num2)
		{
			result = ColorType.Yellow;
		}
		else if (num3 >= num2)
		{
			result = ColorType.Green;
		}
		return result;
	}

	private ColorType GetRankByEndurance(float endurance)
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0 && !MountUtil.IsRidingLocalMount())
		{
			return ColorType.None;
		}
		MountUtil.MountConfig? mountConfigByConfigId = MountUtil.GetMountConfigByConfigId(AzurWorld.mountMgr.GetRideMountConfigId());
		if (!mountConfigByConfigId.HasValue)
		{
			return ColorType.None;
		}
		float paragliderStaminaGiveOut = mountConfigByConfigId.Value.paragliderStaminaGiveOut;
		ColorType colorType = ColorType.None;
		if (endurance < paragliderStaminaGiveOut)
		{
			return ColorType.ExRed;
		}
		return ColorType.Green;
	}

	private void SetStaminaIcon(ColorType type)
	{
		if (m_iconDict.TryGetValue(type, out var value))
		{
			SetIcon(value);
		}
	}

	private void RefreshBar()
	{
		WorldMapPlayerMountStatusType worldMapPlayerMountStatusType = WorldMapPlayerMountStatusType.WmpmstDefault;
		if (mMountType == EMountType.Kibo)
		{
			worldMapPlayerMountStatusType = (EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.mountEntity?.GetEntity<MountEntity>())?.data.mountStatus ?? AzurWorld.mountMgr.GetRideMountStatus();
		}
		else if (mMountType == EMountType.Vehicle)
		{
			worldMapPlayerMountStatusType = AzurWorld.mountMgr.GetRideMountStatus();
		}
		m_goEndurance.Value = worldMapPlayerMountStatusType == WorldMapPlayerMountStatusType.WmpmstGlide;
		if (worldMapPlayerMountStatusType != WorldMapPlayerMountStatusType.WmpmstGlide)
		{
			return;
		}
		int rideMountConfigId = AzurWorld.mountMgr.GetRideMountConfigId();
		if (rideMountConfigId > 0)
		{
			MountUtil.MountConfig? mountConfigByConfigId = MountUtil.GetMountConfigByConfigId(rideMountConfigId);
			if (mountConfigByConfigId.HasValue)
			{
				float paragliderMaxStamina = mountConfigByConfigId.Value.paragliderMaxStamina;
				float valueOrDefault = (EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.mountEntity?.GetEntity<MountEntity>()?.data?.paragliderStamina).GetValueOrDefault();
				RefreshEnduranceColor(valueOrDefault);
				RefreshEnduranceFill(valueOrDefault, paragliderMaxStamina);
			}
		}
	}

	private void RefreshEnduranceColor(float curEndurance)
	{
		m_enduranceCurrentColor = GetRankByEndurance(curEndurance);
		if (m_enduranceCurrentColor == m_enduranceLastColor)
		{
			return;
		}
		m_enduranceLastColor = m_enduranceCurrentColor;
		if (m_colorDict.TryGetValue(m_enduranceCurrentColor, out var value) && ColorUtility.TryParseHtmlString(value, out var color))
		{
			m_colorEnduranceIcon.Value = color;
			m_colorEnduranceBar.Value = color;
			if (m_iconDict.TryGetValue(m_enduranceCurrentColor, out var value2))
			{
				m_imgEnduranceIconBg.Value = value2;
			}
		}
	}

	private void RefreshEnduranceFill(float curEndurance, float maxEndurance)
	{
		m_fillEnduranceBar.Value = 1f;
		if (!(maxEndurance <= 0f))
		{
			float num = curEndurance / maxEndurance;
			float lastRealEnduranceValue = m_lastRealEnduranceValue;
			m_hpEffectShowEndurance.InitHp(lastRealEnduranceValue);
			m_hpEffectShowEndurance.SetHp(num);
			m_lastRealEnduranceValue = num;
		}
	}

	private void SetIcon(string icon)
	{
		m_imgSpeedIconBg.Value = icon;
		m_imgStaminaIconBg.Value = icon;
	}

	private void SetTitle(int speed)
	{
		if (m_lastSpeed != m_Speed)
		{
			DOTxtSpeed((int)m_lastSpeed, speed);
			m_lastSpeed = m_Speed;
		}
	}

	private void SetTxtColor(Color color)
	{
		m_colorTxtSpeed.Value = color;
	}

	private void SetIconColor(Color color)
	{
		m_colorStaminaIcon.Value = color;
		m_colorIconSpeed.Value = color;
	}

	private void SetBoardActive(bool active)
	{
		m_goBoard.Value = active;
	}

	private void SetImgFillColor(Color color)
	{
		m_colorStaminaBar.Value = color;
	}

	private void TryInitTxtTweenCurve()
	{
		if (m_txtTweenCurve == null && m_aniCurve?.curves != null && m_aniCurve.curves.Count != 0)
		{
			m_txtTweenCurve = m_aniCurve.curves.get_Item(0);
		}
	}

	private void DOTxtSpeed(int fromSpeed, int toSpeed)
	{
		fromSpeed = ((fromSpeed >= 0) ? fromSpeed : 0);
		toSpeed = ((toSpeed >= 0) ? toSpeed : 0);
		TryInitTxtTweenCurve();
		DOTween.Kill("ModuleMountStamina.SpeedTxt");
		m_speedTxtTweener = null;
		m_doSpeed = fromSpeed;
		m_txtSpeed.Value = fromSpeed.ToString();
		TweenerCore<int, int, NoOptions> tweenerCore = DOTween.To(() => m_doSpeed, (int value) =>
		{
			m_doSpeed = value;
			m_txtSpeed.Value = value.ToString();
		}, toSpeed, 0.33f).SetId("ModuleMountStamina.SpeedTxt");
		if (m_txtTweenCurve != null)
		{
			tweenerCore.SetEase(m_txtTweenCurve);
		}
		else
		{
			tweenerCore.SetEase(Ease.OutQuad);
		}
		m_speedTxtTweener = tweenerCore;
	}

	private void OnFreedomDialogStart(EFreedomDialogEvent id, VarList args)
	{
		SetBoardActive(active: false);
	}

	private void OnFreedomDialogEnd(EFreedomDialogEvent id, VarList args)
	{
		SetBoardActive(active: true);
	}
}
