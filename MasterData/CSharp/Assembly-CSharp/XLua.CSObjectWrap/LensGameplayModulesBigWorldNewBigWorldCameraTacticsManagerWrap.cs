using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldNewBigWorldCameraTacticsManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NewBigWorldCameraTacticsManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 4, 1);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnEnterBattle", _m_OnEnterBattle);
		Utils.RegisterFunc(L, -3, "OnExitBattle", _m_OnExitBattle);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "OnSwitchExitFinish", _m_OnSwitchExitFinish);
		Utils.RegisterFunc(L, -3, "OnSwitchEnter", _m_OnSwitchEnter);
		Utils.RegisterFunc(L, -3, "OnSwitchExit", _m_OnSwitchExit);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "RotateCam", _m_RotateCam);
		Utils.RegisterFunc(L, -3, "ChangeWorldCameraParams", _m_ChangeWorldCameraParams);
		Utils.RegisterFunc(L, -3, "ResetWorldCameraParams", _m_ResetWorldCameraParams);
		Utils.RegisterFunc(L, -3, "ResetCameraDirectionToCharacterOrientation", _m_ResetCameraDirectionToCharacterOrientation);
		Utils.RegisterFunc(L, -3, "OnSetFixFollowCameraOffset", _m_OnSetFixFollowCameraOffset);
		Utils.RegisterFunc(L, -2, "battleCameraMiniDistance", _g_get_battleCameraMiniDistance);
		Utils.RegisterFunc(L, -2, "battleCameraMaxDistance", _g_get_battleCameraMaxDistance);
		Utils.RegisterFunc(L, -2, "fixFollow", _g_get_fixFollow);
		Utils.RegisterFunc(L, -2, "currentconfig", _g_get_currentconfig);
		Utils.RegisterFunc(L, -1, "currentconfig", _s_set_currentconfig);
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
				NewBigWorldCameraTacticsManager o = new NewBigWorldCameraTacticsManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NewBigWorldCameraTacticsManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				GameObject cameraPrefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v);
				bool isAutoDispose = LuaRef.lua_toboolean(L, 5);
				bool isSetParent = LuaRef.lua_toboolean(L, 6);
				newBigWorldCameraTacticsManager.Initialize(cameraPrefab, parent, v, isAutoDispose, isSetParent);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<ECameraType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				GameObject cameraPrefab2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject parent2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				objectTranslator.Get(L, 4, out ECameraType v2);
				bool isAutoDispose2 = LuaRef.lua_toboolean(L, 5);
				newBigWorldCameraTacticsManager.Initialize(cameraPrefab2, parent2, v2, isAutoDispose2, isSetParent: false);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NewBigWorldCameraTacticsManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterBattle(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitBattle(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchExitFinish(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchExitFinish();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchEnter(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchEnter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchExit(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSwitchExit();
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
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RotateCam(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RotateCam();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeWorldCameraParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<EWorldCameraType>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out EWorldCameraType v);
				string path = Lua.lua_tostring(L, 3);
				int priority = LuaRef.xlua_tointeger(L, 4);
				float minDistance = (float)LuaRef.lua_tonumber(L, 5);
				float maxDistance = (float)LuaRef.lua_tonumber(L, 6);
				int value = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(v, path, priority, minDistance, maxDistance);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<EWorldCameraType>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out EWorldCameraType v2);
				string path2 = Lua.lua_tostring(L, 3);
				int priority2 = LuaRef.xlua_tointeger(L, 4);
				float minDistance2 = (float)LuaRef.lua_tonumber(L, 5);
				int value2 = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(v2, path2, priority2, minDistance2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EWorldCameraType>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EWorldCameraType v3);
				string path3 = Lua.lua_tostring(L, 3);
				int priority3 = LuaRef.xlua_tointeger(L, 4);
				int value3 = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(v3, path3, priority3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NewBigWorldCameraTacticsManager.ChangeWorldCameraParams!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetWorldCameraParams(IntPtr L)
	{
		try
		{
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int removeIndex = LuaRef.xlua_tointeger(L, 2);
			newBigWorldCameraTacticsManager.ResetWorldCameraParams(removeIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCameraDirectionToCharacterOrientation(IntPtr L)
	{
		try
		{
			((NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetCameraDirectionToCharacterOrientation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetFixFollowCameraOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			newBigWorldCameraTacticsManager.OnSetFixFollowCameraOffset(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleCameraMiniDistance(IntPtr L)
	{
		try
		{
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newBigWorldCameraTacticsManager.battleCameraMiniDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleCameraMaxDistance(IntPtr L)
	{
		try
		{
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, newBigWorldCameraTacticsManager.battleCameraMaxDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixFollow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newBigWorldCameraTacticsManager.fixFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentconfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, newBigWorldCameraTacticsManager.currentconfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentconfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = (NewBigWorldCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CameraStateConfig v);
			newBigWorldCameraTacticsManager.currentconfig = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
