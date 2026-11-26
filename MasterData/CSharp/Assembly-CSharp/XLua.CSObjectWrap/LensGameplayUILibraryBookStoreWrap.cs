using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUILibraryBookStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LibraryBookStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 1, 0);
		Utils.RegisterFunc(L, -3, "ReqGetBook", _m_ReqGetBook);
		Utils.RegisterFunc(L, -3, "ReqBookRead", _m_ReqBookRead);
		Utils.RegisterFunc(L, -3, "ReqBookReadBySeriesId", _m_ReqBookReadBySeriesId);
		Utils.RegisterFunc(L, -3, "OnSyncBookInfo", _m_OnSyncBookInfo);
		Utils.RegisterFunc(L, -3, "OnSyncBookReddotInfo", _m_OnSyncBookReddotInfo);
		Utils.RegisterFunc(L, -3, "GetAllItem", _m_GetAllItem);
		Utils.RegisterFunc(L, -3, "IsLibraryBookCollect", _m_IsLibraryBookCollect);
		Utils.RegisterFunc(L, -3, "IsLibraryBookUnReaded", _m_IsLibraryBookUnReaded);
		Utils.RegisterFunc(L, -3, "GetDataById", _m_GetDataById);
		Utils.RegisterFunc(L, -3, "GetSeriesCollectedCount", _m_GetSeriesCollectedCount);
		Utils.RegisterFunc(L, -3, "IsSeriesAnyCollected", _m_IsSeriesAnyCollected);
		Utils.RegisterFunc(L, -3, "IsSeriesContainNew", _m_IsSeriesContainNew);
		Utils.RegisterFunc(L, -3, "GetCollectProcess", _m_GetCollectProcess);
		Utils.RegisterFunc(L, -3, "GetBranchCollectProcess", _m_GetBranchCollectProcess);
		Utils.RegisterFunc(L, -3, "GetTotalCollectProcess", _m_GetTotalCollectProcess);
		Utils.RegisterFunc(L, -3, "GetTotalCollectedNum", _m_GetTotalCollectedNum);
		Utils.RegisterFunc(L, -3, "GetTotalBookNum", _m_GetTotalBookNum);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "ItemDic", _g_get_ItemDic);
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
				LibraryBookStore o = new LibraryBookStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LibraryBookStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetBook(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				uint bookId = LuaRef.xlua_touint(L, 2);
				uint getType = LuaRef.xlua_touint(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				libraryBookStore.ReqGetBook(bookId, getType, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint bookId2 = LuaRef.xlua_touint(L, 2);
				uint getType2 = LuaRef.xlua_touint(L, 3);
				libraryBookStore.ReqGetBook(bookId2, getType2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LibraryBookStore.ReqGetBook!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqBookRead(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<uint>>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				List<uint> bookIds = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				libraryBookStore.ReqBookRead(bookIds, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<uint>>(L, 2))
			{
				List<uint> bookIds2 = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				libraryBookStore.ReqBookRead(bookIds2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LibraryBookStore.ReqBookRead!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqBookReadBySeriesId(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int seriesId = LuaRef.xlua_tointeger(L, 2);
			libraryBookStore.ReqBookReadBySeriesId(seriesId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncBookInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCReadHandbookInfoSync msgData = (SCReadHandbookInfoSync)objectTranslator.GetObject(L, 3, typeof(SCReadHandbookInfoSync));
			libraryBookStore.OnSyncBookInfo(errorCode, msgData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncBookReddotInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			ReadHandbookId msgData = (ReadHandbookId)objectTranslator.GetObject(L, 3, typeof(ReadHandbookId));
			libraryBookStore.OnSyncBookReddotInfo(errorCode, msgData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, LibraryBookItem> allItem = ((LibraryBookStore)objectTranslator.FastGetCSObj(L, 1)).GetAllItem();
			objectTranslator.Push(L, allItem);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLibraryBookCollect(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = libraryBookStore.IsLibraryBookCollect(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLibraryBookUnReaded(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = libraryBookStore.IsLibraryBookUnReaded(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDataById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			LibraryBookItem dataById = libraryBookStore.GetDataById(id);
			objectTranslator.Push(L, dataById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSeriesCollectedCount(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int seriesId = LuaRef.xlua_tointeger(L, 2);
			int seriesCollectedCount = libraryBookStore.GetSeriesCollectedCount(seriesId);
			LuaRef.xlua_pushinteger(L, seriesCollectedCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSeriesAnyCollected(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int seriesId = LuaRef.xlua_tointeger(L, 2);
			bool value = libraryBookStore.IsSeriesAnyCollected(seriesId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSeriesContainNew(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int seriesId = LuaRef.xlua_tointeger(L, 2);
			bool value = libraryBookStore.IsSeriesContainNew(seriesId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollectProcess(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int seriesId = LuaRef.xlua_tointeger(L, 2);
			int collectProcess = libraryBookStore.GetCollectProcess(seriesId);
			LuaRef.xlua_pushinteger(L, collectProcess);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBranchCollectProcess(IntPtr L)
	{
		try
		{
			LibraryBookStore libraryBookStore = (LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int branchId = LuaRef.xlua_tointeger(L, 2);
			libraryBookStore.GetBranchCollectProcess(branchId, out var collectedNum, out var totalNum);
			LuaRef.xlua_pushinteger(L, collectedNum);
			LuaRef.xlua_pushinteger(L, totalNum);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalCollectProcess(IntPtr L)
	{
		try
		{
			((LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTotalCollectProcess(out var collectedNum, out var totalNum);
			LuaRef.xlua_pushinteger(L, collectedNum);
			LuaRef.xlua_pushinteger(L, totalNum);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalCollectedNum(IntPtr L)
	{
		try
		{
			int totalCollectedNum = ((LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTotalCollectedNum();
			LuaRef.xlua_pushinteger(L, totalCollectedNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalBookNum(IntPtr L)
	{
		try
		{
			int totalBookNum = ((LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTotalBookNum();
			LuaRef.xlua_pushinteger(L, totalBookNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore store = LibraryBookStore.GetStore();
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
			((LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((LibraryBookStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ItemDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LibraryBookStore libraryBookStore = (LibraryBookStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, libraryBookStore.ItemDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
