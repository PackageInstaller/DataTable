using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurScanManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ScanManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 0, 0);
		Utils.RegisterFunc(L, -3, "StartScan", _m_StartScan);
		Utils.RegisterFunc(L, -3, "StopScan", _m_StopScan);
		Utils.RegisterFunc(L, -3, "AddModuleSpawner", _m_AddModuleSpawner);
		Utils.RegisterFunc(L, -3, "RemoveModuleSpawner", _m_RemoveModuleSpawner);
		Utils.RegisterFunc(L, -3, "ScanAction", _m_ScanAction);
		Utils.RegisterFunc(L, -3, "SetScanConfigOverride", _m_SetScanConfigOverride);
		Utils.RegisterFunc(L, -3, "ClearScanConfigOverride", _m_ClearScanConfigOverride);
		Utils.RegisterFunc(L, -3, "GetEffectiveScanCd", _m_GetEffectiveScanCd);
		Utils.RegisterFunc(L, -3, "ParseScanCatchPetInfo", _m_ParseScanCatchPetInfo);
		Utils.RegisterFunc(L, -3, "OnGetScanMonsterNews", _m_OnGetScanMonsterNews);
		Utils.RegisterFunc(L, -3, "SendScanPetInfo", _m_SendScanPetInfo);
		Utils.RegisterFunc(L, -3, "CreatePetRankFx", _m_CreatePetRankFx);
		Utils.RegisterFunc(L, -3, "HidePetRankFx", _m_HidePetRankFx);
		Utils.RegisterFunc(L, -3, "OnAddScanEntity", _m_OnAddScanEntity);
		Utils.RegisterFunc(L, -3, "OnRemoveScanEntity", _m_OnRemoveScanEntity);
		Utils.RegisterFunc(L, -3, "OnAddScanEntityBoss", _m_OnAddScanEntityBoss);
		Utils.RegisterFunc(L, -3, "OnRemoveScanEntityBoss", _m_OnRemoveScanEntityBoss);
		Utils.RegisterFunc(L, -3, "OnRemoveScanEntityAll", _m_OnRemoveScanEntityAll);
		Utils.RegisterFunc(L, -3, "OnGetScanEntityBoss", _m_OnGetScanEntityBoss);
		Utils.RegisterFunc(L, -3, "OnGetScanEntity", _m_OnGetScanEntity);
		Utils.RegisterFunc(L, -3, "OnCheckScanBoss", _m_OnCheckScanBoss);
		Utils.RegisterFunc(L, -3, "OnGetScanPetLevel", _m_OnGetScanPetLevel);
		Utils.RegisterFunc(L, -3, "OnSenCatchScanProtoLua", _m_OnSenCatchScanProtoLua);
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
				ScanManager o = new ScanManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ScanManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartScan(IntPtr L)
	{
		try
		{
			((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartScan();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopScan(IntPtr L)
	{
		try
		{
			((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopScan();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddModuleSpawner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ScanManager.EScanSourceModule v);
			int spawnerId = LuaRef.xlua_tointeger(L, 3);
			scanManager.AddModuleSpawner(v, spawnerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveModuleSpawner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ScanManager.EScanSourceModule v);
			int spawnerId = LuaRef.xlua_tointeger(L, 3);
			scanManager.RemoveModuleSpawner(v, spawnerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScanAction(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			scanManager.ScanAction(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetScanConfigOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			float scanRange = (float)LuaRef.lua_tonumber(L, 2);
			float markTime = (float)LuaRef.lua_tonumber(L, 3);
			float scanCd = (float)LuaRef.lua_tonumber(L, 4);
			List<int> defaultTypes = (List<int>)objectTranslator.GetObject(L, 5, typeof(List<int>));
			scanManager.SetScanConfigOverride(scanRange, markTime, scanCd, defaultTypes);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearScanConfigOverride(IntPtr L)
	{
		try
		{
			((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearScanConfigOverride();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEffectiveScanCd(IntPtr L)
	{
		try
		{
			float effectiveScanCd = ((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetEffectiveScanCd();
			LuaRef.lua_pushnumber(L, effectiveScanCd);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseScanCatchPetInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			List<CatchPetInfo> pets = (List<CatchPetInfo>)objectTranslator.GetObject(L, 2, typeof(List<CatchPetInfo>));
			scanManager.ParseScanCatchPetInfo(pets);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetScanMonsterNews(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			CatchPetInfo o = scanManager.OnGetScanMonsterNews(uuid);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendScanPetInfo(IntPtr L)
	{
		try
		{
			((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SendScanPetInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePetRankFx(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			Entity entity = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
			uint rank = LuaRef.xlua_touint(L, 3);
			scanManager.CreatePetRankFx(entity, rank);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HidePetRankFx(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			Entity entity = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
			scanManager.HidePetRankFx(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAddScanEntity(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int objId = LuaRef.xlua_tointeger(L, 2);
			int level = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			scanManager.OnAddScanEntity(objId, level, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveScanEntity(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int objId = LuaRef.xlua_tointeger(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				bool isAll = LuaRef.lua_toboolean(L, 4);
				scanManager.OnRemoveScanEntity(objId, index, isAll);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int objId2 = LuaRef.xlua_tointeger(L, 2);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				scanManager.OnRemoveScanEntity(objId2, index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ScanManager.OnRemoveScanEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAddScanEntityBoss(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int enemyPackId = LuaRef.xlua_tointeger(L, 2);
			int level = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			scanManager.OnAddScanEntityBoss(enemyPackId, level, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveScanEntityBoss(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int enemyPackId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			scanManager.OnRemoveScanEntityBoss(enemyPackId, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveScanEntityAll(IntPtr L)
	{
		try
		{
			((ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRemoveScanEntityAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetScanEntityBoss(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int enemyPackId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			int value = scanManager.OnGetScanEntityBoss(enemyPackId, index);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetScanEntity(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int objId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			int value = scanManager.OnGetScanEntity(objId, index);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckScanBoss(IntPtr L)
	{
		try
		{
			ScanManager scanManager = (ScanManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int objId = LuaRef.xlua_tointeger(L, 2);
			bool value = scanManager.OnCheckScanBoss(objId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetScanPetLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			EnemyUnit unit = (EnemyUnit)objectTranslator.GetObject(L, 2, typeof(EnemyUnit));
			int value = scanManager.OnGetScanPetLevel(unit);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSenCatchScanProtoLua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScanManager scanManager = (ScanManager)objectTranslator.FastGetCSObj(L, 1);
			object datas = objectTranslator.GetObject(L, 2, typeof(object));
			scanManager.OnSenCatchScanProtoLua(datas);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
