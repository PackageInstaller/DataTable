using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldToolsBattleEnemyInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleEnemyInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 6, 6);
		Utils.RegisterFunc(L, -2, "camp", _g_get_camp);
		Utils.RegisterFunc(L, -2, "groupId", _g_get_groupId);
		Utils.RegisterFunc(L, -2, "isBlueActive", _g_get_isBlueActive);
		Utils.RegisterFunc(L, -2, "unitGroupId", _g_get_unitGroupId);
		Utils.RegisterFunc(L, -2, "position", _g_get_position);
		Utils.RegisterFunc(L, -2, "angle", _g_get_angle);
		Utils.RegisterFunc(L, -1, "camp", _s_set_camp);
		Utils.RegisterFunc(L, -1, "groupId", _s_set_groupId);
		Utils.RegisterFunc(L, -1, "isBlueActive", _s_set_isBlueActive);
		Utils.RegisterFunc(L, -1, "unitGroupId", _s_set_unitGroupId);
		Utils.RegisterFunc(L, -1, "position", _s_set_position);
		Utils.RegisterFunc(L, -1, "angle", _s_set_angle);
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
				BattleEnemyInfo o = new BattleEnemyInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.Tools.BattleEnemyInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_camp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleEnemyInfo.camp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groupId(IntPtr L)
	{
		try
		{
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleEnemyInfo.groupId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isBlueActive(IntPtr L)
	{
		try
		{
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleEnemyInfo.isBlueActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitGroupId(IntPtr L)
	{
		try
		{
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleEnemyInfo.unitGroupId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, battleEnemyInfo.position);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_angle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, battleEnemyInfo.angle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_camp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECampType v);
			battleEnemyInfo.camp = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groupId(IntPtr L)
	{
		try
		{
			((BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groupId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isBlueActive(IntPtr L)
	{
		try
		{
			((BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isBlueActive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_unitGroupId(IntPtr L)
	{
		try
		{
			((BattleEnemyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).unitGroupId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			battleEnemyInfo.position = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_angle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleEnemyInfo battleEnemyInfo = (BattleEnemyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			battleEnemyInfo.angle = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
