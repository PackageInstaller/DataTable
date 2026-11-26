using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurAreaManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AreaManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 2, 2);
		Utils.RegisterFunc(L, -3, "GetAreaId", _m_GetAreaId);
		Utils.RegisterFunc(L, -3, "GetMapAreaId", _m_GetMapAreaId);
		Utils.RegisterFunc(L, -3, "BMapAreaIdValid", _m_BMapAreaIdValid);
		Utils.RegisterFunc(L, -3, "GetMapSceneId", _m_GetMapSceneId);
		Utils.RegisterFunc(L, -3, "RspSwicthScene", _m_RspSwicthScene);
		Utils.RegisterFunc(L, -3, "RefreshArea", _m_RefreshArea);
		Utils.RegisterFunc(L, -3, "UpdateSelfMark", _m_UpdateSelfMark);
		Utils.RegisterFunc(L, -3, "QueryAreaId", _m_QueryAreaId);
		Utils.RegisterFunc(L, -3, "QueryMapAreaId", _m_QueryMapAreaId);
		Utils.RegisterFunc(L, -3, "CreateWorldAreaUnit", _m_CreateWorldAreaUnit);
		Utils.RegisterFunc(L, -3, "AddAreaCheck", _m_AddAreaCheck);
		Utils.RegisterFunc(L, -3, "AddDynamicAreaCheck", _m_AddDynamicAreaCheck);
		Utils.RegisterFunc(L, -3, "TryGetAreaCb", _m_TryGetAreaCb);
		Utils.RegisterFunc(L, -3, "RemoveAreaCheck", _m_RemoveAreaCheck);
		Utils.RegisterFunc(L, -3, "TryGetAreaCheckInfo", _m_TryGetAreaCheckInfo);
		Utils.RegisterFunc(L, -3, "UpdateAreaInOut_thread", _m_UpdateAreaInOut_thread);
		Utils.RegisterFunc(L, -3, "RegisterAreaUint", _m_RegisterAreaUint);
		Utils.RegisterFunc(L, -3, "UnregisterAreaUint", _m_UnregisterAreaUint);
		Utils.RegisterFunc(L, -3, "CheckPassGamePlayTagCheck", _m_CheckPassGamePlayTagCheck);
		Utils.RegisterFunc(L, -3, "CheckUnitIsVaildByUid", _m_CheckUnitIsVaildByUid);
		Utils.RegisterFunc(L, -3, "NeedResetAllCheckUnit", _m_NeedResetAllCheckUnit);
		Utils.RegisterFunc(L, -2, "commonPlayerChange", _g_get_commonPlayerChange);
		Utils.RegisterFunc(L, -2, "DebugSwitch", _g_get_DebugSwitch);
		Utils.RegisterFunc(L, -1, "commonPlayerChange", _s_set_commonPlayerChange);
		Utils.RegisterFunc(L, -1, "DebugSwitch", _s_set_DebugSwitch);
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
				AreaManager o = new AreaManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AreaManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAreaId(IntPtr L)
	{
		try
		{
			int areaId = ((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAreaId();
			LuaRef.xlua_pushinteger(L, areaId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapAreaId(IntPtr L)
	{
		try
		{
			int mapAreaId = ((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMapAreaId();
			LuaRef.xlua_pushinteger(L, mapAreaId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BMapAreaIdValid(IntPtr L)
	{
		try
		{
			bool value = ((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BMapAreaIdValid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMapSceneId(IntPtr L)
	{
		try
		{
			int mapSceneId = ((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMapSceneId();
			LuaRef.xlua_pushinteger(L, mapSceneId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSwicthScene(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mapId = LuaRef.xlua_tointeger(L, 2);
			areaManager.RspSwicthScene(mapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			areaManager.RefreshArea(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateSelfMark(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mapAreaId = LuaRef.xlua_tointeger(L, 2);
			areaManager.UpdateSelfMark(mapAreaId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryAreaId(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
			{
				int value2 = areaManager.QueryAreaId();
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			case 4:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
				{
					float x = (float)LuaRef.lua_tonumber(L, 2);
					float y = (float)LuaRef.lua_tonumber(L, 3);
					float z = (float)LuaRef.lua_tonumber(L, 4);
					int value = areaManager.QueryAreaId(x, y, z);
					LuaRef.xlua_pushinteger(L, value);
					return 1;
				}
				break;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				float x2 = (float)LuaRef.lua_tonumber(L, 3);
				float y2 = (float)LuaRef.lua_tonumber(L, 4);
				float z2 = (float)LuaRef.lua_tonumber(L, 5);
				int value3 = areaManager.QueryAreaId(sceneId, x2, y2, z2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AreaManager.QueryAreaId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryMapAreaId(IntPtr L)
	{
		try
		{
			int value = ((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).QueryMapAreaId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldAreaUnit(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int cfgId = LuaRef.xlua_tointeger(L, 2);
			areaManager.CreateWorldAreaUnit(cfgId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAreaCheck(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 3) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 4) && objectTranslator.Assignable<Action<List<IAreaUint>>>(L, 5))
			{
				int cfgId = LuaRef.xlua_tointeger(L, 2);
				Action<IAreaUint, bool> incall = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 3);
				Action<IAreaUint, bool> outcall = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 4);
				Action<List<IAreaUint>> allEntityscb = objectTranslator.GetDelegate<Action<List<IAreaUint>>>(L, 5);
				bool value = areaManager.AddAreaCheck(cfgId, out var uid, incall, outcall, allEntityscb);
				LuaRef.lua_pushboolean(L, value);
				LuaRef.xlua_pushuint(L, uid);
				return 2;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 3) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 4))
			{
				int cfgId2 = LuaRef.xlua_tointeger(L, 2);
				Action<IAreaUint, bool> incall2 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 3);
				Action<IAreaUint, bool> outcall2 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 4);
				bool value2 = areaManager.AddAreaCheck(cfgId2, out var uid2, incall2, outcall2);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.xlua_pushuint(L, uid2);
				return 2;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 3))
			{
				int cfgId3 = LuaRef.xlua_tointeger(L, 2);
				Action<IAreaUint, bool> incall3 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 3);
				bool value3 = areaManager.AddAreaCheck(cfgId3, out var uid3, incall3);
				LuaRef.lua_pushboolean(L, value3);
				LuaRef.xlua_pushuint(L, uid3);
				return 2;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int cfgId4 = LuaRef.xlua_tointeger(L, 2);
				bool value4 = areaManager.AddAreaCheck(cfgId4, out var uid4);
				LuaRef.lua_pushboolean(L, value4);
				LuaRef.xlua_pushuint(L, uid4);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AreaManager.AddAreaCheck!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDynamicAreaCheck(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IDynamicAreaUpdatePos>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 5) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 6) && objectTranslator.Assignable<Action<List<IAreaUint>>>(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8))
			{
				int cfgId = LuaRef.xlua_tointeger(L, 2);
				IDynamicAreaUpdatePos updatePos = (IDynamicAreaUpdatePos)objectTranslator.GetObject(L, 3, typeof(IDynamicAreaUpdatePos));
				objectTranslator.Get(L, 4, out Vector3 val);
				Action<IAreaUint, bool> incall = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 5);
				Action<IAreaUint, bool> outcall = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 6);
				Action<List<IAreaUint>> allEntityscb = objectTranslator.GetDelegate<Action<List<IAreaUint>>>(L, 7);
				int overrideTriggerActionId = LuaRef.xlua_tointeger(L, 8);
				bool value = areaManager.AddDynamicAreaCheck(cfgId, updatePos, val, out var uid, incall, outcall, allEntityscb, overrideTriggerActionId);
				LuaRef.lua_pushboolean(L, value);
				LuaRef.xlua_pushuint(L, uid);
				return 2;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IDynamicAreaUpdatePos>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 5) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 6) && objectTranslator.Assignable<Action<List<IAreaUint>>>(L, 7))
			{
				int cfgId2 = LuaRef.xlua_tointeger(L, 2);
				IDynamicAreaUpdatePos updatePos2 = (IDynamicAreaUpdatePos)objectTranslator.GetObject(L, 3, typeof(IDynamicAreaUpdatePos));
				objectTranslator.Get(L, 4, out Vector3 val2);
				Action<IAreaUint, bool> incall2 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 5);
				Action<IAreaUint, bool> outcall2 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 6);
				Action<List<IAreaUint>> allEntityscb2 = objectTranslator.GetDelegate<Action<List<IAreaUint>>>(L, 7);
				bool value2 = areaManager.AddDynamicAreaCheck(cfgId2, updatePos2, val2, out var uid2, incall2, outcall2, allEntityscb2);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.xlua_pushuint(L, uid2);
				return 2;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IDynamicAreaUpdatePos>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 5) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 6))
			{
				int cfgId3 = LuaRef.xlua_tointeger(L, 2);
				IDynamicAreaUpdatePos updatePos3 = (IDynamicAreaUpdatePos)objectTranslator.GetObject(L, 3, typeof(IDynamicAreaUpdatePos));
				objectTranslator.Get(L, 4, out Vector3 val3);
				Action<IAreaUint, bool> incall3 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 5);
				Action<IAreaUint, bool> outcall3 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 6);
				bool value3 = areaManager.AddDynamicAreaCheck(cfgId3, updatePos3, val3, out var uid3, incall3, outcall3);
				LuaRef.lua_pushboolean(L, value3);
				LuaRef.xlua_pushuint(L, uid3);
				return 2;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IDynamicAreaUpdatePos>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Action<IAreaUint, bool>>(L, 5))
			{
				int cfgId4 = LuaRef.xlua_tointeger(L, 2);
				IDynamicAreaUpdatePos updatePos4 = (IDynamicAreaUpdatePos)objectTranslator.GetObject(L, 3, typeof(IDynamicAreaUpdatePos));
				objectTranslator.Get(L, 4, out Vector3 val4);
				Action<IAreaUint, bool> incall4 = objectTranslator.GetDelegate<Action<IAreaUint, bool>>(L, 5);
				bool value4 = areaManager.AddDynamicAreaCheck(cfgId4, updatePos4, val4, out var uid4, incall4);
				LuaRef.lua_pushboolean(L, value4);
				LuaRef.xlua_pushuint(L, uid4);
				return 2;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IDynamicAreaUpdatePos>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				int cfgId5 = LuaRef.xlua_tointeger(L, 2);
				IDynamicAreaUpdatePos updatePos5 = (IDynamicAreaUpdatePos)objectTranslator.GetObject(L, 3, typeof(IDynamicAreaUpdatePos));
				objectTranslator.Get(L, 4, out Vector3 val5);
				bool value5 = areaManager.AddDynamicAreaCheck(cfgId5, updatePos5, val5, out var uid5);
				LuaRef.lua_pushboolean(L, value5);
				LuaRef.xlua_pushuint(L, uid5);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AreaManager.AddDynamicAreaCheck!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetAreaCb(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			bool value = areaManager.TryGetAreaCb(uid, out var cb);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, cb);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAreaCheck(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			areaManager.RemoveAreaCheck(uid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetAreaCheckInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			bool value = areaManager.TryGetAreaCheckInfo(uid, out var info);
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
	private static int _m_UpdateAreaInOut_thread(IntPtr L)
	{
		try
		{
			((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateAreaInOut_thread();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterAreaUint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			IAreaUint unit = (IAreaUint)objectTranslator.GetObject(L, 2, typeof(IAreaUint));
			areaManager.RegisterAreaUint(unit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterAreaUint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IAreaUint>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				IAreaUint unit = (IAreaUint)objectTranslator.GetObject(L, 2, typeof(IAreaUint));
				bool isNullDel = LuaRef.lua_toboolean(L, 3);
				areaManager.UnregisterAreaUint(unit, isNullDel);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IAreaUint>(L, 2))
			{
				IAreaUint unit2 = (IAreaUint)objectTranslator.GetObject(L, 2, typeof(IAreaUint));
				areaManager.UnregisterAreaUint(unit2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AreaManager.UnregisterAreaUint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPassGamePlayTagCheck(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			string tag = Lua.lua_tostring(L, 3);
			bool value = areaManager.CheckPassGamePlayTagCheck(uid, tag);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckUnitIsVaildByUid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			uint unitUid = LuaRef.xlua_touint(L, 2);
			bool value = areaManager.CheckUnitIsVaildByUid(unitUid, out var iAreaUnit);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushAny(L, iAreaUnit);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NeedResetAllCheckUnit(IntPtr L)
	{
		try
		{
			((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NeedResetAllCheckUnit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_commonPlayerChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AreaManager areaManager = (AreaManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, areaManager.commonPlayerChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DebugSwitch(IntPtr L)
	{
		try
		{
			AreaManager areaManager = (AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, areaManager.DebugSwitch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_commonPlayerChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AreaManager)objectTranslator.FastGetCSObj(L, 1)).commonPlayerChange = (List<IAreaUint>)objectTranslator.GetObject(L, 2, typeof(List<IAreaUint>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DebugSwitch(IntPtr L)
	{
		try
		{
			((AreaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DebugSwitch = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
