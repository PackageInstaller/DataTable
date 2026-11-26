using System;
using System.Collections.Generic;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAlivePropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AliveProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 50, 60, 7);
		Utils.RegisterFunc(L, -3, "RegisterShieldChangeEvent", _m_RegisterShieldChangeEvent);
		Utils.RegisterFunc(L, -3, "RemoveShieldChangeEvent", _m_RemoveShieldChangeEvent);
		Utils.RegisterFunc(L, -3, "RegisterSpHpChangeEvent", _m_RegisterSpHpChangeEvent);
		Utils.RegisterFunc(L, -3, "RemoveSpHpChangeEvent", _m_RemoveSpHpChangeEvent);
		Utils.RegisterFunc(L, -3, "SetSkillMinCdPer", _m_SetSkillMinCdPer);
		Utils.RegisterFunc(L, -3, "SetIsLocalLogic", _m_SetIsLocalLogic);
		Utils.RegisterFunc(L, -3, "SetHpCount", _m_SetHpCount);
		Utils.RegisterFunc(L, -3, "SetHpIndex", _m_SetHpIndex);
		Utils.RegisterFunc(L, -3, "SetOverHeal", _m_SetOverHeal);
		Utils.RegisterFunc(L, -3, "InitCost", _m_InitCost);
		Utils.RegisterFunc(L, -3, "SetCost", _m_SetCost);
		Utils.RegisterFunc(L, -3, "GetKiBoList", _m_GetKiBoList);
		Utils.RegisterFunc(L, -3, "GetKiBoUnsmmonedList", _m_GetKiBoUnsmmonedList);
		Utils.RegisterFunc(L, -3, "RequestKiBoCost", _m_RequestKiBoCost);
		Utils.RegisterFunc(L, -3, "InitKiBoCardList", _m_InitKiBoCardList);
		Utils.RegisterFunc(L, -3, "ChangeCost", _m_ChangeCost);
		Utils.RegisterFunc(L, -3, "GetHitShield", _m_GetHitShield);
		Utils.RegisterFunc(L, -3, "AddShield", _m_AddShield);
		Utils.RegisterFunc(L, -3, "RefreshSheild", _m_RefreshSheild);
		Utils.RegisterFunc(L, -3, "GetShieldHP", _m_GetShieldHP);
		Utils.RegisterFunc(L, -3, "GetShieldMaxHp", _m_GetShieldMaxHp);
		Utils.RegisterFunc(L, -3, "GetDamageShield", _m_GetDamageShield);
		Utils.RegisterFunc(L, -3, "RemoveHitShield", _m_RemoveHitShield);
		Utils.RegisterFunc(L, -3, "RemoveDamageShield", _m_RemoveDamageShield);
		Utils.RegisterFunc(L, -3, "SetWeaknessPoint", _m_SetWeaknessPoint);
		Utils.RegisterFunc(L, -3, "SetForceBreak", _m_SetForceBreak);
		Utils.RegisterFunc(L, -3, "SetLockBreakWeakPoint", _m_SetLockBreakWeakPoint);
		Utils.RegisterFunc(L, -3, "SetPreBreakThresholdPercent", _m_SetPreBreakThresholdPercent);
		Utils.RegisterFunc(L, -3, "AddDamageIndex", _m_AddDamageIndex);
		Utils.RegisterFunc(L, -3, "RemoveDamageIndex", _m_RemoveDamageIndex);
		Utils.RegisterFunc(L, -3, "ClearDamageIndexes", _m_ClearDamageIndexes);
		Utils.RegisterFunc(L, -3, "SetHp", _m_SetHp);
		Utils.RegisterFunc(L, -3, "SetSp", _m_SetSp);
		Utils.RegisterFunc(L, -3, "GetBattlePropertyCurrentValue", _m_GetBattlePropertyCurrentValue);
		Utils.RegisterFunc(L, -3, "GetBattlePropertyData", _m_GetBattlePropertyData);
		Utils.RegisterFunc(L, -3, "ContainsAttrById", _m_ContainsAttrById);
		Utils.RegisterFunc(L, -3, "ChangeProperty", _m_ChangeProperty);
		Utils.RegisterFunc(L, -3, "ResetProperty", _m_ResetProperty);
		Utils.RegisterFunc(L, -3, "AddAttrById", _m_AddAttrById);
		Utils.RegisterFunc(L, -3, "GetAllBattlePropertyData", _m_GetAllBattlePropertyData);
		Utils.RegisterFunc(L, -3, "CollectBattleProperty", _m_CollectBattleProperty);
		Utils.RegisterFunc(L, -3, "SetSyncProperty", _m_SetSyncProperty);
		Utils.RegisterFunc(L, -3, "TryGetValueNoRef", _m_TryGetValueNoRef);
		Utils.RegisterFunc(L, -3, "CloneBattlePropertyTo", _m_CloneBattlePropertyTo);
		Utils.RegisterFunc(L, -3, "SetBaseAttribute", _m_SetBaseAttribute);
		Utils.RegisterFunc(L, -3, "AddBattlePropertyForceValue", _m_AddBattlePropertyForceValue);
		Utils.RegisterFunc(L, -3, "RemoveBattlePropertyForceValue", _m_RemoveBattlePropertyForceValue);
		Utils.RegisterFunc(L, -3, "AddLockHpData", _m_AddLockHpData);
		Utils.RegisterFunc(L, -3, "RemoveLockHpData", _m_RemoveLockHpData);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "dynamicToughnessEnabled", _g_get_dynamicToughnessEnabled);
		Utils.RegisterFunc(L, -2, "breakCount", _g_get_breakCount);
		Utils.RegisterFunc(L, -2, "lookupBreakCount", _g_get_lookupBreakCount);
		Utils.RegisterFunc(L, -2, "skillMinCdPer", _g_get_skillMinCdPer);
		Utils.RegisterFunc(L, -2, "isLocalLogic", _g_get_isLocalLogic);
		Utils.RegisterFunc(L, -2, "shieldOutputValueList", _g_get_shieldOutputValueList);
		Utils.RegisterFunc(L, -2, "shieldHitValueList", _g_get_shieldHitValueList);
		Utils.RegisterFunc(L, -2, "hp", _g_get_hp);
		Utils.RegisterFunc(L, -2, "lastHp", _g_get_lastHp);
		Utils.RegisterFunc(L, -2, "hpIndex", _g_get_hpIndex);
		Utils.RegisterFunc(L, -2, "hpCount", _g_get_hpCount);
		Utils.RegisterFunc(L, -2, "LocalHp", _g_get_LocalHp);
		Utils.RegisterFunc(L, -2, "TotalHp", _g_get_TotalHp);
		Utils.RegisterFunc(L, -2, "OverHeal", _g_get_OverHeal);
		Utils.RegisterFunc(L, -2, "luaHp", _g_get_luaHp);
		Utils.RegisterFunc(L, -2, "luaMaxHp", _g_get_luaMaxHp);
		Utils.RegisterFunc(L, -2, "luaSp", _g_get_luaSp);
		Utils.RegisterFunc(L, -2, "luaMaxSp", _g_get_luaMaxSp);
		Utils.RegisterFunc(L, -2, "luaShieldOutputCount", _g_get_luaShieldOutputCount);
		Utils.RegisterFunc(L, -2, "luaShieldHitCount", _g_get_luaShieldHitCount);
		Utils.RegisterFunc(L, -2, "luaShieldOutputHp", _g_get_luaShieldOutputHp);
		Utils.RegisterFunc(L, -2, "luaShieldHitHp", _g_get_luaShieldHitHp);
		Utils.RegisterFunc(L, -2, "maxHp", _g_get_maxHp);
		Utils.RegisterFunc(L, -2, "totalMaxHp", _g_get_totalMaxHp);
		Utils.RegisterFunc(L, -2, "hpPercent", _g_get_hpPercent);
		Utils.RegisterFunc(L, -2, "weaknessPoint", _g_get_weaknessPoint);
		Utils.RegisterFunc(L, -2, "weaknessPointMax", _g_get_weaknessPointMax);
		Utils.RegisterFunc(L, -2, "preBreakThreshold", _g_get_preBreakThreshold);
		Utils.RegisterFunc(L, -2, "breakDmgUp", _g_get_breakDmgUp);
		Utils.RegisterFunc(L, -2, "sp", _g_get_sp);
		Utils.RegisterFunc(L, -2, "maxSp", _g_get_maxSp);
		Utils.RegisterFunc(L, -2, "moveSpeed", _g_get_moveSpeed);
		Utils.RegisterFunc(L, -2, "fastRunSpeedFactor", _g_get_fastRunSpeedFactor);
		Utils.RegisterFunc(L, -2, "SpeedReviseRatio", _g_get_SpeedReviseRatio);
		Utils.RegisterFunc(L, -2, "runBattleSpeed", _g_get_runBattleSpeed);
		Utils.RegisterFunc(L, -2, "walkBattleSpeed", _g_get_walkBattleSpeed);
		Utils.RegisterFunc(L, -2, "runWorldSpeed", _g_get_runWorldSpeed);
		Utils.RegisterFunc(L, -2, "walkWorldSpeed", _g_get_walkWorldSpeed);
		Utils.RegisterFunc(L, -2, "engageSpeed", _g_get_engageSpeed);
		Utils.RegisterFunc(L, -2, "runSpeedReviseRatio", _g_get_runSpeedReviseRatio);
		Utils.RegisterFunc(L, -2, "flySpeedReviseRatio", _g_get_flySpeedReviseRatio);
		Utils.RegisterFunc(L, -2, "swimSpeedReviseRatio", _g_get_swimSpeedReviseRatio);
		Utils.RegisterFunc(L, -2, "diveSpeedReviseRatio", _g_get_diveSpeedReviseRatio);
		Utils.RegisterFunc(L, -2, "lockBreakWeakPoint", _g_get_lockBreakWeakPoint);
		Utils.RegisterFunc(L, -2, "forceBreak", _g_get_forceBreak);
		Utils.RegisterFunc(L, -2, "mass", _g_get_mass);
		Utils.RegisterFunc(L, -2, "cost", _g_get_cost);
		Utils.RegisterFunc(L, -2, "maxCost", _g_get_maxCost);
		Utils.RegisterFunc(L, -2, "currentKiBoCardList", _g_get_currentKiBoCardList);
		Utils.RegisterFunc(L, -2, "waitKiBoCardList", _g_get_waitKiBoCardList);
		Utils.RegisterFunc(L, -2, "lockHpPercent", _g_get_lockHpPercent);
		Utils.RegisterFunc(L, -2, "lockHpFullPercent", _g_get_lockHpFullPercent);
		Utils.RegisterFunc(L, -2, "lockTotalHpPercent", _g_get_lockTotalHpPercent);
		Utils.RegisterFunc(L, -2, "lockBreakPercent", _g_get_lockBreakPercent);
		Utils.RegisterFunc(L, -2, "lockSpPercent", _g_get_lockSpPercent);
		Utils.RegisterFunc(L, -2, "costChangeEvent", _g_get_costChangeEvent);
		Utils.RegisterFunc(L, -2, "spChangeEvent", _g_get_spChangeEvent);
		Utils.RegisterFunc(L, -2, "RescueVal", _g_get_RescueVal);
		Utils.RegisterFunc(L, -2, "hasEngageRootmotion", _g_get_hasEngageRootmotion);
		Utils.RegisterFunc(L, -2, "hasRunRootmotion", _g_get_hasRunRootmotion);
		Utils.RegisterFunc(L, -1, "lockBreakPercent", _s_set_lockBreakPercent);
		Utils.RegisterFunc(L, -1, "lockSpPercent", _s_set_lockSpPercent);
		Utils.RegisterFunc(L, -1, "costChangeEvent", _s_set_costChangeEvent);
		Utils.RegisterFunc(L, -1, "spChangeEvent", _s_set_spChangeEvent);
		Utils.RegisterFunc(L, -1, "RescueVal", _s_set_RescueVal);
		Utils.RegisterFunc(L, -1, "hasEngageRootmotion", _s_set_hasEngageRootmotion);
		Utils.RegisterFunc(L, -1, "hasRunRootmotion", _s_set_hasRunRootmotion);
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
				AliveProperty o = new AliveProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterShieldChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			aliveProperty.RegisterShieldChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveShieldChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			aliveProperty.RemoveShieldChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterSpHpChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			Action<EAliveSpHpChangeType, int> action = objectTranslator.GetDelegate<Action<EAliveSpHpChangeType, int>>(L, 2);
			aliveProperty.RegisterSpHpChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSpHpChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			Action<EAliveSpHpChangeType, int> action = objectTranslator.GetDelegate<Action<EAliveSpHpChangeType, int>>(L, 2);
			aliveProperty.RemoveSpHpChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkillMinCdPer(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int skillMinCdPer = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.SetSkillMinCdPer(skillMinCdPer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsLocalLogic(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isLocalLogic = LuaRef.lua_toboolean(L, 2);
			aliveProperty.SetIsLocalLogic(isLocalLogic);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHpCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int hpCount = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.SetHpCount(hpCount);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHpIndex(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int hpIndex = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.SetHpIndex(hpIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOverHeal(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float overHeal = (float)LuaRef.lua_tonumber(L, 2);
			aliveProperty.SetOverHeal(overHeal);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitCost(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitCost();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCost(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int cost = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.SetCost(cost);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 2) && objectTranslator.Assignable<KiboCardSelect.EKIBoSelectCostType>(L, 3) && objectTranslator.Assignable<KiboCardSelect.EKIBoTypeSelectType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 6))
			{
				List<AliveProperty.KiBoInfo> kiBoList = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 2, typeof(List<AliveProperty.KiBoInfo>));
				objectTranslator.Get(L, 3, out KiboCardSelect.EKIBoSelectCostType v);
				objectTranslator.Get(L, 4, out KiboCardSelect.EKIBoTypeSelectType v2);
				int entityElementType = LuaRef.xlua_tointeger(L, 5);
				List<AliveProperty.KiBoInfo> fitKiBoInfos = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 6, typeof(List<AliveProperty.KiBoInfo>));
				aliveProperty.GetKiBoList(kiBoList, v, v2, entityElementType, fitKiBoInfos);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 2) && objectTranslator.Assignable<KiboCardSelect.EKIBoSelectCostType>(L, 3) && objectTranslator.Assignable<KiboCardSelect.EKIBoTypeSelectType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				List<AliveProperty.KiBoInfo> kiBoList2 = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 2, typeof(List<AliveProperty.KiBoInfo>));
				objectTranslator.Get(L, 3, out KiboCardSelect.EKIBoSelectCostType v3);
				objectTranslator.Get(L, 4, out KiboCardSelect.EKIBoTypeSelectType v4);
				int entityElementType2 = LuaRef.xlua_tointeger(L, 5);
				aliveProperty.GetKiBoList(kiBoList2, v3, v4, entityElementType2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.GetKiBoList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoUnsmmonedList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 2) && objectTranslator.Assignable<ECampType>(L, 3) && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				List<AliveProperty.KiBoInfo> kiBoList = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 2, typeof(List<AliveProperty.KiBoInfo>));
				objectTranslator.Get(L, 3, out ECampType v);
				List<AliveProperty.KiBoInfo> fitKiBoInfos = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 4, typeof(List<AliveProperty.KiBoInfo>));
				bool isZeroUnsummonedFail = LuaRef.lua_toboolean(L, 5);
				aliveProperty.GetKiBoUnsmmonedList(kiBoList, v, fitKiBoInfos, isZeroUnsummonedFail);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 2) && objectTranslator.Assignable<ECampType>(L, 3) && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 4))
			{
				List<AliveProperty.KiBoInfo> kiBoList2 = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 2, typeof(List<AliveProperty.KiBoInfo>));
				objectTranslator.Get(L, 3, out ECampType v2);
				List<AliveProperty.KiBoInfo> fitKiBoInfos2 = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 4, typeof(List<AliveProperty.KiBoInfo>));
				aliveProperty.GetKiBoUnsmmonedList(kiBoList2, v2, fitKiBoInfos2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<List<AliveProperty.KiBoInfo>>(L, 2) && objectTranslator.Assignable<ECampType>(L, 3))
			{
				List<AliveProperty.KiBoInfo> kiBoList3 = (List<AliveProperty.KiBoInfo>)objectTranslator.GetObject(L, 2, typeof(List<AliveProperty.KiBoInfo>));
				objectTranslator.Get(L, 3, out ECampType v3);
				aliveProperty.GetKiBoUnsmmonedList(kiBoList3, v3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.GetKiBoUnsmmonedList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestKiBoCost(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool isCost = LuaRef.lua_toboolean(L, 3);
				bool value = aliveProperty.RequestKiBoCost(index, isCost);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = aliveProperty.RequestKiBoCost(index2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.RequestKiBoCost!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitKiBoCardList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			KiboDuelSceneData data = (KiboDuelSceneData)objectTranslator.GetObject(L, 2, typeof(KiboDuelSceneData));
			aliveProperty.InitKiBoCardList(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeCost(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float changeCost = (float)LuaRef.lua_tonumber(L, 2);
			float num = aliveProperty.ChangeCost(changeCost);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHitShield(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			ShieldData hitShield = aliveProperty.GetHitShield(id);
			objectTranslator.Push(L, hitShield);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddShield(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			ShieldData shield = (ShieldData)objectTranslator.GetObject(L, 2, typeof(ShieldData));
			aliveProperty.AddShield(shield);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSheild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			ShieldData shield = (ShieldData)objectTranslator.GetObject(L, 2, typeof(ShieldData));
			aliveProperty.RefreshSheild(shield);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShieldHP(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int elementId = LuaRef.xlua_tointeger(L, 2);
			int shieldHP = aliveProperty.GetShieldHP(elementId);
			LuaRef.xlua_pushinteger(L, shieldHP);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShieldMaxHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int elementId = LuaRef.xlua_tointeger(L, 2);
			int shieldMaxHp = aliveProperty.GetShieldMaxHp(elementId);
			LuaRef.xlua_pushinteger(L, shieldMaxHp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDamageShield(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			ShieldData damageShield = aliveProperty.GetDamageShield(id);
			objectTranslator.Push(L, damageShield);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveHitShield(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.RemoveHitShield(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDamageShield(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.RemoveDamageShield(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeaknessPoint(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float v = (float)LuaRef.lua_tonumber(L, 2);
				bool force = LuaRef.lua_toboolean(L, 3);
				bool value = aliveProperty.SetWeaknessPoint(v, force);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float v2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = aliveProperty.SetWeaknessPoint(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.SetWeaknessPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceBreak(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool forceBreak = LuaRef.lua_toboolean(L, 2);
			aliveProperty.SetForceBreak(forceBreak);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLockBreakWeakPoint(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool lockBreakWeakPoint = LuaRef.lua_toboolean(L, 2);
			aliveProperty.SetLockBreakWeakPoint(lockBreakWeakPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPreBreakThresholdPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float preBreakThresholdPercent = (float)LuaRef.lua_tonumber(L, 2);
			aliveProperty.SetPreBreakThresholdPercent(preBreakThresholdPercent);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDamageIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out DamageIndex v);
			aliveProperty.AddDamageIndex(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDamageIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			HurtInfo hurtInfo = (HurtInfo)objectTranslator.GetObject(L, 2, typeof(HurtInfo));
			bool value = aliveProperty.RemoveDamageIndex(hurtInfo, out var damageIndex);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, damageIndex);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearDamageIndexes(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearDamageIndexes();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float value = (float)LuaRef.lua_tonumber(L, 2);
				bool fromServer = LuaRef.lua_toboolean(L, 3);
				aliveProperty.SetHp(value, fromServer);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float value2 = (float)LuaRef.lua_tonumber(L, 2);
				aliveProperty.SetHp(value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.SetHp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float value = (float)LuaRef.lua_tonumber(L, 2);
				bool fromServer = LuaRef.lua_toboolean(L, 3);
				aliveProperty.SetSp(value, fromServer);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float value2 = (float)LuaRef.lua_tonumber(L, 2);
				aliveProperty.SetSp(value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.SetSp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattlePropertyCurrentValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<List<int>>(L, 4))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				bool isRatio = LuaRef.lua_toboolean(L, 3);
				List<int> tags = (List<int>)objectTranslator.GetObject(L, 4, typeof(List<int>));
				float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(id, isRatio, tags);
				LuaRef.lua_pushnumber(L, battlePropertyCurrentValue);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				bool isRatio2 = LuaRef.lua_toboolean(L, 3);
				float battlePropertyCurrentValue2 = aliveProperty.GetBattlePropertyCurrentValue(id2, isRatio2);
				LuaRef.lua_pushnumber(L, battlePropertyCurrentValue2);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id3 = LuaRef.xlua_tointeger(L, 2);
				float battlePropertyCurrentValue3 = aliveProperty.GetBattlePropertyCurrentValue(id3);
				LuaRef.lua_pushnumber(L, battlePropertyCurrentValue3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.GetBattlePropertyCurrentValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattlePropertyData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			BattlePropertyData battlePropertyData = aliveProperty.GetBattlePropertyData(id);
			objectTranslator.Push(L, battlePropertyData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsAttrById(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = aliveProperty.ContainsAttrById(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<EPropertyCalculateType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<List<int>>(L, 7))
			{
				objectTranslator.Get(L, 2, out EPropertyCalculateType v);
				int attributeId = LuaRef.xlua_tointeger(L, 3);
				float output = (float)LuaRef.lua_tonumber(L, 4);
				float changeValue = (float)LuaRef.lua_tonumber(L, 5);
				int counts = LuaRef.xlua_tointeger(L, 6);
				List<int> tags = (List<int>)objectTranslator.GetObject(L, 7, typeof(List<int>));
				bool value = aliveProperty.ChangeProperty(v, attributeId, output, ref changeValue, counts, tags);
				LuaRef.lua_pushboolean(L, value);
				LuaRef.lua_pushnumber(L, changeValue);
				return 2;
			}
			if (num == 6 && objectTranslator.Assignable<EPropertyCalculateType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out EPropertyCalculateType v2);
				int attributeId2 = LuaRef.xlua_tointeger(L, 3);
				float output2 = (float)LuaRef.lua_tonumber(L, 4);
				float changeValue2 = (float)LuaRef.lua_tonumber(L, 5);
				int counts2 = LuaRef.xlua_tointeger(L, 6);
				bool value2 = aliveProperty.ChangeProperty(v2, attributeId2, output2, ref changeValue2, counts2);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.lua_pushnumber(L, changeValue2);
				return 2;
			}
			if (num == 5 && objectTranslator.Assignable<EPropertyCalculateType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out EPropertyCalculateType v3);
				int attributeId3 = LuaRef.xlua_tointeger(L, 3);
				float output3 = (float)LuaRef.lua_tonumber(L, 4);
				float changeValue3 = (float)LuaRef.lua_tonumber(L, 5);
				bool value3 = aliveProperty.ChangeProperty(v3, attributeId3, output3, ref changeValue3);
				LuaRef.lua_pushboolean(L, value3);
				LuaRef.lua_pushnumber(L, changeValue3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.ChangeProperty!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EPropertyCalculateType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<List<int>>(L, 5))
			{
				objectTranslator.Get(L, 2, out EPropertyCalculateType v);
				int attributeId = LuaRef.xlua_tointeger(L, 3);
				float changeValue = (float)LuaRef.lua_tonumber(L, 4);
				List<int> tags = (List<int>)objectTranslator.GetObject(L, 5, typeof(List<int>));
				bool value = aliveProperty.ResetProperty(v, attributeId, ref changeValue, tags);
				LuaRef.lua_pushboolean(L, value);
				LuaRef.lua_pushnumber(L, changeValue);
				return 2;
			}
			if (num == 4 && objectTranslator.Assignable<EPropertyCalculateType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EPropertyCalculateType v2);
				int attributeId2 = LuaRef.xlua_tointeger(L, 3);
				float changeValue2 = (float)LuaRef.lua_tonumber(L, 4);
				bool value2 = aliveProperty.ResetProperty(v2, attributeId2, ref changeValue2);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.lua_pushnumber(L, changeValue2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.ResetProperty!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAttrById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			BattlePropertyData data = (BattlePropertyData)objectTranslator.GetObject(L, 3, typeof(BattlePropertyData));
			aliveProperty.AddAttrById(id, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBattlePropertyData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, BattlePropertyData> allBattlePropertyData = ((AliveProperty)objectTranslator.FastGetCSObj(L, 1)).GetAllBattlePropertyData();
			objectTranslator.Push(L, allBattlePropertyData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectBattleProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrInfos = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
			aliveProperty.CollectBattleProperty(attrInfos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSyncProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			SyncBattlePropertyDataBlock syncProperty = (SyncBattlePropertyDataBlock)objectTranslator.GetObject(L, 2, typeof(SyncBattlePropertyDataBlock));
			aliveProperty.SetSyncProperty(syncProperty);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetValueNoRef(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int k = LuaRef.xlua_tointeger(L, 2);
			bool value = aliveProperty.TryGetValueNoRef(k, out var battlePropertyData);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, battlePropertyData);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloneBattlePropertyTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AliveProperty>(L, 2))
			{
				AliveProperty target = (AliveProperty)objectTranslator.GetObject(L, 2, typeof(AliveProperty));
				aliveProperty.CloneBattlePropertyTo(target);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, SnapshotPropertyManager.SimplePropertyData>>(L, 2))
			{
				Dictionary<int, SnapshotPropertyManager.SimplePropertyData> listData = (Dictionary<int, SnapshotPropertyManager.SimplePropertyData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, SnapshotPropertyManager.SimplePropertyData>));
				aliveProperty.CloneBattlePropertyTo(ref listData);
				objectTranslator.Push(L, listData);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.CloneBattlePropertyTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBaseAttribute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				aliveProperty.SetBaseAttribute(id, value);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2))
			{
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> baseAttribute = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				aliveProperty.SetBaseAttribute(baseAttribute);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, BattlePropertyData>>(L, 2))
			{
				Dictionary<int, BattlePropertyData> baseAttribute2 = (Dictionary<int, BattlePropertyData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, BattlePropertyData>));
				aliveProperty.SetBaseAttribute(baseAttribute2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.SetBaseAttribute!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBattlePropertyForceValue(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			float value = (float)LuaRef.lua_tonumber(L, 3);
			int value2 = aliveProperty.AddBattlePropertyForceValue(id, value);
			LuaRef.xlua_pushinteger(L, value2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBattlePropertyForceValue(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			int forceValueID = LuaRef.xlua_tointeger(L, 3);
			aliveProperty.RemoveBattlePropertyForceValue(id, forceValueID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLockHpData(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int lowerPercent = LuaRef.xlua_tointeger(L, 2);
				int upperPercent = LuaRef.xlua_tointeger(L, 3);
				bool lockTotalHp = LuaRef.lua_toboolean(L, 4);
				int value = aliveProperty.AddLockHpData(lowerPercent, upperPercent, lockTotalHp);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int lowerPercent2 = LuaRef.xlua_tointeger(L, 2);
				int upperPercent2 = LuaRef.xlua_tointeger(L, 3);
				int value2 = aliveProperty.AddLockHpData(lowerPercent2, upperPercent2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveProperty.AddLockHpData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLockHpData(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			aliveProperty.RemoveLockHpData(id);
			return 0;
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
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dynamicToughnessEnabled(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.dynamicToughnessEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.breakCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookupBreakCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lookupBreakCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillMinCdPer(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.skillMinCdPer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLocalLogic(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.isLocalLogic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shieldOutputValueList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.shieldOutputValueList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shieldHitValueList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.shieldHitValueList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.hp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.lastHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpIndex(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.hpIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.hpCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LocalHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.LocalHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TotalHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.TotalHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OverHeal(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.OverHeal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaMaxHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaMaxHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaSp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaSp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaMaxSp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaMaxSp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaShieldOutputCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaShieldOutputCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaShieldHitCount(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaShieldHitCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaShieldOutputHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaShieldOutputHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaShieldHitHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.luaShieldHitHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.maxHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totalMaxHp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.totalMaxHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hpPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.hpPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weaknessPoint(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.weaknessPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weaknessPointMax(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.weaknessPointMax);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preBreakThreshold(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.preBreakThreshold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakDmgUp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.breakDmgUp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.sp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxSp(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.maxSp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.moveSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fastRunSpeedFactor(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.fastRunSpeedFactor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SpeedReviseRatio(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.SpeedReviseRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runBattleSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.runBattleSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_walkBattleSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.walkBattleSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runWorldSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.runWorldSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_walkWorldSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.walkWorldSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_engageSpeed(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.engageSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runSpeedReviseRatio(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.runSpeedReviseRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flySpeedReviseRatio(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.flySpeedReviseRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swimSpeedReviseRatio(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.swimSpeedReviseRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_diveSpeedReviseRatio(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.diveSpeedReviseRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockBreakWeakPoint(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.lockBreakWeakPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceBreak(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.forceBreak);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mass(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.mass);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cost(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.cost);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxCost(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, aliveProperty.maxCost);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentKiBoCardList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.currentKiBoCardList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waitKiBoCardList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.waitKiBoCardList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockHpPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lockHpPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockHpFullPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lockHpFullPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockTotalHpPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lockTotalHpPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockBreakPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lockBreakPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockSpPercent(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.lockSpPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_costChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.costChangeEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveProperty.spChangeEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RescueVal(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveProperty.RescueVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasEngageRootmotion(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.hasEngageRootmotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasRunRootmotion(IntPtr L)
	{
		try
		{
			AliveProperty aliveProperty = (AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveProperty.hasRunRootmotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockBreakPercent(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lockBreakPercent = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockSpPercent(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lockSpPercent = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_costChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveProperty)objectTranslator.FastGetCSObj(L, 1)).costChangeEvent = (EventListHandler<AliveProperty.CostChange>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<AliveProperty.CostChange>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveProperty)objectTranslator.FastGetCSObj(L, 1)).spChangeEvent = (EventListHandler<TSpElementParams.ERecoverTagType, float, float>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<TSpElementParams.ERecoverTagType, float, float>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_RescueVal(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RescueVal = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasEngageRootmotion(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasEngageRootmotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasRunRootmotion(IntPtr L)
	{
		try
		{
			((AliveProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasRunRootmotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
