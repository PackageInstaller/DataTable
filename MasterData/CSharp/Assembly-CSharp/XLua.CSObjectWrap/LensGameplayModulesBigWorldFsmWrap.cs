using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldFsmWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Fsm);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 65, 14, 7);
		Utils.RegisterFunc(L, -3, "IsFlying", _m_IsFlying);
		Utils.RegisterFunc(L, -3, "IsKiboCatchAim", _m_IsKiboCatchAim);
		Utils.RegisterFunc(L, -3, "IsMonsterFlying", _m_IsMonsterFlying);
		Utils.RegisterFunc(L, -3, "IsSwimming", _m_IsSwimming);
		Utils.RegisterFunc(L, -3, "IsMountSwimming", _m_IsMountSwimming);
		Utils.RegisterFunc(L, -3, "Jump", _m_Jump);
		Utils.RegisterFunc(L, -3, "IsObstacleCrossing", _m_IsObstacleCrossing);
		Utils.RegisterFunc(L, -3, "CanKiboAim", _m_CanKiboAim);
		Utils.RegisterFunc(L, -3, "JumpForWorldInteract", _m_JumpForWorldInteract);
		Utils.RegisterFunc(L, -3, "IsMountMoving", _m_IsMountMoving);
		Utils.RegisterFunc(L, -3, "IsIdleOrMoving", _m_IsIdleOrMoving);
		Utils.RegisterFunc(L, -3, "EnableCameraDirectionAssist", _m_EnableCameraDirectionAssist);
		Utils.RegisterFunc(L, -3, "Collection", _m_Collection);
		Utils.RegisterFunc(L, -3, "IsRideOn", _m_IsRideOn);
		Utils.RegisterFunc(L, -3, "IsRideOff", _m_IsRideOff);
		Utils.RegisterFunc(L, -3, "IsSprint", _m_IsSprint);
		Utils.RegisterFunc(L, -3, "IsSkill", _m_IsSkill);
		Utils.RegisterFunc(L, -3, "IsAllowIK", _m_IsAllowIK);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "ResetDefaultParameter", _m_ResetDefaultParameter);
		Utils.RegisterFunc(L, -3, "RefreshFsmConfig", _m_RefreshFsmConfig);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "UpdateStateConditionsParallel", _m_UpdateStateConditionsParallel);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "FixedUpdate", _m_FixedUpdate);
		Utils.RegisterFunc(L, -3, "LateFixedUpdate", _m_LateFixedUpdate);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -3, "ChangeState", _m_ChangeState);
		Utils.RegisterFunc(L, -3, "ChangeStateParallel", _m_ChangeStateParallel);
		Utils.RegisterFunc(L, -3, "UnequalJudgment", _m_UnequalJudgment);
		Utils.RegisterFunc(L, -3, "ForceChangeState", _m_ForceChangeState);
		Utils.RegisterFunc(L, -3, "ForceChangeStateParallel", _m_ForceChangeStateParallel);
		Utils.RegisterFunc(L, -3, "UpdateMovementDirectionType", _m_UpdateMovementDirectionType);
		Utils.RegisterFunc(L, -3, "ForceChangeStateParallelWithCanTransition", _m_ForceChangeStateParallelWithCanTransition);
		Utils.RegisterFunc(L, -3, "ChangeStateFromService", _m_ChangeStateFromService);
		Utils.RegisterFunc(L, -3, "AddOnStateEnterHandler", _m_AddOnStateEnterHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnStateEnterHandler", _m_RemoveOnStateEnterHandler);
		Utils.RegisterFunc(L, -3, "GetCurrentStateType", _m_GetCurrentStateType);
		Utils.RegisterFunc(L, -3, "GetPreviousState", _m_GetPreviousState);
		Utils.RegisterFunc(L, -3, "GetCurrentStateIndex", _m_GetCurrentStateIndex);
		Utils.RegisterFunc(L, -3, "GetCurrentState", _m_GetCurrentState);
		Utils.RegisterFunc(L, -3, "CanEnter", _m_CanEnter);
		Utils.RegisterFunc(L, -3, "CanMoveRotateModeSetting", _m_CanMoveRotateModeSetting);
		Utils.RegisterFunc(L, -3, "SetStateMoveRotateMode", _m_SetStateMoveRotateMode);
		Utils.RegisterFunc(L, -3, "UnSetStateMoveRotateMode", _m_UnSetStateMoveRotateMode);
		Utils.RegisterFunc(L, -3, "CheckStateTransitionValidity", _m_CheckStateTransitionValidity);
		Utils.RegisterFunc(L, -3, "HasState", _m_HasState);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "GetTrigger", _m_GetTrigger);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "GetInteger", _m_GetInteger);
		Utils.RegisterFunc(L, -3, "SetInteger", _m_SetInteger);
		Utils.RegisterFunc(L, -3, "SetBool", _m_SetBool);
		Utils.RegisterFunc(L, -3, "GetIndex", _m_GetIndex);
		Utils.RegisterFunc(L, -3, "SetTrigger", _m_SetTrigger);
		Utils.RegisterFunc(L, -3, "SetFloat", _m_SetFloat);
		Utils.RegisterFunc(L, -3, "GetParameterType", _m_GetParameterType);
		Utils.RegisterFunc(L, -3, "Translate", _m_Translate);
		Utils.RegisterFunc(L, -3, "TranslateTransform", _m_TranslateTransform);
		Utils.RegisterFunc(L, -3, "UpdateRotation", _m_UpdateRotation);
		Utils.RegisterFunc(L, -3, "SetPose", _m_SetPose);
		Utils.RegisterFunc(L, -3, "GetPose", _m_GetPose);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput", _m_HandlePlayerInput);
		Utils.RegisterFunc(L, -3, "SetPause", _m_SetPause);
		Utils.RegisterFunc(L, -2, "lockState", _g_get_lockState);
		Utils.RegisterFunc(L, -2, "fsmConfig", _g_get_fsmConfig);
		Utils.RegisterFunc(L, -2, "currentFsmStateType", _g_get_currentFsmStateType);
		Utils.RegisterFunc(L, -2, "currentState", _g_get_currentState);
		Utils.RegisterFunc(L, -2, "states", _g_get_states);
		Utils.RegisterFunc(L, -2, "transitions", _g_get_transitions);
		Utils.RegisterFunc(L, -2, "globalData", _g_get_globalData);
		Utils.RegisterFunc(L, -2, "Paused", _g_get_Paused);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "onStateEnterHandler", _g_get_onStateEnterHandler);
		Utils.RegisterFunc(L, -2, "onStateLeaveHandler", _g_get_onStateLeaveHandler);
		Utils.RegisterFunc(L, -2, "updateMode", _g_get_updateMode);
		Utils.RegisterFunc(L, -2, "anyStates", _g_get_anyStates);
		Utils.RegisterFunc(L, -1, "lockState", _s_set_lockState);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "onStateEnterHandler", _s_set_onStateEnterHandler);
		Utils.RegisterFunc(L, -1, "onStateLeaveHandler", _s_set_onStateLeaveHandler);
		Utils.RegisterFunc(L, -1, "updateMode", _s_set_updateMode);
		Utils.RegisterFunc(L, -1, "anyStates", _s_set_anyStates);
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
				Fsm o = new Fsm();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFlying(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFlying();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsKiboCatchAim(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsKiboCatchAim();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMonsterFlying(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMonsterFlying();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSwimming(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsSwimming();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMountSwimming(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMountSwimming();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Jump(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Jump();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsObstacleCrossing(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsObstacleCrossing();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanKiboAim(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanKiboAim();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpForWorldInteract(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).JumpForWorldInteract();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMountMoving(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMountMoving();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsIdleOrMoving(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsIdleOrMoving();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableCameraDirectionAssist(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnableCameraDirectionAssist();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Collection(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Collection();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRideOn(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRideOn();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRideOff(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRideOff();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSprint(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsSprint();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSkill(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsSkill();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAllowIK(IntPtr L)
	{
		try
		{
			bool value = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAllowIK();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			fsm.Ctor(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			fsm.Initialize(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDefaultParameter(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDefaultParameter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshFsmConfig(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshFsmConfig();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			fsm.Update(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStateConditionsParallel(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStateConditionsParallel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FixedUpdate(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FixedUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateFixedUpdate(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateFixedUpdate();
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
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<IFsmArgs>(L, 3))
			{
				long stateId = LuaRef.lua_toint64(L, 2);
				IFsmArgs args = (IFsmArgs)objectTranslator.GetObject(L, 3, typeof(IFsmArgs));
				bool value = fsm.ChangeState(stateId, args);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				long stateId2 = LuaRef.lua_toint64(L, 2);
				bool value2 = fsm.ChangeState(stateId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EFsmStateType>(L, 2) && objectTranslator.Assignable<IFsmArgs>(L, 3))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val);
				IFsmArgs args2 = (IFsmArgs)objectTranslator.GetObject(L, 3, typeof(IFsmArgs));
				bool value3 = fsm.ChangeState(val, args2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EFsmStateType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val2);
				bool value4 = fsm.ChangeState(val2);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.ChangeState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeStateParallel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<IFsmArgs>(L, 3))
			{
				long stateId = LuaRef.lua_toint64(L, 2);
				IFsmArgs args = (IFsmArgs)objectTranslator.GetObject(L, 3, typeof(IFsmArgs));
				bool value = fsm.ChangeStateParallel(stateId, args);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				long stateId2 = LuaRef.lua_toint64(L, 2);
				bool value2 = fsm.ChangeStateParallel(stateId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EFsmStateType>(L, 2) && objectTranslator.Assignable<IFsmArgs>(L, 3))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val);
				IFsmArgs args2 = (IFsmArgs)objectTranslator.GetObject(L, 3, typeof(IFsmArgs));
				bool value3 = fsm.ChangeStateParallel(val, args2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EFsmStateType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val2);
				bool value4 = fsm.ChangeStateParallel(val2);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.ChangeStateParallel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnequalJudgment(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			bool value = fsm.UnequalJudgment(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceChangeState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EFsmStateType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<IFsmArgs>(L, 4))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val);
				bool checkEnterAndLeave = LuaRef.lua_toboolean(L, 3);
				IFsmArgs args = (IFsmArgs)objectTranslator.GetObject(L, 4, typeof(IFsmArgs));
				bool value = fsm.ForceChangeState(val, checkEnterAndLeave, args);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EFsmStateType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val2);
				bool checkEnterAndLeave2 = LuaRef.lua_toboolean(L, 3);
				bool value2 = fsm.ForceChangeState(val2, checkEnterAndLeave2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EFsmStateType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val3);
				bool value3 = fsm.ForceChangeState(val3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.ForceChangeState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceChangeStateParallel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EFsmStateType>(L, 2) && objectTranslator.Assignable<IFsmArgs>(L, 3))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val);
				IFsmArgs args = (IFsmArgs)objectTranslator.GetObject(L, 3, typeof(IFsmArgs));
				bool value = fsm.ForceChangeStateParallel(val, args);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EFsmStateType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val2);
				bool value2 = fsm.ForceChangeStateParallel(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.ForceChangeStateParallel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateMovementDirectionType(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateMovementDirectionType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceChangeStateParallelWithCanTransition(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceChangeStateParallelWithCanTransition();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeStateFromService(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EFsmStateType>(L, 2) && objectTranslator.Assignable<EFsmStateType>(L, 3) && objectTranslator.Assignable<IFsmArgs>(L, 4))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val);
				objectTranslator.Get(L, 3, out EFsmStateType val2);
				IFsmArgs args = (IFsmArgs)objectTranslator.GetObject(L, 4, typeof(IFsmArgs));
				fsm.ChangeStateFromService(val, val2, args);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EFsmStateType>(L, 2) && objectTranslator.Assignable<EFsmStateType>(L, 3))
			{
				objectTranslator.Get(L, 2, out EFsmStateType val3);
				objectTranslator.Get(L, 3, out EFsmStateType val4);
				fsm.ChangeStateFromService(val3, val4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.ChangeStateFromService!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnStateEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			Action<int> handle = objectTranslator.GetDelegate<Action<int>>(L, 2);
			fsm.AddOnStateEnterHandler(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnStateEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			Action<int> handle = objectTranslator.GetDelegate<Action<int>>(L, 2);
			fsm.RemoveOnStateEnterHandler(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EFsmStateType currentStateType = ((Fsm)objectTranslator.FastGetCSObj(L, 1)).GetCurrentStateType();
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, currentStateType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreviousState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EFsmStateType previousState = ((Fsm)objectTranslator.FastGetCSObj(L, 1)).GetPreviousState();
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, previousState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStateIndex(IntPtr L)
	{
		try
		{
			int currentStateIndex = ((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentStateIndex();
			LuaRef.xlua_pushinteger(L, currentStateIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IFsmState currentState = ((Fsm)objectTranslator.FastGetCSObj(L, 1)).GetCurrentState();
			objectTranslator.PushAny(L, currentState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAliveUnitStateMachineType v);
			bool value = fsm.CanEnter(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanMoveRotateModeSetting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESettingType v);
			bool value = fsm.CanMoveRotateModeSetting(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStateMoveRotateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<ESettingType>(L, 2) && objectTranslator.Assignable<EFsmStateType>(L, 3) && objectTranslator.Assignable<MoveRotateModeBehaviorData.ECombineType>(L, 4) && objectTranslator.Assignable<EFsmCharacterVelocityType>(L, 5))
			{
				objectTranslator.Get(L, 2, out ESettingType v);
				objectTranslator.Get(L, 3, out EFsmStateType val);
				objectTranslator.Get(L, 4, out MoveRotateModeBehaviorData.ECombineType v2);
				objectTranslator.Get(L, 5, out EFsmCharacterVelocityType v3);
				int value = fsm.SetStateMoveRotateMode(v, val, v2, v3);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<ESettingType>(L, 2) && objectTranslator.Assignable<EFsmStateType>(L, 3) && objectTranslator.Assignable<MoveRotateModeBehaviorData.ECombineType>(L, 4) && objectTranslator.Assignable<EFsmRotationModeType>(L, 5))
			{
				objectTranslator.Get(L, 2, out ESettingType v4);
				objectTranslator.Get(L, 3, out EFsmStateType val2);
				objectTranslator.Get(L, 4, out MoveRotateModeBehaviorData.ECombineType v5);
				objectTranslator.Get(L, 5, out EFsmRotationModeType v6);
				int value2 = fsm.SetStateMoveRotateMode(v4, val2, v5, v6);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<ESettingType>(L, 2) && objectTranslator.Assignable<EFsmStateType>(L, 3) && objectTranslator.Assignable<MoveRotateModeBehaviorData.ECombineType>(L, 4) && objectTranslator.Assignable<EFsmCharacterVelocityType>(L, 5) && objectTranslator.Assignable<EFsmRotationModeType>(L, 6))
			{
				objectTranslator.Get(L, 2, out ESettingType v7);
				objectTranslator.Get(L, 3, out EFsmStateType val3);
				objectTranslator.Get(L, 4, out MoveRotateModeBehaviorData.ECombineType v8);
				objectTranslator.Get(L, 5, out EFsmCharacterVelocityType v9);
				objectTranslator.Get(L, 6, out EFsmRotationModeType v10);
				int value3 = fsm.SetStateMoveRotateMode(v7, val3, v8, v9, v10);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.SetStateMoveRotateMode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnSetStateMoveRotateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			int modeId = LuaRef.xlua_tointeger(L, 3);
			fsm.UnSetStateMoveRotateMode(val, modeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckStateTransitionValidity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			bool value = fsm.CheckStateTransitionValidity(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasState(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			bool value = fsm.HasState(type);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBool(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			bool value = fsm.GetBool(name);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTrigger(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			bool trigger = fsm.GetTrigger(name);
			LuaRef.lua_pushboolean(L, trigger);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			MyFloat myFloat = fsm.GetFloat(name);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInteger(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			int integer = fsm.GetInteger(name);
			LuaRef.xlua_pushinteger(L, integer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInteger(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int name = LuaRef.xlua_tointeger(L, 2);
				int v = LuaRef.xlua_tointeger(L, 3);
				bool isSyncService = LuaRef.lua_toboolean(L, 4);
				fsm.SetInteger(name, v, isSyncService);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int name2 = LuaRef.xlua_tointeger(L, 2);
				int v2 = LuaRef.xlua_tointeger(L, 3);
				fsm.SetInteger(name2, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.SetInteger!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBool(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			bool v = LuaRef.lua_toboolean(L, 3);
			fsm.SetBool(name, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIndex(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			int index = fsm.GetIndex(name);
			LuaRef.xlua_pushinteger(L, index);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTrigger(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int trigger = LuaRef.xlua_tointeger(L, 2);
			fsm.SetTrigger(trigger);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFloat(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			float v = (float)LuaRef.lua_tonumber(L, 3);
			fsm.SetFloat(name, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameterType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int name = LuaRef.xlua_tointeger(L, 2);
			EAnimatorControllerParameterType parameterType = fsm.GetParameterType(name);
			objectTranslator.Push(L, parameterType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Translate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool accumulatedVelocity = LuaRef.lua_toboolean(L, 3);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 4);
			fsm.Translate(val, accumulatedVelocity, deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TranslateTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool accumulatedVelocity = LuaRef.lua_toboolean(L, 3);
				float deltatTime = (float)LuaRef.lua_tonumber(L, 4);
				bool applyToTransform = LuaRef.lua_toboolean(L, 5);
				Vector3 val2 = fsm.TranslateTransform(val, accumulatedVelocity, deltatTime, applyToTransform);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				bool accumulatedVelocity2 = LuaRef.lua_toboolean(L, 3);
				float deltatTime2 = (float)LuaRef.lua_tonumber(L, 4);
				Vector3 val4 = fsm.TranslateTransform(val3, accumulatedVelocity2, deltatTime2);
				objectTranslator.PushUnityEngineVector3(L, val4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.TranslateTransform!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateRotation(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateRotation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmPoseType v);
			fsm.SetPose(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EFsmPoseType pose = ((Fsm)objectTranslator.FastGetCSObj(L, 1)).GetPose();
			objectTranslator.Push(L, pose);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandlePlayerInput(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPause(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool pause = LuaRef.lua_toboolean(L, 2);
				fsm.SetPause(pause);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EFsmPauseSourceType>(L, 3))
			{
				bool pause2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EFsmPauseSourceType v);
				fsm.SetPause(pause2, v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Fsm.SetPause!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockState(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, fsm.lockState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fsmConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.fsmConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentFsmStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, fsm.currentFsmStateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, fsm.currentState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_states(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.states);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transitions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.transitions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.globalData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Paused(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, fsm.Paused);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, fsm.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			Fsm fsm = (Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, fsm.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onStateEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.onStateEnterHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onStateLeaveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.onStateLeaveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.updateMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anyStates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, fsm.anyStates);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockState(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lockState = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((Fsm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onStateEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Fsm)objectTranslator.FastGetCSObj(L, 1)).onStateEnterHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onStateLeaveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Fsm)objectTranslator.FastGetCSObj(L, 1)).onStateLeaveHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updateMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Fsm fsm = (Fsm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmUpdateMode v);
			fsm.updateMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anyStates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Fsm)objectTranslator.FastGetCSObj(L, 1)).anyStates = (List<IFsmState>)objectTranslator.GetObject(L, 2, typeof(List<IFsmState>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
