using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleUIBattleDataManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIBattleDataManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 22, 3, 3);
		Utils.RegisterFunc(L, -3, "PlayerUnit", _m_PlayerUnit);
		Utils.RegisterFunc(L, -3, "GetMonsterEntityDict", _m_GetMonsterEntityDict);
		Utils.RegisterFunc(L, -3, "AddMonsterEntity", _m_AddMonsterEntity);
		Utils.RegisterFunc(L, -3, "SetComboEventArgs", _m_SetComboEventArgs);
		Utils.RegisterFunc(L, -3, "SetNoticeCatchEnterMsgReceiveData", _m_SetNoticeCatchEnterMsgReceiveData);
		Utils.RegisterFunc(L, -3, "ClearNoticeCatchEnterMsgReceiveData", _m_ClearNoticeCatchEnterMsgReceiveData);
		Utils.RegisterFunc(L, -3, "GetComboCount", _m_GetComboCount);
		Utils.RegisterFunc(L, -3, "GetComboTotalDamange", _m_GetComboTotalDamange);
		Utils.RegisterFunc(L, -3, "ResetBattleLimitTime", _m_ResetBattleLimitTime);
		Utils.RegisterFunc(L, -3, "PetDecryptRoulette", _m_PetDecryptRoulette);
		Utils.RegisterFunc(L, -3, "OnPetDecryptRouletteWithEntity", _m_OnPetDecryptRouletteWithEntity);
		Utils.RegisterFunc(L, -3, "OnPetDecryptRouletteeWithoutEntity", _m_OnPetDecryptRouletteeWithoutEntity);
		Utils.RegisterFunc(L, -3, "CheckPetPuzzleOutMaxCD", _m_CheckPetPuzzleOutMaxCD);
		Utils.RegisterFunc(L, -3, "CheckPetPuzzleInCD", _m_CheckPetPuzzleInCD);
		Utils.RegisterFunc(L, -3, "RecordPetPuzzleTime", _m_RecordPetPuzzleTime);
		Utils.RegisterFunc(L, -3, "RecordPetPuzzleMaxTime", _m_RecordPetPuzzleMaxTime);
		Utils.RegisterFunc(L, -3, "SetPetPuzzleDoing", _m_SetPetPuzzleDoing);
		Utils.RegisterFunc(L, -3, "RecordPetPuzzleDoingEntityId", _m_RecordPetPuzzleDoingEntityId);
		Utils.RegisterFunc(L, -3, "GetPetPuzzleDoing", _m_GetPetPuzzleDoing);
		Utils.RegisterFunc(L, -3, "GetHeroInCD", _m_GetHeroInCD);
		Utils.RegisterFunc(L, -3, "GetHeroWarningLock", _m_GetHeroWarningLock);
		Utils.RegisterFunc(L, -3, "TransmitCommandPetUltraSkill", _m_TransmitCommandPetUltraSkill);
		Utils.RegisterFunc(L, -2, "battleLimitTime", _g_get_battleLimitTime);
		Utils.RegisterFunc(L, -2, "battleStartTime", _g_get_battleStartTime);
		Utils.RegisterFunc(L, -2, "noticeCatchEnterMsgReceiveData", _g_get_noticeCatchEnterMsgReceiveData);
		Utils.RegisterFunc(L, -1, "battleLimitTime", _s_set_battleLimitTime);
		Utils.RegisterFunc(L, -1, "battleStartTime", _s_set_battleStartTime);
		Utils.RegisterFunc(L, -1, "noticeCatchEnterMsgReceiveData", _s_set_noticeCatchEnterMsgReceiveData);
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
				UIBattleDataManager o = new UIBattleDataManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.UIBattleDataManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayerUnit(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isCreate = LuaRef.lua_toboolean(L, 2);
			uIBattleDataManager.PlayerUnit(isCreate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterEntityDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, EntityHandle> monsterEntityDict = ((UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1)).GetMonsterEntityDict();
			objectTranslator.Push(L, monsterEntityDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddMonsterEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			bool isAdd = LuaRef.lua_toboolean(L, 3);
			EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
			uIBattleDataManager.AddMonsterEntity(entityId, isAdd, monsterEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetComboEventArgs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			ComboEventArgs comboEventArgs = (ComboEventArgs)objectTranslator.GetObject(L, 2, typeof(ComboEventArgs));
			uIBattleDataManager.SetComboEventArgs(comboEventArgs);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNoticeCatchEnterMsgReceiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			List<CatchPetInfo> noticeCatchEnterMsgReceiveData = (List<CatchPetInfo>)objectTranslator.GetObject(L, 2, typeof(List<CatchPetInfo>));
			uIBattleDataManager.SetNoticeCatchEnterMsgReceiveData(noticeCatchEnterMsgReceiveData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNoticeCatchEnterMsgReceiveData(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearNoticeCatchEnterMsgReceiveData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetComboCount(IntPtr L)
	{
		try
		{
			int comboCount = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetComboCount();
			LuaRef.xlua_pushinteger(L, comboCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetComboTotalDamange(IntPtr L)
	{
		try
		{
			float comboTotalDamange = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetComboTotalDamange();
			LuaRef.lua_pushnumber(L, comboTotalDamange);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetBattleLimitTime(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetBattleLimitTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetDecryptRoulette(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong uid = LuaRef.lua_touint64(L, 2);
			uIBattleDataManager.PetDecryptRoulette(uid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPetDecryptRouletteWithEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle pet = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool isSuccess = LuaRef.lua_toboolean(L, 3);
			uIBattleDataManager.OnPetDecryptRouletteWithEntity(pet, isSuccess);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPetDecryptRouletteeWithoutEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle pet = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool isSuccess = LuaRef.lua_toboolean(L, 3);
			uIBattleDataManager.OnPetDecryptRouletteeWithoutEntity(pet, isSuccess);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPetPuzzleOutMaxCD(IntPtr L)
	{
		try
		{
			bool value = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckPetPuzzleOutMaxCD();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPetPuzzleInCD(IntPtr L)
	{
		try
		{
			bool value = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckPetPuzzleInCD();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordPetPuzzleTime(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordPetPuzzleTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordPetPuzzleMaxTime(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordPetPuzzleMaxTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetPuzzleDoing(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool petPuzzleDoing = LuaRef.lua_toboolean(L, 2);
			uIBattleDataManager.SetPetPuzzleDoing(petPuzzleDoing);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordPetPuzzleDoingEntityId(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			uIBattleDataManager.RecordPetPuzzleDoingEntityId(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetPuzzleDoing(IntPtr L)
	{
		try
		{
			bool petPuzzleDoing = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetPuzzleDoing();
			LuaRef.lua_pushboolean(L, petPuzzleDoing);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroInCD(IntPtr L)
	{
		try
		{
			bool heroInCD = ((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHeroInCD();
			LuaRef.lua_pushboolean(L, heroInCD);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroWarningLock(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroId = LuaRef.lua_touint64(L, 2);
			bool heroWarningLock = uIBattleDataManager.GetHeroWarningLock(heroId);
			LuaRef.lua_pushboolean(L, heroWarningLock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TransmitCommandPetUltraSkill(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TransmitCommandPetUltraSkill();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleLimitTime(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, uIBattleDataManager.battleLimitTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleStartTime(IntPtr L)
	{
		try
		{
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, uIBattleDataManager.battleStartTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_noticeCatchEnterMsgReceiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBattleDataManager uIBattleDataManager = (UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBattleDataManager.noticeCatchEnterMsgReceiveData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_battleLimitTime(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).battleLimitTime = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_battleStartTime(IntPtr L)
	{
		try
		{
			((UIBattleDataManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).battleStartTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_noticeCatchEnterMsgReceiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIBattleDataManager)objectTranslator.FastGetCSObj(L, 1)).noticeCatchEnterMsgReceiveData = (UIBattleDataManager.CatchEnterMsgReceiveData)objectTranslator.GetObject(L, 2, typeof(UIBattleDataManager.CatchEnterMsgReceiveData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
