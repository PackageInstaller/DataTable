using System;
using System.Collections.Generic;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIAnnouncementStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnnouncementStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 36, 14, 14);
		Utils.RegisterFunc(L, -3, "UpdateCurrentMarquee", _m_UpdateCurrentMarquee);
		Utils.RegisterFunc(L, -3, "IsContentValid", _m_IsContentValid);
		Utils.RegisterFunc(L, -3, "StartMarqueeCheckTimer", _m_StartMarqueeCheckTimer);
		Utils.RegisterFunc(L, -3, "CheckMarqueeValidity", _m_CheckMarqueeValidity);
		Utils.RegisterFunc(L, -3, "SyncClear", _m_SyncClear);
		Utils.RegisterFunc(L, -3, "SyncMarqueeClear", _m_SyncMarqueeClear);
		Utils.RegisterFunc(L, -3, "IsInit", _m_IsInit);
		Utils.RegisterFunc(L, -3, "OnAnnounceTimeout", _m_OnAnnounceTimeout);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "OnSocket_10701", _m_OnSocket_10701);
		Utils.RegisterFunc(L, -3, "OnSocket_10700", _m_OnSocket_10700);
		Utils.RegisterFunc(L, -3, "GetAnnouncementOnLogin", _m_GetAnnouncementOnLogin);
		Utils.RegisterFunc(L, -3, "ReqAnnouncementByCs", _m_ReqAnnouncementByCs);
		Utils.RegisterFunc(L, -3, "ReqMarqueeByCs", _m_ReqMarqueeByCs);
		Utils.RegisterFunc(L, -3, "SyncAnnouncementAndMarqueeDatas", _m_SyncAnnouncementAndMarqueeDatas);
		Utils.RegisterFunc(L, -3, "SyncAnnouncementAndMarqueeDatasAll", _m_SyncAnnouncementAndMarqueeDatasAll);
		Utils.RegisterFunc(L, -3, "SyncAnnouncementResponeDataInfoOfGateway", _m_SyncAnnouncementResponeDataInfoOfGateway);
		Utils.RegisterFunc(L, -3, "SyncMarqueeDatas", _m_SyncMarqueeDatas);
		Utils.RegisterFunc(L, -3, "SyncMarqueeResponeDataInfoOfGateway", _m_SyncMarqueeResponeDataInfoOfGateway);
		Utils.RegisterFunc(L, -3, "SyncAnnouncementDatasByHttp", _m_SyncAnnouncementDatasByHttp);
		Utils.RegisterFunc(L, -3, "SyncAnnouncementDatas", _m_SyncAnnouncementDatas);
		Utils.RegisterFunc(L, -3, "GetAnnouncementIsRead", _m_GetAnnouncementIsRead);
		Utils.RegisterFunc(L, -3, "SetAnnouncementIsRead", _m_SetAnnouncementIsRead);
		Utils.RegisterFunc(L, -3, "DisposeAnnouncementDatas", _m_DisposeAnnouncementDatas);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "GetAnnouncementResponeDataInfoOfGateway", _m_GetAnnouncementResponeDataInfoOfGateway);
		Utils.RegisterFunc(L, -3, "GetHasRequestAnnouncementData", _m_GetHasRequestAnnouncementData);
		Utils.RegisterFunc(L, -3, "GetHasRequestMarqueeData", _m_GetHasRequestMarqueeData);
		Utils.RegisterFunc(L, -3, "SetHasRequestAnnouncementData", _m_SetHasRequestAnnouncementData);
		Utils.RegisterFunc(L, -3, "SetHasRequestMarqueeData", _m_SetHasRequestMarqueeData);
		Utils.RegisterFunc(L, -3, "GetCurrentMarquee", _m_GetCurrentMarquee);
		Utils.RegisterFunc(L, -3, "GetMarqueeDatas", _m_GetMarqueeDatas);
		Utils.RegisterFunc(L, -3, "GetAnnouncementDatas", _m_GetAnnouncementDatas);
		Utils.RegisterFunc(L, -3, "GetAnnouncementDataById", _m_GetAnnouncementDataById);
		Utils.RegisterFunc(L, -3, "GetMarqueeCheckTimerId", _m_GetMarqueeCheckTimerId);
		Utils.RegisterFunc(L, -3, "RevrtMarqueeCheckTimerId", _m_RevrtMarqueeCheckTimerId);
		Utils.RegisterFunc(L, -2, "announcementDatas", _g_get_announcementDatas);
		Utils.RegisterFunc(L, -2, "announcementMarqueeDatas", _g_get_announcementMarqueeDatas);
		Utils.RegisterFunc(L, -2, "currentMarquee", _g_get_currentMarquee);
		Utils.RegisterFunc(L, -2, "currentTimeMs", _g_get_currentTimeMs);
		Utils.RegisterFunc(L, -2, "addNumber", _g_get_addNumber);
		Utils.RegisterFunc(L, -2, "isOpen", _g_get_isOpen);
		Utils.RegisterFunc(L, -2, "nowEndTime", _g_get_nowEndTime);
		Utils.RegisterFunc(L, -2, "nowMarqueeId", _g_get_nowMarqueeId);
		Utils.RegisterFunc(L, -2, "sceneType", _g_get_sceneType);
		Utils.RegisterFunc(L, -2, "sortedMarquees", _g_get_sortedMarquees);
		Utils.RegisterFunc(L, -2, "announcementResponeDataInfoOfGateway", _g_get_announcementResponeDataInfoOfGateway);
		Utils.RegisterFunc(L, -2, "readed", _g_get_readed);
		Utils.RegisterFunc(L, -2, "hasRequestAnnouncementData", _g_get_hasRequestAnnouncementData);
		Utils.RegisterFunc(L, -2, "hasRequestMarqueeData", _g_get_hasRequestMarqueeData);
		Utils.RegisterFunc(L, -1, "announcementDatas", _s_set_announcementDatas);
		Utils.RegisterFunc(L, -1, "announcementMarqueeDatas", _s_set_announcementMarqueeDatas);
		Utils.RegisterFunc(L, -1, "currentMarquee", _s_set_currentMarquee);
		Utils.RegisterFunc(L, -1, "currentTimeMs", _s_set_currentTimeMs);
		Utils.RegisterFunc(L, -1, "addNumber", _s_set_addNumber);
		Utils.RegisterFunc(L, -1, "isOpen", _s_set_isOpen);
		Utils.RegisterFunc(L, -1, "nowEndTime", _s_set_nowEndTime);
		Utils.RegisterFunc(L, -1, "nowMarqueeId", _s_set_nowMarqueeId);
		Utils.RegisterFunc(L, -1, "sceneType", _s_set_sceneType);
		Utils.RegisterFunc(L, -1, "sortedMarquees", _s_set_sortedMarquees);
		Utils.RegisterFunc(L, -1, "announcementResponeDataInfoOfGateway", _s_set_announcementResponeDataInfoOfGateway);
		Utils.RegisterFunc(L, -1, "readed", _s_set_readed);
		Utils.RegisterFunc(L, -1, "hasRequestAnnouncementData", _s_set_hasRequestAnnouncementData);
		Utils.RegisterFunc(L, -1, "hasRequestMarqueeData", _s_set_hasRequestMarqueeData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "GetAnnouncementIds", _m_GetAnnouncementIds_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAnnouncementTabById", _m_GetAnnouncementTabById_xlua_st_);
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
				AnnouncementStore o = new AnnouncementStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCurrentMarquee(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool forceChange = LuaRef.lua_toboolean(L, 2);
				announcementStore.UpdateCurrentMarquee(forceChange);
				return 0;
			}
			if (num == 1)
			{
				announcementStore.UpdateCurrentMarquee();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementStore.UpdateCurrentMarquee!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsContentValid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementDataBase announcementData = (AnnouncementDataBase)objectTranslator.GetObject(L, 2, typeof(AnnouncementDataBase));
			bool value = announcementStore.IsContentValid(announcementData);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartMarqueeCheckTimer(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartMarqueeCheckTimer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMarqueeValidity(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckMarqueeValidity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncClear(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SyncClear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMarqueeClear(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SyncMarqueeClear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInit(IntPtr L)
	{
		try
		{
			bool value = ((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInit();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAnnounceTimeout(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAnnounceTimeout();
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
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_10701(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCAnnounceSync rsp = (SCAnnounceSync)objectTranslator.GetObject(L, 3, typeof(SCAnnounceSync));
			announcementStore.OnSocket_10701(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_10700(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCPaomaLightSync rsp = (SCPaomaLightSync)objectTranslator.GetObject(L, 3, typeof(SCPaomaLightSync));
			announcementStore.OnSocket_10700(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementOnLogin(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAnnouncementOnLogin();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqAnnouncementByCs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				announcementStore.ReqAnnouncementByCs(callback);
				return 0;
			}
			if (num == 1)
			{
				announcementStore.ReqAnnouncementByCs();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementStore.ReqAnnouncementByCs!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqMarqueeByCs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				announcementStore.ReqMarqueeByCs(callback);
				return 0;
			}
			if (num == 1)
			{
				announcementStore.ReqMarqueeByCs();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementStore.ReqMarqueeByCs!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAnnouncementAndMarqueeDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementRespond announcementRespone = (AnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncAnnouncementAndMarqueeDatas(announcementRespone, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAnnouncementAndMarqueeDatasAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementRespond announcementRespone = (AnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncAnnouncementAndMarqueeDatasAll(announcementRespone, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAnnouncementResponeDataInfoOfGateway(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementRespond announcementRespone = (AnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncAnnouncementResponeDataInfoOfGateway(announcementRespone, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMarqueeDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			MarqueeAnnouncementRespond protoData = (MarqueeAnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(MarqueeAnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncMarqueeDatas(protoData, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMarqueeResponeDataInfoOfGateway(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementRespond announcementRespone = (AnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncMarqueeResponeDataInfoOfGateway(announcementRespone, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAnnouncementDatasByHttp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementRespond announcementRespone = (AnnouncementRespond)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespond));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncAnnouncementDatasByHttp(announcementRespone, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAnnouncementDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			AnnouncementDataInfos protoData = (AnnouncementDataInfos)objectTranslator.GetObject(L, 2, typeof(AnnouncementDataInfos));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			announcementStore.SyncAnnouncementDatas(protoData, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementIsRead(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool announcementIsRead = announcementStore.GetAnnouncementIsRead(id);
			LuaRef.lua_pushboolean(L, announcementIsRead);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnnouncementIsRead(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int announcementIsRead = LuaRef.xlua_tointeger(L, 2);
			announcementStore.SetAnnouncementIsRead(announcementIsRead);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAnnouncementDatas(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeAnnouncementDatas();
			return 0;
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
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementResponeDataInfoOfGateway(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementResponeDataInfo announcementResponeDataInfoOfGateway = ((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).GetAnnouncementResponeDataInfoOfGateway();
			objectTranslator.Push(L, announcementResponeDataInfoOfGateway);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasRequestAnnouncementData(IntPtr L)
	{
		try
		{
			bool hasRequestAnnouncementData = ((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHasRequestAnnouncementData();
			LuaRef.lua_pushboolean(L, hasRequestAnnouncementData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasRequestMarqueeData(IntPtr L)
	{
		try
		{
			bool hasRequestMarqueeData = ((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHasRequestMarqueeData();
			LuaRef.lua_pushboolean(L, hasRequestMarqueeData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHasRequestAnnouncementData(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHasRequestAnnouncementData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHasRequestMarqueeData(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHasRequestMarqueeData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMarquee(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MarqueeData currentMarquee = ((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).GetCurrentMarquee();
			objectTranslator.Push(L, currentMarquee);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMarqueeDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<MarqueeData> marqueeDatas = ((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).GetMarqueeDatas();
			objectTranslator.Push(L, marqueeDatas);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, AnnouncementDataBase> announcementDatas = ((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).GetAnnouncementDatas();
			objectTranslator.Push(L, announcementDatas);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementIds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> announcementIds = AnnouncementStore.GetAnnouncementIds();
			objectTranslator.Push(L, announcementIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementTabById_xlua_st_(IntPtr L)
	{
		try
		{
			int announcementTabById = AnnouncementStore.GetAnnouncementTabById(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, announcementTabById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementDataById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			AnnouncementDataBase announcementDataById = announcementStore.GetAnnouncementDataById(id);
			objectTranslator.Push(L, announcementDataById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMarqueeCheckTimerId(IntPtr L)
	{
		try
		{
			int marqueeCheckTimerId = ((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMarqueeCheckTimerId();
			LuaRef.xlua_pushinteger(L, marqueeCheckTimerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RevrtMarqueeCheckTimerId(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RevrtMarqueeCheckTimerId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_announcementDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.announcementDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_announcementMarqueeDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.announcementMarqueeDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentMarquee(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.currentMarquee);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentTimeMs(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, announcementStore.currentTimeMs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_addNumber(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, announcementStore.addNumber);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOpen(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, announcementStore.isOpen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nowEndTime(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, announcementStore.nowEndTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nowMarqueeId(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, announcementStore.nowMarqueeId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sceneType(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, announcementStore.sceneType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sortedMarquees(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.sortedMarquees);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_announcementResponeDataInfoOfGateway(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.announcementResponeDataInfoOfGateway);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_readed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementStore announcementStore = (AnnouncementStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementStore.readed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasRequestAnnouncementData(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, announcementStore.hasRequestAnnouncementData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasRequestMarqueeData(IntPtr L)
	{
		try
		{
			AnnouncementStore announcementStore = (AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, announcementStore.hasRequestMarqueeData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_announcementDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).announcementDatas = (Dictionary<int, AnnouncementDataBase>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, AnnouncementDataBase>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_announcementMarqueeDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).announcementMarqueeDatas = (List<MarqueeData>)objectTranslator.GetObject(L, 2, typeof(List<MarqueeData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentMarquee(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).currentMarquee = (MarqueeData)objectTranslator.GetObject(L, 2, typeof(MarqueeData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentTimeMs(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).currentTimeMs = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_addNumber(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).addNumber = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isOpen(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOpen = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nowEndTime(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nowEndTime = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nowMarqueeId(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nowMarqueeId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sceneType(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sceneType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sortedMarquees(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).sortedMarquees = (List<MarqueeData>)objectTranslator.GetObject(L, 2, typeof(List<MarqueeData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_announcementResponeDataInfoOfGateway(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).announcementResponeDataInfoOfGateway = (AnnouncementResponeDataInfo)objectTranslator.GetObject(L, 2, typeof(AnnouncementResponeDataInfo));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_readed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementStore)objectTranslator.FastGetCSObj(L, 1)).readed = (Dictionary<int, bool>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasRequestAnnouncementData(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasRequestAnnouncementData = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasRequestMarqueeData(IntPtr L)
	{
		try
		{
			((AnnouncementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasRequestMarqueeData = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
