using System;
using Lens.Tools.RuntimeDebug;
using Lens.Tools.RuntimeDebug.Actions;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensToolsRuntimeDebugRuntimeDebugActionHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RuntimeDebugActionHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 16, 0, 0);
		Utils.RegisterFunc(L, -4, "InvokeButtonAction", _m_InvokeButtonAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeInputAction", _m_InvokeInputAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetToggleState", _m_GetToggleState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetToggleState", _m_SetToggleState_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTouchToggleActive", _m_GetTouchToggleActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTouchToggleActive", _m_SetTouchToggleActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsVisible", _m_IsVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterButton", _m_RegisterButton_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterToggle", _m_RegisterToggle_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterInput", _m_RegisterInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterFlag", _m_RegisterFlag_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterEnum", _m_RegisterEnum_xlua_st_);
		Utils.RegisterFunc(L, -4, "Unregister", _m_Unregister_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterByGroup", _m_UnregisterByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearAllCachedActions", _m_ClearAllCachedActions_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeButtonAction_xlua_st_(IntPtr L)
	{
		try
		{
			string groupName = Lua.lua_tostring(L, 1);
			string actionName = Lua.lua_tostring(L, 2);
			bool value = RuntimeDebugActionHelper.InvokeButtonAction(groupName, actionName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeInputAction_xlua_st_(IntPtr L)
	{
		try
		{
			string groupName = Lua.lua_tostring(L, 1);
			string actionName = Lua.lua_tostring(L, 2);
			string inputStr = Lua.lua_tostring(L, 3);
			bool value = RuntimeDebugActionHelper.InvokeInputAction(groupName, actionName, inputStr);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetToggleState_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				bool defaultVal = LuaRef.lua_toboolean(L, 3);
				bool toggleState = RuntimeDebugActionHelper.GetToggleState(groupName, actionName, defaultVal);
				LuaRef.lua_pushboolean(L, toggleState);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				bool toggleState2 = RuntimeDebugActionHelper.GetToggleState(groupName2, actionName2);
				LuaRef.lua_pushboolean(L, toggleState2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.GetToggleState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetToggleState_xlua_st_(IntPtr L)
	{
		try
		{
			string groupName = Lua.lua_tostring(L, 1);
			string actionName = Lua.lua_tostring(L, 2);
			bool isOn = LuaRef.lua_toboolean(L, 3);
			bool value = RuntimeDebugActionHelper.SetToggleState(groupName, actionName, isOn);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTouchToggleActive_xlua_st_(IntPtr L)
	{
		try
		{
			bool touchToggleActive = RuntimeDebugActionHelper.GetTouchToggleActive();
			LuaRef.lua_pushboolean(L, touchToggleActive);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTouchToggleActive_xlua_st_(IntPtr L)
	{
		try
		{
			RuntimeDebugActionHelper.SetTouchToggleActive(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsVisible_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = RuntimeDebugActionHelper.IsVisible();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterButton_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				Action action = objectTranslator.GetDelegate<Action>(L, 3);
				bool autoClosePanel = LuaRef.lua_toboolean(L, 4);
				string desc = Lua.lua_tostring(L, 5);
				string shortcut = Lua.lua_tostring(L, 6);
				BaseDebugAction o = RuntimeDebugActionHelper.RegisterButton(groupName, actionName, action, autoClosePanel, desc, shortcut);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				Action action2 = objectTranslator.GetDelegate<Action>(L, 3);
				bool autoClosePanel2 = LuaRef.lua_toboolean(L, 4);
				string desc2 = Lua.lua_tostring(L, 5);
				BaseDebugAction o2 = RuntimeDebugActionHelper.RegisterButton(groupName2, actionName2, action2, autoClosePanel2, desc2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string groupName3 = Lua.lua_tostring(L, 1);
				string actionName3 = Lua.lua_tostring(L, 2);
				Action action3 = objectTranslator.GetDelegate<Action>(L, 3);
				bool autoClosePanel3 = LuaRef.lua_toboolean(L, 4);
				BaseDebugAction o3 = RuntimeDebugActionHelper.RegisterButton(groupName3, actionName3, action3, autoClosePanel3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3))
			{
				string groupName4 = Lua.lua_tostring(L, 1);
				string actionName4 = Lua.lua_tostring(L, 2);
				Action action4 = objectTranslator.GetDelegate<Action>(L, 3);
				BaseDebugAction o4 = RuntimeDebugActionHelper.RegisterButton(groupName4, actionName4, action4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.RegisterButton!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterToggle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<bool>>(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				Func<bool> actionGet = objectTranslator.GetDelegate<Func<bool>>(L, 3);
				Action<bool> actionSet = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				bool autoClosePanel = LuaRef.lua_toboolean(L, 5);
				string desc = Lua.lua_tostring(L, 6);
				string shortcut = Lua.lua_tostring(L, 7);
				BaseDebugAction o = RuntimeDebugActionHelper.RegisterToggle(groupName, actionName, actionGet, actionSet, autoClosePanel, desc, shortcut);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<bool>>(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				Func<bool> actionGet2 = objectTranslator.GetDelegate<Func<bool>>(L, 3);
				Action<bool> actionSet2 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				bool autoClosePanel2 = LuaRef.lua_toboolean(L, 5);
				string desc2 = Lua.lua_tostring(L, 6);
				BaseDebugAction o2 = RuntimeDebugActionHelper.RegisterToggle(groupName2, actionName2, actionGet2, actionSet2, autoClosePanel2, desc2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<bool>>(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string groupName3 = Lua.lua_tostring(L, 1);
				string actionName3 = Lua.lua_tostring(L, 2);
				Func<bool> actionGet3 = objectTranslator.GetDelegate<Func<bool>>(L, 3);
				Action<bool> actionSet3 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				bool autoClosePanel3 = LuaRef.lua_toboolean(L, 5);
				BaseDebugAction o3 = RuntimeDebugActionHelper.RegisterToggle(groupName3, actionName3, actionGet3, actionSet3, autoClosePanel3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<bool>>(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4))
			{
				string groupName4 = Lua.lua_tostring(L, 1);
				string actionName4 = Lua.lua_tostring(L, 2);
				Func<bool> actionGet4 = objectTranslator.GetDelegate<Func<bool>>(L, 3);
				Action<bool> actionSet4 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				BaseDebugAction o4 = RuntimeDebugActionHelper.RegisterToggle(groupName4, actionName4, actionGet4, actionSet4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.RegisterToggle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterInput_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 3);
				bool autoClosePanel = LuaRef.lua_toboolean(L, 4);
				string desc = Lua.lua_tostring(L, 5);
				string shortcut = Lua.lua_tostring(L, 6);
				BaseDebugAction o = RuntimeDebugActionHelper.RegisterInput(groupName, actionName, action, autoClosePanel, desc, shortcut);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				Action<string> action2 = objectTranslator.GetDelegate<Action<string>>(L, 3);
				bool autoClosePanel2 = LuaRef.lua_toboolean(L, 4);
				string desc2 = Lua.lua_tostring(L, 5);
				BaseDebugAction o2 = RuntimeDebugActionHelper.RegisterInput(groupName2, actionName2, action2, autoClosePanel2, desc2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string groupName3 = Lua.lua_tostring(L, 1);
				string actionName3 = Lua.lua_tostring(L, 2);
				Action<string> action3 = objectTranslator.GetDelegate<Action<string>>(L, 3);
				bool autoClosePanel3 = LuaRef.lua_toboolean(L, 4);
				BaseDebugAction o3 = RuntimeDebugActionHelper.RegisterInput(groupName3, actionName3, action3, autoClosePanel3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string groupName4 = Lua.lua_tostring(L, 1);
				string actionName4 = Lua.lua_tostring(L, 2);
				Action<string> action4 = objectTranslator.GetDelegate<Action<string>>(L, 3);
				BaseDebugAction o4 = RuntimeDebugActionHelper.RegisterInput(groupName4, actionName4, action4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.RegisterInput!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterFlag_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 3) && objectTranslator.Assignable<Action<int>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				string[] flags = (string[])objectTranslator.GetObject(L, 3, typeof(string[]));
				Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 4);
				bool autoClosePanel = LuaRef.lua_toboolean(L, 5);
				string desc = Lua.lua_tostring(L, 6);
				string shortcut = Lua.lua_tostring(L, 7);
				BaseDebugAction o = RuntimeDebugActionHelper.RegisterFlag(groupName, actionName, flags, action, autoClosePanel, desc, shortcut);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 3) && objectTranslator.Assignable<Action<int>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				string[] flags2 = (string[])objectTranslator.GetObject(L, 3, typeof(string[]));
				Action<int> action2 = objectTranslator.GetDelegate<Action<int>>(L, 4);
				bool autoClosePanel2 = LuaRef.lua_toboolean(L, 5);
				string desc2 = Lua.lua_tostring(L, 6);
				BaseDebugAction o2 = RuntimeDebugActionHelper.RegisterFlag(groupName2, actionName2, flags2, action2, autoClosePanel2, desc2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 3) && objectTranslator.Assignable<Action<int>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string groupName3 = Lua.lua_tostring(L, 1);
				string actionName3 = Lua.lua_tostring(L, 2);
				string[] flags3 = (string[])objectTranslator.GetObject(L, 3, typeof(string[]));
				Action<int> action3 = objectTranslator.GetDelegate<Action<int>>(L, 4);
				bool autoClosePanel3 = LuaRef.lua_toboolean(L, 5);
				BaseDebugAction o3 = RuntimeDebugActionHelper.RegisterFlag(groupName3, actionName3, flags3, action3, autoClosePanel3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 3) && objectTranslator.Assignable<Action<int>>(L, 4))
			{
				string groupName4 = Lua.lua_tostring(L, 1);
				string actionName4 = Lua.lua_tostring(L, 2);
				string[] flags4 = (string[])objectTranslator.GetObject(L, 3, typeof(string[]));
				Action<int> action4 = objectTranslator.GetDelegate<Action<int>>(L, 4);
				BaseDebugAction o4 = RuntimeDebugActionHelper.RegisterFlag(groupName4, actionName4, flags4, action4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.RegisterFlag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEnum_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 3) && objectTranslator.Assignable<Func<int>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 8) || LuaRef.lua_type(L, 8) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string actionName = Lua.lua_tostring(L, 2);
				Type enumType = (Type)objectTranslator.GetObject(L, 3, typeof(Type));
				Func<int> actionGet = objectTranslator.GetDelegate<Func<int>>(L, 4);
				Action<int> actionSet = objectTranslator.GetDelegate<Action<int>>(L, 5);
				bool autoClosePanel = LuaRef.lua_toboolean(L, 6);
				string desc = Lua.lua_tostring(L, 7);
				string shortcut = Lua.lua_tostring(L, 8);
				BaseDebugAction o = RuntimeDebugActionHelper.RegisterEnum(groupName, actionName, enumType, actionGet, actionSet, autoClosePanel, desc, shortcut);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 3) && objectTranslator.Assignable<Func<int>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 1);
				string actionName2 = Lua.lua_tostring(L, 2);
				Type enumType2 = (Type)objectTranslator.GetObject(L, 3, typeof(Type));
				Func<int> actionGet2 = objectTranslator.GetDelegate<Func<int>>(L, 4);
				Action<int> actionSet2 = objectTranslator.GetDelegate<Action<int>>(L, 5);
				bool autoClosePanel2 = LuaRef.lua_toboolean(L, 6);
				string desc2 = Lua.lua_tostring(L, 7);
				BaseDebugAction o2 = RuntimeDebugActionHelper.RegisterEnum(groupName2, actionName2, enumType2, actionGet2, actionSet2, autoClosePanel2, desc2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 3) && objectTranslator.Assignable<Func<int>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string groupName3 = Lua.lua_tostring(L, 1);
				string actionName3 = Lua.lua_tostring(L, 2);
				Type enumType3 = (Type)objectTranslator.GetObject(L, 3, typeof(Type));
				Func<int> actionGet3 = objectTranslator.GetDelegate<Func<int>>(L, 4);
				Action<int> actionSet3 = objectTranslator.GetDelegate<Action<int>>(L, 5);
				bool autoClosePanel3 = LuaRef.lua_toboolean(L, 6);
				BaseDebugAction o3 = RuntimeDebugActionHelper.RegisterEnum(groupName3, actionName3, enumType3, actionGet3, actionSet3, autoClosePanel3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 3) && objectTranslator.Assignable<Func<int>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5))
			{
				string groupName4 = Lua.lua_tostring(L, 1);
				string actionName4 = Lua.lua_tostring(L, 2);
				Type enumType4 = (Type)objectTranslator.GetObject(L, 3, typeof(Type));
				Func<int> actionGet4 = objectTranslator.GetDelegate<Func<int>>(L, 4);
				Action<int> actionSet4 = objectTranslator.GetDelegate<Action<int>>(L, 5);
				BaseDebugAction o4 = RuntimeDebugActionHelper.RegisterEnum(groupName4, actionName4, enumType4, actionGet4, actionSet4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Tools.RuntimeDebug.RuntimeDebugActionHelper.RegisterEnum!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Unregister_xlua_st_(IntPtr L)
	{
		try
		{
			RuntimeDebugActionHelper.Unregister((BaseDebugAction)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(BaseDebugAction)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			RuntimeDebugActionHelper.UnregisterByGroup(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllCachedActions_xlua_st_(IntPtr L)
	{
		try
		{
			RuntimeDebugActionHelper.ClearAllCachedActions();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
