using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersJoystickManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(JoystickManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "Enable", _m_Enable_xlua_st_);
		Utils.RegisterFunc(L, -4, "Disable", _m_Disable_xlua_st_);
		Utils.RegisterFunc(L, -4, "EditorSetMoveMent", _m_EditorSetMoveMent_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPlayerJoystick", _m_SetPlayerJoystick_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerJoystick", _m_GetPlayerJoystick_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsDraggingJoystick", _m_IsDraggingJoystick_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsBanJoystick", _m_IsBanJoystick_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsBanJoystick", _m_GetIsBanJoystick_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResetJoyState", _m_ResetJoyState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetJoystickHandlePosition", _m_SetJoystickHandlePosition_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				JoystickManager o = new JoystickManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.JoystickManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Enable_xlua_st_(IntPtr L)
	{
		try
		{
			JoystickManager.Enable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disable_xlua_st_(IntPtr L)
	{
		try
		{
			JoystickManager.Disable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EditorSetMoveMent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector2 val);
			JoystickManager.EditorSetMoveMent(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerJoystick_xlua_st_(IntPtr L)
	{
		try
		{
			JoystickManager.SetPlayerJoystick((LJoystick)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LJoystick)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerJoystick_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick playerJoystick = JoystickManager.GetPlayerJoystick();
			objectTranslator.Push(L, playerJoystick);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsDraggingJoystick_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = JoystickManager.IsDraggingJoystick();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBanJoystick_xlua_st_(IntPtr L)
	{
		try
		{
			JoystickManager.IsBanJoystick(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsBanJoystick_xlua_st_(IntPtr L)
	{
		try
		{
			bool isBanJoystick = JoystickManager.GetIsBanJoystick();
			LuaRef.lua_pushboolean(L, isBanJoystick);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetJoyState_xlua_st_(IntPtr L)
	{
		try
		{
			JoystickManager.ResetJoyState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetJoystickHandlePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick joystick = (LJoystick)objectTranslator.GetObject(L, 1, typeof(LJoystick));
			objectTranslator.Get(L, 2, out Vector2 val);
			JoystickManager.SetJoystickHandlePosition(joystick, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
