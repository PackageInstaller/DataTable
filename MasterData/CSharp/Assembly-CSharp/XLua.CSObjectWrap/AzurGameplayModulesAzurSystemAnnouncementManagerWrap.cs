using System;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayModulesAzurSystemAnnouncementManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnnouncementManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "GetAnnouncementStore", _m_GetAnnouncementStore);
		Utils.RegisterFunc(L, -3, "CheckAnnounceTimeout", _m_CheckAnnounceTimeout);
		Utils.RegisterFunc(L, -3, "GetAnnounceMinEndTime", _m_GetAnnounceMinEndTime);
		Utils.RegisterFunc(L, -3, "ClearTimer", _m_ClearTimer);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "ReqAnnouncementData", _m_ReqAnnouncementData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGateWayData", _m_GetGateWayData_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqGateWayData", _m_ReqGateWayData_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoRequest", _m_DoRequest_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAnnouncementRespondCache", _m_GetAnnouncementRespondCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurDeviceNumber", _m_GetCurDeviceNumber_xlua_st_);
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
				AnnouncementManager o = new AnnouncementManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Modules.AzurSystem.AnnouncementManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = ((AnnouncementManager)objectTranslator.FastGetCSObj(L, 1)).GetAnnouncementStore();
			objectTranslator.Push(L, announcementStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqAnnouncementData_xlua_st_(IntPtr L)
	{
		try
		{
			AnnouncementManager.ReqAnnouncementData(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AnnouncementManager.ReqAnnouncementCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGateWayData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<AnnouncementRespond, int>>(L, 1))
			{
				AnnouncementManager.GetGateWayData(objectTranslator.GetDelegate<Action<AnnouncementRespond, int>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				AnnouncementManager.GetGateWayData();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Modules.AzurSystem.AnnouncementManager.GetGateWayData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGateWayData_xlua_st_(IntPtr L)
	{
		try
		{
			AnnouncementManager.ReqGateWayData(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AnnouncementManager.ReqAnnouncementCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoRequest_xlua_st_(IntPtr L)
	{
		try
		{
			AnnouncementManager.DoRequest(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AnnouncementManager.ReqAnnouncementCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementRespondCache_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementRespond announcementRespondCache = AnnouncementManager.GetAnnouncementRespondCache();
			objectTranslator.Push(L, announcementRespondCache);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurDeviceNumber_xlua_st_(IntPtr L)
	{
		try
		{
			uint curDeviceNumber = AnnouncementManager.GetCurDeviceNumber();
			LuaRef.xlua_pushuint(L, curDeviceNumber);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAnnounceTimeout(IntPtr L)
	{
		try
		{
			((AnnouncementManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckAnnounceTimeout();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnounceMinEndTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			(double, double) announceMinEndTime = ((AnnouncementManager)objectTranslator.FastGetCSObj(L, 1)).GetAnnounceMinEndTime();
			objectTranslator.Push(L, announceMinEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearTimer(IntPtr L)
	{
		try
		{
			((AnnouncementManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearTimer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((AnnouncementManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
