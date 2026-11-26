using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageCoolRunning")]
public class PageCoolRunning : Page, IEscSystem, IUISystem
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

	private ModuleCoolRunningControl m_moduleCoolRunningControl;

	private PageMainCity m_pageMainCity;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleSkillControlTrans = bind.GetComponent<RectTransform>("moduleSkillControlTrans");
		m_moduleJoystickParentTrans = bind.GetComponent<RectTransform>("moduleJoystickParentTrans");
		m_modulePlayerHpTrans = bind.GetComponent<RectTransform>("modulePlayerHpTrans");
		m_moduleBossHpTrans = bind.GetComponent<RectTransform>("moduleBossHpTrans");
	}

	public override void OnPreOpen()
	{
	}

	public override void Created()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		m_moduleCoolRunningControl = AddModule<ModuleCoolRunningControl, GameObject>(this, m_moduleSkillControlTrans.gameObject);
		CoolRunningUiOption coolRunningUiOption = options as CoolRunningUiOption;
		moduleCtrl.AddSubModule(3, "moduleSkyBattlePlayerHp", m_modulePlayerHpTrans, typeof(ModuleSkyBattlePlayerHp), coolRunningUiOption);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		moduleCtrl.OpenSubModulesByIndex(isPcPlatformForUI ? 1 : 2, null, isForceSync: true);
	}

	public override void OnClose()
	{
		base.OnClose();
		OnCloseCallback();
	}

	public override void OnShow()
	{
		base.OnShow();
		CoolRunningUiOption coolRunningUiOption = options as CoolRunningUiOption;
		if (!string.IsNullOrEmpty(coolRunningUiOption?.playAudioEvent))
		{
			AudioManager.Play(coolRunningUiOption.playAudioEvent);
		}
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		if (m_pageMainCity != null)
		{
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleStarHealing")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl?.GetSubModule("modulePlayerHp")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleBattleControl")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleQuickItemBarEntrance")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleMiniMap")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleHero")?.obj?.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("LeftBottomLayout")?.gameObject?.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("transTask")?.gameObject?.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("transGeneral")?.gameObject?.TrySetActive(isActive: false);
			m_pageMainCity.GetBindComponent("trans_moduleMovementBlock")?.gameObject?.TrySetActive(isActive: false);
		}
		ShowOrHideShortcut(isShow: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		CoolRunningUiOption coolRunningUiOption = options as CoolRunningUiOption;
		if (!string.IsNullOrEmpty(coolRunningUiOption?.stopAudioEvent))
		{
			AudioManager.Play(coolRunningUiOption.stopAudioEvent);
		}
		if (m_pageMainCity != null)
		{
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleStarHealing")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl?.GetSubModule("modulePlayerHp")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleBattleControl")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleQuickItemBarEntrance")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleMiniMap")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.moduleCtrl?.GetSubModule("moduleHero")?.obj?.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("LeftBottomLayout")?.gameObject?.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("transTask")?.gameObject?.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("transGeneral")?.gameObject?.TrySetActive(isActive: true);
			m_pageMainCity.GetBindComponent("trans_moduleMovementBlock")?.gameObject?.TrySetActive(isActive: true);
		}
		ShowOrHideShortcut(isShow: false);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_moduleCoolRunningControl = null;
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

	public void OnEsc()
	{
	}
}
