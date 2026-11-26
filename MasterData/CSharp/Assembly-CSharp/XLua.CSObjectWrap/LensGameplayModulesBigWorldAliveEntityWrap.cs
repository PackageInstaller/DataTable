using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.GeometricPathFramework;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAliveEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AliveEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 98, 35, 12);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "WaitDelete", _m_WaitDelete);
		Utils.RegisterFunc(L, -3, "RefreshLod", _m_RefreshLod);
		Utils.RegisterFunc(L, -3, "PauseAI", _m_PauseAI);
		Utils.RegisterFunc(L, -3, "ResumeAI", _m_ResumeAI);
		Utils.RegisterFunc(L, -3, "RemoveAI", _m_RemoveAI);
		Utils.RegisterFunc(L, -3, "InitMoveType", _m_InitMoveType);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "IsInCollisionArea", _m_IsInCollisionArea);
		Utils.RegisterFunc(L, -3, "OnLateFixedUpdate", _m_OnLateFixedUpdate);
		Utils.RegisterFunc(L, -3, "OnDying", _m_OnDying);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "ResetAttr", _m_ResetAttr);
		Utils.RegisterFunc(L, -3, "OnDead", _m_OnDead);
		Utils.RegisterFunc(L, -3, "Transmit", _m_Transmit);
		Utils.RegisterFunc(L, -3, "ClearGameObjectActive", _m_ClearGameObjectActive);
		Utils.RegisterFunc(L, -3, "SetGameObjectActive", _m_SetGameObjectActive);
		Utils.RegisterFunc(L, -3, "ClearLogicSourceType", _m_ClearLogicSourceType);
		Utils.RegisterFunc(L, -3, "SetAnimatorInfo", _m_SetAnimatorInfo);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "SetAnimatorFloat", _m_SetAnimatorFloat);
		Utils.RegisterFunc(L, -3, "SetAnimatorInteger", _m_SetAnimatorInteger);
		Utils.RegisterFunc(L, -3, "SetAnimatorBool", _m_SetAnimatorBool);
		Utils.RegisterFunc(L, -3, "GetAnimatorFloat", _m_GetAnimatorFloat);
		Utils.RegisterFunc(L, -3, "GetAnimatorInteger", _m_GetAnimatorInteger);
		Utils.RegisterFunc(L, -3, "GetAnimatorBool", _m_GetAnimatorBool);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "PlayInFixedTime", _m_PlayInFixedTime);
		Utils.RegisterFunc(L, -3, "CrossFade", _m_CrossFade);
		Utils.RegisterFunc(L, -3, "CrossFadeInFixedTime", _m_CrossFadeInFixedTime);
		Utils.RegisterFunc(L, -3, "ClearAllAnimClip", _m_ClearAllAnimClip);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput_RemoteControlled", _m_HandlePlayerInput_RemoteControlled);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput", _m_HandlePlayerInput);
		Utils.RegisterFunc(L, -3, "UpdateStateParameter_localControlled", _m_UpdateStateParameter_localControlled);
		Utils.RegisterFunc(L, -3, "UpdateStateParameter_RemoteControlled", _m_UpdateStateParameter_RemoteControlled);
		Utils.RegisterFunc(L, -3, "GetRootMotionDeltaRotation", _m_GetRootMotionDeltaRotation);
		Utils.RegisterFunc(L, -3, "GetRootMotionVelocity", _m_GetRootMotionVelocity);
		Utils.RegisterFunc(L, -3, "GetStateRootMotionSpeedNoScale", _m_GetStateRootMotionSpeedNoScale);
		Utils.RegisterFunc(L, -3, "GetRootMotionAverageSpeedNoScale", _m_GetRootMotionAverageSpeedNoScale);
		Utils.RegisterFunc(L, -3, "GetRootMotionAverageSpeedNoScaleNoAniSpeed", _m_GetRootMotionAverageSpeedNoScaleNoAniSpeed);
		Utils.RegisterFunc(L, -3, "GetStateRootMotionSpeed", _m_GetStateRootMotionSpeed);
		Utils.RegisterFunc(L, -3, "GetTheoreticalSpeedNoScale", _m_GetTheoreticalSpeedNoScale);
		Utils.RegisterFunc(L, -3, "GetTheoreticalSpeed", _m_GetTheoreticalSpeed);
		Utils.RegisterFunc(L, -3, "GetAnimationSpeed", _m_GetAnimationSpeed);
		Utils.RegisterFunc(L, -3, "SetMovementControlType", _m_SetMovementControlType);
		Utils.RegisterFunc(L, -3, "MoveToLocation", _m_MoveToLocation);
		Utils.RegisterFunc(L, -3, "MoveToLocationWithNavMesh", _m_MoveToLocationWithNavMesh);
		Utils.RegisterFunc(L, -3, "SetCharacterMovementLod", _m_SetCharacterMovementLod);
		Utils.RegisterFunc(L, -3, "SetWorldPosition", _m_SetWorldPosition);
		Utils.RegisterFunc(L, -3, "SetPosition", _m_SetPosition);
		Utils.RegisterFunc(L, -3, "SafeSetPosition", _m_SafeSetPosition);
		Utils.RegisterFunc(L, -3, "SetGroundPosition", _m_SetGroundPosition);
		Utils.RegisterFunc(L, -3, "SetDeltaPos", _m_SetDeltaPos);
		Utils.RegisterFunc(L, -3, "SetAngles", _m_SetAngles);
		Utils.RegisterFunc(L, -3, "SetRotation", _m_SetRotation);
		Utils.RegisterFunc(L, -3, "SetEuler", _m_SetEuler);
		Utils.RegisterFunc(L, -3, "SetScale", _m_SetScale);
		Utils.RegisterFunc(L, -3, "SetSize", _m_SetSize);
		Utils.RegisterFunc(L, -3, "Rotate", _m_Rotate);
		Utils.RegisterFunc(L, -3, "Translate", _m_Translate);
		Utils.RegisterFunc(L, -3, "TranslateTransform", _m_TranslateTransform);
		Utils.RegisterFunc(L, -3, "UpdateRotation", _m_UpdateRotation);
		Utils.RegisterFunc(L, -3, "TranslateWithRVO", _m_TranslateWithRVO);
		Utils.RegisterFunc(L, -3, "TranslateTo", _m_TranslateTo);
		Utils.RegisterFunc(L, -3, "GetPlayer", _m_GetPlayer);
		Utils.RegisterFunc(L, -3, "CheckMask", _m_CheckMask);
		Utils.RegisterFunc(L, -3, "EnableRimLightEffect", _m_EnableRimLightEffect);
		Utils.RegisterFunc(L, -3, "PlaySolveEffect", _m_PlaySolveEffect);
		Utils.RegisterFunc(L, -3, "GraduallyFade", _m_GraduallyFade);
		Utils.RegisterFunc(L, -3, "ForceGraduallyFadeEnd", _m_ForceGraduallyFadeEnd);
		Utils.RegisterFunc(L, -3, "SetCurrentMoveType", _m_SetCurrentMoveType);
		Utils.RegisterFunc(L, -3, "SetCharacterMovement", _m_SetCharacterMovement);
		Utils.RegisterFunc(L, -3, "AsyncGroundCheck", _m_AsyncGroundCheck);
		Utils.RegisterFunc(L, -3, "OnSetStarColor", _m_OnSetStarColor);
		Utils.RegisterFunc(L, -3, "StopSkill", _m_StopSkill);
		Utils.RegisterFunc(L, -3, "CaptureSnapshot", _m_CaptureSnapshot);
		Utils.RegisterFunc(L, -3, "ChangePlayerNetworkStateHandler", _m_ChangePlayerNetworkStateHandler);
		Utils.RegisterFunc(L, -3, "GetCurrentMoveType", _m_GetCurrentMoveType);
		Utils.RegisterFunc(L, -3, "IsGroundMove", _m_IsGroundMove);
		Utils.RegisterFunc(L, -3, "IsWaterSurfaceMove", _m_IsWaterSurfaceMove);
		Utils.RegisterFunc(L, -3, "IsAirMove", _m_IsAirMove);
		Utils.RegisterFunc(L, -3, "StartTakeOff", _m_StartTakeOff);
		Utils.RegisterFunc(L, -3, "CheckTakeOffComplete", _m_CheckTakeOffComplete);
		Utils.RegisterFunc(L, -3, "StartLandOn", _m_StartLandOn);
		Utils.RegisterFunc(L, -3, "CheckLandOnComplete", _m_CheckLandOnComplete);
		Utils.RegisterFunc(L, -3, "StartSocialAction", _m_StartSocialAction);
		Utils.RegisterFunc(L, -3, "DoMoveToPoint", _m_DoMoveToPoint);
		Utils.RegisterFunc(L, -3, "DoMoveToPointExact", _m_DoMoveToPointExact);
		Utils.RegisterFunc(L, -3, "DoMoveDirection", _m_DoMoveDirection);
		Utils.RegisterFunc(L, -3, "DoMoveEngage", _m_DoMoveEngage);
		Utils.RegisterFunc(L, -3, "DoMoveFollow", _m_DoMoveFollow);
		Utils.RegisterFunc(L, -3, "DoMoveFloatGun", _m_DoMoveFloatGun);
		Utils.RegisterFunc(L, -3, "DoMoveRootMotion", _m_DoMoveRootMotion);
		Utils.RegisterFunc(L, -3, "DoMoveToWorldPoint", _m_DoMoveToWorldPoint);
		Utils.RegisterFunc(L, -3, "DoCommmonGeometricPathMove", _m_DoCommmonGeometricPathMove);
		Utils.RegisterFunc(L, -3, "DoInfiniteCircleMove", _m_DoInfiniteCircleMove);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "model", _g_get_model);
		Utils.RegisterFunc(L, -2, "avatarBehaviour", _g_get_avatarBehaviour);
		Utils.RegisterFunc(L, -2, "ai", _g_get_ai);
		Utils.RegisterFunc(L, -2, "fsm", _g_get_fsm);
		Utils.RegisterFunc(L, -2, "movementProvider", _g_get_movementProvider);
		Utils.RegisterFunc(L, -2, "transformSetProvider", _g_get_transformSetProvider);
		Utils.RegisterFunc(L, -2, "currentStateType", _g_get_currentStateType);
		Utils.RegisterFunc(L, -2, "currentStateName", _g_get_currentStateName);
		Utils.RegisterFunc(L, -2, "rootMotionController", _g_get_rootMotionController);
		Utils.RegisterFunc(L, -2, "characterMovement", _g_get_characterMovement);
		Utils.RegisterFunc(L, -2, "shouldSync", _g_get_shouldSync);
		Utils.RegisterFunc(L, -2, "isAlive", _g_get_isAlive);
		Utils.RegisterFunc(L, -2, "biologyAvatar", _g_get_biologyAvatar);
		Utils.RegisterFunc(L, -2, "LogicRotation", _g_get_LogicRotation);
		Utils.RegisterFunc(L, -2, "LogicForward", _g_get_LogicForward);
		Utils.RegisterFunc(L, -2, "LogicPosition", _g_get_LogicPosition);
		Utils.RegisterFunc(L, -2, "moveNetwork", _g_get_moveNetwork);
		Utils.RegisterFunc(L, -2, "damageNetwork", _g_get_damageNetwork);
		Utils.RegisterFunc(L, -2, "basicInfoNetwork", _g_get_basicInfoNetwork);
		Utils.RegisterFunc(L, -2, "battlePropertyNetWork", _g_get_battlePropertyNetWork);
		Utils.RegisterFunc(L, -2, "buffNetwork", _g_get_buffNetwork);
		Utils.RegisterFunc(L, -2, "skillNetwork", _g_get_skillNetwork);
		Utils.RegisterFunc(L, -2, "attributeNetwork", _g_get_attributeNetwork);
		Utils.RegisterFunc(L, -2, "fsmNetwork", _g_get_fsmNetwork);
		Utils.RegisterFunc(L, -2, "presentationNetwork", _g_get_presentationNetwork);
		Utils.RegisterFunc(L, -2, "hitNetwork", _g_get_hitNetwork);
		Utils.RegisterFunc(L, -2, "aliveStateNetwork", _g_get_aliveStateNetwork);
		Utils.RegisterFunc(L, -2, "bulletNetWork", _g_get_bulletNetWork);
		Utils.RegisterFunc(L, -2, "animatorNetWork", _g_get_animatorNetWork);
		Utils.RegisterFunc(L, -2, "kbVersusPvpBtNetwork", _g_get_kbVersusPvpBtNetwork);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -2, "useUnityRootMotion", _g_get_useUnityRootMotion);
		Utils.RegisterFunc(L, -2, "asyncPhysicsQueryAbility", _g_get_asyncPhysicsQueryAbility);
		Utils.RegisterFunc(L, -1, "model", _s_set_model);
		Utils.RegisterFunc(L, -1, "ai", _s_set_ai);
		Utils.RegisterFunc(L, -1, "fsm", _s_set_fsm);
		Utils.RegisterFunc(L, -1, "movementProvider", _s_set_movementProvider);
		Utils.RegisterFunc(L, -1, "transformSetProvider", _s_set_transformSetProvider);
		Utils.RegisterFunc(L, -1, "rootMotionController", _s_set_rootMotionController);
		Utils.RegisterFunc(L, -1, "LogicRotation", _s_set_LogicRotation);
		Utils.RegisterFunc(L, -1, "LogicPosition", _s_set_LogicPosition);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.RegisterFunc(L, -1, "useUnityRootMotion", _s_set_useUnityRootMotion);
		Utils.RegisterFunc(L, -1, "asyncPhysicsQueryAbility", _s_set_asyncPhysicsQueryAbility);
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
				AliveEntity o = new AliveEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				aliveEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				aliveEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = aliveEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = aliveEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBorn(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WaitDelete(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WaitDelete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshLod(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshLod();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PauseAI(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PauseAI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeAI(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResumeAI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAI(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitMoveType(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitMoveType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInCollisionArea(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInCollisionArea();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateFixedUpdate(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateFixedUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDying(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDying();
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
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAttr(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool refreshSkillData = LuaRef.lua_toboolean(L, 2);
			aliveEntity.ResetAttr(refreshSkillData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDead(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDead();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Transmit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 3, typeof(ITransmitArgs));
			aliveEntity.Transmit(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearGameObjectActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int prority = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.ClearGameObjectActive(v, prority);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				aliveEntity.ClearGameObjectActive(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.ClearGameObjectActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGameObjectActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				bool active = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 4);
				aliveEntity.SetGameObjectActive(active, v, priority);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool active2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v2);
				aliveEntity.SetGameObjectActive(active2, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.SetGameObjectActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearLogicSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.ClearLogicSourceType(v, priority);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				aliveEntity.ClearLogicSourceType(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.ClearLogicSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorInfo(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAnimatorInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			aliveEntity.PlayAnimation(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorFloat(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			float value = (float)LuaRef.lua_tonumber(L, 3);
			aliveEntity.SetAnimatorFloat(parameterName, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorInteger(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			int value = LuaRef.xlua_tointeger(L, 3);
			aliveEntity.SetAnimatorInteger(parameterName, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorBool(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			bool value = LuaRef.lua_toboolean(L, 3);
			aliveEntity.SetAnimatorBool(parameterName, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorFloat(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			float animatorFloat = aliveEntity.GetAnimatorFloat(parameterName);
			LuaRef.lua_pushnumber(L, animatorFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorInteger(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			int animatorInteger = aliveEntity.GetAnimatorInteger(parameterName);
			LuaRef.xlua_pushinteger(L, animatorInteger);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorBool(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			bool animatorBool = aliveEntity.GetAnimatorBool(parameterName);
			LuaRef.lua_pushboolean(L, animatorBool);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 4);
				aliveEntity.Play(stateName, layerIndex, normalizedTime);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.Play(stateName2, layerIndex2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				aliveEntity.Play(stateName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayInFixedTime(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float fixedTime = (float)LuaRef.lua_tonumber(L, 4);
				aliveEntity.PlayInFixedTime(stateName, layerIndex, fixedTime);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.PlayInFixedTime(stateName2, layerIndex2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				aliveEntity.PlayInFixedTime(stateName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.PlayInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFade(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float normalizedOffsetTime = (float)LuaRef.lua_tonumber(L, 4);
				float dValue = (float)LuaRef.lua_tonumber(L, 5);
				aliveEntity.CrossFade(stateName, layerIndex, normalizedOffsetTime, dValue);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float normalizedOffsetTime2 = (float)LuaRef.lua_tonumber(L, 4);
				aliveEntity.CrossFade(stateName2, layerIndex2, normalizedOffsetTime2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.CrossFade(stateName3, layerIndex3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				aliveEntity.CrossFade(stateName4);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex4 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime3 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue2 = (float)LuaRef.lua_tonumber(L, 6);
				aliveEntity.CrossFade(stateName5, normalizedTransitionTime, layerIndex4, normalizedOffsetTime3, dValue2);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime2 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex5 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime4 = (float)LuaRef.lua_tonumber(L, 5);
				aliveEntity.CrossFade(stateName6, normalizedTransitionTime2, layerIndex5, normalizedOffsetTime4);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime3 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex6 = LuaRef.xlua_tointeger(L, 4);
				aliveEntity.CrossFade(stateName7, normalizedTransitionTime3, layerIndex6);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName8 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime4 = (float)LuaRef.lua_tonumber(L, 3);
				aliveEntity.CrossFade(stateName8, normalizedTransitionTime4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.CrossFade!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFadeInFixedTime(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float fixedOffsetTime = (float)LuaRef.lua_tonumber(L, 4);
				float dValue = (float)LuaRef.lua_tonumber(L, 5);
				aliveEntity.CrossFadeInFixedTime(stateName, layerIndex, fixedOffsetTime, dValue);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float fixedOffsetTime2 = (float)LuaRef.lua_tonumber(L, 4);
				aliveEntity.CrossFadeInFixedTime(stateName2, layerIndex2, fixedOffsetTime2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				aliveEntity.CrossFadeInFixedTime(stateName3, layerIndex3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				aliveEntity.CrossFadeInFixedTime(stateName4);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex4 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime = (float)LuaRef.lua_tonumber(L, 5);
				float dValue2 = (float)LuaRef.lua_tonumber(L, 6);
				aliveEntity.CrossFadeInFixedTime(stateName5, fixedTransitionTime, layerIndex4, normalizedOffsetTime, dValue2);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime2 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex5 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime2 = (float)LuaRef.lua_tonumber(L, 5);
				aliveEntity.CrossFadeInFixedTime(stateName6, fixedTransitionTime2, layerIndex5, normalizedOffsetTime2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime3 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex6 = LuaRef.xlua_tointeger(L, 4);
				aliveEntity.CrossFadeInFixedTime(stateName7, fixedTransitionTime3, layerIndex6);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName8 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime4 = (float)LuaRef.lua_tonumber(L, 3);
				aliveEntity.CrossFadeInFixedTime(stateName8, fixedTransitionTime4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.CrossFadeInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllAnimClip(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllAnimClip();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandlePlayerInput_RemoteControlled(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput_RemoteControlled();
			return 0;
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
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStateParameter_localControlled(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStateParameter_localControlled();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStateParameter_RemoteControlled(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStateParameter_RemoteControlled();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionDeltaRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				Quaternion rootMotionDeltaRotation = aliveEntity.GetRootMotionDeltaRotation(deltaTime);
				objectTranslator.PushUnityEngineQuaternion(L, rootMotionDeltaRotation);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Quaternion rootMotionDeltaRotation2 = aliveEntity.GetRootMotionDeltaRotation(offsetTime, deltaTime2);
				objectTranslator.PushUnityEngineQuaternion(L, rootMotionDeltaRotation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetRootMotionDeltaRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				Vector3 rootMotionVelocity = aliveEntity.GetRootMotionVelocity(deltaTime);
				objectTranslator.PushUnityEngineVector3(L, rootMotionVelocity);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Vector3 rootMotionVelocity2 = aliveEntity.GetRootMotionVelocity(offsetTime, deltaTime2);
				objectTranslator.PushUnityEngineVector3(L, rootMotionVelocity2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetRootMotionVelocity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateRootMotionSpeedNoScale(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string stateName = Lua.lua_tostring(L, 2);
			float stateRootMotionSpeedNoScale = aliveEntity.GetStateRootMotionSpeedNoScale(stateName);
			LuaRef.lua_pushnumber(L, stateRootMotionSpeedNoScale);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionAverageSpeedNoScale(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				float rootMotionAverageSpeedNoScale2 = aliveEntity.GetRootMotionAverageSpeedNoScale();
				LuaRef.lua_pushnumber(L, rootMotionAverageSpeedNoScale2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 2);
					float rootMotionAverageSpeedNoScale = aliveEntity.GetRootMotionAverageSpeedNoScale(velocityReviseRatio);
					LuaRef.lua_pushnumber(L, rootMotionAverageSpeedNoScale);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetRootMotionAverageSpeedNoScale!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionAverageSpeedNoScaleNoAniSpeed(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				float rootMotionAverageSpeedNoScaleNoAniSpeed2 = aliveEntity.GetRootMotionAverageSpeedNoScaleNoAniSpeed();
				LuaRef.lua_pushnumber(L, rootMotionAverageSpeedNoScaleNoAniSpeed2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 2);
					float rootMotionAverageSpeedNoScaleNoAniSpeed = aliveEntity.GetRootMotionAverageSpeedNoScaleNoAniSpeed(velocityReviseRatio);
					LuaRef.lua_pushnumber(L, rootMotionAverageSpeedNoScaleNoAniSpeed);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetRootMotionAverageSpeedNoScaleNoAniSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateRootMotionSpeed(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float scale = (float)LuaRef.lua_tonumber(L, 2);
				float stateRootMotionSpeed = aliveEntity.GetStateRootMotionSpeed(scale);
				LuaRef.lua_pushnumber(L, stateRootMotionSpeed);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float scale2 = (float)LuaRef.lua_tonumber(L, 3);
				float stateRootMotionSpeed2 = aliveEntity.GetStateRootMotionSpeed(stateName, scale2);
				LuaRef.lua_pushnumber(L, stateRootMotionSpeed2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				float scale3 = (float)LuaRef.lua_tonumber(L, 3);
				float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 4);
				float stateRootMotionSpeed3 = aliveEntity.GetStateRootMotionSpeed(stateName2, scale3, velocityReviseRatio);
				LuaRef.lua_pushnumber(L, stateRootMotionSpeed3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetStateRootMotionSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTheoreticalSpeedNoScale(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float fixedVelocity = (float)LuaRef.lua_tonumber(L, 2);
			float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 3);
			float theoreticalSpeedNoScale = aliveEntity.GetTheoreticalSpeedNoScale(fixedVelocity, velocityReviseRatio);
			LuaRef.lua_pushnumber(L, theoreticalSpeedNoScale);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTheoreticalSpeed(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float fixedVelocity = (float)LuaRef.lua_tonumber(L, 2);
			float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 3);
			float scale = (float)LuaRef.lua_tonumber(L, 4);
			float theoreticalSpeed = aliveEntity.GetTheoreticalSpeed(fixedVelocity, velocityReviseRatio, scale);
			LuaRef.lua_pushnumber(L, theoreticalSpeed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimationSpeed(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				float rootMotionSpeed = (float)LuaRef.lua_tonumber(L, 2);
				float fixedVelocity = (float)LuaRef.lua_tonumber(L, 3);
				float velocityReviseRatio = (float)LuaRef.lua_tonumber(L, 4);
				float animationSpeed = aliveEntity.GetAnimationSpeed(rootMotionSpeed, fixedVelocity, velocityReviseRatio);
				LuaRef.lua_pushnumber(L, animationSpeed);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float fixedVelocity2 = (float)LuaRef.lua_tonumber(L, 3);
				float velocityReviseRatio2 = (float)LuaRef.lua_tonumber(L, 4);
				float animationSpeed2 = aliveEntity.GetAnimationSpeed(stateName, fixedVelocity2, velocityReviseRatio2);
				LuaRef.lua_pushnumber(L, animationSpeed2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GetAnimationSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementControlType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMovementDirectionType v);
			aliveEntity.SetMovementControlType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveToLocation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Action arriveCallback = objectTranslator.GetDelegate<Action>(L, 3);
				float speed = (float)LuaRef.lua_tonumber(L, 4);
				aliveEntity.MoveToLocation(val, arriveCallback, speed);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				Action arriveCallback2 = objectTranslator.GetDelegate<Action>(L, 3);
				aliveEntity.MoveToLocation(val2, arriveCallback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.MoveToLocation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveToLocationWithNavMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			Action arriveCallback = objectTranslator.GetDelegate<Action>(L, 3);
			aliveEntity.MoveToLocationWithNavMesh(val, arriveCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCharacterMovementLod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EcMovementLod v);
			aliveEntity.SetCharacterMovementLod(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.SetWorldPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool forceMovement = LuaRef.lua_toboolean(L, 3);
				aliveEntity.SetPosition(val, forceMovement);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				aliveEntity.SetPosition(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.SetPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SafeSetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool forceMovement = LuaRef.lua_toboolean(L, 3);
				bool value = aliveEntity.SafeSetPosition(val, forceMovement);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool value2 = aliveEntity.SafeSetPosition(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.SafeSetPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGroundPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.SetGroundPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDeltaPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			float dtime = (float)LuaRef.lua_tonumber(L, 3);
			aliveEntity.SetDeltaPos(val, dtime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAngles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.SetAngles(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			aliveEntity.SetRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEuler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.SetEuler(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.SetScale(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSize(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float size = (float)LuaRef.lua_tonumber(L, 2);
			aliveEntity.SetSize(size);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Rotate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				aliveEntity.Rotate(val);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Quaternion>(L, 2))
			{
				objectTranslator.Get(L, 2, out Quaternion val2);
				aliveEntity.Rotate(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.Rotate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Translate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float deltatTime = (float)LuaRef.lua_tonumber(L, 3);
				bool accumulatedVelocity = LuaRef.lua_toboolean(L, 4);
				bool ignoreGlobalTimeScale = LuaRef.lua_toboolean(L, 5);
				aliveEntity.Translate(val, deltatTime, accumulatedVelocity, ignoreGlobalTimeScale);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				float deltatTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool accumulatedVelocity2 = LuaRef.lua_toboolean(L, 4);
				aliveEntity.Translate(val2, deltatTime2, accumulatedVelocity2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				float deltatTime3 = (float)LuaRef.lua_tonumber(L, 3);
				aliveEntity.Translate(val3, deltatTime3);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val4);
				aliveEntity.Translate(val4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.Translate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TranslateTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float deltatTime = (float)LuaRef.lua_tonumber(L, 3);
				bool accumulatedVelocity = LuaRef.lua_toboolean(L, 4);
				bool applyToTransform = LuaRef.lua_toboolean(L, 5);
				Vector3 val2 = aliveEntity.TranslateTransform(val, deltatTime, accumulatedVelocity, applyToTransform);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				float deltatTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool accumulatedVelocity2 = LuaRef.lua_toboolean(L, 4);
				Vector3 val4 = aliveEntity.TranslateTransform(val3, deltatTime2, accumulatedVelocity2);
				objectTranslator.PushUnityEngineVector3(L, val4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.TranslateTransform!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateRotation(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateRotation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TranslateWithRVO(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool accumulatedVelocity = LuaRef.lua_toboolean(L, 3);
				bool ignoreGlobalTimeScale = LuaRef.lua_toboolean(L, 4);
				aliveEntity.TranslateWithRVO(val, accumulatedVelocity, ignoreGlobalTimeScale);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool accumulatedVelocity2 = LuaRef.lua_toboolean(L, 3);
				aliveEntity.TranslateWithRVO(val2, accumulatedVelocity2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				aliveEntity.TranslateWithRVO(val3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.TranslateWithRVO!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TranslateTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool accumulatedVelocity = LuaRef.lua_toboolean(L, 3);
				aliveEntity.TranslateTo(val, accumulatedVelocity);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				aliveEntity.TranslateTo(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.TranslateTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle player = ((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).GetPlayer();
			objectTranslator.Push(L, player);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int passiveType = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out ECollisionDefinitionType v);
			bool value = aliveEntity.CheckMask(passiveType, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableRimLightEffect(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			float fadeTime = (float)LuaRef.lua_tonumber(L, 3);
			float lightTime = (float)LuaRef.lua_tonumber(L, 4);
			float blackTime = (float)LuaRef.lua_tonumber(L, 5);
			float minValue = (float)LuaRef.lua_tonumber(L, 6);
			float maxValue = (float)LuaRef.lua_tonumber(L, 7);
			float power = (float)LuaRef.lua_tonumber(L, 8);
			aliveEntity.EnableRimLightEffect(enable, fadeTime, lightTime, blackTime, minValue, maxValue, power);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySolveEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
			{
				float solveTime = (float)LuaRef.lua_tonumber(L, 2);
				float delaySolveTime = (float)LuaRef.lua_tonumber(L, 3);
				bool show = LuaRef.lua_toboolean(L, 4);
				Action start = objectTranslator.GetDelegate<Action>(L, 5);
				Action end = objectTranslator.GetDelegate<Action>(L, 6);
				aliveEntity.PlaySolveEffect(solveTime, delaySolveTime, show, start, end);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				float solveTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float delaySolveTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool show2 = LuaRef.lua_toboolean(L, 4);
				Action start2 = objectTranslator.GetDelegate<Action>(L, 5);
				aliveEntity.PlaySolveEffect(solveTime2, delaySolveTime2, show2, start2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float solveTime3 = (float)LuaRef.lua_tonumber(L, 2);
				float delaySolveTime3 = (float)LuaRef.lua_tonumber(L, 3);
				bool show3 = LuaRef.lua_toboolean(L, 4);
				aliveEntity.PlaySolveEffect(solveTime3, delaySolveTime3, show3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.PlaySolveEffect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GraduallyFade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				bool visible = LuaRef.lua_toboolean(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action onEnd = objectTranslator.GetDelegate<Action>(L, 4);
				aliveEntity.GraduallyFade(visible, duration, onEnd);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool visible2 = LuaRef.lua_toboolean(L, 2);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				aliveEntity.GraduallyFade(visible2, duration2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.GraduallyFade!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceGraduallyFadeEnd(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceGraduallyFadeEnd();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ControlProperty.EMoveType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				aliveEntity.SetCurrentMoveType(v, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ControlProperty.EMoveType>(L, 2))
			{
				objectTranslator.Get(L, 2, out ControlProperty.EMoveType v2);
				aliveEntity.SetCurrentMoveType(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.SetCurrentMoveType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCharacterMovement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			CharacterMovement characterMovement = (CharacterMovement)objectTranslator.GetObject(L, 2, typeof(CharacterMovement));
			aliveEntity.SetCharacterMovement(characterMovement);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AsyncGroundCheck(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AsyncGroundCheck();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetStarColor(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int starColorId = LuaRef.xlua_tointeger(L, 2);
			aliveEntity.OnSetStarColor(starColorId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopSkill(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopSkill();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureSnapshot(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CaptureSnapshot();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangePlayerNetworkStateHandler(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangePlayerNetworkStateHandler();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty.EMoveType currentMoveType = ((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).GetCurrentMoveType();
			objectTranslator.Push(L, currentMoveType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGroundMove(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsGroundMove();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWaterSurfaceMove(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWaterSurfaceMove();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAirMove(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAirMove();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartTakeOff(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartTakeOff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTakeOffComplete(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckTakeOffComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartLandOn(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
			aliveEntity.StartLandOn(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLandOnComplete(IntPtr L)
	{
		try
		{
			bool value = ((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckLandOnComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartSocialAction(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			aliveEntity.StartSocialAction(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveToPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoMoveToPoint(val, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				DoMoveHandler o2 = entity.DoMoveToPoint(val2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				bool isHeatMapAvoid = LuaRef.lua_toboolean(L, 3);
				EntityHandle tarEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				bool isStuckChangeDir = LuaRef.lua_toboolean(L, 5);
				DoMoveHandler o3 = entity.DoMoveToPoint(val3, isHeatMapAvoid, tarEntity, isStuckChangeDir);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val4);
				bool isHeatMapAvoid2 = LuaRef.lua_toboolean(L, 3);
				EntityHandle tarEntity2 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				DoMoveHandler o4 = entity.DoMoveToPoint(val4, isHeatMapAvoid2, tarEntity2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveToPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveToPointExact(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoMoveToPointExact(val, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				DoMoveHandler o2 = entity.DoMoveToPointExact(val2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveToPointExact!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool isHeatMapAvoid = LuaRef.lua_toboolean(L, 3);
				bool isAvoidBarrier = LuaRef.lua_toboolean(L, 4);
				DoMoveHandler o = entity.DoMoveDirection(val, isHeatMapAvoid, isAvoidBarrier);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool isHeatMapAvoid2 = LuaRef.lua_toboolean(L, 3);
				DoMoveHandler o2 = entity.DoMoveDirection(val2, isHeatMapAvoid2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				DoMoveHandler o3 = entity.DoMoveDirection(val3);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveDirection!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveEngage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<EngageMove.MoveType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<EntityHandle>(L, 5) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out EngageMove.MoveType v);
				objectTranslator.Get(L, 3, out Vector3 val);
				EntityHandle lookAtEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				EntityHandle tarEntity = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
				objectTranslator.Get(L, 6, out DoMoveSystem.PostPipelineType v2);
				bool isHeatMapAvoid = LuaRef.lua_toboolean(L, 7);
				DoMoveHandler o = entity.DoMoveEngage(v, val, lookAtEntity, tarEntity, v2, isHeatMapAvoid);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<EngageMove.MoveType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<EntityHandle>(L, 5) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 6))
			{
				objectTranslator.Get(L, 2, out EngageMove.MoveType v3);
				objectTranslator.Get(L, 3, out Vector3 val2);
				EntityHandle lookAtEntity2 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				EntityHandle tarEntity2 = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
				objectTranslator.Get(L, 6, out DoMoveSystem.PostPipelineType v4);
				DoMoveHandler o2 = entity.DoMoveEngage(v3, val2, lookAtEntity2, tarEntity2, v4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<EngageMove.MoveType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<EntityHandle>(L, 5))
			{
				objectTranslator.Get(L, 2, out EngageMove.MoveType v5);
				objectTranslator.Get(L, 3, out Vector3 val3);
				EntityHandle lookAtEntity3 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				EntityHandle tarEntity3 = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
				DoMoveHandler o3 = entity.DoMoveEngage(v5, val3, lookAtEntity3, tarEntity3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EngageMove.MoveType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				objectTranslator.Get(L, 2, out EngageMove.MoveType v6);
				objectTranslator.Get(L, 3, out Vector3 val4);
				EntityHandle lookAtEntity4 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				DoMoveHandler o4 = entity.DoMoveEngage(v6, val4, lookAtEntity4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveEngage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveFollow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Entity>(L, 2) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 3))
			{
				Entity tarEntity = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
				objectTranslator.Get(L, 3, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoMoveFollow(tarEntity, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Entity>(L, 2))
			{
				Entity tarEntity2 = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
				DoMoveHandler o2 = entity.DoMoveFollow(tarEntity2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 1)
			{
				DoMoveHandler o3 = entity.DoMoveFollow();
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveFollow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveFloatGun(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Entity>(L, 2) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 3))
			{
				Entity tarEntity = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
				objectTranslator.Get(L, 3, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoMoveFloatGun(tarEntity, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Entity>(L, 2))
			{
				Entity tarEntity2 = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
				DoMoveHandler o2 = entity.DoMoveFloatGun(tarEntity2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 1)
			{
				DoMoveHandler o3 = entity.DoMoveFloatGun();
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveFloatGun!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveRootMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			DoMoveHandler o = DoMoveExtension.DoMoveRootMotion(isHeatMapAvoid: LuaRef.lua_toboolean(L, 3), tarEntity: (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle)), entity: entity, point: val);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoMoveToWorldPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Entity>(L, 4) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool isCloseRVO = LuaRef.lua_toboolean(L, 3);
				Entity tarEntity = (Entity)objectTranslator.GetObject(L, 4, typeof(Entity));
				objectTranslator.Get(L, 5, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoMoveToWorldPoint(val, isCloseRVO, tarEntity, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Entity>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool isCloseRVO2 = LuaRef.lua_toboolean(L, 3);
				Entity tarEntity2 = (Entity)objectTranslator.GetObject(L, 4, typeof(Entity));
				DoMoveHandler o2 = entity.DoMoveToWorldPoint(val2, isCloseRVO2, tarEntity2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				bool isCloseRVO3 = LuaRef.lua_toboolean(L, 3);
				DoMoveHandler o3 = entity.DoMoveToWorldPoint(val3, isCloseRVO3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val4);
				DoMoveHandler o4 = entity.DoMoveToWorldPoint(val4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoMoveToWorldPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoCommmonGeometricPathMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<List<BasePathSegment>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 6))
			{
				List<BasePathSegment> pathSegments = (List<BasePathSegment>)objectTranslator.GetObject(L, 2, typeof(List<BasePathSegment>));
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out Vector3 val2);
				int startIndex = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoCommmonGeometricPathMove(pathSegments, val, val2, startIndex, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<List<BasePathSegment>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				List<BasePathSegment> pathSegments2 = (List<BasePathSegment>)objectTranslator.GetObject(L, 2, typeof(List<BasePathSegment>));
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Vector3 val4);
				int startIndex2 = LuaRef.xlua_tointeger(L, 5);
				DoMoveHandler o2 = entity.DoCommmonGeometricPathMove(pathSegments2, val3, val4, startIndex2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<List<BasePathSegment>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				List<BasePathSegment> pathSegments3 = (List<BasePathSegment>)objectTranslator.GetObject(L, 2, typeof(List<BasePathSegment>));
				objectTranslator.Get(L, 3, out Vector3 val5);
				objectTranslator.Get(L, 4, out Vector3 val6);
				DoMoveHandler o3 = entity.DoCommmonGeometricPathMove(pathSegments3, val5, val6);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoCommmonGeometricPathMove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoInfiniteCircleMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity entity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<DoMoveSystem.PostPipelineType>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float radius = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val2);
				objectTranslator.Get(L, 5, out DoMoveSystem.PostPipelineType v);
				DoMoveHandler o = entity.DoInfiniteCircleMove(val, radius, val2, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				float radius2 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val4);
				DoMoveHandler o2 = entity.DoInfiniteCircleMove(val3, radius2, val4);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveEntity.DoInfiniteCircleMove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_className(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, aliveEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_model(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, aliveEntity.model);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarBehaviour(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.avatarBehaviour);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ai(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.ai);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fsm(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.fsm);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_movementProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.movementProvider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transformSetProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, aliveEntity.transformSetProvider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushLensGameplayManagersEAnimationType(L, aliveEntity.currentStateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentStateName(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, aliveEntity.currentStateName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rootMotionController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.rootMotionController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterMovement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.characterMovement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shouldSync(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveEntity.shouldSync);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAlive(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveEntity.isAlive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_biologyAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.biologyAvatar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LogicRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, aliveEntity.LogicRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LogicForward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, aliveEntity.LogicForward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LogicPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, aliveEntity.LogicPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.moveNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_damageNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.damageNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_basicInfoNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.basicInfoNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battlePropertyNetWork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.battlePropertyNetWork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buffNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.buffNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.skillNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attributeNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.attributeNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fsmNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.fsmNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_presentationNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.presentationNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hitNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.hitNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aliveStateNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.aliveStateNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bulletNetWork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.bulletNetWork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animatorNetWork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.animatorNetWork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kbVersusPvpBtNetwork(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.kbVersusPvpBtNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useUnityRootMotion(IntPtr L)
	{
		try
		{
			AliveEntity aliveEntity = (AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveEntity.useUnityRootMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_asyncPhysicsQueryAbility(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveEntity.asyncPhysicsQueryAbility);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_model(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).model = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ai(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).ai = (BehaviourTreeOwner)objectTranslator.GetObject(L, 2, typeof(BehaviourTreeOwner));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fsm(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).fsm = (FSMOwner)objectTranslator.GetObject(L, 2, typeof(FSMOwner));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_movementProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).movementProvider = (DoMoveHandlerFactory)objectTranslator.GetObject(L, 2, typeof(DoMoveHandlerFactory));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_transformSetProvider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).transformSetProvider = (ITransformSetProvider)objectTranslator.GetObject(L, 2, typeof(ITransformSetProvider));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rootMotionController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).rootMotionController = (RootMotionController)objectTranslator.GetObject(L, 2, typeof(RootMotionController));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LogicRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			aliveEntity.LogicRotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LogicPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveEntity aliveEntity = (AliveEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			aliveEntity.LogicPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).data = (AliveData)objectTranslator.GetObject(L, 2, typeof(AliveData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (AliveHandler)objectTranslator.GetObject(L, 2, typeof(AliveHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useUnityRootMotion(IntPtr L)
	{
		try
		{
			((AliveEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useUnityRootMotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_asyncPhysicsQueryAbility(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveEntity)objectTranslator.FastGetCSObj(L, 1)).asyncPhysicsQueryAbility = (AsyncPhysicsQueryAbility)objectTranslator.GetObject(L, 2, typeof(AsyncPhysicsQueryAbility));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
