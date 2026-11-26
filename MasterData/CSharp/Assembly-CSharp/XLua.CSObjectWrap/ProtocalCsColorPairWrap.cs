using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsColorPairWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ColorPair);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 2, 2);
		Utils.RegisterFunc(L, -3, "SetIndex", _m_SetIndex);
		Utils.RegisterFunc(L, -3, "ShouldSerializeIndex", _m_ShouldSerializeIndex);
		Utils.RegisterFunc(L, -3, "ResetIndex", _m_ResetIndex);
		Utils.RegisterFunc(L, -3, "SetColorId", _m_SetColorId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeColorId", _m_ShouldSerializeColorId);
		Utils.RegisterFunc(L, -3, "ResetColorId", _m_ResetColorId);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "index", _g_get_index);
		Utils.RegisterFunc(L, -2, "colorId", _g_get_colorId);
		Utils.RegisterFunc(L, -1, "index", _s_set_index);
		Utils.RegisterFunc(L, -1, "colorId", _s_set_colorId);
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
				ColorPair o = new ColorPair();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.ColorPair constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIndex(IntPtr L)
	{
		try
		{
			ColorPair colorPair = (ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint index = LuaRef.xlua_touint(L, 2);
			colorPair.SetIndex(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeIndex(IntPtr L)
	{
		try
		{
			bool value = ((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeIndex();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetIndex(IntPtr L)
	{
		try
		{
			((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetIndex();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorId(IntPtr L)
	{
		try
		{
			ColorPair colorPair = (ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint colorId = LuaRef.xlua_touint(L, 2);
			colorPair.SetColorId(colorId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeColorId(IntPtr L)
	{
		try
		{
			bool value = ((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeColorId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetColorId(IntPtr L)
	{
		try
		{
			((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetColorId();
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
			((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_index(IntPtr L)
	{
		try
		{
			ColorPair colorPair = (ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, colorPair.index);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colorId(IntPtr L)
	{
		try
		{
			ColorPair colorPair = (ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, colorPair.colorId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_index(IntPtr L)
	{
		try
		{
			((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).index = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_colorId(IntPtr L)
	{
		try
		{
			((ColorPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).colorId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
