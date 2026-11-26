using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILListWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LList);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 17, 13);
		Utils.RegisterFunc(L, -3, "UpdateCurrent", _m_UpdateCurrent);
		Utils.RegisterFunc(L, -3, "StopFrameLoading", _m_StopFrameLoading);
		Utils.RegisterFunc(L, -3, "IsFrameLoading", _m_IsFrameLoading);
		Utils.RegisterFunc(L, -3, "GetLoadProgress", _m_GetLoadProgress);
		Utils.RegisterFunc(L, -3, "ReloadData", _m_ReloadData);
		Utils.RegisterFunc(L, -3, "AddItemByIndex", _m_AddItemByIndex);
		Utils.RegisterFunc(L, -3, "RemoveItemByIndex", _m_RemoveItemByIndex);
		Utils.RegisterFunc(L, -3, "GetItemByIndex", _m_GetItemByIndex);
		Utils.RegisterFunc(L, -3, "RefreshItemByIndex", _m_RefreshItemByIndex);
		Utils.RegisterFunc(L, -3, "SetTableComponent", _m_SetTableComponent);
		Utils.RegisterFunc(L, -3, "CheckIsLuaTable", _m_CheckIsLuaTable);
		Utils.RegisterFunc(L, -3, "GetCSharpItemById", _m_GetCSharpItemById);
		Utils.RegisterFunc(L, -3, "GetItemById", _m_GetItemById);
		Utils.RegisterFunc(L, -3, "setIsFrame", _m_setIsFrame);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -2, "hasIgnoreNode", _g_get_hasIgnoreNode);
		Utils.RegisterFunc(L, -2, "isLoaded", _g_get_isLoaded);
		Utils.RegisterFunc(L, -2, "totalCount", _g_get_totalCount);
		Utils.RegisterFunc(L, -2, "itemsPerFrame", _g_get_itemsPerFrame);
		Utils.RegisterFunc(L, -2, "IsRefreshType", _g_get_IsRefreshType);
		Utils.RegisterFunc(L, -2, "frameDelay", _g_get_frameDelay);
		Utils.RegisterFunc(L, -2, "FirstFrameLoader", _g_get_FirstFrameLoader);
		Utils.RegisterFunc(L, -2, "RefreshFrameLoader", _g_get_RefreshFrameLoader);
		Utils.RegisterFunc(L, -2, "bindList", _g_get_bindList);
		Utils.RegisterFunc(L, -2, "onAddHandler", _g_get_onAddHandler);
		Utils.RegisterFunc(L, -2, "onDeleteHandler", _g_get_onDeleteHandler);
		Utils.RegisterFunc(L, -2, "onRefreshHandler", _g_get_onRefreshHandler);
		Utils.RegisterFunc(L, -2, "onLoadCompleteHandler", _g_get_onLoadCompleteHandler);
		Utils.RegisterFunc(L, -2, "luaTable", _g_get_luaTable);
		Utils.RegisterFunc(L, -2, "tableComponent", _g_get_tableComponent);
		Utils.RegisterFunc(L, -2, "prefab", _g_get_prefab);
		Utils.RegisterFunc(L, -2, "CsModuleName", _g_get_CsModuleName);
		Utils.RegisterFunc(L, -1, "totalCount", _s_set_totalCount);
		Utils.RegisterFunc(L, -1, "itemsPerFrame", _s_set_itemsPerFrame);
		Utils.RegisterFunc(L, -1, "IsRefreshType", _s_set_IsRefreshType);
		Utils.RegisterFunc(L, -1, "frameDelay", _s_set_frameDelay);
		Utils.RegisterFunc(L, -1, "bindList", _s_set_bindList);
		Utils.RegisterFunc(L, -1, "onAddHandler", _s_set_onAddHandler);
		Utils.RegisterFunc(L, -1, "onDeleteHandler", _s_set_onDeleteHandler);
		Utils.RegisterFunc(L, -1, "onRefreshHandler", _s_set_onRefreshHandler);
		Utils.RegisterFunc(L, -1, "onLoadCompleteHandler", _s_set_onLoadCompleteHandler);
		Utils.RegisterFunc(L, -1, "luaTable", _s_set_luaTable);
		Utils.RegisterFunc(L, -1, "tableComponent", _s_set_tableComponent);
		Utils.RegisterFunc(L, -1, "prefab", _s_set_prefab);
		Utils.RegisterFunc(L, -1, "CsModuleName", _s_set_CsModuleName);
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
				LList o = new LList();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LList constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCurrent(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int curTotal = LuaRef.xlua_tointeger(L, 2);
			lList.UpdateCurrent(curTotal);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFrameLoading(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopFrameLoading();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFrameLoading(IntPtr L)
	{
		try
		{
			bool value = ((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFrameLoading();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLoadProgress(IntPtr L)
	{
		try
		{
			float loadProgress = ((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLoadProgress();
			LuaRef.lua_pushnumber(L, loadProgress);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReloadData(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isReload = LuaRef.lua_toboolean(L, 2);
				lList.ReloadData(isReload);
				return 0;
			}
			if (num == 1)
			{
				lList.ReloadData();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LList.ReloadData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddItemByIndex(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool isAnim = LuaRef.lua_toboolean(L, 3);
				bool value = lList.AddItemByIndex(index, isAnim);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = lList.AddItemByIndex(index2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LList.AddItemByIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveItemByIndex(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = lList.RemoveItemByIndex(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemByIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Transform itemByIndex = lList.GetItemByIndex(index);
			objectTranslator.Push(L, itemByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshItemByIndex(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool isAnim = LuaRef.lua_toboolean(L, 3);
				lList.RefreshItemByIndex(index, isAnim);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				lList.RefreshItemByIndex(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LList.RefreshItemByIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<UIModule>(L, 4))
			{
				bool bAdd = LuaRef.lua_toboolean(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				UIModule uiModule = (UIModule)objectTranslator.GetObject(L, 4, typeof(UIModule));
				lList.SetTableComponent(bAdd, index, uiModule);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool bAdd2 = LuaRef.lua_toboolean(L, 2);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				lList.SetTableComponent(bAdd2, index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LList.SetTableComponent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsLuaTable(IntPtr L)
	{
		try
		{
			bool value = ((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsLuaTable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCSharpItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UIModule cSharpItemById = lList.GetCSharpItemById(id);
			objectTranslator.Push(L, cSharpItemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			LuaTable itemById = lList.GetItemById(id);
			objectTranslator.Push(L, itemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setIsFrame(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isFrame = LuaRef.lua_toboolean(L, 2);
			lList.setIsFrame(isFrame);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasIgnoreNode(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lList.hasIgnoreNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLoaded(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lList.isLoaded);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totalCount(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lList.totalCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemsPerFrame(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lList.itemsPerFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsRefreshType(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lList.IsRefreshType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameDelay(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lList.frameDelay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FirstFrameLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.FirstFrameLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RefreshFrameLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.RefreshFrameLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, lList.bindList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onAddHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.onAddHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDeleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.onDeleteHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onRefreshHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.onRefreshHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onLoadCompleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.onLoadCompleteHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaTable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.luaTable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.tableComponent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_prefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LList lList = (LList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lList.prefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CsModuleName(IntPtr L)
	{
		try
		{
			LList lList = (LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lList.CsModuleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_totalCount(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).totalCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemsPerFrame(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemsPerFrame = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsRefreshType(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRefreshType = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameDelay(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameDelay = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bindList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).bindList = objectTranslator.GetObject(L, 2, typeof(object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onAddHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).onAddHandler = objectTranslator.GetDelegate<Action<GameObject, int, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDeleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).onDeleteHandler = objectTranslator.GetDelegate<Action<GameObject, int, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onRefreshHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).onRefreshHandler = objectTranslator.GetDelegate<Action<GameObject, int, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onLoadCompleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).onLoadCompleteHandler = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_luaTable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).luaTable = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).tableComponent = (Dictionary<int, UIModule>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, UIModule>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_prefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LList)objectTranslator.FastGetCSObj(L, 1)).prefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CsModuleName(IntPtr L)
	{
		try
		{
			((LList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CsModuleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
