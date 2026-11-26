using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIMonthCardLuaWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MonthCardLuaWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "ActiveMonthCard", _m_ActiveMonthCard_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqGetMonthCardReward", _m_ReqGetMonthCardReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHasMonthCard", _m_GetHasMonthCard_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHasOpenedMonthCardPage", _m_GetHasOpenedMonthCardPage_xlua_st_);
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
				MonthCardLuaWrapper o = new MonthCardLuaWrapper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.MonthCardLuaWrapper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveMonthCard_xlua_st_(IntPtr L)
	{
		try
		{
			MonthCardLuaWrapper.ActiveMonthCard(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetMonthCardReward_xlua_st_(IntPtr L)
	{
		try
		{
			MonthCardLuaWrapper.ReqGetMonthCardReward();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasMonthCard_xlua_st_(IntPtr L)
	{
		try
		{
			MonthCardLuaWrapper.GetHasMonthCard();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasOpenedMonthCardPage_xlua_st_(IntPtr L)
	{
		try
		{
			MonthCardLuaWrapper.GetHasOpenedMonthCardPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
