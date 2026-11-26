using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIReportStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ReportStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "TryOpenReportPlayerBox", _m_TryOpenReportPlayerBox);
		Utils.RegisterFunc(L, -3, "TryOpenReportPlayerMultipleBox", _m_TryOpenReportPlayerMultipleBox);
		Utils.RegisterFunc(L, -3, "TryOpenKiboDuelReportBox", _m_TryOpenKiboDuelReportBox);
		Utils.RegisterFunc(L, -3, "TryOpenNestCoopReportBox", _m_TryOpenNestCoopReportBox);
		Utils.RegisterFunc(L, -3, "TryOpenMultiBattleReportBox", _m_TryOpenMultiBattleReportBox);
		Utils.RegisterFunc(L, -3, "ReqReportOnPlayers", _m_ReqReportOnPlayers);
		Utils.RegisterFunc(L, -3, "RecordReportSuccess", _m_RecordReportSuccess);
		Utils.RegisterFunc(L, -3, "IsReportInCooldown", _m_IsReportInCooldown);
		Utils.RegisterFunc(L, -3, "ShowReportCooldownTip", _m_ShowReportCooldownTip);
		Utils.RegisterFunc(L, -3, "IsReportTypeEnabled", _m_IsReportTypeEnabled);
		Utils.RegisterFunc(L, -3, "IsReportTypeEnabledById", _m_IsReportTypeEnabledById);
		Utils.RegisterFunc(L, -3, "IsKiboDuelReportEnabled", _m_IsKiboDuelReportEnabled);
		Utils.RegisterFunc(L, -3, "IsNestCoopReportEnabled", _m_IsNestCoopReportEnabled);
		Utils.RegisterFunc(L, -3, "IsMultiBattleReportEnabled", _m_IsMultiBattleReportEnabled);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
		Utils.RegisterFunc(L, -4, "FillReasonEntryIds", _m_FillReasonEntryIds_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetReasonName", _m_GetReasonName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetReportDescLimit", _m_GetReportDescLimit_xlua_st_);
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
				ReportStore o = new ReportStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ReportStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore store = ReportStore.GetStore();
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
			((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenReportPlayerBox(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			LuaTable table = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			reportStore.TryOpenReportPlayerBox(table);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenReportPlayerMultipleBox(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<List<string>>(L, 2) && objectTranslator.Assignable<EComplainType>(L, 3) && objectTranslator.Assignable<List<uint>>(L, 4))
			{
				List<string> reportObjects = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
				objectTranslator.Get(L, 3, out EComplainType v);
				List<uint> playerIds = (List<uint>)objectTranslator.GetObject(L, 4, typeof(List<uint>));
				reportStore.TryOpenReportPlayerMultipleBox(reportObjects, v, playerIds);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<List<string>>(L, 2) && objectTranslator.Assignable<EComplainType>(L, 3))
			{
				List<string> reportObjects2 = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
				objectTranslator.Get(L, 3, out EComplainType v2);
				reportStore.TryOpenReportPlayerMultipleBox(reportObjects2, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ReportStore.TryOpenReportPlayerMultipleBox!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenKiboDuelReportBox(IntPtr L)
	{
		try
		{
			((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryOpenKiboDuelReportBox();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenNestCoopReportBox(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<NestSettlementPlayerData>>(L, 2) && objectTranslator.Assignable<EComplainType>(L, 3))
			{
				List<NestSettlementPlayerData> playerData = (List<NestSettlementPlayerData>)objectTranslator.GetObject(L, 2, typeof(List<NestSettlementPlayerData>));
				objectTranslator.Get(L, 3, out EComplainType v);
				reportStore.TryOpenNestCoopReportBox(playerData, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<NestSettlementPlayerData>>(L, 2))
			{
				List<NestSettlementPlayerData> playerData2 = (List<NestSettlementPlayerData>)objectTranslator.GetObject(L, 2, typeof(List<NestSettlementPlayerData>));
				reportStore.TryOpenNestCoopReportBox(playerData2);
				return 0;
			}
			if (num == 1)
			{
				reportStore.TryOpenNestCoopReportBox();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ReportStore.TryOpenNestCoopReportBox!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenMultiBattleReportBox(IntPtr L)
	{
		try
		{
			((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryOpenMultiBattleReportBox();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqReportOnPlayers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			PageReportParams reportParams = (PageReportParams)objectTranslator.GetObject(L, 2, typeof(PageReportParams));
			Action<int> callback = objectTranslator.GetDelegate<Action<int>>(L, 3);
			reportStore.ReqReportOnPlayers(reportParams, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordReportSuccess(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EComplainType v);
			reportStore.RecordReportSuccess(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReportInCooldown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EComplainType v);
			bool value = reportStore.IsReportInCooldown(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowReportCooldownTip(IntPtr L)
	{
		try
		{
			((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowReportCooldownTip();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReportTypeEnabled(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EComplainType v);
			bool value = reportStore.IsReportTypeEnabled(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReportTypeEnabledById(IntPtr L)
	{
		try
		{
			ReportStore reportStore = (ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int reportType = LuaRef.xlua_tointeger(L, 2);
			bool value = reportStore.IsReportTypeEnabledById(reportType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsKiboDuelReportEnabled(IntPtr L)
	{
		try
		{
			bool value = ((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsKiboDuelReportEnabled();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNestCoopReportEnabled(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReportStore reportStore = (ReportStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<NestSettlementPlayerData>>(L, 2) && objectTranslator.Assignable<EComplainType>(L, 3))
			{
				List<NestSettlementPlayerData> playerData = (List<NestSettlementPlayerData>)objectTranslator.GetObject(L, 2, typeof(List<NestSettlementPlayerData>));
				objectTranslator.Get(L, 3, out EComplainType v);
				bool value = reportStore.IsNestCoopReportEnabled(playerData, v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<List<NestSettlementPlayerData>>(L, 2))
			{
				List<NestSettlementPlayerData> playerData2 = (List<NestSettlementPlayerData>)objectTranslator.GetObject(L, 2, typeof(List<NestSettlementPlayerData>));
				bool value2 = reportStore.IsNestCoopReportEnabled(playerData2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 1)
			{
				bool value3 = reportStore.IsNestCoopReportEnabled();
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ReportStore.IsNestCoopReportEnabled!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMultiBattleReportEnabled(IntPtr L)
	{
		try
		{
			bool value = ((ReportStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMultiBattleReportEnabled();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillReasonEntryIds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> reasonEntryIds = (List<int>)objectTranslator.GetObject(L, 1, typeof(List<int>));
			objectTranslator.Get(L, 2, out EComplainType v);
			ReportStore.FillReasonEntryIds(reasonEntryIds, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReasonName_xlua_st_(IntPtr L)
	{
		try
		{
			string reasonName = ReportStore.GetReasonName(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, reasonName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReportDescLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int reportDescLimit = ReportStore.GetReportDescLimit();
			LuaRef.xlua_pushinteger(L, reportDescLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
