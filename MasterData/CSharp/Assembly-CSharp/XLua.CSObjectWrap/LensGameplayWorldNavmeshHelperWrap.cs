using System;
using System.Collections.Generic;
using Lens.Gameplay.World;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldNavmeshHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NavmeshHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 2, 2);
		Utils.RegisterFunc(L, -4, "NeedSetDestination", _m_NeedSetDestination_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalculatePath", _m_CalculatePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopFind", _m_StopFind_xlua_st_);
		Utils.RegisterFunc(L, -4, "VerticalSamplePosition", _m_VerticalSamplePosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SamplePosition", _m_SamplePosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SampleCollisionPosition", _m_SampleCollisionPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "AlignCollisionPosition", _m_AlignCollisionPosition_xlua_st_);
		Utils.RegisterFunc(L, -2, "AStarPathfinding", _g_get_AStarPathfinding);
		Utils.RegisterFunc(L, -2, "AStarDemoUpdate", _g_get_AStarDemoUpdate);
		Utils.RegisterFunc(L, -1, "AStarPathfinding", _s_set_AStarPathfinding);
		Utils.RegisterFunc(L, -1, "AStarDemoUpdate", _s_set_AStarDemoUpdate);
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
				NavmeshHelper o = new NavmeshHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NeedSetDestination_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				float stoppingDis = (float)LuaRef.lua_tonumber(L, 3);
				bool value = NavmeshHelper.NeedSetDestination(val, val2, stoppingDis);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				bool value2 = NavmeshHelper.NeedSetDestination(val3, val4);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.NeedSetDestination!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculatePath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<PathFinder.GraphType>(L, 7))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				Action<List<Vector3>> onPathFound = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind = objectTranslator.GetDelegate<Action>(L, 4);
				float agentRadius = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out PathFinder.GraphType v);
				int value = NavmeshHelper.CalculatePath(val, val2, onPathFound, onPathNotFind, agentRadius, agentWadeDepth, v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				Action<List<Vector3>> onPathFound2 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind2 = objectTranslator.GetDelegate<Action>(L, 4);
				float agentRadius2 = (float)LuaRef.lua_tonumber(L, 5);
				float agentWadeDepth2 = (float)LuaRef.lua_tonumber(L, 6);
				int value2 = NavmeshHelper.CalculatePath(val3, val4, onPathFound2, onPathNotFind2, agentRadius2, agentWadeDepth2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val5);
				objectTranslator.Get(L, 2, out Vector3 val6);
				Action<List<Vector3>> onPathFound3 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind3 = objectTranslator.GetDelegate<Action>(L, 4);
				float agentRadius3 = (float)LuaRef.lua_tonumber(L, 5);
				int value3 = NavmeshHelper.CalculatePath(val5, val6, onPathFound3, onPathNotFind3, agentRadius3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val7);
				objectTranslator.Get(L, 2, out Vector3 val8);
				Action<List<Vector3>> onPathFound4 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				Action onPathNotFind4 = objectTranslator.GetDelegate<Action>(L, 4);
				int value4 = NavmeshHelper.CalculatePath(val7, val8, onPathFound4, onPathNotFind4);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action<List<Vector3>>>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val9);
				objectTranslator.Get(L, 2, out Vector3 val10);
				Action<List<Vector3>> onPathFound5 = objectTranslator.GetDelegate<Action<List<Vector3>>>(L, 3);
				int value5 = NavmeshHelper.CalculatePath(val9, val10, onPathFound5);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.CalculatePath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFind_xlua_st_(IntPtr L)
	{
		try
		{
			NavmeshHelper.StopFind(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_VerticalSamplePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				int areaMask = LuaRef.xlua_tointeger(L, 2);
				int calCount = LuaRef.xlua_tointeger(L, 3);
				float radius = (float)LuaRef.lua_tonumber(L, 4);
				bool value = NavmeshHelper.VerticalSamplePosition(val, out var hitPosition, areaMask, calCount, radius);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, hitPosition);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				int areaMask2 = LuaRef.xlua_tointeger(L, 2);
				int calCount2 = LuaRef.xlua_tointeger(L, 3);
				bool value2 = NavmeshHelper.VerticalSamplePosition(val2, out var hitPosition2, areaMask2, calCount2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, hitPosition2);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				int areaMask3 = LuaRef.xlua_tointeger(L, 2);
				bool value3 = NavmeshHelper.VerticalSamplePosition(val3, out var hitPosition3, areaMask3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, hitPosition3);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				bool value4 = NavmeshHelper.VerticalSamplePosition(val4, out var hitPosition4);
				LuaRef.lua_pushboolean(L, value4);
				objectTranslator.PushUnityEngineVector3(L, hitPosition4);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.VerticalSamplePosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SamplePosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float maxDis = (float)LuaRef.lua_tonumber(L, 2);
				int areaMask = LuaRef.xlua_tointeger(L, 3);
				bool value = NavmeshHelper.SamplePosition(val, out var nearest, maxDis, areaMask);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, nearest);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float maxDis2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = NavmeshHelper.SamplePosition(val2, out var nearest2, maxDis2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, nearest2);
				return 2;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				bool value3 = NavmeshHelper.SamplePosition(val3, out var nearest3);
				LuaRef.lua_pushboolean(L, value3);
				objectTranslator.PushUnityEngineVector3(L, nearest3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.SamplePosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SampleCollisionPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				float maxDis = (float)LuaRef.lua_tonumber(L, 2);
				int mask = LuaRef.xlua_tointeger(L, 3);
				bool value = NavmeshHelper.SampleCollisionPosition(val, out var hit, maxDis, mask);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, hit);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				float maxDis2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = NavmeshHelper.SampleCollisionPosition(val2, out var hit2, maxDis2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, hit2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.SampleCollisionPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AlignCollisionPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				int mask = LuaRef.xlua_tointeger(L, 2);
				Vector3 val2 = NavmeshHelper.AlignCollisionPosition(val, mask);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				Vector3 val4 = NavmeshHelper.AlignCollisionPosition(val3);
				objectTranslator.PushUnityEngineVector3(L, val4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.NavmeshHelper.AlignCollisionPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AStarPathfinding(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NavmeshHelper.AStarPathfinding);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AStarDemoUpdate(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NavmeshHelper.AStarDemoUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AStarPathfinding(IntPtr L)
	{
		try
		{
			NavmeshHelper.AStarPathfinding = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AStarDemoUpdate(IntPtr L)
	{
		try
		{
			NavmeshHelper.AStarDemoUpdate = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
