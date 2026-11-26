using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageSkyBattle")]
public class PageSkyBattle : Page, IUpdateSystem, IEscSystem, IUISystem
{
	private enum EBattletStatus
	{
		None,
		PC,
		Mobile
	}

	private const string MODULE_SKILL_CONTROL_TRANS = "moduleSkillControlTrans";

	private const string MODULE_JOYSTICK_PARENT_TRANS = "moduleJoystickParentTrans";

	private const string MODULE_PLAYER_HP_TRANS = "modulePlayerHpTrans";

	private const string MODULE_BOSS_HP_TRANS = "moduleBossHpTrans";

	private RectTransform m_moduleSkillControlTrans;

	private RectTransform m_moduleJoystickParentTrans;

	private RectTransform m_modulePlayerHpTrans;

	private RectTransform m_moduleBossHpTrans;

	private ModuleSkyBattleControl m_moduleSkillControl;

	private PageMainCity m_pageMainCity;

	private ModuleSkyBattlePlayerHp m_playerHp;

	private ModuleSkyBattleBossHpList m_BossHpList;

	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleSkillControlTrans = bind.GetComponent<RectTransform>("moduleSkillControlTrans");
		m_moduleJoystickParentTrans = bind.GetComponent<RectTransform>("moduleJoystickParentTrans");
		m_modulePlayerHpTrans = bind.GetComponent<RectTransform>("modulePlayerHpTrans");
		m_moduleBossHpTrans = bind.GetComponent<RectTransform>("moduleBossHpTrans");
	}

	public override void Created()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		ModuleMovementBlockMobileOption moduleMovementBlockMobileOption = new ModuleMovementBlockMobileOption();
		moduleMovementBlockMobileOption.isHideBoard = true;
		SkyBattleUiOption p = options as SkyBattleUiOption;
		m_moduleSkillControl = AddModule<ModuleSkyBattleControl, GameObject>(this, m_moduleSkillControlTrans.gameObject);
		moduleCtrl.AddSubModule(2, "moduleMovementBlockMobile", m_moduleJoystickParentTrans, typeof(ModuleMovementBlockMobile), moduleMovementBlockMobileOption);
		m_playerHp = AddModule<ModuleSkyBattlePlayerHp, GameObject, UIModuleOptions>(this, m_modulePlayerHpTrans.gameObject, p);
		m_BossHpList = AddModule<ModuleSkyBattleBossHpList, GameObject, UIModuleOptions>(this, m_moduleBossHpTrans.gameObject, p);
	}

	public void OnEsc()
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
		OnRefreshSkillPanel();
	}

	private void OnRefreshSkillPanel()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		moduleCtrl.OpenSubModulesByIndex(isPcPlatformForUI ? 1 : 2, null, isForceSync: true);
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UIManager.GetPage("pageChallengeMain") is PageChallengeMain pageChallengeMain && pageChallengeMain.canvas != null)
		{
			pageChallengeMain.canvas.sortingOrder = 20;
		}
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		if (m_pageMainCity != null)
		{
			m_pageMainCity.moduleCtrl.GetSubModule("modulePlayerHp")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleBattleControl")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleQuickItemBarEntrance")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleMiniMap")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleHero")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl.GetSubModule("ModuleMountStamina")?.obj.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("LeftBottomLayout")?.gameObject.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("transTask")?.gameObject.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("transMovementBlock")?.gameObject.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("transGeneral")?.gameObject.TrySetActive(isActive: false);
		}
		ShowOrHideShortcut(isShow: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_pageMainCity != null)
		{
			m_pageMainCity.moduleCtrl.GetSubModule("modulePlayerHp")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleBattleControl")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleQuickItemBarEntrance")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleMiniMap")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl.GetSubModule("moduleHero")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl.GetSubModule("ModuleMountStamina")?.obj.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("LeftBottomLayout")?.gameObject.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("transTask")?.gameObject.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("transMovementBlock")?.gameObject.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("transGeneral")?.gameObject.TrySetActive(isActive: true);
			(m_pageMainCity.moduleCtrl.GetSubModule("moduleMainCityBtnFunc")?.script)?.OnShow();
		}
		ShowOrHideShortcut(isShow: false);
	}

	public override void OnClose()
	{
		RemoveListeners();
		base.OnClose();
		OnCloseCallback();
	}

	public override void Destroy()
	{
		base.Destroy();
		m_moduleSkillControl = null;
		m_moduleSkillControlTrans = null;
	}

	private void ShowOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageQuickItemBar;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}
}
