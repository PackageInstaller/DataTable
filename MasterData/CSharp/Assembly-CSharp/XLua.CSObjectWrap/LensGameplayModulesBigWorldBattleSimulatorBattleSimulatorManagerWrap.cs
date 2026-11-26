using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleSimulatorBattleSimulatorManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleSimulatorManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 16, 13);
		Utils.RegisterFunc(L, -3, "ExitBattle", _m_ExitBattle);
		Utils.RegisterFunc(L, -2, "battleTeam", _g_get_battleTeam);
		Utils.RegisterFunc(L, -2, "battleEnemy", _g_get_battleEnemy);
		Utils.RegisterFunc(L, -2, "debugMonsterList", _g_get_debugMonsterList);
		Utils.RegisterFunc(L, -2, "defaultHeroId", _g_get_defaultHeroId);
		Utils.RegisterFunc(L, -2, "useConfigWave", _g_get_useConfigWave);
		Utils.RegisterFunc(L, -2, "isRandomWave", _g_get_isRandomWave);
		Utils.RegisterFunc(L, -2, "fixedWave", _g_get_fixedWave);
		Utils.RegisterFunc(L, -2, "useFormation", _g_get_useFormation);
		Utils.RegisterFunc(L, -2, "dpsRecord", _g_get_dpsRecord);
		Utils.RegisterFunc(L, -2, "ignoreLevelPressure", _g_get_ignoreLevelPressure);
		Utils.RegisterFunc(L, -2, "isAutoFight", _g_get_isAutoFight);
		Utils.RegisterFunc(L, -2, "isNoTeam", _g_get_isNoTeam);
		Utils.RegisterFunc(L, -2, "waveCount", _g_get_waveCount);
		Utils.RegisterFunc(L, -2, "startWave", _g_get_startWave);
		Utils.RegisterFunc(L, -2, "startSubWave", _g_get_startSubWave);
		Utils.RegisterFunc(L, -2, "isNoMainControl", _g_get_isNoMainControl);
		Utils.RegisterFunc(L, -1, "defaultHeroId", _s_set_defaultHeroId);
		Utils.RegisterFunc(L, -1, "useConfigWave", _s_set_useConfigWave);
		Utils.RegisterFunc(L, -1, "isRandomWave", _s_set_isRandomWave);
		Utils.RegisterFunc(L, -1, "fixedWave", _s_set_fixedWave);
		Utils.RegisterFunc(L, -1, "useFormation", _s_set_useFormation);
		Utils.RegisterFunc(L, -1, "dpsRecord", _s_set_dpsRecord);
		Utils.RegisterFunc(L, -1, "ignoreLevelPressure", _s_set_ignoreLevelPressure);
		Utils.RegisterFunc(L, -1, "isAutoFight", _s_set_isAutoFight);
		Utils.RegisterFunc(L, -1, "isNoTeam", _s_set_isNoTeam);
		Utils.RegisterFunc(L, -1, "waveCount", _s_set_waveCount);
		Utils.RegisterFunc(L, -1, "startWave", _s_set_startWave);
		Utils.RegisterFunc(L, -1, "startSubWave", _s_set_startSubWave);
		Utils.RegisterFunc(L, -1, "isNoMainControl", _s_set_isNoMainControl);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 0);
		Utils.RegisterFunc(L, -4, "SetBattleSimulationMonsterList", _m_SetBattleSimulationMonsterList_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBattleSimulationInfo", _m_SetBattleSimulationInfo_xlua_st_);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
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
				BattleSimulatorManager o = new BattleSimulatorManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleSimulator.BattleSimulatorManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattleSimulationMonsterList_xlua_st_(IntPtr L)
	{
		try
		{
			BattleSimulatorManager.SetBattleSimulationMonsterList((List<EntityManager.CreateMonsterData>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<EntityManager.CreateMonsterData>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattleSimulationInfo_xlua_st_(IntPtr L)
	{
		try
		{
			bool isConfig = LuaRef.lua_toboolean(L, 1);
			bool isRandom = LuaRef.lua_toboolean(L, 2);
			bool isFixed = LuaRef.lua_toboolean(L, 3);
			bool isFormation = LuaRef.lua_toboolean(L, 4);
			bool isRecordDps = LuaRef.lua_toboolean(L, 5);
			bool autoFight = LuaRef.lua_toboolean(L, 6);
			int waveCount = LuaRef.xlua_tointeger(L, 7);
			int startWave = LuaRef.xlua_tointeger(L, 8);
			int startSubWave = LuaRef.xlua_tointeger(L, 9);
			bool ignoreLevelPressure = LuaRef.lua_toboolean(L, 10);
			BattleSimulatorManager.SetBattleSimulationInfo(isConfig, isRandom, isFixed, isFormation, isRecordDps, autoFight, waveCount, startWave, startSubWave, ignoreLevelPressure);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitBattle(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleSimulatorManager.battleTeam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleEnemy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleSimulatorManager.battleEnemy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_debugMonsterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleSimulatorManager.debugMonsterList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleSimulatorManager.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultHeroId(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleSimulatorManager.defaultHeroId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useConfigWave(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.useConfigWave);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRandomWave(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.isRandomWave);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixedWave(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.fixedWave);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useFormation(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.useFormation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dpsRecord(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.dpsRecord);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreLevelPressure(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.ignoreLevelPressure);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAutoFight(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.isAutoFight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNoTeam(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.isNoTeam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waveCount(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleSimulatorManager.waveCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startWave(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleSimulatorManager.startWave);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startSubWave(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleSimulatorManager.startSubWave);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNoMainControl(IntPtr L)
	{
		try
		{
			BattleSimulatorManager battleSimulatorManager = (BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, battleSimulatorManager.isNoMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultHeroId(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).defaultHeroId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useConfigWave(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useConfigWave = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isRandomWave(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRandomWave = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fixedWave(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fixedWave = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useFormation(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useFormation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dpsRecord(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dpsRecord = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreLevelPressure(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreLevelPressure = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAutoFight(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isAutoFight = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNoTeam(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNoTeam = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waveCount(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waveCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startWave(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).startWave = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startSubWave(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).startSubWave = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNoMainControl(IntPtr L)
	{
		try
		{
			((BattleSimulatorManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNoMainControl = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
