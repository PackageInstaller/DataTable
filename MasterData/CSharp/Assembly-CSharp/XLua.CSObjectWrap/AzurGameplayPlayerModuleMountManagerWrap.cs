using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMountManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MountManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 63, 1, 1);
		Utils.RegisterFunc(L, -3, "CheckCanRideMount", _m_CheckCanRideMount);
		Utils.RegisterFunc(L, -3, "CheckCanLeaveMount", _m_CheckCanLeaveMount);
		Utils.RegisterFunc(L, -3, "CheckCanChangeMountStatus", _m_CheckCanChangeMountStatus);
		Utils.RegisterFunc(L, -3, "ForceLeaveMount", _m_ForceLeaveMount);
		Utils.RegisterFunc(L, -3, "SkillLeaveMount", _m_SkillLeaveMount);
		Utils.RegisterFunc(L, -3, "HandleMountAfterSkillLeave", _m_HandleMountAfterSkillLeave);
		Utils.RegisterFunc(L, -3, "GetMountCurrentStamina", _m_GetMountCurrentStamina);
		Utils.RegisterFunc(L, -3, "GetMountMaxSatiety", _m_GetMountMaxSatiety);
		Utils.RegisterFunc(L, -3, "GetCurrentMountCurrentSatiety", _m_GetCurrentMountCurrentSatiety);
		Utils.RegisterFunc(L, -3, "GetCurrentMountMaxSatiety", _m_GetCurrentMountMaxSatiety);
		Utils.RegisterFunc(L, -3, "GetCurrentMountStaminaType", _m_GetCurrentMountStaminaType);
		Utils.RegisterFunc(L, -3, "TempDispatchRideMount", _m_TempDispatchRideMount);
		Utils.RegisterFunc(L, -3, "TempDispatchLeaveMount", _m_TempDispatchLeaveMount);
		Utils.RegisterFunc(L, -3, "CheckLongPressSwitchFly", _m_CheckLongPressSwitchFly);
		Utils.RegisterFunc(L, -3, "SetLongPressFlyTimer", _m_SetLongPressFlyTimer);
		Utils.RegisterFunc(L, -3, "StopLongPressSwitchFlyTimer", _m_StopLongPressSwitchFlyTimer);
		Utils.RegisterFunc(L, -3, "CheckCanSwitchFlyableMount", _m_CheckCanSwitchFlyableMount);
		Utils.RegisterFunc(L, -3, "SwitchNextFlyableMount", _m_SwitchNextFlyableMount);
		Utils.RegisterFunc(L, -3, "RegisterMountSnackRecoverListener", _m_RegisterMountSnackRecoverListener);
		Utils.RegisterFunc(L, -3, "UnregisterMountSnackRecoverListener", _m_UnregisterMountSnackRecoverListener);
		Utils.RegisterFunc(L, -3, "PlayMountSnackRecoverEffect", _m_PlayMountSnackRecoverEffect);
		Utils.RegisterFunc(L, -3, "ReqSetMountRoulettePosData", _m_ReqSetMountRoulettePosData);
		Utils.RegisterFunc(L, -3, "ReqRemoveMountRoulettePosData", _m_ReqRemoveMountRoulettePosData);
		Utils.RegisterFunc(L, -3, "ReqSetVehicleRoulettePos", _m_ReqSetVehicleRoulettePos);
		Utils.RegisterFunc(L, -3, "ReqRemoveVehicleRoulettePos", _m_ReqRemoveVehicleRoulettePos);
		Utils.RegisterFunc(L, -3, "ReqChangeMountStatus", _m_ReqChangeMountStatus);
		Utils.RegisterFunc(L, -3, "ReqRideMount", _m_ReqRideMount);
		Utils.RegisterFunc(L, -3, "ReqRideMountFromUI", _m_ReqRideMountFromUI);
		Utils.RegisterFunc(L, -3, "ReqLeaveMount", _m_ReqLeaveMount);
		Utils.RegisterFunc(L, -3, "ReqMountAction", _m_ReqMountAction);
		Utils.RegisterFunc(L, -3, "RegisterNetListener", _m_RegisterNetListener);
		Utils.RegisterFunc(L, -3, "RegistExtraStuff", _m_RegistExtraStuff);
		Utils.RegisterFunc(L, -3, "UnregistExtraStuff", _m_UnregistExtraStuff);
		Utils.RegisterFunc(L, -3, "OnSocket_CSProtoRideMountInfo", _m_OnSocket_CSProtoRideMountInfo);
		Utils.RegisterFunc(L, -3, "SyncMountRouletteData", _m_SyncMountRouletteData);
		Utils.RegisterFunc(L, -3, "OnSocket_SyncVehicleData", _m_OnSocket_SyncVehicleData);
		Utils.RegisterFunc(L, -3, "SyncVehicleRouletteData", _m_SyncVehicleRouletteData);
		Utils.RegisterFunc(L, -3, "GetMountRouletteDataByPos", _m_GetMountRouletteDataByPos);
		Utils.RegisterFunc(L, -3, "GetMountRouletteData", _m_GetMountRouletteData);
		Utils.RegisterFunc(L, -3, "GetRecordMountSatietyPercent", _m_GetRecordMountSatietyPercent);
		Utils.RegisterFunc(L, -3, "RecordMountSatietyPercent", _m_RecordMountSatietyPercent);
		Utils.RegisterFunc(L, -3, "GetEquipMountId", _m_GetEquipMountId);
		Utils.RegisterFunc(L, -3, "GetRideMountId", _m_GetRideMountId);
		Utils.RegisterFunc(L, -3, "CheckMountCanSkill", _m_CheckMountCanSkill);
		Utils.RegisterFunc(L, -3, "GetMountSatietyCostByType", _m_GetMountSatietyCostByType);
		Utils.RegisterFunc(L, -3, "GetRideMountStatus", _m_GetRideMountStatus);
		Utils.RegisterFunc(L, -3, "GetIsMountUnlock", _m_GetIsMountUnlock);
		Utils.RegisterFunc(L, -3, "GetIdMountSaddleUnlock", _m_GetIdMountSaddleUnlock);
		Utils.RegisterFunc(L, -3, "GetIsRouletteEmpty", _m_GetIsRouletteEmpty);
		Utils.RegisterFunc(L, -3, "GetMountSpeed", _m_GetMountSpeed);
		Utils.RegisterFunc(L, -3, "GetStatusBySpeed", _m_GetStatusBySpeed);
		Utils.RegisterFunc(L, -3, "GetOwnedMountGuidByConfigId", _m_GetOwnedMountGuidByConfigId);
		Utils.RegisterFunc(L, -3, "GetNextFlyableMountID", _m_GetNextFlyableMountID);
		Utils.RegisterFunc(L, -3, "GetRouletteFlyableMountID", _m_GetRouletteFlyableMountID);
		Utils.RegisterFunc(L, -3, "ShowFlyMountSaddle", _m_ShowFlyMountSaddle);
		Utils.RegisterFunc(L, -3, "ShowFlyMountSaddleEnqueueNoPlay", _m_ShowFlyMountSaddleEnqueueNoPlay);
		Utils.RegisterFunc(L, -3, "GetMountTypeByGuid", _m_GetMountTypeByGuid);
		Utils.RegisterFunc(L, -3, "GetMountTypeNumberByGuid", _m_GetMountTypeNumberByGuid);
		Utils.RegisterFunc(L, -3, "GetVehicleShowSpeed", _m_GetVehicleShowSpeed);
		Utils.RegisterFunc(L, -3, "CheckContainsVehicle", _m_CheckContainsVehicle);
		Utils.RegisterFunc(L, -3, "CheckContainsVehicleByCfgId", _m_CheckContainsVehicleByCfgId);
		Utils.RegisterFunc(L, -3, "GetVehicleData", _m_GetVehicleData);
		Utils.RegisterFunc(L, -3, "GetAllVehicleData", _m_GetAllVehicleData);
		Utils.RegisterFunc(L, -2, "longPressFlyTimer", _g_get_longPressFlyTimer);
		Utils.RegisterFunc(L, -1, "longPressFlyTimer", _s_set_longPressFlyTimer);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "NeedShowMount", _m_NeedShowMount_xlua_st_);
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
				MountManager o = new MountManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanRideMount(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				long playerId = LuaRef.lua_toint64(L, 2);
				ulong mountId = LuaRef.lua_touint64(L, 3);
				bool inAir = LuaRef.lua_toboolean(L, 4);
				bool value = mountManager.CheckCanRideMount(playerId, mountId, inAir);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)))
			{
				long playerId2 = LuaRef.lua_toint64(L, 2);
				ulong mountId2 = LuaRef.lua_touint64(L, 3);
				bool value2 = mountManager.CheckCanRideMount(playerId2, mountId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.CheckCanRideMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanLeaveMount(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long playerId = LuaRef.lua_toint64(L, 2);
			bool value = mountManager.CheckCanLeaveMount(playerId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanChangeMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			bool value = mountManager.CheckCanChangeMountStatus(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceLeaveMount(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceLeaveMount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SkillLeaveMount(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkillLeaveMount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleMountAfterSkillLeave(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandleMountAfterSkillLeave();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountCurrentStamina(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong rid = LuaRef.lua_touint64(L, 2);
			float mountCurrentStamina = mountManager.GetMountCurrentStamina(rid);
			LuaRef.lua_pushnumber(L, mountCurrentStamina);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountMaxSatiety(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong rid = LuaRef.lua_touint64(L, 2);
			float mountMaxSatiety = mountManager.GetMountMaxSatiety(rid);
			LuaRef.lua_pushnumber(L, mountMaxSatiety);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMountCurrentSatiety(IntPtr L)
	{
		try
		{
			float currentMountCurrentSatiety = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentMountCurrentSatiety();
			LuaRef.lua_pushnumber(L, currentMountCurrentSatiety);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMountMaxSatiety(IntPtr L)
	{
		try
		{
			float currentMountMaxSatiety = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentMountMaxSatiety();
			LuaRef.lua_pushnumber(L, currentMountMaxSatiety);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMountStaminaType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			float currerntStamina = (float)LuaRef.lua_tonumber(L, 2);
			float maxStamina = (float)LuaRef.lua_tonumber(L, 3);
			EMountStaminaType currentMountStaminaType = mountManager.GetCurrentMountStaminaType(currerntStamina, maxStamina);
			objectTranslator.Push(L, currentMountStaminaType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TempDispatchRideMount(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isForce = LuaRef.lua_toboolean(L, 2);
				mountManager.TempDispatchRideMount(isForce);
				return 0;
			}
			if (num == 1)
			{
				mountManager.TempDispatchRideMount();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.TempDispatchRideMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TempDispatchLeaveMount(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isForce = LuaRef.lua_toboolean(L, 2);
				mountManager.TempDispatchLeaveMount(isForce);
				return 0;
			}
			if (num == 1)
			{
				mountManager.TempDispatchLeaveMount();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.TempDispatchLeaveMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLongPressSwitchFly(IntPtr L)
	{
		try
		{
			bool value = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckLongPressSwitchFly();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLongPressFlyTimer(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLongPressFlyTimer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopLongPressSwitchFlyTimer(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopLongPressSwitchFlyTimer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanSwitchFlyableMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MountStore.EMountFastTakeType v);
			bool value = mountManager.CheckCanSwitchFlyableMount(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchNextFlyableMount(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SwitchNextFlyableMount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterMountSnackRecoverListener(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterMountSnackRecoverListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterMountSnackRecoverListener(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterMountSnackRecoverListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayMountSnackRecoverEffect(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong mountUid = LuaRef.lua_touint64(L, 2);
			mountManager.PlayMountSnackRecoverEffect(mountUid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetMountRoulettePosData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong petId = LuaRef.lua_touint64(L, 2);
			uint pos = LuaRef.xlua_touint(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			mountManager.ReqSetMountRoulettePosData(petId, pos, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRemoveMountRoulettePosData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			uint pos = LuaRef.xlua_touint(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			mountManager.ReqRemoveMountRoulettePosData(pos, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetVehicleRoulettePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			uint pos = LuaRef.xlua_touint(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			mountManager.ReqSetVehicleRoulettePos(guid, pos, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRemoveVehicleRoulettePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			uint pos = LuaRef.xlua_touint(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			mountManager.ReqRemoveVehicleRoulettePos(pos, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<WorldMapPlayerMountStatusType>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				mountManager.ReqChangeMountStatus(v, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<WorldMapPlayerMountStatusType>(L, 2))
			{
				objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v2);
				mountManager.ReqChangeMountStatus(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.ReqChangeMountStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRideMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<EMountPreloadSlot>(L, 7))
			{
				ulong mountId = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback = objectTranslator.GetDelegate<Action>(L, 4);
				bool doRecord = LuaRef.lua_toboolean(L, 5);
				bool inAir = LuaRef.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out EMountPreloadSlot v);
				mountManager.ReqRideMount(mountId, failCallback, successCallback, doRecord, inAir, v);
				return 0;
			}
			if (num == 6 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				ulong mountId2 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback2 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback2 = objectTranslator.GetDelegate<Action>(L, 4);
				bool doRecord2 = LuaRef.lua_toboolean(L, 5);
				bool inAir2 = LuaRef.lua_toboolean(L, 6);
				mountManager.ReqRideMount(mountId2, failCallback2, successCallback2, doRecord2, inAir2);
				return 0;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				ulong mountId3 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback3 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback3 = objectTranslator.GetDelegate<Action>(L, 4);
				bool doRecord3 = LuaRef.lua_toboolean(L, 5);
				mountManager.ReqRideMount(mountId3, failCallback3, successCallback3, doRecord3);
				return 0;
			}
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				ulong mountId4 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback4 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback4 = objectTranslator.GetDelegate<Action>(L, 4);
				mountManager.ReqRideMount(mountId4, failCallback4, successCallback4);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3))
			{
				ulong mountId5 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback5 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				mountManager.ReqRideMount(mountId5, failCallback5);
				return 0;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong mountId6 = LuaRef.lua_touint64(L, 2);
				mountManager.ReqRideMount(mountId6);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.ReqRideMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRideMountFromUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				ulong mountId = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback = objectTranslator.GetDelegate<Action>(L, 4);
				bool doRecord = LuaRef.lua_toboolean(L, 5);
				bool inAir = LuaRef.lua_toboolean(L, 6);
				mountManager.ReqRideMountFromUI(mountId, failCallback, successCallback, doRecord, inAir);
				return 0;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				ulong mountId2 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback2 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback2 = objectTranslator.GetDelegate<Action>(L, 4);
				bool doRecord2 = LuaRef.lua_toboolean(L, 5);
				mountManager.ReqRideMountFromUI(mountId2, failCallback2, successCallback2, doRecord2);
				return 0;
			}
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				ulong mountId3 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback3 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				Action successCallback3 = objectTranslator.GetDelegate<Action>(L, 4);
				mountManager.ReqRideMountFromUI(mountId3, failCallback3, successCallback3);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<int, object>>(L, 3))
			{
				ulong mountId4 = LuaRef.lua_touint64(L, 2);
				Action<int, object> failCallback4 = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				mountManager.ReqRideMountFromUI(mountId4, failCallback4);
				return 0;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong mountId5 = LuaRef.lua_touint64(L, 2);
				mountManager.ReqRideMountFromUI(mountId5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.ReqRideMountFromUI!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLeaveMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				bool isForce = LuaRef.lua_toboolean(L, 2);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				mountManager.ReqLeaveMount(isForce, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isForce2 = LuaRef.lua_toboolean(L, 2);
				mountManager.ReqLeaveMount(isForce2);
				return 0;
			}
			if (num == 1)
			{
				mountManager.ReqLeaveMount();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountManager.ReqLeaveMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqMountAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMountSatietyType v);
			mountManager.ReqMountAction(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterNetListener(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterNetListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistExtraStuff(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegistExtraStuff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregistExtraStuff(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregistExtraStuff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_CSProtoRideMountInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int protoId = LuaRef.xlua_tointeger(L, 2);
			object netInfo = objectTranslator.GetObject(L, 3, typeof(object));
			mountManager.OnSocket_CSProtoRideMountInfo(protoId, netInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMountRouletteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			PetBagInfo data = (PetBagInfo)objectTranslator.GetObject(L, 2, typeof(PetBagInfo));
			mountManager.SyncMountRouletteData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_SyncVehicleData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			int protoId = LuaRef.xlua_tointeger(L, 2);
			object netInfo = objectTranslator.GetObject(L, 3, typeof(object));
			mountManager.OnSocket_SyncVehicleData(protoId, netInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncVehicleRouletteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			SCVehicleDataSync data = (SCVehicleDataSync)objectTranslator.GetObject(L, 2, typeof(SCVehicleDataSync));
			mountManager.SyncVehicleRouletteData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountRouletteDataByPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			uint pos = LuaRef.xlua_touint(L, 2);
			objectTranslator.Get(L, 3, out EMountType val);
			ulong mountRouletteDataByPos = mountManager.GetMountRouletteDataByPos(pos, val);
			LuaRef.lua_pushuint64(L, mountRouletteDataByPos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountRouletteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMountType val);
			Dictionary<uint, ulong> mountRouletteData = mountManager.GetMountRouletteData(val);
			objectTranslator.Push(L, mountRouletteData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecordMountSatietyPercent(IntPtr L)
	{
		try
		{
			float recordMountSatietyPercent = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRecordMountSatietyPercent();
			LuaRef.lua_pushnumber(L, recordMountSatietyPercent);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordMountSatietyPercent(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float percent = (float)LuaRef.lua_tonumber(L, 2);
			mountManager.RecordMountSatietyPercent(percent);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEquipMountId(IntPtr L)
	{
		try
		{
			ulong equipMountId = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetEquipMountId();
			LuaRef.lua_pushuint64(L, equipMountId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRideMountId(IntPtr L)
	{
		try
		{
			ulong rideMountId = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRideMountId();
			LuaRef.lua_pushuint64(L, rideMountId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMountCanSkill(IntPtr L)
	{
		try
		{
			bool value = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckMountCanSkill();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountSatietyCostByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong mountId = LuaRef.lua_touint64(L, 2);
			objectTranslator.Get(L, 3, out EMountSatietyType v);
			float mountSatietyCostByType = mountManager.GetMountSatietyCostByType(mountId, v);
			LuaRef.lua_pushnumber(L, mountSatietyCostByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRideMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldMapPlayerMountStatusType rideMountStatus = ((MountManager)objectTranslator.FastGetCSObj(L, 1)).GetRideMountStatus();
			objectTranslator.Push(L, rideMountStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsMountUnlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong mountGuid = LuaRef.lua_touint64(L, 2);
			(bool, int) isMountUnlock = mountManager.GetIsMountUnlock(mountGuid);
			objectTranslator.Push(L, isMountUnlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIdMountSaddleUnlock(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint saddleId = LuaRef.xlua_touint(L, 2);
			bool idMountSaddleUnlock = mountManager.GetIdMountSaddleUnlock(saddleId);
			LuaRef.lua_pushboolean(L, idMountSaddleUnlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsRouletteEmpty(IntPtr L)
	{
		try
		{
			bool isRouletteEmpty = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsRouletteEmpty();
			LuaRef.lua_pushboolean(L, isRouletteEmpty);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountSpeed(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			float satietyPer = (float)LuaRef.lua_tonumber(L, 3);
			float mountSpeed = mountManager.GetMountSpeed(guid, satietyPer);
			LuaRef.lua_pushnumber(L, mountSpeed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStatusBySpeed(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			float speed = (float)LuaRef.lua_tonumber(L, 3);
			int statusBySpeed = mountManager.GetStatusBySpeed(guid, speed);
			LuaRef.xlua_pushinteger(L, statusBySpeed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOwnedMountGuidByConfigId(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			ulong ownedMountGuidByConfigId = mountManager.GetOwnedMountGuidByConfigId(configId);
			LuaRef.lua_pushuint64(L, ownedMountGuidByConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextFlyableMountID(IntPtr L)
	{
		try
		{
			ulong nextFlyableMountID = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNextFlyableMountID();
			LuaRef.lua_pushuint64(L, nextFlyableMountID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRouletteFlyableMountID(IntPtr L)
	{
		try
		{
			ulong rouletteFlyableMountID = ((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRouletteFlyableMountID();
			LuaRef.lua_pushuint64(L, rouletteFlyableMountID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFlyMountSaddle(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowFlyMountSaddle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFlyMountSaddleEnqueueNoPlay(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowFlyMountSaddleEnqueueNoPlay();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NeedShowMount_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountManager.NeedShowMount();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountTypeByGuid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong mountGuid = LuaRef.lua_touint64(L, 2);
			EMountType mountTypeByGuid = mountManager.GetMountTypeByGuid(mountGuid);
			objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, mountTypeByGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountTypeNumberByGuid(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong mountGuid = LuaRef.lua_touint64(L, 2);
			int mountTypeNumberByGuid = mountManager.GetMountTypeNumberByGuid(mountGuid);
			LuaRef.xlua_pushinteger(L, mountTypeNumberByGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVehicleShowSpeed(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			float vehicleShowSpeed = mountManager.GetVehicleShowSpeed(guid);
			LuaRef.lua_pushnumber(L, vehicleShowSpeed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckContainsVehicle(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong vehicleGuid = LuaRef.lua_touint64(L, 2);
			bool value = mountManager.CheckContainsVehicle(vehicleGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckContainsVehicleByCfgId(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			bool value = mountManager.CheckContainsVehicleByCfgId(configId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVehicleData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MountManager mountManager = (MountManager)objectTranslator.FastGetCSObj(L, 1);
			ulong vehicleGuid = LuaRef.lua_touint64(L, 2);
			VehicleData vehicleData = mountManager.GetVehicleData(vehicleGuid);
			objectTranslator.Push(L, vehicleData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllVehicleData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<ulong, VehicleData> allVehicleData = ((MountManager)objectTranslator.FastGetCSObj(L, 1)).GetAllVehicleData();
			objectTranslator.Push(L, allVehicleData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_longPressFlyTimer(IntPtr L)
	{
		try
		{
			MountManager mountManager = (MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, mountManager.longPressFlyTimer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_longPressFlyTimer(IntPtr L)
	{
		try
		{
			((MountManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).longPressFlyTimer = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
