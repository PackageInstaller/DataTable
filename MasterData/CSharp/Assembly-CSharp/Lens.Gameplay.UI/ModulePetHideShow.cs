using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetHideShow : UIModule
{
	private enum PetHideStateEnum
	{
		None,
		OnStage,
		OffStage,
		Blocked
	}

	protected class Const
	{
		public static string go_petHideShowCd = "go_petHideShowCd";

		public static string go_petHideShow = "go_petHideShow";

		public static string desaturate_up = "desaturate_up";

		public static string desaturate_down = "desaturate_down";

		public static string onClick_petHideShow = "onClick_petHideShow";
	}

	private const string TXT_HIDE_SHOW_CD_PET = "txt_hideShowCdPet";

	private const string FILL_MASK_HIDE_SHOW_PET = "fill_maskHideShowPet";

	private const string GO_PET_HIDE_SHOW_CD = "go_petHideShowCd";

	private const string GO_PET_HIDE_SHOW = "go_petHideShow";

	private const string DESATURATE_UP = "desaturate_up";

	private const string DESATURATE_DOWN = "desaturate_down";

	private const string ON_CLICK_PET_HIDE_SHOW = "onClick_petHideShow";

	private ActionBinderWrap m_onClickPetHideShow;

	private const string PET_HIDE_SHOW_ANIM = "petHideShowAnim";

	protected const string PET_HIDE_SHOW_ICON = "petHideShowIcon";

	protected const string PET_HIDE_SHOW_BTN = "petHideShowBtn";

	private const string STATE_CTRL = "stateCtrl";

	private Animator m_petHideShowAnim;

	protected RectTransform m_petHideShowIcon;

	protected LButton m_petHideShowBtn;

	private LUIStateController m_stateCtrl;

	private int m_BoundPetEntityId = -1;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private Color m_ColorWhite = Color.white;

	private Color m_ColorGray = new Color(0.498f, 0.498f, 0.498f);

	private TimerComponent m_timer;

	private PetHideStateEnum m_petHideState;

	private bool m_isDesaturateGray;

	private bool m_isPetHideShow;

	private bool m_isPetBlocked = true;

	private bool m_isShowOrHide = true;

	private HeroEntity heroEntity;

	private Lens.Gameplay.Modules.BigWorld.HeroData heroData;

	private EntityHandle petEntityHandle;

	private PetEntity petEntity;

	private Lens.Gameplay.Modules.BigWorld.PetData petData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_petHideShowAnim = bind.GetComponent<Animator>("petHideShowAnim");
		m_petHideShowIcon = bind.GetComponent<RectTransform>("petHideShowIcon");
		m_petHideShowBtn = bind.GetComponent<LButton>("petHideShowBtn");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_onClickPetHideShow = new ActionBinderWrap("onClick_petHideShow", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		InitNode();
	}

	private void InitNode()
	{
		bind.SetBool(Const.go_petHideShow, val: false);
		bind.SetBool(Const.go_petHideShowCd, val: false);
		m_isPetHideShow = false;
		bind.SetColor(Const.desaturate_up, m_ColorWhite);
		bind.SetColor(Const.desaturate_down, m_ColorWhite);
		m_isDesaturateGray = false;
	}

	public override void OnOpen()
	{
		m_onClickPetHideShow += new UnityAction(OnClick_petHideShow);
		RegisterListeners();
		OnMainControlSet(EPlayerEvent.ESetMainControl, null);
		SetContentShow(CanShowPetHideShowContent());
		OnControlSchemeChange();
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, MountChangeMount);
	}

	public override void OnShow()
	{
		m_petHideState = PetHideStateEnum.None;
		m_isShowOrHide = true;
		m_isPetBlocked = false;
		SetContentShow(CanShowPetHideShowContent());
		MarkDirty();
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isShowOrHide = false;
		ClearPetHideShowShortcuts();
	}

	public override void Destroy()
	{
		base.Destroy();
		ShortcutGuidePcManager.ShowSingleShortcut(11, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(12, isAdd: false, isGray: false);
	}

	private void Refresh(float deltaTime)
	{
		if (!HasCarriedPet() || petEntityHandle == null || !petEntityHandle.IsValid() || petEntity == null || petData == null)
		{
			SetPetHideShow(bShow: false);
			return;
		}
		if (ShouldHidePetHideShowShortcut())
		{
			SetPetHideShow(bShow: false);
			return;
		}
		if (petEntity.GetPlayer() == null)
		{
			SetPetHideShow(bShow: false);
			return;
		}
		float num = petEntity.PetHideShowCdTime(out var totalTime, out var state);
		if (totalTime.Equals(0f))
		{
			SetPetHideShow(bShow: false);
			return;
		}
		SetPetHideShow(bShow: true);
		if (num > 0f)
		{
			SetDesaturateGray(bGray: false);
			SetPetHideShowAnimOnStage((PetHideStateEnum)state);
		}
		else if (state == 3)
		{
			SetDesaturateGray(bGray: true);
			if (!m_isPetBlocked && m_isShowOrHide)
			{
				RefreshPetHideShowShortcut(PetHideStateEnum.OffStage, isGray: false);
				m_isPetBlocked = true;
			}
		}
		else
		{
			SetDesaturateGray(bGray: false);
			SetPetHideShowAnimOnStage((PetHideStateEnum)state);
			m_isPetBlocked = false;
		}
	}

	private bool HasCarriedPet()
	{
		if (heroEntity?.data == null)
		{
			return false;
		}
		return AzurWorld.heroMgr.GetHeroPetGuid(heroEntity.data.UUID) != 0;
	}

	private bool CanShowPetHideShowContent()
	{
		if (heroEntity != null && HasCarriedPet())
		{
			return !CheckPetBtnIsNotAvliable();
		}
		return false;
	}

	private bool CheckPetBtnIsNotAvliable()
	{
		if (!MountUtil.IsRidingMountOfType(EMountType.Vehicle))
		{
			if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
			{
				return IsHideShowGray();
			}
			return false;
		}
		return true;
	}

	private bool ShouldHidePetHideShowShortcut()
	{
		if (!MountUtil.IsRidingMountOfType(EMountType.Vehicle))
		{
			return IsHideShowGray();
		}
		return true;
	}

	private void RefreshSkillIcon()
	{
		TryGetPetData();
		bool flag = HasCarriedPet() && petData != null && !CheckPetBtnIsNotAvliable();
		SetContentShow((heroEntity != null) & flag);
		if (heroEntity == null)
		{
			SetPetHideShow(bShow: false);
			return;
		}
		SetPetHideShow(flag);
		if (flag)
		{
			MarkDirty();
		}
	}

	private void SetContentShow(bool bShow)
	{
		bind.SetBool(Const.go_petHideShow, CanShowPetHideShowBtn(bShow));
		Emit(EMainCity.RefreshPageMainLeftBottomLayout);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			if (bShow)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainHideShowPet", 8, m_petHideShowIcon, new Vector3(0f, -9f, 0f), 0.975f, LuaCallMode.Self);
			}
			else
			{
				LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, "MainHideShowPet", LuaCallMode.Self);
			}
		}
	}

	private void SetPetHideShow(bool bShow)
	{
		if (!m_isPetHideShow.Equals(bShow))
		{
			m_isPetHideShow = bShow;
			m_petHideState = PetHideStateEnum.None;
			m_isPetBlocked = false;
			if (!bShow)
			{
				ClearPetHideShowShortcuts();
			}
			bind.SetBool(Const.go_petHideShow, CanShowPetHideShowBtn(bShow));
			Emit(EMainCity.RefreshPageMainLeftBottomLayout);
		}
	}

	private static bool CanShowPetHideShowBtn(bool bShow)
	{
		if (bShow)
		{
			return !AppConfigManager.IsPcPlatformForUI;
		}
		return false;
	}

	private void ClearPetHideShowShortcuts()
	{
		if (!AzurWorld.HomeDormMgr.IsInDorm)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(11, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(12, isAdd: false, isGray: false);
			if (AppConfigManager.IsMobilePlatformForGamepad)
			{
				LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			}
		}
	}

	private void RefreshPetHideShowShortcut(PetHideStateEnum state, bool isGray)
	{
		if (!AzurWorld.HomeDormMgr.IsInDorm && m_isShowOrHide)
		{
			if (ShouldHidePetHideShowShortcut())
			{
				ClearPetHideShowShortcuts();
				return;
			}
			ShortcutGuidePcManager.ShowSingleShortcut(11, state != PetHideStateEnum.OffStage, isGray);
			ShortcutGuidePcManager.ShowSingleShortcut(12, state == PetHideStateEnum.OffStage, isGray);
		}
	}

	private void SetDesaturateGray(bool bGray)
	{
		if (!m_isDesaturateGray.Equals(bGray))
		{
			m_isDesaturateGray = bGray;
			if (m_isDesaturateGray)
			{
				bind.SetColor(Const.desaturate_down, m_ColorGray);
				bind.SetColor(Const.desaturate_up, m_ColorGray);
			}
			else
			{
				bind.SetColor(Const.desaturate_down, m_ColorWhite);
				bind.SetColor(Const.desaturate_up, m_ColorWhite);
			}
		}
	}

	private void SetPetHideShowAnimOnStage(PetHideStateEnum state)
	{
		bool value = state == PetHideStateEnum.OffStage;
		if (m_petHideShowAnim != null && m_petHideShowAnim.gameObject.activeInHierarchy)
		{
			m_petHideShowAnim.SetBool(Animator.StringToHash("OnStage"), value);
		}
		m_petHideState = state;
		if (!HasCarriedPet() || ShouldHidePetHideShowShortcut())
		{
			ClearPetHideShowShortcuts();
		}
		else
		{
			RefreshPetHideShowShortcut(m_petHideState, isGray: false);
		}
	}

	private void OnPetEntityLoadFinish()
	{
		RefreshHeroEntity();
		RefreshSkillIcon();
	}

	private void OnSetMainControl()
	{
		RefreshHeroEntity();
		RefreshSkillIcon();
	}

	private void RefreshHeroEntity()
	{
		heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		heroData = heroEntity?.data;
	}

	private void OnPlayerOnMount()
	{
		bool flag = CanShowPetHideShowContent() && !ShouldHidePetHideShowShortcut();
		SetContentShow(flag);
		if (!flag)
		{
			SetPetHideShow(bShow: false);
		}
		else
		{
			MarkDirty();
		}
	}

	private void OnPlayerOutMount()
	{
		bool flag = CanShowPetHideShowContent();
		SetContentShow(flag);
		m_petHideState = PetHideStateEnum.None;
		if (!flag)
		{
			SetPetHideShow(bShow: false);
		}
		else
		{
			MarkDirty();
		}
	}

	private void OnCSEntityMountStateChange()
	{
		bool flag = CanShowPetHideShowContent() && !ShouldHidePetHideShowShortcut();
		SetContentShow(flag);
		if (!flag)
		{
			SetPetHideShow(bShow: false);
		}
		else
		{
			MarkDirty();
		}
	}

	public override void OnClose()
	{
		petEntityHandle = null;
		RemovePetEvent();
		heroEntity = null;
		heroData = null;
		petEntity = null;
		petData = null;
		m_onClickPetHideShow -= new UnityAction(OnClick_petHideShow);
		RemoveListeners();
		m_timer.RemoveTimer("ModulePetHideShow");
		Emit(EMainCity.RefreshPageMainLeftBottomLayout);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, MountChangeMount);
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
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("setMainControl", OnSetMainControl);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("playMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
		LuaShitManager.MountManager.DoMgrAddListenerFunc("onCSEntityMountStateChange", OnCSEntityMountStateChange);
		LuaShitManager.GetTable("L_SettingStore").DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_petHideShowBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainHideShowPet);
		}
	}

	private void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.PetEntityChange, OnCurrentPetEntityChange);
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("petEntityLoadFinish", OnPetEntityLoadFinish);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("setMainControl", OnSetMainControl);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("playMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		LuaShitManager.MountManager.DoMgrRemoveListenerFunc("onCSEntityMountStateChange", OnCSEntityMountStateChange);
		LuaShitManager.GetTable("L_SettingStore").DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_petHideShowBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainHideShowPet);
	}

	private void OnControlSchemeChange(BaseEventArgs args = null)
	{
		m_stateCtrl?.ChangeStatus(InputManager.IsEnableGamePad ? 1 : 0);
	}

	private void TryGetPetData()
	{
		petEntityHandle = heroData?.petEntity;
		PetEntity petEntity = petEntityHandle?.GetEntity<PetEntity>();
		Lens.Gameplay.Modules.BigWorld.PetData petData = petEntity?.data;
		if (m_BoundPetEntityId != (petData?.entityId ?? (-1)))
		{
			RemovePetEvent();
			this.petEntity = petEntity;
			this.petData = petData;
			m_BoundPetEntityId = petData?.entityId ?? (-1);
			m_petHideState = PetHideStateEnum.None;
			m_isShowOrHide = true;
			m_isPetBlocked = false;
			RegisterPetEvent();
		}
		else
		{
			this.petEntity = petEntity;
		}
		MarkDirty();
	}

	private void RegisterPetEvent()
	{
		if (petData != null)
		{
			petData.RegisterHideShowStateChangeEvent(RegisterHideShowStateChangeEvent);
		}
	}

	private void RemovePetEvent()
	{
		m_BoundPetEntityId = -1;
		if (petData != null)
		{
			petData.RemoveHideShowStateChangeEvent(RegisterHideShowStateChangeEvent);
		}
	}

	private void MarkDirty()
	{
		if (!m_timer.FindTimer("ModulePetHideShow.Refresh"))
		{
			m_timer.AddTimerOnce("ModulePetHideShow.Refresh", Refresh, 0f);
		}
	}

	private void RegisterHideShowStateChangeEvent()
	{
		MarkDirty();
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshForControllingEntity();
	}

	private void RefreshForControllingEntity()
	{
		RefreshHeroEntity();
		Lens.Gameplay.Modules.BigWorld.PetData petData = heroData?.petEntity?.GetEntity<PetEntity>()?.data;
		if (m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData) || m_BoundPetEntityId != (petData?.entityId ?? (-1)))
		{
			RefreshSkillIcon();
		}
	}

	private void OnCurrentPetEntityChange(EModuleBattleEvents id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshHeroEntity();
		RefreshSkillIcon();
	}

	private void OnRefreshSkillPanel()
	{
		RefreshHeroEntity();
		SetContentShow(CanShowPetHideShowContent());
	}

	private void OnClick_petHideShow()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_FunctionPanel_Click_Mobile");
		}
		LuaShitManager.PlayerManager.DoAction("firePetHideShow");
	}

	private void MountChangeMount(EMountEvent id, VarList args)
	{
		bool flag = ShouldHidePetHideShowShortcut();
		if ((AzurWorld.HomeDormMgr.IsInDorm || !HasCarriedPet()) | flag)
		{
			ClearPetHideShowShortcuts();
			if (flag)
			{
				SetPetHideShow(bShow: false);
			}
		}
		else if (m_isPetHideShow)
		{
			RefreshPetHideShowShortcut(m_petHideState, isGray: false);
		}
	}

	private bool IsHideShowGray()
	{
		ulong mountGuid = AzurWorld.playerMgr.myPlayerData.mountData.mountGuid;
		FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.GetFormationHero();
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.Mount && MountUtil.IsServerMountGuid(mountGuid))
		{
			return formationHero.createData.petGuid == mountGuid;
		}
		return false;
	}
}
