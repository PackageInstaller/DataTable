using System;
using System.Collections.Generic;
using Lens.Framework.Utility;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityMultiPlatformMgrWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MultiPlatformMgr);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 8, 8);
		Utils.RegisterFunc(L, -4, "GetRuntimeImagePath", _m_GetRuntimeImagePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRuntimeImageBasePath", _m_GetRuntimeImageBasePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRuntimeImageVariantSuffixFromPath", _m_GetRuntimeImageVariantSuffixFromPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRuntimeImageSuffix", _m_GetRuntimeImageSuffix_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateRuntimeNodeValidation", _m_UpdateRuntimeNodeValidation_xlua_st_);
		Utils.RegisterFunc(L, -4, "NotifyNodeGuardEnabled", _m_NotifyNodeGuardEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearNodeGuardViolation", _m_ClearNodeGuardViolation_xlua_st_);
		Utils.RegisterFunc(L, -2, "IsIos", _g_get_IsIos);
		Utils.RegisterFunc(L, -2, "platform", _g_get_platform);
		Utils.RegisterFunc(L, -2, "platformInt", _g_get_platformInt);
		Utils.RegisterFunc(L, -2, "pc", _g_get_pc);
		Utils.RegisterFunc(L, -2, "mobile", _g_get_mobile);
		Utils.RegisterFunc(L, -2, "NodeRuntimeCheckMode", _g_get_NodeRuntimeCheckMode);
		Utils.RegisterFunc(L, -2, "NodeRuntimeCheckInterval", _g_get_NodeRuntimeCheckInterval);
		Utils.RegisterFunc(L, -2, "Platform2GameViewSize", _g_get_Platform2GameViewSize);
		Utils.RegisterFunc(L, -1, "IsIos", _s_set_IsIos);
		Utils.RegisterFunc(L, -1, "platform", _s_set_platform);
		Utils.RegisterFunc(L, -1, "platformInt", _s_set_platformInt);
		Utils.RegisterFunc(L, -1, "pc", _s_set_pc);
		Utils.RegisterFunc(L, -1, "mobile", _s_set_mobile);
		Utils.RegisterFunc(L, -1, "NodeRuntimeCheckMode", _s_set_NodeRuntimeCheckMode);
		Utils.RegisterFunc(L, -1, "NodeRuntimeCheckInterval", _s_set_NodeRuntimeCheckInterval);
		Utils.RegisterFunc(L, -1, "Platform2GameViewSize", _s_set_Platform2GameViewSize);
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
				MultiPlatformMgr o = new MultiPlatformMgr();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.MultiPlatformMgr constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeImagePath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string runtimeImagePath = MultiPlatformMgr.GetRuntimeImagePath(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, runtimeImagePath);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EPlatform>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out EPlatform val);
				string runtimeImagePath2 = MultiPlatformMgr.GetRuntimeImagePath(path, val);
				Lua.lua_pushstring(L, runtimeImagePath2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.MultiPlatformMgr.GetRuntimeImagePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeImageBasePath_xlua_st_(IntPtr L)
	{
		try
		{
			string runtimeImageBasePath = MultiPlatformMgr.GetRuntimeImageBasePath(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, runtimeImageBasePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeImageVariantSuffixFromPath_xlua_st_(IntPtr L)
	{
		try
		{
			string runtimeImageVariantSuffixFromPath = MultiPlatformMgr.GetRuntimeImageVariantSuffixFromPath(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, runtimeImageVariantSuffixFromPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeImageSuffix_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EPlatform val);
			string runtimeImageSuffix = MultiPlatformMgr.GetRuntimeImageSuffix(val);
			Lua.lua_pushstring(L, runtimeImageSuffix);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateRuntimeNodeValidation_xlua_st_(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.UpdateRuntimeNodeValidation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyNodeGuardEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.NotifyNodeGuardEnabled((MultiPlatformNodeRuntimeGuard)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(MultiPlatformNodeRuntimeGuard)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNodeGuardViolation_xlua_st_(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.ClearNodeGuardViolation((MultiPlatformNodeRuntimeGuard)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(MultiPlatformNodeRuntimeGuard)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsIos(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, MultiPlatformMgr.IsIos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_platform(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushLensFrameworkUtilityEPlatform(L, MultiPlatformMgr.platform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_platformInt(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, MultiPlatformMgr.platformInt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pc(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushuint(L, MultiPlatformMgr.pc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mobile(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushuint(L, MultiPlatformMgr.mobile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NodeRuntimeCheckMode(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MultiPlatformMgr.NodeRuntimeCheckMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NodeRuntimeCheckInterval(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, MultiPlatformMgr.NodeRuntimeCheckInterval);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Platform2GameViewSize(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MultiPlatformMgr.Platform2GameViewSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsIos(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.IsIos = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_platform(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EPlatform val);
			MultiPlatformMgr.platform = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_platformInt(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.platformInt = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pc(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.pc = LuaRef.xlua_touint(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mobile(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.mobile = LuaRef.xlua_touint(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NodeRuntimeCheckMode(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EMultiPlatformNodeRuntimeCheckMode v);
			MultiPlatformMgr.NodeRuntimeCheckMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NodeRuntimeCheckInterval(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.NodeRuntimeCheckInterval = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Platform2GameViewSize(IntPtr L)
	{
		try
		{
			MultiPlatformMgr.Platform2GameViewSize = (Dictionary<EPlatform, Vector2>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<EPlatform, Vector2>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
