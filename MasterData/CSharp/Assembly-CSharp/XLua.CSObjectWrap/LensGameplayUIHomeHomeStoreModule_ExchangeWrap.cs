using System;
using System.Collections.Generic;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeStoreModule_ExchangeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeStoreModule_Exchange);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 5, 2);
		Utils.RegisterFunc(L, -3, "OnInit", _m_OnInit);
		Utils.RegisterFunc(L, -3, "OnClear", _m_OnClear);
		Utils.RegisterFunc(L, -3, "OnSCHome_6219", _m_OnSCHome_6219);
		Utils.RegisterFunc(L, -3, "OnSCHome_ExchangeInfo_6228", _m_OnSCHome_ExchangeInfo_6228);
		Utils.RegisterFunc(L, -3, "OnSCHome_ExchangeObj_6229", _m_OnSCHome_ExchangeObj_6229);
		Utils.RegisterFunc(L, -3, "ReqAddExchangeBoxItem", _m_ReqAddExchangeBoxItem);
		Utils.RegisterFunc(L, -3, "ReqRemoveExchangeBoxItem", _m_ReqRemoveExchangeBoxItem);
		Utils.RegisterFunc(L, -3, "ReqSettleImmediately", _m_ReqSettleImmediately);
		Utils.RegisterFunc(L, -3, "ReqClearExchangeBoxItem", _m_ReqClearExchangeBoxItem);
		Utils.RegisterFunc(L, -3, "ReqGetIncomeHistory", _m_ReqGetIncomeHistory);
		Utils.RegisterFunc(L, -3, "GetPriceChange", _m_GetPriceChange);
		Utils.RegisterFunc(L, -3, "GetPriceChangeByItem", _m_GetPriceChangeByItem);
		Utils.RegisterFunc(L, -3, "IsPriceUpByItemId", _m_IsPriceUpByItemId);
		Utils.RegisterFunc(L, -3, "GetPriceAndStateByProductId", _m_GetPriceAndStateByProductId);
		Utils.RegisterFunc(L, -3, "GetPriceAndStateByItemId", _m_GetPriceAndStateByItemId);
		Utils.RegisterFunc(L, -3, "GetMaxAddableNum", _m_GetMaxAddableNum);
		Utils.RegisterFunc(L, -3, "FillAllExchangeItem", _m_FillAllExchangeItem);
		Utils.RegisterFunc(L, -3, "GetAllExchangeItem", _m_GetAllExchangeItem);
		Utils.RegisterFunc(L, -3, "RecordNewsPanelOpenTime", _m_RecordNewsPanelOpenTime);
		Utils.RegisterFunc(L, -3, "IsNewsPanelOpenedToday", _m_IsNewsPanelOpenedToday);
		Utils.RegisterFunc(L, -3, "RecordIncomeHistoryPanelOpenTime", _m_RecordIncomeHistoryPanelOpenTime);
		Utils.RegisterFunc(L, -3, "IsIncomeHistoryOpenedToday", _m_IsIncomeHistoryOpenedToday);
		Utils.RegisterFunc(L, -3, "OpenHistoyPanel", _m_OpenHistoyPanel);
		Utils.RegisterFunc(L, -2, "ExchangeInfoData", _g_get_ExchangeInfoData);
		Utils.RegisterFunc(L, -2, "ExchangeBoxData", _g_get_ExchangeBoxData);
		Utils.RegisterFunc(L, -2, "ExchangeHistoryData", _g_get_ExchangeHistoryData);
		Utils.RegisterFunc(L, -2, "dayRefreshSecond", _g_get_dayRefreshSecond);
		Utils.RegisterFunc(L, -2, "weekLimitIncome", _g_get_weekLimitIncome);
		Utils.RegisterFunc(L, -1, "dayRefreshSecond", _s_set_dayRefreshSecond);
		Utils.RegisterFunc(L, -1, "weekLimitIncome", _s_set_weekLimitIncome);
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
				HomeStoreModule_Exchange o = new HomeStoreModule_Exchange();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInit(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnClear(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSCHome_6219(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			HomeExchangeNewInfo data = (HomeExchangeNewInfo)objectTranslator.GetObject(L, 3, typeof(HomeExchangeNewInfo));
			homeStoreModule_Exchange.OnSCHome_6219(errorCode, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSCHome_ExchangeInfo_6228(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCHomeExchangeInfo data = (SCHomeExchangeInfo)objectTranslator.GetObject(L, 3, typeof(SCHomeExchangeInfo));
			homeStoreModule_Exchange.OnSCHome_ExchangeInfo_6228(errorCode, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSCHome_ExchangeObj_6229(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCExchangeObj data = (SCExchangeObj)objectTranslator.GetObject(L, 3, typeof(SCExchangeObj));
			homeStoreModule_Exchange.OnSCHome_ExchangeObj_6229(errorCode, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqAddExchangeBoxItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				int num2 = LuaRef.xlua_tointeger(L, 3);
				int guid = LuaRef.xlua_tointeger(L, 4);
				Action cb = objectTranslator.GetDelegate<Action>(L, 5);
				homeStoreModule_Exchange.ReqAddExchangeBoxItem(id, num2, guid, cb);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				int num3 = LuaRef.xlua_tointeger(L, 3);
				int guid2 = LuaRef.xlua_tointeger(L, 4);
				homeStoreModule_Exchange.ReqAddExchangeBoxItem(id2, num3, guid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.ReqAddExchangeBoxItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRemoveExchangeBoxItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				int guid = LuaRef.xlua_tointeger(L, 3);
				Action cb = objectTranslator.GetDelegate<Action>(L, 4);
				homeStoreModule_Exchange.ReqRemoveExchangeBoxItem(id, guid, cb);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				int guid2 = LuaRef.xlua_tointeger(L, 3);
				homeStoreModule_Exchange.ReqRemoveExchangeBoxItem(id2, guid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.ReqRemoveExchangeBoxItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSettleImmediately(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action cb = objectTranslator.GetDelegate<Action>(L, 2);
				homeStoreModule_Exchange.ReqSettleImmediately(cb);
				return 0;
			}
			if (num == 1)
			{
				homeStoreModule_Exchange.ReqSettleImmediately();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.ReqSettleImmediately!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqClearExchangeBoxItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action cb = objectTranslator.GetDelegate<Action>(L, 2);
				homeStoreModule_Exchange.ReqClearExchangeBoxItem(cb);
				return 0;
			}
			if (num == 1)
			{
				homeStoreModule_Exchange.ReqClearExchangeBoxItem();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.ReqClearExchangeBoxItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetIncomeHistory(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action cb = objectTranslator.GetDelegate<Action>(L, 2);
				homeStoreModule_Exchange.ReqGetIncomeHistory(cb);
				return 0;
			}
			if (num == 1)
			{
				homeStoreModule_Exchange.ReqGetIncomeHistory();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.ReqGetIncomeHistory!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPriceChange(IntPtr L)
	{
		try
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			int priceChange = homeStoreModule_Exchange.GetPriceChange(id);
			LuaRef.xlua_pushinteger(L, priceChange);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPriceChangeByItem(IntPtr L)
	{
		try
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int itemType = LuaRef.xlua_tointeger(L, 2);
			int itemId = LuaRef.xlua_tointeger(L, 3);
			int priceChangeByItem = homeStoreModule_Exchange.GetPriceChangeByItem(itemType, itemId);
			LuaRef.xlua_pushinteger(L, priceChangeByItem);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPriceUpByItemId(IntPtr L)
	{
		try
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int itemType = LuaRef.xlua_tointeger(L, 3);
			bool value = homeStoreModule_Exchange.IsPriceUpByItemId(itemId, itemType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPriceAndStateByProductId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int productId = LuaRef.xlua_tointeger(L, 2);
			int priceAndStateByProductId = homeStoreModule_Exchange.GetPriceAndStateByProductId(productId, out var priceState);
			LuaRef.xlua_pushinteger(L, priceAndStateByProductId);
			objectTranslator.Push(L, priceState);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPriceAndStateByItemId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int resType = LuaRef.xlua_tointeger(L, 3);
			int priceAndStateByItemId = homeStoreModule_Exchange.GetPriceAndStateByItemId(itemId, resType, out var priceState);
			LuaRef.xlua_pushinteger(L, priceAndStateByItemId);
			objectTranslator.Push(L, priceState);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxAddableNum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeExchangeBagItemData v);
			int maxAddableNum = homeStoreModule_Exchange.GetMaxAddableNum(v);
			LuaRef.xlua_pushinteger(L, maxAddableNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillAllExchangeItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			List<HomeExchangeBagItemData> result = (List<HomeExchangeBagItemData>)objectTranslator.GetObject(L, 2, typeof(List<HomeExchangeBagItemData>));
			homeStoreModule_Exchange.FillAllExchangeItem(result);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllExchangeItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeExchangeBagItemData> allExchangeItem = ((HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1)).GetAllExchangeItem();
			objectTranslator.Push(L, allExchangeItem);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordNewsPanelOpenTime(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordNewsPanelOpenTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNewsPanelOpenedToday(IntPtr L)
	{
		try
		{
			bool value = ((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNewsPanelOpenedToday();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordIncomeHistoryPanelOpenTime(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordIncomeHistoryPanelOpenTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsIncomeHistoryOpenedToday(IntPtr L)
	{
		try
		{
			bool value = ((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsIncomeHistoryOpenedToday();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenHistoyPanel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				bool needTip = LuaRef.lua_toboolean(L, 2);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				homeStoreModule_Exchange.OpenHistoyPanel(needTip, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needTip2 = LuaRef.lua_toboolean(L, 2);
				homeStoreModule_Exchange.OpenHistoyPanel(needTip2);
				return 0;
			}
			if (num == 1)
			{
				homeStoreModule_Exchange.OpenHistoyPanel();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Exchange.OpenHistoyPanel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ExchangeInfoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStoreModule_Exchange.ExchangeInfoData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ExchangeBoxData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStoreModule_Exchange.ExchangeBoxData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ExchangeHistoryData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeStoreModule_Exchange.ExchangeHistoryData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dayRefreshSecond(IntPtr L)
	{
		try
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, homeStoreModule_Exchange.dayRefreshSecond);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weekLimitIncome(IntPtr L)
	{
		try
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeStoreModule_Exchange.weekLimitIncome);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dayRefreshSecond(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dayRefreshSecond = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_weekLimitIncome(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Exchange)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).weekLimitIncome = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
