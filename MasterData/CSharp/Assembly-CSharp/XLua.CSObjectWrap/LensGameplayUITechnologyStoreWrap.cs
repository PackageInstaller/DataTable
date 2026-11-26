using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUITechnologyStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TechnologyStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 31, 1, 0);
		Utils.RegisterFunc(L, -3, "req_homeTechnologyLevelUp", _m_req_homeTechnologyLevelUp);
		Utils.RegisterFunc(L, -3, "ReqTechnologyFirstOpen", _m_ReqTechnologyFirstOpen);
		Utils.RegisterFunc(L, -3, "RspSyncTechnologyTypeInfo", _m_RspSyncTechnologyTypeInfo);
		Utils.RegisterFunc(L, -3, "RspSyncTechnologyInfo", _m_RspSyncTechnologyInfo);
		Utils.RegisterFunc(L, -3, "getTechTypeInfo", _m_getTechTypeInfo);
		Utils.RegisterFunc(L, -3, "getTechTypeSubCnt", _m_getTechTypeSubCnt);
		Utils.RegisterFunc(L, -3, "getAllTechnology", _m_getAllTechnology);
		Utils.RegisterFunc(L, -3, "isTechnologyUnlock", _m_isTechnologyUnlock);
		Utils.RegisterFunc(L, -3, "getTechnologyInfo", _m_getTechnologyInfo);
		Utils.RegisterFunc(L, -3, "GetTechnologyNodeStatus", _m_GetTechnologyNodeStatus);
		Utils.RegisterFunc(L, -3, "getCurTechnologyLevelById", _m_getCurTechnologyLevelById);
		Utils.RegisterFunc(L, -3, "getCurTechnologyMaxLevelById", _m_getCurTechnologyMaxLevelById);
		Utils.RegisterFunc(L, -3, "getCurTechnologyFirstOpenById", _m_getCurTechnologyFirstOpenById);
		Utils.RegisterFunc(L, -3, "getAllCurTechnologyList", _m_getAllCurTechnologyList);
		Utils.RegisterFunc(L, -3, "getAllCurTechnologyListByType", _m_getAllCurTechnologyListByType);
		Utils.RegisterFunc(L, -3, "getTechnologyTypeRedList", _m_getTechnologyTypeRedList);
		Utils.RegisterFunc(L, -3, "GetTechnologyRedByTreeId", _m_GetTechnologyRedByTreeId);
		Utils.RegisterFunc(L, -3, "IsTechnolotyUnlock", _m_IsTechnolotyUnlock);
		Utils.RegisterFunc(L, -3, "CheckTechnologyRed", _m_CheckTechnologyRed);
		Utils.RegisterFunc(L, -3, "MarkRedDirtyById", _m_MarkRedDirtyById);
		Utils.RegisterFunc(L, -3, "MarkRedDirtyByType", _m_MarkRedDirtyByType);
		Utils.RegisterFunc(L, -3, "MarkRedDirtyAll", _m_MarkRedDirtyAll);
		Utils.RegisterFunc(L, -3, "showPointRewardTip", _m_showPointRewardTip);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "technologyTreeId2TechnologyId", _m_technologyTreeId2TechnologyId);
		Utils.RegisterFunc(L, -3, "technologyId2TechnologyTreeId", _m_technologyId2TechnologyTreeId);
		Utils.RegisterFunc(L, -3, "GetTechnologyTplId", _m_GetTechnologyTplId);
		Utils.RegisterFunc(L, -3, "GetLevel1NodeId", _m_GetLevel1NodeId);
		Utils.RegisterFunc(L, -3, "IsLevel1NodeEnable", _m_IsLevel1NodeEnable);
		Utils.RegisterFunc(L, -3, "IsProductUnlockable", _m_IsProductUnlockable);
		Utils.RegisterFunc(L, -2, "TechnologyPoint", _g_get_TechnologyPoint);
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
				TechnologyStore o = new TechnologyStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.TechnologyStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_req_homeTechnologyLevelUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			int subType = LuaRef.xlua_tointeger(L, 3);
			Action callback = objectTranslator.GetDelegate<Action>(L, 4);
			technologyStore.req_homeTechnologyLevelUp(type, subType, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTechnologyFirstOpen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int treeId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				technologyStore.ReqTechnologyFirstOpen(treeId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int treeId2 = LuaRef.xlua_tointeger(L, 2);
				technologyStore.ReqTechnologyFirstOpen(treeId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.TechnologyStore.ReqTechnologyFirstOpen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncTechnologyTypeInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			SCTechnologyTypeSync data = (SCTechnologyTypeSync)objectTranslator.GetObject(L, 2, typeof(SCTechnologyTypeSync));
			bool value = technologyStore.RspSyncTechnologyTypeInfo(data);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncTechnologyInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			TechnologyTypeList data = (TechnologyTypeList)objectTranslator.GetObject(L, 2, typeof(TechnologyTypeList));
			bool value = technologyStore.RspSyncTechnologyInfo(data);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getTechTypeInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int techType = LuaRef.xlua_tointeger(L, 2);
			TechnologyTypeInfoData techTypeInfo = technologyStore.getTechTypeInfo(techType);
			objectTranslator.Push(L, techTypeInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getTechTypeSubCnt(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techType = LuaRef.xlua_tointeger(L, 2);
			int tabId = LuaRef.xlua_tointeger(L, 3);
			int techTypeSubCnt = technologyStore.getTechTypeSubCnt(techType, tabId);
			LuaRef.xlua_pushinteger(L, techTypeSubCnt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getAllTechnology(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<KeyValuePair<int, TechnologyTypeInfoData>> allTechnology = ((TechnologyStore)objectTranslator.FastGetCSObj(L, 1)).getAllTechnology();
			objectTranslator.Push(L, allTechnology);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_isTechnologyUnlock(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			bool value = technologyStore.isTechnologyUnlock(techTreeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getTechnologyInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			TechnologyData technologyInfo = technologyStore.getTechnologyInfo(techTreeId);
			objectTranslator.Push(L, technologyInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTechnologyNodeStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			TechnologyNodeStatus technologyNodeStatus = technologyStore.GetTechnologyNodeStatus(techTreeId);
			objectTranslator.Push(L, technologyNodeStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurTechnologyLevelById(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			int curTechnologyLevelById = technologyStore.getCurTechnologyLevelById(techTreeId);
			LuaRef.xlua_pushinteger(L, curTechnologyLevelById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurTechnologyMaxLevelById(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			int curTechnologyMaxLevelById = technologyStore.getCurTechnologyMaxLevelById(techTreeId);
			LuaRef.xlua_pushinteger(L, curTechnologyMaxLevelById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurTechnologyFirstOpenById(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			bool curTechnologyFirstOpenById = technologyStore.getCurTechnologyFirstOpenById(techTreeId);
			LuaRef.lua_pushboolean(L, curTechnologyFirstOpenById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getAllCurTechnologyList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> allCurTechnologyList = ((TechnologyStore)objectTranslator.FastGetCSObj(L, 1)).getAllCurTechnologyList();
			objectTranslator.Push(L, allCurTechnologyList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getAllCurTechnologyListByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			List<int> allCurTechnologyListByType = technologyStore.getAllCurTechnologyListByType(type);
			objectTranslator.Push(L, allCurTechnologyListByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getTechnologyTypeRedList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> technologyTypeRedList = ((TechnologyStore)objectTranslator.FastGetCSObj(L, 1)).getTechnologyTypeRedList();
			objectTranslator.Push(L, technologyTypeRedList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTechnologyRedByTreeId(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int treeId = LuaRef.xlua_tointeger(L, 2);
			bool technologyRedByTreeId = technologyStore.GetTechnologyRedByTreeId(treeId);
			LuaRef.lua_pushboolean(L, technologyRedByTreeId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTechnolotyUnlock(IntPtr L)
	{
		try
		{
			bool value = ((TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsTechnolotyUnlock();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTechnologyRed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyStore technologyStore = (TechnologyStore)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = technologyStore.CheckTechnologyRed(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkRedDirtyById(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techTreeId = LuaRef.xlua_tointeger(L, 2);
			technologyStore.MarkRedDirtyById(techTreeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkRedDirtyByType(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int techType = LuaRef.xlua_tointeger(L, 2);
			technologyStore.MarkRedDirtyByType(techType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkRedDirtyAll(IntPtr L)
	{
		try
		{
			((TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarkRedDirtyAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_showPointRewardTip(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int addNum = LuaRef.xlua_tointeger(L, 2);
			technologyStore.showPointRewardTip(addNum);
			return 0;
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
			TechnologyStore store = TechnologyStore.GetStore();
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
			((TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_technologyTreeId2TechnologyId(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int treeId = LuaRef.xlua_tointeger(L, 2);
			int value = technologyStore.technologyTreeId2TechnologyId(treeId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_technologyId2TechnologyTreeId(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			int value = technologyStore.technologyId2TechnologyTreeId(id);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTechnologyTplId(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int treeId = LuaRef.xlua_tointeger(L, 2);
			int level = LuaRef.xlua_tointeger(L, 3);
			int technologyTplId = technologyStore.GetTechnologyTplId(treeId, level);
			LuaRef.xlua_pushinteger(L, technologyTplId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLevel1NodeId(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int treeId = LuaRef.xlua_tointeger(L, 2);
			int level1NodeId = technologyStore.GetLevel1NodeId(treeId);
			LuaRef.xlua_pushinteger(L, level1NodeId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLevel1NodeEnable(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int treeId = LuaRef.xlua_tointeger(L, 2);
			bool value = technologyStore.IsLevel1NodeEnable(treeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsProductUnlockable(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int productId = LuaRef.xlua_tointeger(L, 2);
			bool value = technologyStore.IsProductUnlockable(productId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TechnologyPoint(IntPtr L)
	{
		try
		{
			TechnologyStore technologyStore = (TechnologyStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, technologyStore.TechnologyPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
