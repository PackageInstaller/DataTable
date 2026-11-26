using Lens.Framework.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class UILuaModule : UIModule
{
	public LuaTable scriptObject;

	public string uiName;

	public LuaFunction luaCreated;

	public LuaFunction luaOpen;

	public LuaFunction luaShow;

	public LuaFunction luaHide;

	public LuaFunction luaClose;

	public LuaFunction luaOpenModules;

	public LuaFunction luaShowModules;

	public LuaFunction luaHideModules;

	public LuaFunction luaCloseModules;

	public LuaFunction luaUnBind;

	public LuaFunction luaDestroy;

	public virtual void SetUiName()
	{
	}

	public override void Initialize(GameObject go)
	{
		SetUiName();
		gameObject = go;
		bind = AddComponent<BindDataComponent, GameObject>(go);
		scriptObject = UIManager.luaMiddleware.CreateModule(uiName);
		luaCreated = scriptObject.Get<LuaFunction>("created");
		luaOpen = scriptObject.Get<LuaFunction>("open");
		luaShow = scriptObject.Get<LuaFunction>("show");
		luaHide = scriptObject.Get<LuaFunction>("hide");
		luaClose = scriptObject.Get<LuaFunction>("close");
		luaOpenModules = scriptObject.Get<LuaFunction>("openModules");
		luaShowModules = scriptObject.Get<LuaFunction>("showModules");
		luaHideModules = scriptObject.Get<LuaFunction>("hideModules");
		luaCloseModules = scriptObject.Get<LuaFunction>("closeModules");
		luaUnBind = scriptObject.Get<LuaFunction>("_ensureUnbind");
		luaDestroy = scriptObject.Get<LuaFunction>("_dispose");
		if (gameObject.GetComponent<LBlendDefinition>() != null)
		{
			transition = AddComponent<TransitionComponent, GameObject>(go);
		}
		Created();
	}

	public override void Initialize(GameObject go, UIModuleOptions options)
	{
		base.options = options;
		Initialize(go);
	}

	public override void Created()
	{
		scriptObject.Set("uiBinding", gameObject.GetComponent<UIBinding>());
		if (parent is Page)
		{
			luaCreated?.Action<LuaTable, LuaTable, LuaTable, IUIEntity>(scriptObject, null, null, parent as Page);
		}
		else
		{
			luaCreated?.Action<LuaTable, LuaTable, LuaTable, IUIEntity>(scriptObject, null, null, parent);
		}
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
		if (!scriptObject.ContainsKey("isOpen") || !scriptObject.Get<bool>("isOpen"))
		{
			luaOpen?.Action(scriptObject);
			luaOpenModules?.Action(scriptObject);
		}
	}

	public override void OnShow()
	{
		if (!scriptObject.ContainsKey("isShow") || !scriptObject.Get<bool>("isShow"))
		{
			scriptObject.Set("isShow", value: true);
			luaShow?.Action(scriptObject, options);
			luaShowModules?.Action(scriptObject);
		}
	}

	public override void OnHide()
	{
		scriptObject?.Set("isShow", value: false);
		luaHide?.Action(scriptObject);
		luaHideModules?.Action(scriptObject);
	}

	public override void OnClose()
	{
		scriptObject.Set("isOpen", value: false);
		luaClose?.Action(scriptObject);
		luaCloseModules?.Action(scriptObject);
	}

	public override void Destroy()
	{
		luaUnBind?.Action(scriptObject);
		luaDestroy?.Action(scriptObject);
		luaCreated?.Dispose();
		luaOpen?.Dispose();
		luaShow?.Dispose();
		luaHide?.Dispose();
		luaClose?.Dispose();
		luaOpenModules?.Dispose();
		luaShowModules?.Dispose();
		luaHideModules?.Dispose();
		luaCloseModules?.Dispose();
		luaUnBind?.Dispose();
		luaDestroy?.Dispose();
		luaCreated = null;
		luaOpen = null;
		luaShow = null;
		luaHide = null;
		luaClose = null;
		luaOpenModules = null;
		luaShowModules = null;
		luaHideModules = null;
		luaCloseModules = null;
		luaUnBind = null;
		luaDestroy = null;
		scriptObject?.Dispose();
		scriptObject = null;
		base.Destroy();
	}

	public void OnReset()
	{
	}
}
