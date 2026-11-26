using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCslaborInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(laborInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 4, 4);
		Utils.RegisterFunc(L, -3, "SetLaborId", _m_SetLaborId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeLaborId", _m_ShouldSerializeLaborId);
		Utils.RegisterFunc(L, -3, "ResetLaborId", _m_ResetLaborId);
		Utils.RegisterFunc(L, -3, "SetLaborGrade", _m_SetLaborGrade);
		Utils.RegisterFunc(L, -3, "ShouldSerializeLaborGrade", _m_ShouldSerializeLaborGrade);
		Utils.RegisterFunc(L, -3, "ResetLaborGrade", _m_ResetLaborGrade);
		Utils.RegisterFunc(L, -3, "SetUpperLaborGrade", _m_SetUpperLaborGrade);
		Utils.RegisterFunc(L, -3, "ShouldSerializeUpperLaborGrade", _m_ShouldSerializeUpperLaborGrade);
		Utils.RegisterFunc(L, -3, "ResetUpperLaborGrade", _m_ResetUpperLaborGrade);
		Utils.RegisterFunc(L, -3, "SetLaborExp", _m_SetLaborExp);
		Utils.RegisterFunc(L, -3, "ShouldSerializeLaborExp", _m_ShouldSerializeLaborExp);
		Utils.RegisterFunc(L, -3, "ResetLaborExp", _m_ResetLaborExp);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "laborId", _g_get_laborId);
		Utils.RegisterFunc(L, -2, "laborGrade", _g_get_laborGrade);
		Utils.RegisterFunc(L, -2, "upperLaborGrade", _g_get_upperLaborGrade);
		Utils.RegisterFunc(L, -2, "laborExp", _g_get_laborExp);
		Utils.RegisterFunc(L, -1, "laborId", _s_set_laborId);
		Utils.RegisterFunc(L, -1, "laborGrade", _s_set_laborGrade);
		Utils.RegisterFunc(L, -1, "upperLaborGrade", _s_set_upperLaborGrade);
		Utils.RegisterFunc(L, -1, "laborExp", _s_set_laborExp);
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
				laborInfo o = new laborInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.laborInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLaborId(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint laborId = LuaRef.xlua_touint(L, 2);
			laborInfo2.SetLaborId(laborId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeLaborId(IntPtr L)
	{
		try
		{
			bool value = ((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeLaborId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLaborId(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLaborId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLaborGrade(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint laborGrade = LuaRef.xlua_touint(L, 2);
			laborInfo2.SetLaborGrade(laborGrade);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeLaborGrade(IntPtr L)
	{
		try
		{
			bool value = ((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeLaborGrade();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLaborGrade(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLaborGrade();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpperLaborGrade(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint upperLaborGrade = LuaRef.xlua_touint(L, 2);
			laborInfo2.SetUpperLaborGrade(upperLaborGrade);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeUpperLaborGrade(IntPtr L)
	{
		try
		{
			bool value = ((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeUpperLaborGrade();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetUpperLaborGrade(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetUpperLaborGrade();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLaborExp(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint laborExp = LuaRef.xlua_touint(L, 2);
			laborInfo2.SetLaborExp(laborExp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeLaborExp(IntPtr L)
	{
		try
		{
			bool value = ((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeLaborExp();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLaborExp(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLaborExp();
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
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_laborId(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, laborInfo2.laborId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_laborGrade(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, laborInfo2.laborGrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_upperLaborGrade(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, laborInfo2.upperLaborGrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_laborExp(IntPtr L)
	{
		try
		{
			laborInfo laborInfo2 = (laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, laborInfo2.laborExp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_laborId(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).laborId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_laborGrade(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).laborGrade = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_upperLaborGrade(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).upperLaborGrade = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_laborExp(IntPtr L)
	{
		try
		{
			((laborInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).laborExp = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
