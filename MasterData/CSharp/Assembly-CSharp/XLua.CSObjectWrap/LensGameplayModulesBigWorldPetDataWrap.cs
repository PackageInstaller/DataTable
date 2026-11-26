using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPetDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 30, 33, 22);
		Utils.RegisterFunc(L, -3, "GetModelPath", _m_GetModelPath);
		Utils.RegisterFunc(L, -3, "GetControllerPath", _m_GetControllerPath);
		Utils.RegisterFunc(L, -3, "RegisterPetStateChangeEvent", _m_RegisterPetStateChangeEvent);
		Utils.RegisterFunc(L, -3, "RemovePetStateChangeEvent", _m_RemovePetStateChangeEvent);
		Utils.RegisterFunc(L, -3, "RegisterHideShowStateChangeEvent", _m_RegisterHideShowStateChangeEvent);
		Utils.RegisterFunc(L, -3, "RemoveHideShowStateChangeEvent", _m_RemoveHideShowStateChangeEvent);
		Utils.RegisterFunc(L, -3, "RegisterPetBreakTargetChangeEvent", _m_RegisterPetBreakTargetChangeEvent);
		Utils.RegisterFunc(L, -3, "RemovePetBreakTargetChangeEvent", _m_RemovePetBreakTargetChangeEvent);
		Utils.RegisterFunc(L, -3, "RegisterJointStrikeTypeChangeEvent", _m_RegisterJointStrikeTypeChangeEvent);
		Utils.RegisterFunc(L, -3, "RemoveJointStrikeTypeChangeEvent", _m_RemoveJointStrikeTypeChangeEvent);
		Utils.RegisterFunc(L, -3, "SetPetState", _m_SetPetState);
		Utils.RegisterFunc(L, -3, "SetPuzzleTargetId", _m_SetPuzzleTargetId);
		Utils.RegisterFunc(L, -3, "SetIsStay", _m_SetIsStay);
		Utils.RegisterFunc(L, -3, "SetParagliderStamina", _m_SetParagliderStamina);
		Utils.RegisterFunc(L, -3, "SetIsTempStay", _m_SetIsTempStay);
		Utils.RegisterFunc(L, -3, "SetIsManualStopBT", _m_SetIsManualStopBT);
		Utils.RegisterFunc(L, -3, "SetHeroLastTarget", _m_SetHeroLastTarget);
		Utils.RegisterFunc(L, -3, "SetHeroEntity", _m_SetHeroEntity);
		Utils.RegisterFunc(L, -3, "SetLockTarget", _m_SetLockTarget);
		Utils.RegisterFunc(L, -3, "SetConfig", _m_SetConfig);
		Utils.RegisterFunc(L, -3, "GetPetResponseSkillId", _m_GetPetResponseSkillId);
		Utils.RegisterFunc(L, -3, "GetPetResponseSkillList", _m_GetPetResponseSkillList);
		Utils.RegisterFunc(L, -3, "GetPetUltimateCfgProperty", _m_GetPetUltimateCfgProperty);
		Utils.RegisterFunc(L, -3, "SetCreatePetData", _m_SetCreatePetData);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -3, "IsPresent", _m_IsPresent);
		Utils.RegisterFunc(L, -3, "IsFloatGun", _m_IsFloatGun);
		Utils.RegisterFunc(L, -3, "IsFloatGunCanBeAttacked", _m_IsFloatGunCanBeAttacked);
		Utils.RegisterFunc(L, -3, "SetWorldProperty", _m_SetWorldProperty);
		Utils.RegisterFunc(L, -2, "createPetData", _g_get_createPetData);
		Utils.RegisterFunc(L, -2, "StarColorId", _g_get_StarColorId);
		Utils.RegisterFunc(L, -2, "heroLastTarget", _g_get_heroLastTarget);
		Utils.RegisterFunc(L, -2, "isTempStay", _g_get_isTempStay);
		Utils.RegisterFunc(L, -2, "hideShowCdTime", _g_get_hideShowCdTime);
		Utils.RegisterFunc(L, -2, "hideShowIsDisable", _g_get_hideShowIsDisable);
		Utils.RegisterFunc(L, -2, "isManualStopBT", _g_get_isManualStopBT);
		Utils.RegisterFunc(L, -2, "isManualAi", _g_get_isManualAi);
		Utils.RegisterFunc(L, -2, "isHenshinSource", _g_get_isHenshinSource);
		Utils.RegisterFunc(L, -2, "isHenshinTarget", _g_get_isHenshinTarget);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "petUltimateCfgProperty", _g_get_petUltimateCfgProperty);
		Utils.RegisterFunc(L, -2, "petPuzzleStayState", _g_get_petPuzzleStayState);
		Utils.RegisterFunc(L, -2, "worldProperty", _g_get_worldProperty);
		Utils.RegisterFunc(L, -2, "dodgeCoolDown", _g_get_dodgeCoolDown);
		Utils.RegisterFunc(L, -2, "PetName", _g_get_PetName);
		Utils.RegisterFunc(L, -2, "paragliderStamina", _g_get_paragliderStamina);
		Utils.RegisterFunc(L, -2, "RebornTime", _g_get_RebornTime);
		Utils.RegisterFunc(L, -2, "PetType", _g_get_PetType);
		Utils.RegisterFunc(L, -2, "EnemyType", _g_get_EnemyType);
		Utils.RegisterFunc(L, -2, "mountStatus", _g_get_mountStatus);
		Utils.RegisterFunc(L, -2, "petState", _g_get_petState);
		Utils.RegisterFunc(L, -2, "puzzleTargetId", _g_get_puzzleTargetId);
		Utils.RegisterFunc(L, -2, "existPetBreakTarget", _g_get_existPetBreakTarget);
		Utils.RegisterFunc(L, -2, "jointStrikeType", _g_get_jointStrikeType);
		Utils.RegisterFunc(L, -2, "jointStrikeCoolDownTime", _g_get_jointStrikeCoolDownTime);
		Utils.RegisterFunc(L, -2, "flashParamMediaPackId", _g_get_flashParamMediaPackId);
		Utils.RegisterFunc(L, -2, "canOperateJumpState", _g_get_canOperateJumpState);
		Utils.RegisterFunc(L, -2, "canOperateDodge", _g_get_canOperateDodge);
		Utils.RegisterFunc(L, -2, "heroEntity", _g_get_heroEntity);
		Utils.RegisterFunc(L, -2, "isPreloadMount", _g_get_isPreloadMount);
		Utils.RegisterFunc(L, -2, "remoteSwitch", _g_get_remoteSwitch);
		Utils.RegisterFunc(L, -2, "skillMountStatus", _g_get_skillMountStatus);
		Utils.RegisterFunc(L, -1, "hideShowCdTime", _s_set_hideShowCdTime);
		Utils.RegisterFunc(L, -1, "hideShowIsDisable", _s_set_hideShowIsDisable);
		Utils.RegisterFunc(L, -1, "isManualAi", _s_set_isManualAi);
		Utils.RegisterFunc(L, -1, "isHenshinSource", _s_set_isHenshinSource);
		Utils.RegisterFunc(L, -1, "isHenshinTarget", _s_set_isHenshinTarget);
		Utils.RegisterFunc(L, -1, "petPuzzleStayState", _s_set_petPuzzleStayState);
		Utils.RegisterFunc(L, -1, "dodgeCoolDown", _s_set_dodgeCoolDown);
		Utils.RegisterFunc(L, -1, "PetName", _s_set_PetName);
		Utils.RegisterFunc(L, -1, "RebornTime", _s_set_RebornTime);
		Utils.RegisterFunc(L, -1, "PetType", _s_set_PetType);
		Utils.RegisterFunc(L, -1, "EnemyType", _s_set_EnemyType);
		Utils.RegisterFunc(L, -1, "mountStatus", _s_set_mountStatus);
		Utils.RegisterFunc(L, -1, "petState", _s_set_petState);
		Utils.RegisterFunc(L, -1, "puzzleTargetId", _s_set_puzzleTargetId);
		Utils.RegisterFunc(L, -1, "existPetBreakTarget", _s_set_existPetBreakTarget);
		Utils.RegisterFunc(L, -1, "jointStrikeType", _s_set_jointStrikeType);
		Utils.RegisterFunc(L, -1, "jointStrikeCoolDownTime", _s_set_jointStrikeCoolDownTime);
		Utils.RegisterFunc(L, -1, "flashParamMediaPackId", _s_set_flashParamMediaPackId);
		Utils.RegisterFunc(L, -1, "heroEntity", _s_set_heroEntity);
		Utils.RegisterFunc(L, -1, "isPreloadMount", _s_set_isPreloadMount);
		Utils.RegisterFunc(L, -1, "remoteSwitch", _s_set_remoteSwitch);
		Utils.RegisterFunc(L, -1, "skillMountStatus", _s_set_skillMountStatus);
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
				PetData o = new PetData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModelPath(IntPtr L)
	{
		try
		{
			string modelPath = ((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetModelPath();
			Lua.lua_pushstring(L, modelPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetControllerPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AnimatorControllerType v);
			string controllerPath = petData.GetControllerPath(v);
			Lua.lua_pushstring(L, controllerPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPetStateChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			petData.RegisterPetStateChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePetStateChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			petData.RemovePetStateChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterHideShowStateChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			petData.RegisterHideShowStateChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveHideShowStateChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			petData.RemoveHideShowStateChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPetBreakTargetChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			petData.RegisterPetBreakTargetChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePetBreakTargetChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			petData.RemovePetBreakTargetChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterJointStrikeTypeChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action<EPetJoinStrikeType, EPetJoinStrikeType> action = objectTranslator.GetDelegate<Action<EPetJoinStrikeType, EPetJoinStrikeType>>(L, 2);
			petData.RegisterJointStrikeTypeChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveJointStrikeTypeChangeEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			Action<EPetJoinStrikeType, EPetJoinStrikeType> action = objectTranslator.GetDelegate<Action<EPetJoinStrikeType, EPetJoinStrikeType>>(L, 2);
			petData.RemoveJointStrikeTypeChangeEvent(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetState(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petState = LuaRef.xlua_tointeger(L, 2);
			petData.SetPetState(petState);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPuzzleTargetId(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petState = LuaRef.xlua_tointeger(L, 2);
			int targetId = LuaRef.xlua_tointeger(L, 3);
			petData.SetPuzzleTargetId(petState, targetId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsStay(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isStay = LuaRef.lua_toboolean(L, 2);
			petData.SetIsStay(isStay);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetParagliderStamina(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float paragliderStamina = (float)LuaRef.lua_tonumber(L, 2);
			petData.SetParagliderStamina(paragliderStamina);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsTempStay(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isTempStay = LuaRef.lua_toboolean(L, 2);
			petData.SetIsTempStay(isTempStay);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsManualStopBT(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isManualStopBT = LuaRef.lua_toboolean(L, 2);
			petData.SetIsManualStopBT(isManualStopBT);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroLastTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle heroLastTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petData.SetHeroLastTarget(heroLastTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle heroEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petData.SetHeroEntity(heroEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLockTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle lockTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petData.SetLockTarget(lockTarget);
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
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDPet v);
			petData.SetConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetResponseSkillId(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetResponseSkillId(out var slot1Id, out var slot2Id);
			LuaRef.xlua_pushinteger(L, slot1Id);
			LuaRef.xlua_pushinteger(L, slot2Id);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetResponseSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			List<SkillProperty.Skill> list = (List<SkillProperty.Skill>)objectTranslator.GetObject(L, 2, typeof(List<SkillProperty.Skill>));
			int petResponseSkillList = petData.GetPetResponseSkillList(list);
			LuaRef.xlua_pushinteger(L, petResponseSkillList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetUltimateCfgProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool nullAlloc = LuaRef.lua_toboolean(L, 2);
				PetUltimateCfgProperty petUltimateCfgProperty = petData.GetPetUltimateCfgProperty(nullAlloc);
				objectTranslator.Push(L, petUltimateCfgProperty);
				return 1;
			}
			if (num == 1)
			{
				PetUltimateCfgProperty petUltimateCfgProperty2 = petData.GetPetUltimateCfgProperty();
				objectTranslator.Push(L, petUltimateCfgProperty2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetData.GetPetUltimateCfgProperty!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCreatePetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityManager.CreatePetData v);
			petData.SetCreatePetData(v);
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
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPresent(IntPtr L)
	{
		try
		{
			bool value = ((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPresent();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFloatGun(IntPtr L)
	{
		try
		{
			bool value = ((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFloatGun();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFloatGunCanBeAttacked(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECampType v);
			bool value = petData.IsFloatGunCanBeAttacked(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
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
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldProperty = LuaRef.xlua_tointeger(L, 2);
			petData.SetWorldProperty(worldProperty);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_createPetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.createPetData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StarColorId(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.StarColorId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroLastTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.heroLastTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isTempStay(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isTempStay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hideShowCdTime(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.hideShowCdTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hideShowIsDisable(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.hideShowIsDisable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isManualStopBT(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isManualStopBT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isManualAi(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isManualAi);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHenshinSource(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isHenshinSource);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHenshinTarget(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isHenshinTarget);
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
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petUltimateCfgProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.petUltimateCfgProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petPuzzleStayState(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.petPuzzleStayState);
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
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.worldProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dodgeCoolDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.dodgeCoolDown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetName(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petData.PetName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_paragliderStamina(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.paragliderStamina);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RebornTime(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.RebornTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetType(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.PetType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnemyType(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.EnemyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.mountStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petState(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.petState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_puzzleTargetId(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.puzzleTargetId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_existPetBreakTarget(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.existPetBreakTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jointStrikeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.jointStrikeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jointStrikeCoolDownTime(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.jointStrikeCoolDownTime);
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
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.flashParamMediaPackId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canOperateJumpState(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.canOperateJumpState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canOperateDodge(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.canOperateDodge);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.heroEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPreloadMount(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isPreloadMount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_remoteSwitch(IntPtr L)
	{
		try
		{
			PetData petData = (PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.remoteSwitch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.skillMountStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hideShowCdTime(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hideShowCdTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hideShowIsDisable(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hideShowIsDisable = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isManualAi(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isManualAi = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isHenshinSource(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isHenshinSource = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isHenshinTarget(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isHenshinTarget = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petPuzzleStayState(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petPuzzleStayState = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dodgeCoolDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetData)objectTranslator.FastGetCSObj(L, 1)).dodgeCoolDown = (CoolDown)objectTranslator.GetObject(L, 2, typeof(CoolDown));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_PetName(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_RebornTime(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RebornTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_PetType(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EnemyType(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnemyType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			petData.mountStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petState(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petState = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_puzzleTargetId(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).puzzleTargetId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_existPetBreakTarget(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).existPetBreakTarget = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jointStrikeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetData petData = (PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPetJoinStrikeType v);
			petData.jointStrikeType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jointStrikeCoolDownTime(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).jointStrikeCoolDownTime = (float)LuaRef.lua_tonumber(L, 2);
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
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flashParamMediaPackId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetData)objectTranslator.FastGetCSObj(L, 1)).heroEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPreloadMount(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPreloadMount = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_remoteSwitch(IntPtr L)
	{
		try
		{
			((PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).remoteSwitch = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetData)objectTranslator.FastGetCSObj(L, 1)).skillMountStatus = (List<WorldMapPlayerMountStatusType>)objectTranslator.GetObject(L, 2, typeof(List<WorldMapPlayerMountStatusType>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
