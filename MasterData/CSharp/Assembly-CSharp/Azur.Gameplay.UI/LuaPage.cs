using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using XLua;

namespace Azur.Gameplay.UI;

public sealed class LuaPage : Page, ICheckable
{
	public LuaTable scriptObject;

	public LuaFunction luaReCreated;

	public LuaFunction luaCreated;

	public LuaFunction luaPreOpen;

	public LuaFunction luaOpen;

	public LuaFunction luaSetup;

	public LuaFunction luaShow;

	public LuaFunction luaHide;

	public LuaFunction luaPreClose;

	public LuaFunction luaClose;

	public LuaFunction luaUpdate;

	public LuaFunction luaOpenModules;

	public LuaFunction luaShowModules;

	public LuaFunction luaHideModules;

	public LuaFunction luaCloseModules;

	public LuaFunction luaUnBind;

	public LuaFunction luaDestroy;

	public LuaFunction luaRefreshPageView;

	public LuaFunction luaRefreshPagePanel;

	public LuaFunction luaPlayTransitionModules;

	public LuaFunction luaOnTopChange;

	public LuaFunction luaOnTopChangeModules;

	public LuaFunction luaGamepadEsc;

	private int m_pageUpdateHandlerId;

	public LuaUIOptions luaOption => options as LuaUIOptions;

	public LuaUIOptions luaCloseOption => closeOptions as LuaUIOptions;

	public bool Check(UIOptions options)
	{
		LuaTable tab = ((LuaUIOptions)options)?.table;
		string luaRelatePath = config.resConfig.luaRelatePath;
		bool result = UIManager.luaMiddleware.CheckUIOpen(luaRelatePath, tab);
		base.options = options;
		return result;
	}

	public override void Initialize(PageConfig config)
	{
		base.Initialize(config);
		scriptObject = UIManager.luaMiddleware.CreatePage(config.name, config.resConfig.luaRelatePath);
		scriptObject.Set("status", "opening");
		scriptObject.Set("assetName", config.resConfig.assetRelateName);
		scriptObject.Set("csharpPage", this);
		scriptObject.Set("options", options);
		luaReCreated = scriptObject.Get<LuaFunction>("reCreated");
		luaCreated = scriptObject.Get<LuaFunction>("created");
		luaPreOpen = scriptObject.Get<LuaFunction>("preOpen");
		luaOpen = scriptObject.Get<LuaFunction>("open");
		luaSetup = scriptObject.Get<LuaFunction>("setup");
		luaShow = scriptObject.Get<LuaFunction>("show");
		luaHide = scriptObject.Get<LuaFunction>("hide");
		luaPreClose = scriptObject.Get<LuaFunction>("preClose");
		luaClose = scriptObject.Get<LuaFunction>("close");
		luaUpdate = scriptObject.Get<LuaFunction>("update");
		luaOnTopChange = scriptObject.Get<LuaFunction>("onTopChange");
		luaOpenModules = scriptObject.Get<LuaFunction>("openModules");
		luaShowModules = scriptObject.Get<LuaFunction>("showModules");
		luaHideModules = scriptObject.Get<LuaFunction>("hideModules");
		luaCloseModules = scriptObject.Get<LuaFunction>("closeModules");
		luaOnTopChangeModules = scriptObject.Get<LuaFunction>("onTopChangeModules");
		luaPlayTransitionModules = scriptObject.Get<LuaFunction>("playTransitionModules");
		luaUnBind = scriptObject.Get<LuaFunction>("_ensureUnbind");
		luaDestroy = scriptObject.Get<LuaFunction>("_dispose");
		luaRefreshPageView = scriptObject.Get<LuaFunction>("refreshPageView");
		luaRefreshPagePanel = scriptObject.Get<LuaFunction>("refreshPagePanel");
		luaGamepadEsc = scriptObject.Get<LuaFunction>("gamepadEsc");
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		scriptObject.Set("options", luaOption?.table);
		if (status != EUIStatus.None)
		{
			luaRefreshPageView.Action(scriptObject, luaOption?.table);
		}
	}

	public override void RefreshPagePanel()
	{
		base.RefreshPagePanel();
		luaRefreshPagePanel.Action(scriptObject, luaOption?.table);
	}

	public override void SetCloseOptions(UIOptions options)
	{
		base.SetCloseOptions(options);
		scriptObject.Set("closeOptions", luaCloseOption?.table);
	}

	public override void ReCreated()
	{
		luaReCreated?.Action(scriptObject, gameObject);
	}

	public override void Created()
	{
		scriptObject.Set("uiBinding", gameObject.GetComponent<UIBinding>());
		scriptObject.Set("canvas", canvas);
		scriptObject.Set("graphicRaycaster", raycaster);
		scriptObject.Set("canvasGroup", transition.group);
		scriptObject.Set("blendDefinition", transition.blendDefinition);
		luaCreated?.Action(scriptObject, gameObject);
	}

	public override void PlayTransition(EUITransitionType type)
	{
		luaPlayTransitionModules?.Action(scriptObject, (int)type);
	}

	public override void OnPreOpen()
	{
		scriptObject.Set("status", "shown");
		luaPreOpen?.Action(scriptObject, luaOption?.table);
		luaSetup?.Action(scriptObject, luaOption?.table);
	}

	public override void OnOpen()
	{
		luaOpen?.Action(scriptObject, luaOption?.table);
		luaOpenModules?.Action(scriptObject, luaOption?.table);
	}

	public override void OnShow()
	{
		base.OnShow();
		scriptObject.Set("status", "shown");
		luaShow?.Action(scriptObject, luaOption?.table);
		luaShowModules?.Action(scriptObject);
		if (luaUpdate != null && m_pageUpdateHandlerId <= 0)
		{
			m_pageUpdateHandlerId = UIManager.GetPageUpdateHandlerId();
			UIManager.luaMiddleware.AddPageUpdateHandler(m_pageUpdateHandlerId, scriptObject, luaUpdate);
		}
	}

	public override void OnTopChange()
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		if (!LuaManager.IsLuaStarted() || luaEnv == null)
		{
			return;
		}
		using LuaTable luaTable = luaEnv.NewTable();
		luaTable.Set("topLv", topLv);
		luaTable.Set("lastTopLv", lastTopLv);
		luaTable.Set("isOnTop", isOnTop);
		luaTable.Set("lastIsOnTop", lastIsOnTop);
		luaOnTopChange?.Action(scriptObject, luaTable);
		luaOnTopChangeModules?.Action(scriptObject, luaTable);
	}

	public override void OnHide()
	{
		try
		{
			scriptObject.Set("status", "hided");
			luaHide?.Action(scriptObject, luaOption?.table);
			luaHideModules?.Action(scriptObject);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		if (m_pageUpdateHandlerId > 0)
		{
			UIManager.luaMiddleware.RemovePageUpdateHandler(m_pageUpdateHandlerId);
			m_pageUpdateHandlerId = 0;
		}
	}

	public override void OnClose()
	{
		overrideInputMap = EInputMapType.BlanketInputMap;
		scriptObject.Set("status", "closed");
		luaClose?.Action(scriptObject, luaOption?.table);
		luaCloseModules?.Action(scriptObject, luaOption?.table);
		if (luaOption != null && luaOption.table.ContainsKey("closeCallback"))
		{
			luaOption.table.Get<LuaFunction>("closeCallback").Action();
		}
		if (luaCloseOption != null && luaCloseOption.table.ContainsKey("closeCallback"))
		{
			luaCloseOption.table.Get<Action>("closeCallback")();
		}
	}

	public override void Destroy()
	{
		try
		{
			luaUnBind?.Action(scriptObject);
			luaDestroy?.Action(scriptObject);
			if (luaOption != null)
			{
				luaOption.table?.Dispose();
				if (luaOption.objIndex != 0)
				{
					ClassManager.Free(luaOption);
				}
				options = null;
			}
			scriptObject.Set<string, object>("csharpPage", null);
			scriptObject.Set<string, object>("options", null);
			scriptObject.Dispose();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		finally
		{
			if (m_pageUpdateHandlerId > 0)
			{
				UIManager.luaMiddleware.RemovePageUpdateHandler(m_pageUpdateHandlerId);
				m_pageUpdateHandlerId = 0;
			}
			base.Destroy();
		}
	}

	public WaitComponent AddWaitComponent()
	{
		return AddComponent<WaitComponent>();
	}

	public void RemoveWaitComponent()
	{
		RemoveComponent<WaitComponent>();
	}

	public override bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad || inputActionBinding == null)
		{
			return false;
		}
		if (luaGamepadEsc != null && luaGamepadEsc.Func<LuaTable, LuaTable, bool>(scriptObject, luaOption?.table))
		{
			return true;
		}
		return base.GamepadEsc();
	}
}
