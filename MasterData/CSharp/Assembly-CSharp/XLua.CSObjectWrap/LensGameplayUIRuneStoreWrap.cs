using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIRuneStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RuneStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "OnGetAllGiftList", _m_OnGetAllGiftList);
		Utils.RegisterFunc(L, -3, "OnCheckCanCompose", _m_OnCheckCanCompose);
		Utils.RegisterFunc(L, -3, "OnCheckCanGetByGiftBag", _m_OnCheckCanGetByGiftBag);
		Utils.RegisterFunc(L, -3, "OnGetNumByTypeWithId", _m_OnGetNumByTypeWithId);
		Utils.RegisterFunc(L, -3, "OnAddNumByTypeWithId", _m_OnAddNumByTypeWithId);
		Utils.RegisterFunc(L, -3, "OnGetRewardList", _m_OnGetRewardList);
		Utils.RegisterFunc(L, -3, "OnGetRefreshBagGiftNum", _m_OnGetRefreshBagGiftNum);
		Utils.RegisterFunc(L, -3, "OnGetAllItemsInGift", _m_OnGetAllItemsInGift);
		Utils.RegisterFunc(L, -3, "OnCheckIsCanMaterialByRuneId", _m_OnCheckIsCanMaterialByRuneId);
		Utils.RegisterFunc(L, -3, "OnComputeCanCompose", _m_OnComputeCanCompose);
		Utils.RegisterFunc(L, -3, "OnGetCheckAllCanGrantList", _m_OnGetCheckAllCanGrantList);
		Utils.RegisterFunc(L, -3, "RequestComposeRune", _m_RequestComposeRune);
		Utils.RegisterFunc(L, -3, "RequestComposeRuneByGift", _m_RequestComposeRuneByGift);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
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
				RuneStore o = new RuneStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore store = RuneStore.GetStore();
			objectTranslator.Push(L, store);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((RuneStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((RuneStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetAllGiftList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TDCommonItem> o = ((RuneStore)objectTranslator.FastGetCSObj(L, 1)).OnGetAllGiftList();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckCanCompose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int composeID = LuaRef.xlua_tointeger(L, 2);
				int composeNum = LuaRef.xlua_tointeger(L, 3);
				bool value = runeStore.OnCheckCanCompose(composeID, composeNum, out var composeList);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Push(L, composeList);
				return 2;
			}
			if (num == 8 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				int composeID2 = LuaRef.xlua_tointeger(L, 2);
				int composeNum2 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> mapCostCache = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCostCache = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isUesGift = LuaRef.lua_toboolean(L, 7);
				bool isAddMap = LuaRef.lua_toboolean(L, 8);
				bool value2 = runeStore.OnCheckCanCompose(composeID2, composeNum2, mapCostCache, curCostCache, tmpCostCache, isUesGift, isAddMap);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnCheckCanCompose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckCanGetByGiftBag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<RewardData>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out RewardData v);
				bool isUseGift = LuaRef.lua_toboolean(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> threeCost = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isAddMap = LuaRef.lua_toboolean(L, 7);
				bool value = runeStore.OnCheckCanGetByGiftBag(v, isUseGift, costMap, curCost, threeCost, isAddMap);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<RewardData>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6))
			{
				objectTranslator.Get(L, 2, out RewardData v2);
				bool isUseGift2 = LuaRef.lua_toboolean(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> threeCost2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool value2 = runeStore.OnCheckCanGetByGiftBag(v2, isUseGift2, costMap2, curCost2, threeCost2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnCheckCanGetByGiftBag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetNumByTypeWithId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, Dictionary<int, int>> costMap = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Dictionary<int, int>>));
			int itemType = LuaRef.xlua_tointeger(L, 3);
			int itemId = LuaRef.xlua_tointeger(L, 4);
			int value = runeStore.OnGetNumByTypeWithId(costMap, itemType, itemId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAddNumByTypeWithId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, Dictionary<int, int>> costMap = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Dictionary<int, int>>));
			int itemType = LuaRef.xlua_tointeger(L, 3);
			int itemId = LuaRef.xlua_tointeger(L, 4);
			int itemNum = LuaRef.xlua_tointeger(L, 5);
			runeStore.OnAddNumByTypeWithId(costMap, itemType, itemId, itemNum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetRewardList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 2))
			{
				Dictionary<int, Dictionary<int, int>> itemDic = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Dictionary<int, int>>));
				List<RewardData> o = runeStore.OnGetRewardList(itemDic);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 2) && objectTranslator.Assignable<RewardData>(L, 3))
			{
				Dictionary<int, Dictionary<int, int>> itemDic2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Dictionary<int, int>>));
				objectTranslator.Get(L, 3, out RewardData v);
				List<RewardData> o2 = runeStore.OnGetRewardList(itemDic2, v);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnGetRewardList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetRefreshBagGiftNum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, int> o = ((RuneStore)objectTranslator.FastGetCSObj(L, 1)).OnGetRefreshBagGiftNum();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetAllItemsInGift(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int itemID = LuaRef.xlua_tointeger(L, 2);
				int itemType = LuaRef.xlua_tointeger(L, 3);
				bool isHadInBag = LuaRef.lua_toboolean(L, 4);
				List<TDCommonItem> o = runeStore.OnGetAllItemsInGift(itemID, itemType, isHadInBag);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int itemID2 = LuaRef.xlua_tointeger(L, 2);
				int itemType2 = LuaRef.xlua_tointeger(L, 3);
				List<TDCommonItem> o2 = runeStore.OnGetAllItemsInGift(itemID2, itemType2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnGetAllItemsInGift!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckIsCanMaterialByRuneId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int talentRuneId = LuaRef.xlua_tointeger(L, 2);
				bool useGiftBag = LuaRef.lua_toboolean(L, 3);
				Dictionary<int, Dictionary<int, int>> mapCostCache = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isAddMapCost = LuaRef.lua_toboolean(L, 5);
				bool canCompose = LuaRef.lua_toboolean(L, 6);
				bool value = runeStore.OnCheckIsCanMaterialByRuneId(talentRuneId, useGiftBag, mapCostCache, isAddMapCost, canCompose);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int talentRuneId2 = LuaRef.xlua_tointeger(L, 2);
				bool useGiftBag2 = LuaRef.lua_toboolean(L, 3);
				Dictionary<int, Dictionary<int, int>> mapCostCache2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isAddMapCost2 = LuaRef.lua_toboolean(L, 5);
				bool value2 = runeStore.OnCheckIsCanMaterialByRuneId(talentRuneId2, useGiftBag2, mapCostCache2, isAddMapCost2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4))
			{
				int talentRuneId3 = LuaRef.xlua_tointeger(L, 2);
				bool useGiftBag3 = LuaRef.lua_toboolean(L, 3);
				Dictionary<int, Dictionary<int, int>> mapCostCache3 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				bool value3 = runeStore.OnCheckIsCanMaterialByRuneId(talentRuneId3, useGiftBag3, mapCostCache3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int talentRuneId4 = LuaRef.xlua_tointeger(L, 2);
				bool useGiftBag4 = LuaRef.lua_toboolean(L, 3);
				bool value4 = runeStore.OnCheckIsCanMaterialByRuneId(talentRuneId4, useGiftBag4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int talentRuneId5 = LuaRef.xlua_tointeger(L, 2);
				bool value5 = runeStore.OnCheckIsCanMaterialByRuneId(talentRuneId5);
				LuaRef.lua_pushboolean(L, value5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnCheckIsCanMaterialByRuneId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnComputeCanCompose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 10 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<HashSet<int>>(L, 10))
			{
				int composeID = LuaRef.xlua_tointeger(L, 2);
				int composeNum = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isUseGift = LuaRef.lua_toboolean(L, 7);
				bool isAddMapCost = LuaRef.lua_toboolean(L, 8);
				bool canCompose = LuaRef.lua_toboolean(L, 9);
				HashSet<int> hadList = (HashSet<int>)objectTranslator.GetObject(L, 10, typeof(HashSet<int>));
				bool value = runeStore.OnComputeCanCompose(composeID, composeNum, costMap, curCost, tmpCostCache, isUseGift, isAddMapCost, canCompose, hadList);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 9 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				int composeID2 = LuaRef.xlua_tointeger(L, 2);
				int composeNum2 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache2 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isUseGift2 = LuaRef.lua_toboolean(L, 7);
				bool isAddMapCost2 = LuaRef.lua_toboolean(L, 8);
				bool canCompose2 = LuaRef.lua_toboolean(L, 9);
				bool value2 = runeStore.OnComputeCanCompose(composeID2, composeNum2, costMap2, curCost2, tmpCostCache2, isUseGift2, isAddMapCost2, canCompose2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 8 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				int composeID3 = LuaRef.xlua_tointeger(L, 2);
				int composeNum3 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap3 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost3 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache3 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isUseGift3 = LuaRef.lua_toboolean(L, 7);
				bool isAddMapCost3 = LuaRef.lua_toboolean(L, 8);
				bool value3 = runeStore.OnComputeCanCompose(composeID3, composeNum3, costMap3, curCost3, tmpCostCache3, isUseGift3, isAddMapCost3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				int composeID4 = LuaRef.xlua_tointeger(L, 2);
				int composeNum4 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap4 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost4 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache4 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool isUseGift4 = LuaRef.lua_toboolean(L, 7);
				bool value4 = runeStore.OnComputeCanCompose(composeID4, composeNum4, costMap4, curCost4, tmpCostCache4, isUseGift4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 6))
			{
				int composeID5 = LuaRef.xlua_tointeger(L, 2);
				int composeNum5 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap5 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost5 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> tmpCostCache5 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, Dictionary<int, int>>));
				bool value5 = runeStore.OnComputeCanCompose(composeID5, composeNum5, costMap5, curCost5, tmpCostCache5);
				LuaRef.lua_pushboolean(L, value5);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 5))
			{
				int composeID6 = LuaRef.xlua_tointeger(L, 2);
				int composeNum6 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap6 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				Dictionary<int, Dictionary<int, int>> curCost6 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 5, typeof(Dictionary<int, Dictionary<int, int>>));
				bool value6 = runeStore.OnComputeCanCompose(composeID6, composeNum6, costMap6, curCost6);
				LuaRef.lua_pushboolean(L, value6);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Dictionary<int, Dictionary<int, int>>>(L, 4))
			{
				int composeID7 = LuaRef.xlua_tointeger(L, 2);
				int composeNum7 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, Dictionary<int, int>> costMap7 = (Dictionary<int, Dictionary<int, int>>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, Dictionary<int, int>>));
				bool value7 = runeStore.OnComputeCanCompose(composeID7, composeNum7, costMap7);
				LuaRef.lua_pushboolean(L, value7);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.OnComputeCanCompose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCheckAllCanGrantList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> needGrantList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool useGiftBag = LuaRef.lua_toboolean(L, 3);
			bool canCompose = LuaRef.lua_toboolean(L, 4);
			bool value = runeStore.OnGetCheckAllCanGrantList(needGrantList, useGiftBag, canCompose, out var canGrantList, out var canGrantMaterialsRewardList);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, canGrantList);
			objectTranslator.Push(L, canGrantMaterialsRewardList);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestComposeRune(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<CommonItem>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<OnNetMsgCallback>(L, 6))
			{
				int runeID = LuaRef.xlua_tointeger(L, 2);
				List<CommonItem> totalCosts = (List<CommonItem>)objectTranslator.GetObject(L, 3, typeof(List<CommonItem>));
				int num2 = LuaRef.xlua_tointeger(L, 4);
				bool equip = LuaRef.lua_toboolean(L, 5);
				OnNetMsgCallback cb = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 6);
				runeStore.RequestComposeRune(runeID, totalCosts, num2, equip, cb);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<CommonItem>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int runeID2 = LuaRef.xlua_tointeger(L, 2);
				List<CommonItem> totalCosts2 = (List<CommonItem>)objectTranslator.GetObject(L, 3, typeof(List<CommonItem>));
				int num3 = LuaRef.xlua_tointeger(L, 4);
				bool equip2 = LuaRef.lua_toboolean(L, 5);
				runeStore.RequestComposeRune(runeID2, totalCosts2, num3, equip2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<CommonItem>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int runeID3 = LuaRef.xlua_tointeger(L, 2);
				List<CommonItem> totalCosts3 = (List<CommonItem>)objectTranslator.GetObject(L, 3, typeof(List<CommonItem>));
				int num4 = LuaRef.xlua_tointeger(L, 4);
				runeStore.RequestComposeRune(runeID3, totalCosts3, num4);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<CommonItem>>(L, 3))
			{
				int runeID4 = LuaRef.xlua_tointeger(L, 2);
				List<CommonItem> totalCosts4 = (List<CommonItem>)objectTranslator.GetObject(L, 3, typeof(List<CommonItem>));
				runeStore.RequestComposeRune(runeID4, totalCosts4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.RequestComposeRune!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestComposeRuneByGift(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuneStore runeStore = (RuneStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<RewardData>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<OnNetMsgCallback>(L, 6))
			{
				int runeID = LuaRef.xlua_tointeger(L, 2);
				List<RewardData> totalCosts = (List<RewardData>)objectTranslator.GetObject(L, 3, typeof(List<RewardData>));
				int num2 = LuaRef.xlua_tointeger(L, 4);
				bool equip = LuaRef.lua_toboolean(L, 5);
				OnNetMsgCallback cb = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 6);
				runeStore.RequestComposeRuneByGift(runeID, totalCosts, num2, equip, cb);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<RewardData>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int runeID2 = LuaRef.xlua_tointeger(L, 2);
				List<RewardData> totalCosts2 = (List<RewardData>)objectTranslator.GetObject(L, 3, typeof(List<RewardData>));
				int num3 = LuaRef.xlua_tointeger(L, 4);
				bool equip2 = LuaRef.lua_toboolean(L, 5);
				runeStore.RequestComposeRuneByGift(runeID2, totalCosts2, num3, equip2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<RewardData>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int runeID3 = LuaRef.xlua_tointeger(L, 2);
				List<RewardData> totalCosts3 = (List<RewardData>)objectTranslator.GetObject(L, 3, typeof(List<RewardData>));
				int num4 = LuaRef.xlua_tointeger(L, 4);
				runeStore.RequestComposeRuneByGift(runeID3, totalCosts3, num4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.RuneStore.RequestComposeRuneByGift!");
	}
}
