using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHomeMainRightCenter : UIModule
{
	private TimerComponent m_timerComponent;

	private HomeStore m_homeStore;

	private bool m_isAllowPlow;

	private bool m_isShown;

	private bool m_isPlowKeyRegistered;

	private RectTransform m_pcTrans;

	private RectTransform m_mobileTrans;

	private LTextMeshProUGUI m_filedNumText;

	private RectTransform m_switchMobileTrans;

	private LButton m_farmBtn;

	private RectTransform m_tran_pc;

	private Animation m_anim_landEnterBtn;

	public override void Created()
	{
		InitBindComponents();
		m_timerComponent = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_pcTrans.ActiveTrans(isActive: true);
			m_mobileTrans.ActiveTrans(isActive: false);
		}
		else
		{
			if (AppConfigManager.IsMobilePlatformForGamepad)
			{
				ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			}
			m_pcTrans.ActiveTrans(isActive: false);
			m_mobileTrans.ActiveTrans(isActive: true);
		}
		m_homeStore = StoreManager.GetStore<HomeStore>();
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForGamepad)
		{
			UIManager.RegisterEvent(EUIStatus.Showed, OnPageStatusChanged);
			UIManager.RegisterEvent(EUIStatus.Hide, OnPageStatusChanged);
		}
		RefreshFieldNumData();
	}

	public void ShowShortCut(int id, bool isAdd)
	{
		ModuleShortcutGuideEventArgs e = ClassManager.Get<ModuleShortcutGuideEventArgs>();
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = false;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}

	public override void OnClose()
	{
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForGamepad)
		{
			UIManager.UnregisterEvent(EUIStatus.Showed, OnPageStatusChanged);
			UIManager.UnregisterEvent(EUIStatus.Hide, OnPageStatusChanged);
		}
		RemovePlowKeyListener();
		m_timerComponent?.ClearTimer();
		m_timerComponent = null;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		else if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
	}

	public override void OnShow()
	{
		m_isShown = true;
		RefreshPlowKeyListener();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			if (!AzurWorld.HomeDormMgr.IsInDorm)
			{
				ShowShortCut(7, !InputManager.IsEnableGamePad);
				ShowShortCut(45, !InputManager.IsEnableGamePad);
			}
			else
			{
				ShowShortCut(36, isAdd: true);
			}
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EPageHomeCenter, OpenPageHomeCenter);
		}
		else
		{
			m_switchMobileTrans.ActiveTrans(HomeUtil.OnCheckIsUnLockHomePlowLand());
		}
		RefreshFieldNumData();
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_anim_landEnterBtn?.Play("anim_mainrightcenter_mobile_LandEnterBtn_in");
		}
	}

	private void OpenPageHomeCenter(bool isPress)
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(165) && isPress)
		{
			UIManager.Open("pageHomeCenterNew");
		}
	}

	public void OnRefreshFarmModel(bool isShow)
	{
		if (isShow)
		{
			m_isAllowPlow = HomeUtil.OnCheckIsUnLockHomePlowLand();
		}
		else
		{
			m_isAllowPlow = false;
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_switchMobileTrans.ActiveTrans(isActive: false);
			bool flag = UIManager.GetPage("PageHomeCropEditor") != null;
			if (isShow && !AzurWorld.HomeDormMgr.IsInDorm && !flag)
			{
				ShowShortCut(5, m_isAllowPlow);
			}
			else
			{
				ShowShortCut(5, isAdd: false);
			}
		}
		else if (isShow)
		{
			m_switchMobileTrans.ActiveTrans(HomeUtil.OnCheckIsUnLockHomePlowLand());
		}
		else
		{
			m_switchMobileTrans.ActiveTrans(isActive: false);
		}
	}

	public void RemoveShortCut()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			if (!AzurWorld.HomeDormMgr.IsInDorm)
			{
				ShowShortCut(5, isAdd: false);
				ShowShortCut(7, isAdd: false);
				ShowShortCut(45, isAdd: false);
				m_isAllowPlow = false;
			}
			else
			{
				ShowShortCut(36, isAdd: false);
			}
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EPageHomeCenter, OpenPageHomeCenter);
		}
	}

	public override void OnHide()
	{
		m_isShown = false;
		RemovePlowKeyListener();
		RemoveShortCut();
		RefreshFieldNumData();
	}

	private void OnPageStatusChanged(EUIStatus id, VarList args)
	{
		RefreshPlowKeyListener();
	}

	private void RefreshPlowKeyListener()
	{
		if (!m_isShown || (!AppConfigManager.IsPcPlatformForUI && !AppConfigManager.IsMobilePlatformForGamepad))
		{
			RemovePlowKeyListener();
			return;
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && topPage.name == UIPageName.pageMainCity)
		{
			if (!m_isPlowKeyRegistered)
			{
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEnterPlowMode, OnHomeEnterPlowMode, CanConsumePlowTriangle);
				m_isPlowKeyRegistered = true;
			}
		}
		else
		{
			RemovePlowKeyListener();
		}
	}

	private void RemovePlowKeyListener()
	{
		if (m_isPlowKeyRegistered)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEnterPlowMode, OnHomeEnterPlowMode);
			m_isPlowKeyRegistered = false;
		}
	}

	private void OnHomeEnterPlowMode(bool isPress)
	{
		if (isPress)
		{
			OnPressKeyCodeE();
		}
	}

	private bool CanConsumePlowTriangle()
	{
		if (AzurWorld.HomeDormMgr.IsInDorm || !m_isAllowPlow || AzurWorld.HomeMgr.CaressModule.IsInCaressing())
		{
			return false;
		}
		AzurWorld.HomeMgr.BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		if (blockId != 0)
		{
			return AzurWorld.HomeMgr.BlockModule.OnIsUnLockByBlockId(blockId);
		}
		return false;
	}

	public void OnPressKeyCodeE()
	{
		if (AzurWorld.HomeDormMgr.IsInDorm || !m_isAllowPlow || AzurWorld.HomeMgr.CaressModule.IsInCaressing())
		{
			return;
		}
		AzurWorld.HomeMgr.BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		if (blockId == 0 || !AzurWorld.HomeMgr.BlockModule.OnIsUnLockByBlockId(blockId))
		{
			WorldAdapter.ShowFlyMsg("notice_home_arrange_tip_7", isWordsKey: true);
		}
		else if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_anim_landEnterBtn?.Play("anim_mainrightcenter_mobile_LandEnterBtn_out");
			UIManager.uiListenerMiddleware.TempPauseInput(isPause: true);
			m_timerComponent.AddTimerOnce("PageHomeCropEditor", (float deltaTime) =>
			{
				UIManager.uiListenerMiddleware.TempPauseInput(isPause: false);
				UIManager.Open("PageHomeCropEditor");
			}, 0.2f);
		}
		else
		{
			UIManager.Open("PageHomeCropEditor");
		}
	}

	public void RefreshFieldNumData()
	{
		m_filedNumText.text = TDWordsTable.Get("ui_home_plantmode");
	}

	public void OnControlSchemeChange(BaseEventArgs args)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			bool flag = UIManager.GetPage(UIPageName.pageMainCity)?.isOnTop ?? false;
			if (!AzurWorld.HomeDormMgr.IsInDorm)
			{
				ShowShortCut(7, flag && !InputManager.IsEnableGamePad);
				ShowShortCut(45, flag && !InputManager.IsEnableGamePad);
			}
		}
	}

	private void InitBindComponents()
	{
		m_pcTrans = bind.GetComponent<RectTransform>("pcTrans");
		m_mobileTrans = bind.GetComponent<RectTransform>("mobileTrans");
		m_filedNumText = bind.GetComponent<LTextMeshProUGUI>("filedNumText");
		m_switchMobileTrans = bind.GetComponent<RectTransform>("switchMobileTrans");
		m_farmBtn = bind.GetComponent<LButton>("farmBtn");
		m_tran_pc = bind.GetComponent<RectTransform>("tran_pc");
		m_anim_landEnterBtn = bind.GetComponent<Animation>("anim_landEnterBtn");
		m_pcTrans.ActiveTrans(isActive: true);
		m_mobileTrans.ActiveTrans(isActive: false);
		m_filedNumText.text = "";
		m_switchMobileTrans.ActiveTrans(isActive: false);
		m_farmBtn.onClick.AddListener(OnPressKeyCodeE);
	}
}
