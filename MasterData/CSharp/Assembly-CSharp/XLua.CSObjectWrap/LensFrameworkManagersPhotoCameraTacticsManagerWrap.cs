using System;
using Lens.Framework.Managers;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersPhotoCameraTacticsManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PhotoCameraTacticsManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 1, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnSwitchEnter", _m_OnSwitchEnter);
		Utils.RegisterFunc(L, -3, "OnExitCleanup", _m_OnExitCleanup);
		Utils.RegisterFunc(L, -3, "RefreshRotation", _m_RefreshRotation);
		Utils.RegisterFunc(L, -3, "ResetDistanceLimit", _m_ResetDistanceLimit);
		Utils.RegisterFunc(L, -3, "RefreshFixedFollow", _m_RefreshFixedFollow);
		Utils.RegisterFunc(L, -3, "CheckRideState", _m_CheckRideState);
		Utils.RegisterFunc(L, -3, "OnEnterIdle", _m_OnEnterIdle);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -2, "FixedFollow", _g_get_FixedFollow);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "CAMERA_PREFAB_PATH", "Program/Camera/pre_photoCamera.prefab");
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
				PhotoCameraTacticsManager o = new PhotoCameraTacticsManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.PhotoCameraTacticsManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoCameraTacticsManager photoCameraTacticsManager = (PhotoCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				GameObject cameraPrefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v);
				bool isAutoDispose = LuaRef.lua_toboolean(L, 5);
				bool isSetParent = LuaRef.lua_toboolean(L, 6);
				photoCameraTacticsManager.Initialize(cameraPrefab, parent, v, isAutoDispose, isSetParent);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				GameObject cameraPrefab2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v2);
				bool isAutoDispose2 = LuaRef.lua_toboolean(L, 5);
				photoCameraTacticsManager.Initialize(cameraPrefab2, parent2, v2, isAutoDispose2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.PhotoCameraTacticsManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchEnter(IntPtr L)
	{
		try
		{
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchEnter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitCleanup(IntPtr L)
	{
		try
		{
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitCleanup();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshRotation(IntPtr L)
	{
		try
		{
			PhotoCameraTacticsManager photoCameraTacticsManager = (PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float angle = (float)LuaRef.lua_tonumber(L, 2);
				bool isAbsolute = LuaRef.lua_toboolean(L, 3);
				photoCameraTacticsManager.RefreshRotation(angle, isAbsolute);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float angle2 = (float)LuaRef.lua_tonumber(L, 2);
				photoCameraTacticsManager.RefreshRotation(angle2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.PhotoCameraTacticsManager.RefreshRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDistanceLimit(IntPtr L)
	{
		try
		{
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDistanceLimit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshFixedFollow(IntPtr L)
	{
		try
		{
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshFixedFollow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRideState(IntPtr L)
	{
		try
		{
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckRideState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterIdle(IntPtr L)
	{
		try
		{
			PhotoCameraTacticsManager photoCameraTacticsManager = (PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int stateType = LuaRef.xlua_tointeger(L, 2);
			photoCameraTacticsManager.OnEnterIdle(stateType);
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
			((PhotoCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FixedFollow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoCameraTacticsManager photoCameraTacticsManager = (PhotoCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoCameraTacticsManager.FixedFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
