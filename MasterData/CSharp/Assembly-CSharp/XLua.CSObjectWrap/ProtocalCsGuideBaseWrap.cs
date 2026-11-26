using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsGuideBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GuideBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 3, 3);
		Utils.RegisterFunc(L, -3, "SetId", _m_SetId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeId", _m_ShouldSerializeId);
		Utils.RegisterFunc(L, -3, "ResetId", _m_ResetId);
		Utils.RegisterFunc(L, -3, "SetSubId", _m_SetSubId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeSubId", _m_ShouldSerializeSubId);
		Utils.RegisterFunc(L, -3, "ResetSubId", _m_ResetSubId);
		Utils.RegisterFunc(L, -3, "SetComplete", _m_SetComplete);
		Utils.RegisterFunc(L, -3, "ShouldSerializeComplete", _m_ShouldSerializeComplete);
		Utils.RegisterFunc(L, -3, "ResetComplete", _m_ResetComplete);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "subId", _g_get_subId);
		Utils.RegisterFunc(L, -2, "complete", _g_get_complete);
		Utils.RegisterFunc(L, -1, "id", _s_set_id);
		Utils.RegisterFunc(L, -1, "subId", _s_set_subId);
		Utils.RegisterFunc(L, -1, "complete", _s_set_complete);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				GuideBase o = new GuideBase();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.GuideBase constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetId(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			guideBase.SetId(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeId(IntPtr L)
	{
		try
		{
			bool value = ((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetId(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSubId(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint subId = LuaRef.xlua_touint(L, 2);
			guideBase.SetSubId(subId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeSubId(IntPtr L)
	{
		try
		{
			bool value = ((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeSubId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSubId(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSubId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetComplete(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool complete = LuaRef.lua_toboolean(L, 2);
			guideBase.SetComplete(complete);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeComplete(IntPtr L)
	{
		try
		{
			bool value = ((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetComplete(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetComplete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, guideBase.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subId(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, guideBase.subId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_complete(IntPtr L)
	{
		try
		{
			GuideBase guideBase = (GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, guideBase.complete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_id(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subId(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_complete(IntPtr L)
	{
		try
		{
			((GuideBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).complete = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
