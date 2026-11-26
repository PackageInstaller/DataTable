using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 43, 30, 11);
		Utils.RegisterFunc(L, -3, "UpdateCatchCoolDown", _m_UpdateCatchCoolDown);
		Utils.RegisterFunc(L, -3, "SetSetCDTime", _m_SetSetCDTime);
		Utils.RegisterFunc(L, -3, "AddDecryptPetEntityID", _m_AddDecryptPetEntityID);
		Utils.RegisterFunc(L, -3, "RemoveDecryptPetEntityID", _m_RemoveDecryptPetEntityID);
		Utils.RegisterFunc(L, -3, "HaveDecryptPetEntity", _m_HaveDecryptPetEntity);
		Utils.RegisterFunc(L, -3, "GetDecryptPetEntityIDList", _m_GetDecryptPetEntityIDList);
		Utils.RegisterFunc(L, -3, "AddPlayerSkillInputIgnore", _m_AddPlayerSkillInputIgnore);
		Utils.RegisterFunc(L, -3, "RemovePlayerSkillInputIgnore", _m_RemovePlayerSkillInputIgnore);
		Utils.RegisterFunc(L, -3, "CanPlayerSkillInput", _m_CanPlayerSkillInput);
		Utils.RegisterFunc(L, -3, "SetRemovePlayerSkillInputIgnoreCallback", _m_SetRemovePlayerSkillInputIgnoreCallback);
		Utils.RegisterFunc(L, -3, "SetRemovePlayerSkillInputAxis", _m_SetRemovePlayerSkillInputAxis);
		Utils.RegisterFunc(L, -3, "SetControllingEntity", _m_SetControllingEntity);
		Utils.RegisterFunc(L, -3, "SetMountEntity", _m_SetMountEntity);
		Utils.RegisterFunc(L, -3, "AddChildEntity", _m_AddChildEntity);
		Utils.RegisterFunc(L, -3, "RemoveChildEntity", _m_RemoveChildEntity);
		Utils.RegisterFunc(L, -3, "SetMaxSwitchEnergyPoint", _m_SetMaxSwitchEnergyPoint);
		Utils.RegisterFunc(L, -3, "SetExtraSwitchEnergyPoint", _m_SetExtraSwitchEnergyPoint);
		Utils.RegisterFunc(L, -3, "AddExtraSwitchEnergyPoint", _m_AddExtraSwitchEnergyPoint);
		Utils.RegisterFunc(L, -3, "SetSwitchEnergyRecoverTime", _m_SetSwitchEnergyRecoverTime);
		Utils.RegisterFunc(L, -3, "SetSwitchCDRemainTime", _m_SetSwitchCDRemainTime);
		Utils.RegisterFunc(L, -3, "SetIsInSwitchStateCD", _m_SetIsInSwitchStateCD);
		Utils.RegisterFunc(L, -3, "SetPlayerOriginMoveAxis", _m_SetPlayerOriginMoveAxis);
		Utils.RegisterFunc(L, -3, "SetPlayerMoveAxis", _m_SetPlayerMoveAxis);
		Utils.RegisterFunc(L, -3, "SetExtraSwitchEnergyRecoverTimePrecent", _m_SetExtraSwitchEnergyRecoverTimePrecent);
		Utils.RegisterFunc(L, -3, "AddExtraSwitchEnergyRecoverTimePrecent", _m_AddExtraSwitchEnergyRecoverTimePrecent);
		Utils.RegisterFunc(L, -3, "ModifySwitchEnergyPoint", _m_ModifySwitchEnergyPoint);
		Utils.RegisterFunc(L, -3, "SetSwitchEnergyPoint", _m_SetSwitchEnergyPoint);
		Utils.RegisterFunc(L, -3, "SetLastEnergyPointRecoverTime", _m_SetLastEnergyPointRecoverTime);
		Utils.RegisterFunc(L, -3, "SetIsInBattleState", _m_SetIsInBattleState);
		Utils.RegisterFunc(L, -3, "SetLastEnterBattleTime", _m_SetLastEnterBattleTime);
		Utils.RegisterFunc(L, -3, "SetPlayerControl", _m_SetPlayerControl);
		Utils.RegisterFunc(L, -3, "SetPlayerIndex", _m_SetPlayerIndex);
		Utils.RegisterFunc(L, -3, "SetPlayerInStory", _m_SetPlayerInStory);
		Utils.RegisterFunc(L, -3, "SetRidePos", _m_SetRidePos);
		Utils.RegisterFunc(L, -3, "GetRidePos", _m_GetRidePos);
		Utils.RegisterFunc(L, -3, "SetPlayerMouseLock", _m_SetPlayerMouseLock);
		Utils.RegisterFunc(L, -3, "SetPlayerWalkMoveLock", _m_SetPlayerWalkMoveLock);
		Utils.RegisterFunc(L, -3, "SetOnWalk", _m_SetOnWalk);
		Utils.RegisterFunc(L, -3, "SetPlayerCamp", _m_SetPlayerCamp);
		Utils.RegisterFunc(L, -3, "SetPlayerNetworkState", _m_SetPlayerNetworkState);
		Utils.RegisterFunc(L, -3, "AddTempAiPath", _m_AddTempAiPath);
		Utils.RegisterFunc(L, -3, "GetTempAiPathList", _m_GetTempAiPathList);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "controllingEntity", _g_get_controllingEntity);
		Utils.RegisterFunc(L, -2, "setDefaultListenerTransformation", _g_get_setDefaultListenerTransformation);
		Utils.RegisterFunc(L, -2, "childEntities", _g_get_childEntities);
		Utils.RegisterFunc(L, -2, "unitConfig", _g_get_unitConfig);
		Utils.RegisterFunc(L, -2, "switchEnergyPoint", _g_get_switchEnergyPoint);
		Utils.RegisterFunc(L, -2, "isInSwitchCD", _g_get_isInSwitchCD);
		Utils.RegisterFunc(L, -2, "catchCdTime", _g_get_catchCdTime);
		Utils.RegisterFunc(L, -2, "petIsShow", _g_get_petIsShow);
		Utils.RegisterFunc(L, -2, "catchCoolDown", _g_get_catchCoolDown);
		Utils.RegisterFunc(L, -2, "catchCd", _g_get_catchCd);
		Utils.RegisterFunc(L, -2, "switchCDRemainTime", _g_get_switchCDRemainTime);
		Utils.RegisterFunc(L, -2, "playerMoveAxis", _g_get_playerMoveAxis);
		Utils.RegisterFunc(L, -2, "playerOriginMoveAxis", _g_get_playerOriginMoveAxis);
		Utils.RegisterFunc(L, -2, "maxSwitchEnergyPoint", _g_get_maxSwitchEnergyPoint);
		Utils.RegisterFunc(L, -2, "lastEnergyPointRecoverTime", _g_get_lastEnergyPointRecoverTime);
		Utils.RegisterFunc(L, -2, "isInBattleSwtichState", _g_get_isInBattleSwtichState);
		Utils.RegisterFunc(L, -2, "lastEnterBattleTime", _g_get_lastEnterBattleTime);
		Utils.RegisterFunc(L, -2, "kiBoCostRecoverPer", _g_get_kiBoCostRecoverPer);
		Utils.RegisterFunc(L, -2, "kiBoCostRecoverState", _g_get_kiBoCostRecoverState);
		Utils.RegisterFunc(L, -2, "onWalk", _g_get_onWalk);
		Utils.RegisterFunc(L, -2, "playerControl", _g_get_playerControl);
		Utils.RegisterFunc(L, -2, "switchEnergyRecoverTime", _g_get_switchEnergyRecoverTime);
		Utils.RegisterFunc(L, -2, "playerInStory", _g_get_playerInStory);
		Utils.RegisterFunc(L, -2, "playerMouseLock", _g_get_playerMouseLock);
		Utils.RegisterFunc(L, -2, "playerWalkMoveLock", _g_get_playerWalkMoveLock);
		Utils.RegisterFunc(L, -2, "mountEntity", _g_get_mountEntity);
		Utils.RegisterFunc(L, -2, "isMainPlayer", _g_get_isMainPlayer);
		Utils.RegisterFunc(L, -2, "playerIndex", _g_get_playerIndex);
		Utils.RegisterFunc(L, -2, "doubleJump", _g_get_doubleJump);
		Utils.RegisterFunc(L, -2, "CatchCDBreakUpdate", _g_get_CatchCDBreakUpdate);
		Utils.RegisterFunc(L, -1, "controllingEntity", _s_set_controllingEntity);
		Utils.RegisterFunc(L, -1, "setDefaultListenerTransformation", _s_set_setDefaultListenerTransformation);
		Utils.RegisterFunc(L, -1, "childEntities", _s_set_childEntities);
		Utils.RegisterFunc(L, -1, "petIsShow", _s_set_petIsShow);
		Utils.RegisterFunc(L, -1, "kiBoCostRecoverPer", _s_set_kiBoCostRecoverPer);
		Utils.RegisterFunc(L, -1, "kiBoCostRecoverState", _s_set_kiBoCostRecoverState);
		Utils.RegisterFunc(L, -1, "isMainPlayer", _s_set_isMainPlayer);
		Utils.RegisterFunc(L, -1, "playerIndex", _s_set_playerIndex);
		Utils.RegisterFunc(L, -1, "doubleJump", _s_set_doubleJump);
		Utils.RegisterFunc(L, -1, "CatchCDBreakUpdate", _s_set_CatchCDBreakUpdate);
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
				PlayerData o = new PlayerData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayerData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCatchCoolDown(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			playerData.UpdateCatchCoolDown(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSetCDTime(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSetCDTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDecryptPetEntityID(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityID = LuaRef.xlua_tointeger(L, 2);
			playerData.AddDecryptPetEntityID(entityID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDecryptPetEntityID(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityID = LuaRef.xlua_tointeger(L, 2);
			playerData.RemoveDecryptPetEntityID(entityID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveDecryptPetEntity(IntPtr L)
	{
		try
		{
			bool value = ((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HaveDecryptPetEntity();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDecryptPetEntityIDList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<int> decryptPetEntityIDList = ((PlayerData)objectTranslator.FastGetCSObj(L, 1)).GetDecryptPetEntityIDList();
			objectTranslator.PushAny(L, decryptPetEntityIDList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlayerSkillInputIgnore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerInputType v);
			int value = playerData.AddPlayerSkillInputIgnore(v);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayerSkillInputIgnore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerInputType v);
			int handle = LuaRef.xlua_tointeger(L, 3);
			playerData.RemovePlayerSkillInputIgnore(v, handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanPlayerSkillInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerInputType v);
			bool value = playerData.CanPlayerSkillInput(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRemovePlayerSkillInputIgnoreCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			Action<Vector2> callback = objectTranslator.GetDelegate<Action<Vector2>>(L, 2);
			objectTranslator.Get(L, 3, out Vector2 val);
			playerData.SetRemovePlayerSkillInputIgnoreCallback(callback, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRemovePlayerSkillInputAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			playerData.SetRemovePlayerSkillInputAxis(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerData.SetControllingEntity(controllingEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMountEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle mountEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerData.SetMountEntity(mountEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddChildEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerData.AddChildEntity(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveChildEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerData.RemoveChildEntity(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMaxSwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int maxSwitchEnergyPoint = LuaRef.xlua_tointeger(L, 2);
			playerData.SetMaxSwitchEnergyPoint(maxSwitchEnergyPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExtraSwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int extraSwitchEnergyPoint = LuaRef.xlua_tointeger(L, 2);
			playerData.SetExtraSwitchEnergyPoint(extraSwitchEnergyPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddExtraSwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int delta = LuaRef.xlua_tointeger(L, 2);
			playerData.AddExtraSwitchEnergyPoint(delta);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSwitchEnergyRecoverTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			playerData.SetSwitchEnergyRecoverTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSwitchCDRemainTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float switchCDRemainTime = (float)LuaRef.lua_tonumber(L, 2);
			playerData.SetSwitchCDRemainTime(switchCDRemainTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsInSwitchStateCD(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isInSwitchStateCD = LuaRef.lua_toboolean(L, 2);
			playerData.SetIsInSwitchStateCD(isInSwitchStateCD);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerOriginMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			playerData.SetPlayerOriginMoveAxis(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			playerData.SetPlayerMoveAxis(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExtraSwitchEnergyRecoverTimePrecent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			playerData.SetExtraSwitchEnergyRecoverTimePrecent(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddExtraSwitchEnergyRecoverTimePrecent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			playerData.AddExtraSwitchEnergyRecoverTimePrecent(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ModifySwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int delta = LuaRef.xlua_tointeger(L, 2);
			playerData.ModifySwitchEnergyPoint(delta);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int switchEnergyPoint = LuaRef.xlua_tointeger(L, 2);
			playerData.SetSwitchEnergyPoint(switchEnergyPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastEnergyPointRecoverTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			playerData.SetLastEnergyPointRecoverTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsInBattleState(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isInBattleState = LuaRef.lua_toboolean(L, 2);
			playerData.SetIsInBattleState(isInBattleState);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastEnterBattleTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			playerData.SetLastEnterBattleTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerControl(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool playerControl = LuaRef.lua_toboolean(L, 2);
			playerData.SetPlayerControl(playerControl);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerIndex(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerIndex = LuaRef.xlua_tointeger(L, 2);
			playerData.SetPlayerIndex(playerIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerInStory(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool playerInStory = LuaRef.lua_toboolean(L, 2);
			playerData.SetPlayerInStory(playerInStory);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRidePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			playerData.SetRidePos(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRidePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 ridePos = ((PlayerData)objectTranslator.FastGetCSObj(L, 1)).GetRidePos();
			objectTranslator.PushUnityEngineVector3(L, ridePos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerMouseLock(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool playerMouseLock = LuaRef.lua_toboolean(L, 2);
			playerData.SetPlayerMouseLock(playerMouseLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerWalkMoveLock(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool playerWalkMoveLock = LuaRef.lua_toboolean(L, 2);
			playerData.SetPlayerWalkMoveLock(playerWalkMoveLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnWalk(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool onWalk = LuaRef.lua_toboolean(L, 2);
			playerData.SetOnWalk(onWalk);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerCamp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECampType v);
			playerData.SetPlayerCamp(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerNetworkState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerNetworkState v);
			playerData.SetPlayerNetworkState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTempAiPath(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long hashCode = LuaRef.lua_toint64(L, 2);
			playerData.AddTempAiPath(hashCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTempAiPathList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<long> tempAiPathList = ((PlayerData)objectTranslator.FastGetCSObj(L, 1)).GetTempAiPathList();
			objectTranslator.Push(L, tempAiPathList);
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
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerData.controllingEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setDefaultListenerTransformation(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.setDefaultListenerTransformation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_childEntities(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerData.childEntities);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerData.unitConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerData.switchEnergyPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInSwitchCD(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.isInSwitchCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchCdTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.catchCdTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petIsShow(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.petIsShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchCoolDown(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.catchCoolDown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchCd(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.catchCd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchCDRemainTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.switchCDRemainTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerData.playerMoveAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerOriginMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, playerData.playerOriginMoveAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxSwitchEnergyPoint(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerData.maxSwitchEnergyPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastEnergyPointRecoverTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.lastEnergyPointRecoverTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInBattleSwtichState(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.isInBattleSwtichState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastEnterBattleTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.lastEnterBattleTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoCostRecoverPer(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.kiBoCostRecoverPer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoCostRecoverState(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerData.kiBoCostRecoverState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onWalk(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.onWalk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerControl(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.playerControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchEnergyRecoverTime(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playerData.switchEnergyRecoverTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerInStory(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.playerInStory);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerMouseLock(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.playerMouseLock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerWalkMoveLock(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.playerWalkMoveLock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerData playerData = (PlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerData.mountEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMainPlayer(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.isMainPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerIndex(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerData.playerIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_doubleJump(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.doubleJump);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CatchCDBreakUpdate(IntPtr L)
	{
		try
		{
			PlayerData playerData = (PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerData.CatchCDBreakUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_controllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayerData)objectTranslator.FastGetCSObj(L, 1)).controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setDefaultListenerTransformation(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).setDefaultListenerTransformation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_childEntities(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayerData)objectTranslator.FastGetCSObj(L, 1)).childEntities = (List<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(List<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petIsShow(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petIsShow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoCostRecoverPer(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).kiBoCostRecoverPer = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoCostRecoverState(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).kiBoCostRecoverState = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isMainPlayer(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isMainPlayer = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playerIndex(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playerIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_doubleJump(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).doubleJump = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CatchCDBreakUpdate(IntPtr L)
	{
		try
		{
			((PlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CatchCDBreakUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
