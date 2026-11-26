using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMonsterDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MonsterData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 17, 2);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "SetEnemyType", _m_SetEnemyType);
		Utils.RegisterFunc(L, -3, "SetConfig", _m_SetConfig);
		Utils.RegisterFunc(L, -3, "SetGroup", _m_SetGroup);
		Utils.RegisterFunc(L, -3, "SetWorldProperty", _m_SetWorldProperty);
		Utils.RegisterFunc(L, -3, "SetInWorldMonster", _m_SetInWorldMonster);
		Utils.RegisterFunc(L, -3, "SetSpecialParam", _m_SetSpecialParam);
		Utils.RegisterFunc(L, -3, "SetCatchType", _m_SetCatchType);
		Utils.RegisterFunc(L, -3, "SetEnemyPackId", _m_SetEnemyPackId);
		Utils.RegisterFunc(L, -3, "GetWorldName", _m_GetWorldName);
		Utils.RegisterFunc(L, -3, "GetDynamicWorldName", _m_GetDynamicWorldName);
		Utils.RegisterFunc(L, -2, "monsterType", _g_get_monsterType);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "catchProperty", _g_get_catchProperty);
		Utils.RegisterFunc(L, -2, "worldProperty", _g_get_worldProperty);
		Utils.RegisterFunc(L, -2, "lookAtCameraIndex", _g_get_lookAtCameraIndex);
		Utils.RegisterFunc(L, -2, "flashParamMediaPackId", _g_get_flashParamMediaPackId);
		Utils.RegisterFunc(L, -2, "IsWorldMonster", _g_get_IsWorldMonster);
		Utils.RegisterFunc(L, -2, "BelongGroup", _g_get_BelongGroup);
		Utils.RegisterFunc(L, -2, "BelongUnit", _g_get_BelongUnit);
		Utils.RegisterFunc(L, -2, "EnemyPackId", _g_get_EnemyPackId);
		Utils.RegisterFunc(L, -2, "SpecialTypeParam", _g_get_SpecialTypeParam);
		Utils.RegisterFunc(L, -2, "SpecialParam", _g_get_SpecialParam);
		Utils.RegisterFunc(L, -2, "ColorfulId", _g_get_ColorfulId);
		Utils.RegisterFunc(L, -2, "IsFlash", _g_get_IsFlash);
		Utils.RegisterFunc(L, -2, "CatchType", _g_get_CatchType);
		Utils.RegisterFunc(L, -2, "CanBeChosen", _g_get_CanBeChosen);
		Utils.RegisterFunc(L, -2, "MultipleHpInfoHandler", _g_get_MultipleHpInfoHandler);
		Utils.RegisterFunc(L, -1, "lookAtCameraIndex", _s_set_lookAtCameraIndex);
		Utils.RegisterFunc(L, -1, "flashParamMediaPackId", _s_set_flashParamMediaPackId);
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
				MonsterData o = new MonsterData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnemyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMonsterType v);
			monsterData.SetEnemyType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDEnemy v);
			monsterData.SetConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			EnemyUnit enemyUnit = (EnemyUnit)objectTranslator.GetObject(L, 2, typeof(EnemyUnit));
			monsterData.SetGroup(enemyUnit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			int enemyConfigId = LuaRef.xlua_tointeger(L, 2);
			EnemyUnit enemyUnit = (EnemyUnit)objectTranslator.GetObject(L, 3, typeof(EnemyUnit));
			monsterData.SetWorldProperty(enemyConfigId, enemyUnit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInWorldMonster(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool inWorldMonster = LuaRef.lua_toboolean(L, 2);
			monsterData.SetInWorldMonster(inWorldMonster);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSpecialParam(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int specialTypeParam = LuaRef.xlua_tointeger(L, 2);
			int specialColorParam = LuaRef.xlua_tointeger(L, 3);
			int colorfulId = LuaRef.xlua_tointeger(L, 4);
			monsterData.SetSpecialParam(specialTypeParam, specialColorParam, colorfulId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCatchType(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int catchType = LuaRef.xlua_tointeger(L, 2);
			monsterData.SetCatchType(catchType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnemyPackId(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int enemyPackId = LuaRef.xlua_tointeger(L, 2);
			monsterData.SetEnemyPackId(enemyPackId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldName(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				string worldName2 = monsterData.GetWorldName();
				Lua.lua_pushstring(L, worldName2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int aoiSID = LuaRef.xlua_tointeger(L, 2);
					string worldName = monsterData.GetWorldName(aoiSID);
					Lua.lua_pushstring(L, worldName);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterData.GetWorldName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDynamicWorldName(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			string dynamicWorldName = monsterData.GetDynamicWorldName(uuid);
			Lua.lua_pushstring(L, dynamicWorldName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_monsterType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.monsterType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.catchProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.worldProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtCameraIndex(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, monsterData.lookAtCameraIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flashParamMediaPackId(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, monsterData.flashParamMediaPackId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsWorldMonster(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, monsterData.IsWorldMonster);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BelongGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.BelongGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BelongUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.BelongUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnemyPackId(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, monsterData.EnemyPackId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SpecialTypeParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.SpecialTypeParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SpecialParam(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, monsterData.SpecialParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ColorfulId(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, monsterData.ColorfulId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFlash(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, monsterData.IsFlash);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CatchType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.CatchType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanBeChosen(IntPtr L)
	{
		try
		{
			MonsterData monsterData = (MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, monsterData.CanBeChosen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultipleHpInfoHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterData monsterData = (MonsterData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterData.MultipleHpInfoHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtCameraIndex(IntPtr L)
	{
		try
		{
			((MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lookAtCameraIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flashParamMediaPackId(IntPtr L)
	{
		try
		{
			((MonsterData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flashParamMediaPackId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
