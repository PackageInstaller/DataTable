using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsAttrInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AttrInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 4, 4);
		Utils.RegisterFunc(L, -3, "SetAttrId", _m_SetAttrId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAttrId", _m_ShouldSerializeAttrId);
		Utils.RegisterFunc(L, -3, "ResetAttrId", _m_ResetAttrId);
		Utils.RegisterFunc(L, -3, "SetAttrVal", _m_SetAttrVal);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAttrVal", _m_ShouldSerializeAttrVal);
		Utils.RegisterFunc(L, -3, "ResetAttrVal", _m_ResetAttrVal);
		Utils.RegisterFunc(L, -3, "SetDeadtime", _m_SetDeadtime);
		Utils.RegisterFunc(L, -3, "ShouldSerializeDeadtime", _m_ShouldSerializeDeadtime);
		Utils.RegisterFunc(L, -3, "ResetDeadtime", _m_ResetDeadtime);
		Utils.RegisterFunc(L, -3, "SetExtraLimit", _m_SetExtraLimit);
		Utils.RegisterFunc(L, -3, "ShouldSerializeExtraLimit", _m_ShouldSerializeExtraLimit);
		Utils.RegisterFunc(L, -3, "ResetExtraLimit", _m_ResetExtraLimit);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "attrId", _g_get_attrId);
		Utils.RegisterFunc(L, -2, "attrVal", _g_get_attrVal);
		Utils.RegisterFunc(L, -2, "deadtime", _g_get_deadtime);
		Utils.RegisterFunc(L, -2, "extraLimit", _g_get_extraLimit);
		Utils.RegisterFunc(L, -1, "attrId", _s_set_attrId);
		Utils.RegisterFunc(L, -1, "attrVal", _s_set_attrVal);
		Utils.RegisterFunc(L, -1, "deadtime", _s_set_deadtime);
		Utils.RegisterFunc(L, -1, "extraLimit", _s_set_extraLimit);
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
				AttrInfo o = new AttrInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.AttrInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttrId(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint attrId = LuaRef.xlua_touint(L, 2);
			attrInfo.SetAttrId(attrId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAttrId(IntPtr L)
	{
		try
		{
			bool value = ((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAttrId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAttrId(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAttrId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttrVal(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong attrVal = LuaRef.lua_touint64(L, 2);
			attrInfo.SetAttrVal(attrVal);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAttrVal(IntPtr L)
	{
		try
		{
			bool value = ((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAttrVal();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAttrVal(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAttrVal();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDeadtime(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint deadtime = LuaRef.xlua_touint(L, 2);
			attrInfo.SetDeadtime(deadtime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeDeadtime(IntPtr L)
	{
		try
		{
			bool value = ((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeDeadtime();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDeadtime(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDeadtime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExtraLimit(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong extraLimit = LuaRef.lua_touint64(L, 2);
			attrInfo.SetExtraLimit(extraLimit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeExtraLimit(IntPtr L)
	{
		try
		{
			bool value = ((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeExtraLimit();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetExtraLimit(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetExtraLimit();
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
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrId(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, attrInfo.attrId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrVal(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, attrInfo.attrVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deadtime(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, attrInfo.deadtime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_extraLimit(IntPtr L)
	{
		try
		{
			AttrInfo attrInfo = (AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, attrInfo.extraLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrId(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).attrId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrVal(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).attrVal = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deadtime(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deadtime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_extraLimit(IntPtr L)
	{
		try
		{
			((AttrInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).extraLimit = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
