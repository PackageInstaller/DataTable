using System;
using UnityEngine.InputSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineInputSystemInputActionRebindingExtensionsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(InputActionRebindingExtensions);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "RemoveAllBindingOverrides", _m_RemoveAllBindingOverrides_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveBindingOverridesAsJson", _m_SaveBindingOverridesAsJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadBindingOverridesFromJson", _m_LoadBindingOverridesFromJson_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.InputSystem.InputActionRebindingExtensions does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllBindingOverrides_xlua_st_(IntPtr L)
	{
		try
		{
			((IInputActionCollection2)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(IInputActionCollection2))).RemoveAllBindingOverrides();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveBindingOverridesAsJson_xlua_st_(IntPtr L)
	{
		try
		{
			string str = ((IInputActionCollection2)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(IInputActionCollection2))).SaveBindingOverridesAsJson();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBindingOverridesFromJson_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IInputActionCollection2>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				IInputActionCollection2 actions = (IInputActionCollection2)objectTranslator.GetObject(L, 1, typeof(IInputActionCollection2));
				string json = Lua.lua_tostring(L, 2);
				bool removeExisting = LuaRef.lua_toboolean(L, 3);
				actions.LoadBindingOverridesFromJson(json, removeExisting);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IInputActionCollection2>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				IInputActionCollection2 actions2 = (IInputActionCollection2)objectTranslator.GetObject(L, 1, typeof(IInputActionCollection2));
				string json2 = Lua.lua_tostring(L, 2);
				actions2.LoadBindingOverridesFromJson(json2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.LoadBindingOverridesFromJson!");
	}
}
