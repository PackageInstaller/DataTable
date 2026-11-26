using System;
using UnityEngine;
using UnityEngine.AI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineAINavMeshPathWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NavMeshPath);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 2, 0);
		Utils.RegisterFunc(L, -3, "GetCornersNonAlloc", _m_GetCornersNonAlloc);
		Utils.RegisterFunc(L, -3, "ClearCorners", _m_ClearCorners);
		Utils.RegisterFunc(L, -2, "corners", _g_get_corners);
		Utils.RegisterFunc(L, -2, "status", _g_get_status);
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
				NavMeshPath o = new NavMeshPath();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.AI.NavMeshPath constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCornersNonAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshPath navMeshPath = (NavMeshPath)objectTranslator.FastGetCSObj(L, 1);
			Vector3[] results = (Vector3[])objectTranslator.GetObject(L, 2, typeof(Vector3[]));
			int cornersNonAlloc = navMeshPath.GetCornersNonAlloc(results);
			LuaRef.xlua_pushinteger(L, cornersNonAlloc);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCorners(IntPtr L)
	{
		try
		{
			((NavMeshPath)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCorners();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_corners(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshPath navMeshPath = (NavMeshPath)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshPath.corners);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NavMeshPath navMeshPath = (NavMeshPath)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, navMeshPath.status);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
