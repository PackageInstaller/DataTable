using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurPlayableUnitManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayableUnitManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 3, 0);
		Utils.RegisterFunc(L, -3, "IsAnyPlayableRunning", _m_IsAnyPlayableRunning);
		Utils.RegisterFunc(L, -3, "IsPlayableRunning", _m_IsPlayableRunning);
		Utils.RegisterFunc(L, -3, "TryStartPlayable", _m_TryStartPlayable);
		Utils.RegisterFunc(L, -3, "TryStopPlayable", _m_TryStopPlayable);
		Utils.RegisterFunc(L, -3, "ClearAllPlayables", _m_ClearAllPlayables);
		Utils.RegisterFunc(L, -3, "IsPlayableAllowFly", _m_IsPlayableAllowFly);
		Utils.RegisterFunc(L, -3, "IsPlayableAllowMount", _m_IsPlayableAllowMount);
		Utils.RegisterFunc(L, -3, "GetUnit", _m_GetUnit);
		Utils.RegisterFunc(L, -3, "HasUnit", _m_HasUnit);
		Utils.RegisterFunc(L, -3, "CreateUnit", _m_CreateUnit);
		Utils.RegisterFunc(L, -3, "DestroyUnit", _m_DestroyUnit);
		Utils.RegisterFunc(L, -3, "GetPlayableFinishScore", _m_GetPlayableFinishScore);
		Utils.RegisterFunc(L, -2, "PlayableUnits", _g_get_PlayableUnits);
		Utils.RegisterFunc(L, -2, "RunningPlayableUnits", _g_get_RunningPlayableUnits);
		Utils.RegisterFunc(L, -2, "runningPlayableIds", _g_get_runningPlayableIds);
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
				PlayableUnitManager o = new PlayableUnitManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnitManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAnyPlayableRunning(IntPtr L)
	{
		try
		{
			bool value = ((PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAnyPlayableRunning();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPlayableRunning(IntPtr L)
	{
		try
		{
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playableId = LuaRef.xlua_tointeger(L, 2);
			bool value = playableUnitManager.IsPlayableRunning(playableId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryStartPlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			PlayableUnit unit = (PlayableUnit)objectTranslator.GetObject(L, 2, typeof(PlayableUnit));
			bool value = playableUnitManager.TryStartPlayable(unit);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryStopPlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			PlayableUnit unit = (PlayableUnit)objectTranslator.GetObject(L, 2, typeof(PlayableUnit));
			bool value = playableUnitManager.TryStopPlayable(unit);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllPlayables(IntPtr L)
	{
		try
		{
			((PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllPlayables();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPlayableAllowFly(IntPtr L)
	{
		try
		{
			bool value = ((PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlayableAllowFly();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPlayableAllowMount(IntPtr L)
	{
		try
		{
			bool value = ((PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlayableAllowMount();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			PlayableUnit unit = playableUnitManager.GetUnit(id);
			objectTranslator.Push(L, unit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasUnit(IntPtr L)
	{
		try
		{
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = playableUnitManager.HasUnit(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EPlayableCreateReason>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out EPlayableCreateReason v);
				int worldMapId = LuaRef.xlua_tointeger(L, 5);
				bool isDisableNodeAoiMode = LuaRef.lua_toboolean(L, 6);
				PlayableUnit o = playableUnitManager.CreateUnit(id, val, v, worldMapId, isDisableNodeAoiMode);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EPlayableCreateReason>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val2);
				objectTranslator.Get(L, 4, out EPlayableCreateReason v2);
				int worldMapId2 = LuaRef.xlua_tointeger(L, 5);
				PlayableUnit o2 = playableUnitManager.CreateUnit(id2, val2, v2, worldMapId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EPlayableCreateReason>(L, 4))
			{
				int id3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out EPlayableCreateReason v3);
				PlayableUnit o3 = playableUnitManager.CreateUnit(id3, val3, v3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				int id4 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val4);
				PlayableUnit o4 = playableUnitManager.CreateUnit(id4, val4);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id5 = LuaRef.xlua_tointeger(L, 2);
				PlayableUnit o5 = playableUnitManager.CreateUnit(id5);
				objectTranslator.Push(L, o5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnitManager.CreateUnit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			PlayableUnit unit = (PlayableUnit)objectTranslator.GetObject(L, 2, typeof(PlayableUnit));
			playableUnitManager.DestroyUnit(unit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayableFinishScore(IntPtr L)
	{
		try
		{
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playId = LuaRef.xlua_tointeger(L, 2);
			uint playableFinishScore = playableUnitManager.GetPlayableFinishScore(playId);
			LuaRef.xlua_pushuint(L, playableFinishScore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayableUnits(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnitManager.PlayableUnits);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RunningPlayableUnits(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, playableUnitManager.RunningPlayableUnits);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runningPlayableIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnitManager playableUnitManager = (PlayableUnitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnitManager.runningPlayableIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
