using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldKiBoFieldDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KiBoFieldData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 10, 9);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "SetKiBoNpcEntityId", _m_SetKiBoNpcEntityId);
		Utils.RegisterFunc(L, -3, "GetKiBoBattleMode", _m_GetKiBoBattleMode);
		Utils.RegisterFunc(L, -3, "GetKiBoSummonCount", _m_GetKiBoSummonCount);
		Utils.RegisterFunc(L, -3, "SetFieldState", _m_SetFieldState);
		Utils.RegisterFunc(L, -3, "GetFieldState", _m_GetFieldState);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "GetFsmPath", _m_GetFsmPath);
		Utils.RegisterFunc(L, -2, "AOIVisibleRange", _g_get_AOIVisibleRange);
		Utils.RegisterFunc(L, -2, "AOIEnemyInvisibleDist", _g_get_AOIEnemyInvisibleDist);
		Utils.RegisterFunc(L, -2, "battleFieldState", _g_get_battleFieldState);
		Utils.RegisterFunc(L, -2, "createKiBoFieldData", _g_get_createKiBoFieldData);
		Utils.RegisterFunc(L, -2, "OnKiBoSummonHandler", _g_get_OnKiBoSummonHandler);
		Utils.RegisterFunc(L, -2, "bluePlayer", _g_get_bluePlayer);
		Utils.RegisterFunc(L, -2, "redPlayer", _g_get_redPlayer);
		Utils.RegisterFunc(L, -2, "redBaseTower", _g_get_redBaseTower);
		Utils.RegisterFunc(L, -2, "blueBaseTower", _g_get_blueBaseTower);
		Utils.RegisterFunc(L, -2, "kiBoPveProperty", _g_get_kiBoPveProperty);
		Utils.RegisterFunc(L, -1, "AOIVisibleRange", _s_set_AOIVisibleRange);
		Utils.RegisterFunc(L, -1, "AOIEnemyInvisibleDist", _s_set_AOIEnemyInvisibleDist);
		Utils.RegisterFunc(L, -1, "createKiBoFieldData", _s_set_createKiBoFieldData);
		Utils.RegisterFunc(L, -1, "OnKiBoSummonHandler", _s_set_OnKiBoSummonHandler);
		Utils.RegisterFunc(L, -1, "bluePlayer", _s_set_bluePlayer);
		Utils.RegisterFunc(L, -1, "redPlayer", _s_set_redPlayer);
		Utils.RegisterFunc(L, -1, "redBaseTower", _s_set_redBaseTower);
		Utils.RegisterFunc(L, -1, "blueBaseTower", _s_set_blueBaseTower);
		Utils.RegisterFunc(L, -1, "kiBoPveProperty", _s_set_kiBoPveProperty);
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
				KiBoFieldData o = new KiBoFieldData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.KiBoFieldData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			KiBoFieldData kiBoFieldData = (KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			kiBoFieldData.Init(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetKiBoNpcEntityId(IntPtr L)
	{
		try
		{
			KiBoFieldData kiBoFieldData = (KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int kiBoNpcEntityId = LuaRef.xlua_tointeger(L, 2);
			kiBoFieldData.SetKiBoNpcEntityId(kiBoNpcEntityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoBattleMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager.KiBoBattleMode kiBoBattleMode = ((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).GetKiBoBattleMode();
			objectTranslator.Push(L, kiBoBattleMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoSummonCount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECampType v);
			int count = LuaRef.xlua_tointeger(L, 3);
			int kiboConfigId = LuaRef.xlua_tointeger(L, 4);
			bool kiBoSummonCount = kiBoFieldData.GetKiBoSummonCount(v, count, kiboConfigId, out var outTime);
			LuaRef.lua_pushboolean(L, kiBoSummonCount);
			LuaRef.lua_pushnumber(L, outTime);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFieldState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EBattleFieldState v);
			kiBoFieldData.SetFieldState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFieldState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EBattleFieldState fieldState = ((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).GetFieldState();
			objectTranslator.Push(L, fieldState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFsmPath(IntPtr L)
	{
		try
		{
			string fsmPath = ((KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFsmPath();
			Lua.lua_pushstring(L, fsmPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIVisibleRange(IntPtr L)
	{
		try
		{
			KiBoFieldData kiBoFieldData = (KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, kiBoFieldData.AOIVisibleRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIEnemyInvisibleDist(IntPtr L)
	{
		try
		{
			KiBoFieldData kiBoFieldData = (KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, kiBoFieldData.AOIEnemyInvisibleDist);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleFieldState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.battleFieldState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_createKiBoFieldData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.createKiBoFieldData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnKiBoSummonHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.OnKiBoSummonHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bluePlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.bluePlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.redPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redBaseTower(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.redBaseTower);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blueBaseTower(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.blueBaseTower);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoPveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoFieldData.kiBoPveProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIVisibleRange(IntPtr L)
	{
		try
		{
			((KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOIVisibleRange = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIEnemyInvisibleDist(IntPtr L)
	{
		try
		{
			((KiBoFieldData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOIEnemyInvisibleDist = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_createKiBoFieldData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoFieldData kiBoFieldData = (KiBoFieldData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityManager.CreateKiBoFieldData v);
			kiBoFieldData.createKiBoFieldData = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnKiBoSummonHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).OnKiBoSummonHandler = (EventListHandler<KiBoSummonRecoder>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<KiBoSummonRecoder>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bluePlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).bluePlayer = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_redPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).redPlayer = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_redBaseTower(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).redBaseTower = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blueBaseTower(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).blueBaseTower = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoPveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoFieldData)objectTranslator.FastGetCSObj(L, 1)).kiBoPveProperty = (KiBoPVEProperty)objectTranslator.GetObject(L, 2, typeof(KiBoPVEProperty));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
