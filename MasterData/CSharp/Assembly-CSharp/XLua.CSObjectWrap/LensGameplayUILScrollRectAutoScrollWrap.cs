using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUILScrollRectAutoScrollWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LScrollRectAutoScroll);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 4, 4);
		Utils.RegisterFunc(L, -3, "GetFullMoveTime", _m_GetFullMoveTime);
		Utils.RegisterFunc(L, -3, "GetMoveTime", _m_GetMoveTime);
		Utils.RegisterFunc(L, -2, "normalizedSpeed", _g_get_normalizedSpeed);
		Utils.RegisterFunc(L, -2, "disableWhenDrag", _g_get_disableWhenDrag);
		Utils.RegisterFunc(L, -2, "spaceTime", _g_get_spaceTime);
		Utils.RegisterFunc(L, -2, "itemPerPage", _g_get_itemPerPage);
		Utils.RegisterFunc(L, -1, "normalizedSpeed", _s_set_normalizedSpeed);
		Utils.RegisterFunc(L, -1, "disableWhenDrag", _s_set_disableWhenDrag);
		Utils.RegisterFunc(L, -1, "spaceTime", _s_set_spaceTime);
		Utils.RegisterFunc(L, -1, "itemPerPage", _s_set_itemPerPage);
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
				LScrollRectAutoScroll o = new LScrollRectAutoScroll();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LScrollRectAutoScroll constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFullMoveTime(IntPtr L)
	{
		try
		{
			float fullMoveTime = ((LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFullMoveTime();
			LuaRef.lua_pushnumber(L, fullMoveTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMoveTime(IntPtr L)
	{
		try
		{
			LScrollRectAutoScroll lScrollRectAutoScroll = (LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int pageIndex = LuaRef.xlua_tointeger(L, 2);
			float moveTime = lScrollRectAutoScroll.GetMoveTime(pageIndex);
			LuaRef.lua_pushnumber(L, moveTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalizedSpeed(IntPtr L)
	{
		try
		{
			LScrollRectAutoScroll lScrollRectAutoScroll = (LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRectAutoScroll.normalizedSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_disableWhenDrag(IntPtr L)
	{
		try
		{
			LScrollRectAutoScroll lScrollRectAutoScroll = (LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRectAutoScroll.disableWhenDrag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spaceTime(IntPtr L)
	{
		try
		{
			LScrollRectAutoScroll lScrollRectAutoScroll = (LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRectAutoScroll.spaceTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemPerPage(IntPtr L)
	{
		try
		{
			LScrollRectAutoScroll lScrollRectAutoScroll = (LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lScrollRectAutoScroll.itemPerPage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_normalizedSpeed(IntPtr L)
	{
		try
		{
			((LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).normalizedSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_disableWhenDrag(IntPtr L)
	{
		try
		{
			((LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disableWhenDrag = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spaceTime(IntPtr L)
	{
		try
		{
			((LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).spaceTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemPerPage(IntPtr L)
	{
		try
		{
			((LScrollRectAutoScroll)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemPerPage = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
