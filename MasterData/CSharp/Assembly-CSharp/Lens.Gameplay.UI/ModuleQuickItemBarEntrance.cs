using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleQuickItemBarEntrance : UIModule
{
	private LButton m_entryBtn;

	private void InitBindComponents()
	{
		m_entryBtn = bind.GetComponent<LButton>("entryBtn");
		m_entryBtn.onClick.AddListener(OnClickEntryBtn);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainQuickItemBar", 5, m_entryBtn.gameObject.transform as RectTransform, new Vector2(0f, -67f), LuaCallMode.Self);
		}
	}

	private void DisposeBindComponents()
	{
		m_entryBtn.onClick.RemoveListener(OnClickEntryBtn);
		m_entryBtn = null;
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public override void Created()
	{
		InitBindComponents();
	}

	public override void OnPreOpen()
	{
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		InputManager.AddKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
		RefreshVisibleByQuickItemBarSystemUnlock();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		OnControlSchemeChange(null);
	}

	public override void OnClose()
	{
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		InputManager.RemoveKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void Destroy()
	{
		base.Destroy();
		DisposeBindComponents();
	}

	private void OnClickMainQuickItemBar(bool isPress)
	{
		if (isPress)
		{
			OnClickEntryBtn();
		}
	}

	private void OnClickEntryBtn()
	{
		AzurWorld.QuickItemMgr.isClickMainQuickItemBar = true;
		if (UIManager.GetPage(UIPageName.pageMainCity) is PageMainCity pageMainCity)
		{
			pageMainCity.RefreshToggleAnim(open: false);
		}
	}

	private void RefreshVisibleByQuickItemBarSystemUnlock()
	{
		gameObject.TrySetActive(AzurWorld.QuickItemMgr.isQuickItemManagerSystemUnlock);
	}

	private void OnSystemUnlockUpdate(ESystemUnlockEvent eSystemUnlockEvent, VarList varList)
	{
		if (varList != null && varList.GetInt(0) == 1019)
		{
			RefreshVisibleByQuickItemBarSystemUnlock();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		m_entryBtn.SetActive(!InputManager.IsEnableGamePad);
	}
}
