using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUINestCoopStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NestCoopStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 1, 0);
		Utils.RegisterFunc(L, -3, "SyncNestCoopSiteData", _m_SyncNestCoopSiteData);
		Utils.RegisterFunc(L, -3, "ReqNestCoopAddNpc", _m_ReqNestCoopAddNpc);
		Utils.RegisterFunc(L, -3, "ReqEnterLevel", _m_ReqEnterLevel);
		Utils.RegisterFunc(L, -3, "SyncLevelStarCountInfo", _m_SyncLevelStarCountInfo);
		Utils.RegisterFunc(L, -3, "ReqNestCoopStarlinkAbort", _m_ReqNestCoopStarlinkAbort);
		Utils.RegisterFunc(L, -3, "SyncKiboSummonInfo", _m_SyncKiboSummonInfo);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11503", _m_SyncNestCoopInfo_11503);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11504", _m_SyncNestCoopInfo_11504);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11505", _m_SyncNestCoopInfo_11505);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11511", _m_SyncNestCoopInfo_11511);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11521", _m_SyncNestCoopInfo_11521);
		Utils.RegisterFunc(L, -3, "SyncNestCoopInfo_11522", _m_SyncNestCoopInfo_11522);
		Utils.RegisterFunc(L, -3, "TryGetSiteDataById", _m_TryGetSiteDataById);
		Utils.RegisterFunc(L, -3, "TryGetSiteDataByLevel", _m_TryGetSiteDataByLevel);
		Utils.RegisterFunc(L, -3, "GetDailyGainCurrencyNum", _m_GetDailyGainCurrencyNum);
		Utils.RegisterFunc(L, -3, "GetDailyCatchPetTimes", _m_GetDailyCatchPetTimes);
		Utils.RegisterFunc(L, -3, "CheckDailyCatchPetTimesReachLimit", _m_CheckDailyCatchPetTimesReachLimit);
		Utils.RegisterFunc(L, -3, "GetNpcList", _m_GetNpcList);
		Utils.RegisterFunc(L, -3, "AddNpcPosInfo", _m_AddNpcPosInfo);
		Utils.RegisterFunc(L, -3, "ClearNpcPosInfo", _m_ClearNpcPosInfo);
		Utils.RegisterFunc(L, -3, "TryGetPosByNpcId", _m_TryGetPosByNpcId);
		Utils.RegisterFunc(L, -3, "CheckByAreaNodeId", _m_CheckByAreaNodeId);
		Utils.RegisterFunc(L, -3, "CheckAndTipSiteIsOpen", _m_CheckAndTipSiteIsOpen);
		Utils.RegisterFunc(L, -3, "GetTargetStarSucceedCount", _m_GetTargetStarSucceedCount);
		Utils.RegisterFunc(L, -3, "GetRecElementList", _m_GetRecElementList);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "GetSiteDataDic", _g_get_GetSiteDataDic);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "CheckNestCoopSiteIsActive", _m_CheckNestCoopSiteIsActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetSiteDataByLevelLua", _m_TryGetSiteDataByLevelLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTargetStarSucceedCountByLua", _m_GetTargetStarSucceedCountByLua_xlua_st_);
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
				NestCoopStore o = new NestCoopStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.NestCoopStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopSiteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopSiteData data = (NestCoopSiteData)objectTranslator.GetObject(L, 2, typeof(NestCoopSiteData));
			nestCoopStore.SyncNestCoopSiteData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqNestCoopAddNpc(IntPtr L)
	{
		try
		{
			((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqNestCoopAddNpc();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterLevel(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			nestCoopStore.ReqEnterLevel(levelId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncLevelStarCountInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopStarCount rsp = (NestCoopStarCount)objectTranslator.GetObject(L, 2, typeof(NestCoopStarCount));
			nestCoopStore.SyncLevelStarCountInfo(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqNestCoopStarlinkAbort(IntPtr L)
	{
		try
		{
			((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqNestCoopStarlinkAbort();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncKiboSummonInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopSummonInfo rsp = (NestCoopSummonInfo)objectTranslator.GetObject(L, 2, typeof(NestCoopSummonInfo));
			nestCoopStore.SyncKiboSummonInfo(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11503(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopInfo rsp = (NestCoopInfo)objectTranslator.GetObject(L, 2, typeof(NestCoopInfo));
			nestCoopStore.SyncNestCoopInfo_11503(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11504(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopStat rsp = (NestCoopStat)objectTranslator.GetObject(L, 2, typeof(NestCoopStat));
			nestCoopStore.SyncNestCoopInfo_11504(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11505(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			SCNestCoopCampaign rsp = (SCNestCoopCampaign)objectTranslator.GetObject(L, 2, typeof(SCNestCoopCampaign));
			nestCoopStore.SyncNestCoopInfo_11505(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11511(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopPlayerStateInfo rsp = (NestCoopPlayerStateInfo)objectTranslator.GetObject(L, 2, typeof(NestCoopPlayerStateInfo));
			nestCoopStore.SyncNestCoopInfo_11511(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11521(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			NestCoopStarlinkResult rsp = (NestCoopStarlinkResult)objectTranslator.GetObject(L, 2, typeof(NestCoopStarlinkResult));
			nestCoopStore.SyncNestCoopInfo_11521(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncNestCoopInfo_11522(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			MapPlayerWorldBuffSync rsp = (MapPlayerWorldBuffSync)objectTranslator.GetObject(L, 2, typeof(MapPlayerWorldBuffSync));
			nestCoopStore.SyncNestCoopInfo_11522(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetSiteDataById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			uint siteId = LuaRef.xlua_touint(L, 2);
			bool value = nestCoopStore.TryGetSiteDataById(siteId, out var info);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, info);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetSiteDataByLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			bool value = nestCoopStore.TryGetSiteDataByLevel(level, out var info);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, info);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDailyGainCurrencyNum(IntPtr L)
	{
		try
		{
			uint dailyGainCurrencyNum = ((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDailyGainCurrencyNum();
			LuaRef.xlua_pushuint(L, dailyGainCurrencyNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDailyCatchPetTimes(IntPtr L)
	{
		try
		{
			uint dailyCatchPetTimes = ((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDailyCatchPetTimes();
			LuaRef.xlua_pushuint(L, dailyCatchPetTimes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckDailyCatchPetTimesReachLimit(IntPtr L)
	{
		try
		{
			bool value = ((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckDailyCatchPetTimesReachLimit();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNpcList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<uint> npcList = ((NestCoopStore)objectTranslator.FastGetCSObj(L, 1)).GetNpcList();
			objectTranslator.Push(L, npcList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddNpcPosInfo(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint npcId = LuaRef.xlua_touint(L, 2);
			int pos = LuaRef.xlua_tointeger(L, 3);
			nestCoopStore.AddNpcPosInfo(npcId, pos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNpcPosInfo(IntPtr L)
	{
		try
		{
			((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearNpcPosInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPosByNpcId(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint npcId = LuaRef.xlua_touint(L, 2);
			bool value = nestCoopStore.TryGetPosByNpcId(npcId, out var info);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.xlua_pushinteger(L, info);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckByAreaNodeId(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = nestCoopStore.CheckByAreaNodeId(worldMapId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAndTipSiteIsOpen(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int siteId = LuaRef.xlua_tointeger(L, 2);
			bool value = nestCoopStore.CheckAndTipSiteIsOpen(siteId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckNestCoopSiteIsActive_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = NestCoopStore.CheckNestCoopSiteIsActive(LuaRef.xlua_touint(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetSiteDataByLevelLua_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.NestCoopSiteInfo o = NestCoopStore.TryGetSiteDataByLevelLua(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetStarSucceedCount(IntPtr L)
	{
		try
		{
			NestCoopStore nestCoopStore = (NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint targetStar = LuaRef.xlua_touint(L, 2);
			int targetStarSucceedCount = nestCoopStore.GetTargetStarSucceedCount(targetStar);
			LuaRef.xlua_pushinteger(L, targetStarSucceedCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetStarSucceedCountByLua_xlua_st_(IntPtr L)
	{
		try
		{
			int targetStarSucceedCountByLua = NestCoopStore.GetTargetStarSucceedCountByLua(LuaRef.xlua_touint(L, 1));
			LuaRef.xlua_pushinteger(L, targetStarSucceedCountByLua);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecElementList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> enemyEleList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			List<int> recElementList = nestCoopStore.GetRecElementList(enemyEleList);
			objectTranslator.Push(L, recElementList);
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
			((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((NestCoopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GetSiteDataDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NestCoopStore nestCoopStore = (NestCoopStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, nestCoopStore.GetSiteDataDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
