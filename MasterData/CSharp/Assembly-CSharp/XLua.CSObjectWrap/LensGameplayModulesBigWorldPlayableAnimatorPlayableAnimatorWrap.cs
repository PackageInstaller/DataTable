using System;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayableAnimatorPlayableAnimatorWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayableAnimator);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 62, 21, 13);
		Utils.RegisterFunc(L, -3, "InitAnimator", _m_InitAnimator);
		Utils.RegisterFunc(L, -3, "ClearAnimator", _m_ClearAnimator);
		Utils.RegisterFunc(L, -3, "SetOverrideTypeId", _m_SetOverrideTypeId);
		Utils.RegisterFunc(L, -3, "GetOverrideTypeId", _m_GetOverrideTypeId);
		Utils.RegisterFunc(L, -3, "DestroyAllAnimationClipPlayable", _m_DestroyAllAnimationClipPlayable);
		Utils.RegisterFunc(L, -3, "RebuildAllAnimationClipPlayable", _m_RebuildAllAnimationClipPlayable);
		Utils.RegisterFunc(L, -3, "SetCullingMode", _m_SetCullingMode);
		Utils.RegisterFunc(L, -3, "CancelCullingMode", _m_CancelCullingMode);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "Rebind", _m_Rebind);
		Utils.RegisterFunc(L, -3, "Evaluate", _m_Evaluate);
		Utils.RegisterFunc(L, -3, "OnAnimationEvent", _m_OnAnimationEvent);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaPosition", _m_GetCurrentDeltaPosition);
		Utils.RegisterFunc(L, -3, "GetDeltaPosition", _m_GetDeltaPosition);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaVelocity", _m_GetCurrentDeltaVelocity);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaRotation", _m_GetCurrentDeltaRotation);
		Utils.RegisterFunc(L, -3, "GetRootMotionAverageSpeed", _m_GetRootMotionAverageSpeed);
		Utils.RegisterFunc(L, -3, "UpdateStackDebug", _m_UpdateStackDebug);
		Utils.RegisterFunc(L, -3, "SetControllerHash", _m_SetControllerHash);
		Utils.RegisterFunc(L, -3, "SetEntityId", _m_SetEntityId);
		Utils.RegisterFunc(L, -3, "SetSkipPoseMatchingForNextEntry", _m_SetSkipPoseMatchingForNextEntry);
		Utils.RegisterFunc(L, -3, "GetStateRootMotionSpeed", _m_GetStateRootMotionSpeed);
		Utils.RegisterFunc(L, -3, "HasStateRootMotionSpeed", _m_HasStateRootMotionSpeed);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "PlayInFixedTime", _m_PlayInFixedTime);
		Utils.RegisterFunc(L, -3, "CrossFade", _m_CrossFade);
		Utils.RegisterFunc(L, -3, "CrossFadeInFixedTime", _m_CrossFadeInFixedTime);
		Utils.RegisterFunc(L, -3, "CrossFadeContinuous", _m_CrossFadeContinuous);
		Utils.RegisterFunc(L, -3, "UpdateContinuous", _m_UpdateContinuous);
		Utils.RegisterFunc(L, -3, "AddState", _m_AddState);
		Utils.RegisterFunc(L, -3, "HasState", _m_HasState);
		Utils.RegisterFunc(L, -3, "SetStateSpeed", _m_SetStateSpeed);
		Utils.RegisterFunc(L, -3, "GetLayerIndex", _m_GetLayerIndex);
		Utils.RegisterFunc(L, -3, "GetRuntimeLayer", _m_GetRuntimeLayer);
		Utils.RegisterFunc(L, -3, "GetAnimatorStateLength", _m_GetAnimatorStateLength);
		Utils.RegisterFunc(L, -3, "GetPreviousAnimatorStateInfo", _m_GetPreviousAnimatorStateInfo);
		Utils.RegisterFunc(L, -3, "GetAnimatorBlendStateInfo", _m_GetAnimatorBlendStateInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentAnimatorStateInfoRef", _m_GetCurrentAnimatorStateInfoRef);
		Utils.RegisterFunc(L, -3, "GetPreviousAnimatorStateInfoRef", _m_GetPreviousAnimatorStateInfoRef);
		Utils.RegisterFunc(L, -3, "GetCurrentAnimatorStateInfo", _m_GetCurrentAnimatorStateInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentStateNormalizedTime", _m_GetCurrentStateNormalizedTime);
		Utils.RegisterFunc(L, -3, "GetPreStateNormalizedTime", _m_GetPreStateNormalizedTime);
		Utils.RegisterFunc(L, -3, "GetCurrentStateName", _m_GetCurrentStateName);
		Utils.RegisterFunc(L, -3, "GetPreStateName", _m_GetPreStateName);
		Utils.RegisterFunc(L, -3, "GetCurrentStateWeight", _m_GetCurrentStateWeight);
		Utils.RegisterFunc(L, -3, "GetPreStateWeight", _m_GetPreStateWeight);
		Utils.RegisterFunc(L, -3, "GetCurrentPlayInfo", _m_GetCurrentPlayInfo);
		Utils.RegisterFunc(L, -3, "SetLayerWeight", _m_SetLayerWeight);
		Utils.RegisterFunc(L, -3, "SetLayerSpeed", _m_SetLayerSpeed);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "GetInteger", _m_GetInteger);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "SetBool", _m_SetBool);
		Utils.RegisterFunc(L, -3, "SetInteger", _m_SetInteger);
		Utils.RegisterFunc(L, -3, "SetFloat", _m_SetFloat);
		Utils.RegisterFunc(L, -3, "GetStateLength", _m_GetStateLength);
		Utils.RegisterFunc(L, -3, "GetState", _m_GetState);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -3, "CreateMontage", _m_CreateMontage);
		Utils.RegisterFunc(L, -3, "PlayMontage", _m_PlayMontage);
		Utils.RegisterFunc(L, -3, "CrossFadeMontage", _m_CrossFadeMontage);
		Utils.RegisterFunc(L, -2, "animator", _g_get_animator);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "rootMotionController", _g_get_rootMotionController);
		Utils.RegisterFunc(L, -2, "blackBoard", _g_get_blackBoard);
		Utils.RegisterFunc(L, -2, "lockState", _g_get_lockState);
		Utils.RegisterFunc(L, -2, "applyRootMotion", _g_get_applyRootMotion);
		Utils.RegisterFunc(L, -2, "cullingMode", _g_get_cullingMode);
		Utils.RegisterFunc(L, -2, "updateMode", _g_get_updateMode);
		Utils.RegisterFunc(L, -2, "avatar", _g_get_avatar);
		Utils.RegisterFunc(L, -2, "useLod", _g_get_useLod);
		Utils.RegisterFunc(L, -2, "animationNotifyEvent", _g_get_animationNotifyEvent);
		Utils.RegisterFunc(L, -2, "stateNotify", _g_get_stateNotify);
		Utils.RegisterFunc(L, -2, "isRunning", _g_get_isRunning);
		Utils.RegisterFunc(L, -2, "HasRun", _g_get_HasRun);
		Utils.RegisterFunc(L, -2, "HasEngage", _g_get_HasEngage);
		Utils.RegisterFunc(L, -2, "HasEngageF", _g_get_HasEngageF);
		Utils.RegisterFunc(L, -2, "defaultAnimatorController", _g_get_defaultAnimatorController);
		Utils.RegisterFunc(L, -2, "runtimeAnimatorController", _g_get_runtimeAnimatorController);
		Utils.RegisterFunc(L, -2, "freshBonesCallBack", _g_get_freshBonesCallBack);
		Utils.RegisterFunc(L, -2, "frameFrequencyCount", _g_get_frameFrequencyCount);
		Utils.RegisterFunc(L, -2, "isOpenStackDebug", _g_get_isOpenStackDebug);
		Utils.RegisterFunc(L, -1, "speed", _s_set_speed);
		Utils.RegisterFunc(L, -1, "rootMotionController", _s_set_rootMotionController);
		Utils.RegisterFunc(L, -1, "blackBoard", _s_set_blackBoard);
		Utils.RegisterFunc(L, -1, "lockState", _s_set_lockState);
		Utils.RegisterFunc(L, -1, "applyRootMotion", _s_set_applyRootMotion);
		Utils.RegisterFunc(L, -1, "cullingMode", _s_set_cullingMode);
		Utils.RegisterFunc(L, -1, "updateMode", _s_set_updateMode);
		Utils.RegisterFunc(L, -1, "avatar", _s_set_avatar);
		Utils.RegisterFunc(L, -1, "useLod", _s_set_useLod);
		Utils.RegisterFunc(L, -1, "defaultAnimatorController", _s_set_defaultAnimatorController);
		Utils.RegisterFunc(L, -1, "freshBonesCallBack", _s_set_freshBonesCallBack);
		Utils.RegisterFunc(L, -1, "frameFrequencyCount", _s_set_frameFrequencyCount);
		Utils.RegisterFunc(L, -1, "isOpenStackDebug", _s_set_isOpenStackDebug);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 2, 2);
		Utils.RegisterFunc(L, -2, "lodDistances", _g_get_lodDistances);
		Utils.RegisterFunc(L, -2, "lodFrameFrequencyCounts", _g_get_lodFrameFrequencyCounts);
		Utils.RegisterFunc(L, -1, "lodDistances", _s_set_lodDistances);
		Utils.RegisterFunc(L, -1, "lodFrameFrequencyCounts", _s_set_lodFrameFrequencyCounts);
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
				PlayableAnimator o = new PlayableAnimator();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitAnimator(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitAnimator();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAnimator(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAnimator();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOverrideTypeId(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int overrideTypeId = LuaRef.xlua_tointeger(L, 2);
				bool refreshClip = LuaRef.lua_toboolean(L, 3);
				playableAnimator.SetOverrideTypeId(overrideTypeId, refreshClip);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int overrideTypeId2 = LuaRef.xlua_tointeger(L, 2);
				playableAnimator.SetOverrideTypeId(overrideTypeId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.SetOverrideTypeId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOverrideTypeId(IntPtr L)
	{
		try
		{
			int overrideTypeId = ((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetOverrideTypeId();
			LuaRef.xlua_pushinteger(L, overrideTypeId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAllAnimationClipPlayable(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DestroyAllAnimationClipPlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RebuildAllAnimationClipPlayable(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RebuildAllAnimationClipPlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCullingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AnimatorCullingMode v);
			objectTranslator.Get(L, 3, out ECullingModeLayer v2);
			playableAnimator.SetCullingMode(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelCullingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECullingModeLayer v);
			playableAnimator.CancelCullingMode(v);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			playableAnimator.OnUpdate(deltaTime);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			playableAnimator.Update(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Rebind(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rebind();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Evaluate(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float dt = (float)LuaRef.lua_tonumber(L, 2);
				playableAnimator.Evaluate(dt);
				return 0;
			}
			if (num == 1)
			{
				playableAnimator.Evaluate();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.Evaluate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAnimationEvent(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int animatorEventType = LuaRef.xlua_tointeger(L, 2);
			playableAnimator.OnAnimationEvent(animatorEventType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDeltaPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				bool needIdentity = LuaRef.lua_toboolean(L, 3);
				Vector3 currentDeltaPosition = playableAnimator.GetCurrentDeltaPosition(deltaTime, needIdentity);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 2);
				Vector3 currentDeltaPosition2 = playableAnimator.GetCurrentDeltaPosition(deltaTime2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime3 = (float)LuaRef.lua_tonumber(L, 3);
				bool needIdentity2 = LuaRef.lua_toboolean(L, 4);
				Vector3 currentDeltaPosition3 = playableAnimator.GetCurrentDeltaPosition(offsetTime, deltaTime3, needIdentity2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime4 = (float)LuaRef.lua_tonumber(L, 3);
				Vector3 currentDeltaPosition4 = playableAnimator.GetCurrentDeltaPosition(offsetTime2, deltaTime4);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetCurrentDeltaPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDeltaPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float currentTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
				bool needIdentity = LuaRef.lua_toboolean(L, 4);
				Vector3 deltaPosition = playableAnimator.GetDeltaPosition(ref currentTime, deltaTime, needIdentity);
				objectTranslator.PushUnityEngineVector3(L, deltaPosition);
				LuaRef.lua_pushnumber(L, currentTime);
				return 2;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float currentTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Vector3 deltaPosition2 = playableAnimator.GetDeltaPosition(ref currentTime2, deltaTime2);
				objectTranslator.PushUnityEngineVector3(L, deltaPosition2);
				LuaRef.lua_pushnumber(L, currentTime2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetDeltaPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDeltaVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				bool needIdentity = LuaRef.lua_toboolean(L, 3);
				Vector3 currentDeltaVelocity = playableAnimator.GetCurrentDeltaVelocity(deltaTime, needIdentity);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 2);
				Vector3 currentDeltaVelocity2 = playableAnimator.GetCurrentDeltaVelocity(deltaTime2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime3 = (float)LuaRef.lua_tonumber(L, 3);
				bool needIdentity2 = LuaRef.lua_toboolean(L, 4);
				Vector3 currentDeltaVelocity3 = playableAnimator.GetCurrentDeltaVelocity(offsetTime, deltaTime3, needIdentity2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime4 = (float)LuaRef.lua_tonumber(L, 3);
				Vector3 currentDeltaVelocity4 = playableAnimator.GetCurrentDeltaVelocity(offsetTime2, deltaTime4);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetCurrentDeltaVelocity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDeltaRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				Quaternion currentDeltaRotation = playableAnimator.GetCurrentDeltaRotation(deltaTime);
				objectTranslator.PushUnityEngineQuaternion(L, currentDeltaRotation);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Quaternion currentDeltaRotation2 = playableAnimator.GetCurrentDeltaRotation(offsetTime, deltaTime2);
				objectTranslator.PushUnityEngineQuaternion(L, currentDeltaRotation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetCurrentDeltaRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionAverageSpeed(IntPtr L)
	{
		try
		{
			_ = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_toboolean(L, 2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStackDebug(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStackDebug();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllerHash(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long controllerHash = LuaRef.lua_toint64(L, 2);
			playableAnimator.SetControllerHash(controllerHash);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityId(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long entityId = LuaRef.lua_toint64(L, 2);
			playableAnimator.SetEntityId(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkipPoseMatchingForNextEntry(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool skipPoseMatchingForNextEntry = LuaRef.lua_toboolean(L, 2);
			playableAnimator.SetSkipPoseMatchingForNextEntry(skipPoseMatchingForNextEntry);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateRootMotionSpeed(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				float stateRootMotionSpeed = playableAnimator.GetStateRootMotionSpeed(stateNameHash);
				LuaRef.lua_pushnumber(L, stateRootMotionSpeed);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float stateRootMotionSpeed2 = playableAnimator.GetStateRootMotionSpeed(stateName);
				LuaRef.lua_pushnumber(L, stateRootMotionSpeed2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetStateRootMotionSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasStateRootMotionSpeed(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				bool value = playableAnimator.HasStateRootMotionSpeed(stateNameHash);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName = Lua.lua_tostring(L, 2);
				bool value2 = playableAnimator.HasStateRootMotionSpeed(stateName);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.HasStateRootMotionSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 4);
				bool enablePoseMatching = LuaRef.lua_toboolean(L, 5);
				playableAnimator.Play(stateName, layerIndex, normalizedTime, enablePoseMatching);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime2 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.Play(stateName2, layerIndex2, normalizedTime2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				playableAnimator.Play(stateName3, layerIndex3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				playableAnimator.Play(stateName4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				string layerName = Lua.lua_tostring(L, 3);
				float normalizedTime3 = (float)LuaRef.lua_tonumber(L, 4);
				bool enablePoseMatching2 = LuaRef.lua_toboolean(L, 5);
				playableAnimator.Play(stateName5, layerName, normalizedTime3, enablePoseMatching2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				string layerName2 = Lua.lua_tostring(L, 3);
				float normalizedTime4 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.Play(stateName6, layerName2, normalizedTime4);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				string layerName3 = Lua.lua_tostring(L, 3);
				playableAnimator.Play(stateName7, layerName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayInFixedTime(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float fixedTime = (float)LuaRef.lua_tonumber(L, 4);
				bool enablePoseMatching = LuaRef.lua_toboolean(L, 5);
				playableAnimator.PlayInFixedTime(stateName, layerIndex, fixedTime, enablePoseMatching);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float fixedTime2 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.PlayInFixedTime(stateName2, layerIndex2, fixedTime2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				playableAnimator.PlayInFixedTime(stateName3, layerIndex3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				playableAnimator.PlayInFixedTime(stateName4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				string layerName = Lua.lua_tostring(L, 3);
				float fixedTime3 = (float)LuaRef.lua_tonumber(L, 4);
				bool enablePoseMatching2 = LuaRef.lua_toboolean(L, 5);
				playableAnimator.PlayInFixedTime(stateName5, layerName, fixedTime3, enablePoseMatching2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				string layerName2 = Lua.lua_tostring(L, 3);
				float fixedTime4 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.PlayInFixedTime(stateName6, layerName2, fixedTime4);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				string layerName3 = Lua.lua_tostring(L, 3);
				playableAnimator.PlayInFixedTime(stateName7, layerName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.PlayInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFade(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float normalizedOffsetTime = (float)LuaRef.lua_tonumber(L, 4);
				float dValue = (float)LuaRef.lua_tonumber(L, 5);
				bool enablePoseMatching = LuaRef.lua_toboolean(L, 6);
				playableAnimator.CrossFade(stateName, layerIndex, normalizedOffsetTime, dValue, enablePoseMatching);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float normalizedOffsetTime2 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue2 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFade(stateName2, layerIndex2, normalizedOffsetTime2, dValue2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				float normalizedOffsetTime3 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.CrossFade(stateName3, layerIndex3, normalizedOffsetTime3);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				int layerIndex4 = LuaRef.xlua_tointeger(L, 3);
				playableAnimator.CrossFade(stateName4, layerIndex4);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				playableAnimator.CrossFade(stateName5);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex5 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime4 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue3 = (float)LuaRef.lua_tonumber(L, 6);
				bool enablePoseMatching2 = LuaRef.lua_toboolean(L, 7);
				playableAnimator.CrossFade(stateName6, normalizedTransitionTime, layerIndex5, normalizedOffsetTime4, dValue3, enablePoseMatching2);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime2 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex6 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime5 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue4 = (float)LuaRef.lua_tonumber(L, 6);
				playableAnimator.CrossFade(stateName7, normalizedTransitionTime2, layerIndex6, normalizedOffsetTime5, dValue4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName8 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime3 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex7 = LuaRef.xlua_tointeger(L, 4);
				float normalizedOffsetTime6 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFade(stateName8, normalizedTransitionTime3, layerIndex7, normalizedOffsetTime6);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName9 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime4 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex8 = LuaRef.xlua_tointeger(L, 4);
				playableAnimator.CrossFade(stateName9, normalizedTransitionTime4, layerIndex8);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName10 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime5 = (float)LuaRef.lua_tonumber(L, 3);
				playableAnimator.CrossFade(stateName10, normalizedTransitionTime5);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string stateName11 = Lua.lua_tostring(L, 2);
				string layerName = Lua.lua_tostring(L, 3);
				float normalizedOffsetTime7 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue5 = (float)LuaRef.lua_tonumber(L, 5);
				bool enablePoseMatching3 = LuaRef.lua_toboolean(L, 6);
				playableAnimator.CrossFade(stateName11, layerName, normalizedOffsetTime7, dValue5, enablePoseMatching3);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName12 = Lua.lua_tostring(L, 2);
				string layerName2 = Lua.lua_tostring(L, 3);
				float normalizedOffsetTime8 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue6 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFade(stateName12, layerName2, normalizedOffsetTime8, dValue6);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName13 = Lua.lua_tostring(L, 2);
				string layerName3 = Lua.lua_tostring(L, 3);
				float normalizedOffsetTime9 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.CrossFade(stateName13, layerName3, normalizedOffsetTime9);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string stateName14 = Lua.lua_tostring(L, 2);
				string layerName4 = Lua.lua_tostring(L, 3);
				playableAnimator.CrossFade(stateName14, layerName4);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				string stateName15 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime6 = (float)LuaRef.lua_tonumber(L, 3);
				string layerName5 = Lua.lua_tostring(L, 4);
				float normalizedOffsetTime10 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue7 = (float)LuaRef.lua_tonumber(L, 6);
				bool enablePoseMatching4 = LuaRef.lua_toboolean(L, 7);
				playableAnimator.CrossFade(stateName15, normalizedTransitionTime6, layerName5, normalizedOffsetTime10, dValue7, enablePoseMatching4);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string stateName16 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime7 = (float)LuaRef.lua_tonumber(L, 3);
				string layerName6 = Lua.lua_tostring(L, 4);
				float normalizedOffsetTime11 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue8 = (float)LuaRef.lua_tonumber(L, 6);
				playableAnimator.CrossFade(stateName16, normalizedTransitionTime7, layerName6, normalizedOffsetTime11, dValue8);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName17 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime8 = (float)LuaRef.lua_tonumber(L, 3);
				string layerName7 = Lua.lua_tostring(L, 4);
				float normalizedOffsetTime12 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFade(stateName17, normalizedTransitionTime8, layerName7, normalizedOffsetTime12);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string stateName18 = Lua.lua_tostring(L, 2);
				float normalizedTransitionTime9 = (float)LuaRef.lua_tonumber(L, 3);
				string layerName8 = Lua.lua_tostring(L, 4);
				playableAnimator.CrossFade(stateName18, normalizedTransitionTime9, layerName8);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.CrossFade!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFadeInFixedTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float fixedOffsetTime = (float)LuaRef.lua_tonumber(L, 4);
				float dValue = (float)LuaRef.lua_tonumber(L, 5);
				bool enablePoseMatching = LuaRef.lua_toboolean(L, 6);
				playableAnimator.CrossFadeInFixedTime(stateName, layerIndex, fixedOffsetTime, dValue, enablePoseMatching);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				float fixedOffsetTime2 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue2 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFadeInFixedTime(stateName2, layerIndex2, fixedOffsetTime2, dValue2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				int layerIndex3 = LuaRef.xlua_tointeger(L, 3);
				float fixedOffsetTime3 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.CrossFadeInFixedTime(stateName3, layerIndex3, fixedOffsetTime3);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				int layerIndex4 = LuaRef.xlua_tointeger(L, 3);
				playableAnimator.CrossFadeInFixedTime(stateName4, layerIndex4);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName5 = Lua.lua_tostring(L, 2);
				playableAnimator.CrossFadeInFixedTime(stateName5);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string stateName6 = Lua.lua_tostring(L, 2);
				string layerName = Lua.lua_tostring(L, 3);
				float fixedOffsetTime4 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue3 = (float)LuaRef.lua_tonumber(L, 5);
				bool enablePoseMatching2 = LuaRef.lua_toboolean(L, 6);
				playableAnimator.CrossFadeInFixedTime(stateName6, layerName, fixedOffsetTime4, dValue3, enablePoseMatching2);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName7 = Lua.lua_tostring(L, 2);
				string layerName2 = Lua.lua_tostring(L, 3);
				float fixedOffsetTime5 = (float)LuaRef.lua_tonumber(L, 4);
				float dValue4 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFadeInFixedTime(stateName7, layerName2, fixedOffsetTime5, dValue4);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName8 = Lua.lua_tostring(L, 2);
				string layerName3 = Lua.lua_tostring(L, 3);
				float fixedOffsetTime6 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.CrossFadeInFixedTime(stateName8, layerName3, fixedOffsetTime6);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string stateName9 = Lua.lua_tostring(L, 2);
				string layerName4 = Lua.lua_tostring(L, 3);
				playableAnimator.CrossFadeInFixedTime(stateName9, layerName4);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<TransitionInterruptionSource>(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				string stateName10 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex5 = LuaRef.xlua_tointeger(L, 4);
				float fixedOffsetTime7 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue5 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out TransitionInterruptionSource v);
				bool enablePoseMatching3 = LuaRef.lua_toboolean(L, 8);
				playableAnimator.CrossFadeInFixedTime(stateName10, fixedTransitionTime, layerIndex5, fixedOffsetTime7, dValue5, v, enablePoseMatching3);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<TransitionInterruptionSource>(L, 7))
			{
				string stateName11 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime2 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex6 = LuaRef.xlua_tointeger(L, 4);
				float fixedOffsetTime8 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue6 = (float)LuaRef.lua_tonumber(L, 6);
				objectTranslator.Get(L, 7, out TransitionInterruptionSource v2);
				playableAnimator.CrossFadeInFixedTime(stateName11, fixedTransitionTime2, layerIndex6, fixedOffsetTime8, dValue6, v2);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string stateName12 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime3 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex7 = LuaRef.xlua_tointeger(L, 4);
				float fixedOffsetTime9 = (float)LuaRef.lua_tonumber(L, 5);
				float dValue7 = (float)LuaRef.lua_tonumber(L, 6);
				playableAnimator.CrossFadeInFixedTime(stateName12, fixedTransitionTime3, layerIndex7, fixedOffsetTime9, dValue7);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName13 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime4 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex8 = LuaRef.xlua_tointeger(L, 4);
				float fixedOffsetTime10 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.CrossFadeInFixedTime(stateName13, fixedTransitionTime4, layerIndex8, fixedOffsetTime10);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName14 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime5 = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex9 = LuaRef.xlua_tointeger(L, 4);
				playableAnimator.CrossFadeInFixedTime(stateName14, fixedTransitionTime5, layerIndex9);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName15 = Lua.lua_tostring(L, 2);
				float fixedTransitionTime6 = (float)LuaRef.lua_tonumber(L, 3);
				playableAnimator.CrossFadeInFixedTime(stateName15, fixedTransitionTime6);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.CrossFadeInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFadeContinuous(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ContinuousAniClip.AniState[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				ContinuousAniClip.AniState[] clips = (ContinuousAniClip.AniState[])objectTranslator.GetObject(L, 2, typeof(ContinuousAniClip.AniState[]));
				int configId = LuaRef.xlua_tointeger(L, 3);
				playableAnimator.CrossFadeContinuous(clips, configId);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ContinuousAniClip.AniState[]>(L, 2))
			{
				ContinuousAniClip.AniState[] clips2 = (ContinuousAniClip.AniState[])objectTranslator.GetObject(L, 2, typeof(ContinuousAniClip.AniState[]));
				playableAnimator.CrossFadeContinuous(clips2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.CrossFadeContinuous!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateContinuous(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateContinuous();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AnimationClip>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				AnimationClip clip = (AnimationClip)objectTranslator.GetObject(L, 3, typeof(AnimationClip));
				int layerIndex = LuaRef.xlua_tointeger(L, 4);
				bool value = playableAnimator.AddState(stateName, clip, layerIndex);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AnimationClip>(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				AnimationClip clip2 = (AnimationClip)objectTranslator.GetObject(L, 3, typeof(AnimationClip));
				bool value2 = playableAnimator.AddState(stateName2, clip2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion motion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion));
				int layerIndex2 = LuaRef.xlua_tointeger(L, 4);
				bool value3 = playableAnimator.AddState(stateName3, motion, layerIndex2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion>(L, 3))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion motion2 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion));
				bool value4 = playableAnimator.AddState(stateName4, motion2);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.AddState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasState(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				bool value = playableAnimator.HasState(stateName, layerIndex);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				bool value2 = playableAnimator.HasState(stateName2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.HasState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStateSpeed(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float speed = (float)LuaRef.lua_tonumber(L, 3);
				int layerIndex = LuaRef.xlua_tointeger(L, 4);
				playableAnimator.SetStateSpeed(stateName, speed, layerIndex);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				float speed2 = (float)LuaRef.lua_tonumber(L, 3);
				playableAnimator.SetStateSpeed(stateName2, speed2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.SetStateSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerIndex(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layerName = Lua.lua_tostring(L, 2);
			int layerIndex = playableAnimator.GetLayerIndex(layerName);
			LuaRef.xlua_pushinteger(L, layerIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			RuntimeAnimatorControllerLayer runtimeLayer = playableAnimator.GetRuntimeLayer(layerIndex);
			objectTranslator.Push(L, runtimeLayer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorStateLength(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			string stateName = Lua.lua_tostring(L, 2);
			int layerIndex = LuaRef.xlua_tointeger(L, 3);
			float? animatorStateLength = playableAnimator.GetAnimatorStateLength(stateName, layerIndex);
			objectTranslator.PushAny(L, animatorStateLength);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreviousAnimatorStateInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo previousAnimatorStateInfo = playableAnimator.GetPreviousAnimatorStateInfo(layerIndex);
			objectTranslator.Push(L, previousAnimatorStateInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorBlendStateInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			string blendStateName = Lua.lua_tostring(L, 3);
			AnimatorBlendStateInfo animatorBlendStateInfo = playableAnimator.GetAnimatorBlendStateInfo(layerIndex, blendStateName);
			objectTranslator.Push(L, animatorBlendStateInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAnimatorStateInfoRef(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo v);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfoRef = playableAnimator.GetCurrentAnimatorStateInfoRef(layerIndex, v);
			objectTranslator.Push(L, currentAnimatorStateInfoRef);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreviousAnimatorStateInfoRef(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo v);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo previousAnimatorStateInfoRef = playableAnimator.GetPreviousAnimatorStateInfoRef(layerIndex, v);
			objectTranslator.Push(L, previousAnimatorStateInfoRef);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAnimatorStateInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = playableAnimator.GetCurrentAnimatorStateInfo(layerIndex);
			objectTranslator.Push(L, currentAnimatorStateInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStateNormalizedTime(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			double currentStateNormalizedTime = playableAnimator.GetCurrentStateNormalizedTime(layerIndex);
			LuaRef.lua_pushnumber(L, currentStateNormalizedTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreStateNormalizedTime(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			double preStateNormalizedTime = playableAnimator.GetPreStateNormalizedTime(layerIndex);
			LuaRef.lua_pushnumber(L, preStateNormalizedTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStateName(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			string currentStateName = playableAnimator.GetCurrentStateName(layerIndex);
			Lua.lua_pushstring(L, currentStateName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreStateName(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			string preStateName = playableAnimator.GetPreStateName(layerIndex);
			Lua.lua_pushstring(L, preStateName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStateWeight(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float currentStateWeight = playableAnimator.GetCurrentStateWeight(layerIndex);
			LuaRef.lua_pushnumber(L, currentStateWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreStateWeight(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float preStateWeight = playableAnimator.GetPreStateWeight(layerIndex);
			LuaRef.lua_pushnumber(L, preStateWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPlayInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator.PlayableCurrentInfo currentPlayInfo = ((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).GetCurrentPlayInfo();
			objectTranslator.Push(L, currentPlayInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayerWeight(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float weight = (float)LuaRef.lua_tonumber(L, 3);
			playableAnimator.SetLayerWeight(layerIndex, weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayerSpeed(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float speed = (float)LuaRef.lua_tonumber(L, 3);
			playableAnimator.SetLayerSpeed(layerIndex, speed);
			return 0;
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nameHash = LuaRef.xlua_tointeger(L, 2);
			bool value = playableAnimator.GetBool(nameHash);
			LuaRef.lua_pushboolean(L, value);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nameHash = LuaRef.xlua_tointeger(L, 2);
			int integer = playableAnimator.GetInteger(nameHash);
			LuaRef.xlua_pushinteger(L, integer);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nameHash = LuaRef.xlua_tointeger(L, 2);
			float num = playableAnimator.GetFloat(nameHash);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBool(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			bool value = LuaRef.lua_toboolean(L, 3);
			playableAnimator.SetBool(parameterName, value);
			return 0;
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nameHash = LuaRef.xlua_tointeger(L, 2);
			int value = LuaRef.xlua_tointeger(L, 3);
			playableAnimator.SetInteger(nameHash, value);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int parameterName = LuaRef.xlua_tointeger(L, 2);
			float value = (float)LuaRef.lua_tonumber(L, 3);
			playableAnimator.SetFloat(parameterName, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateLength(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float? stateLength = playableAnimator.GetStateLength(stateName, layerIndex);
				objectTranslator.PushAny(L, stateLength);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				float? stateLength2 = playableAnimator.GetStateLength(stateName2);
				objectTranslator.PushAny(L, stateLength2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetStateLength!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				RuntimeStateMotion state = playableAnimator.GetState(stateName, layerIndex);
				objectTranslator.Push(L, state);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				RuntimeStateMotion state2 = playableAnimator.GetState(stateName2);
				objectTranslator.Push(L, state2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.GetState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMontage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				string[] clipPaths = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState = playableAnimator.CreateMontage(clipPaths, rootMotion);
				objectTranslator.Push(L, runtimeMontageState);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<string[]>(L, 2))
			{
				string[] clipPaths2 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				RuntimeMontageState runtimeMontageState2 = playableAnimator.CreateMontage(clipPaths2);
				objectTranslator.Push(L, runtimeMontageState2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				AnimationClip[] clips = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion2 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState3 = playableAnimator.CreateMontage(clips, rootMotion2);
				objectTranslator.Push(L, runtimeMontageState3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<AnimationClip[]>(L, 2))
			{
				AnimationClip[] clips2 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				RuntimeMontageState runtimeMontageState4 = playableAnimator.CreateMontage(clips2);
				objectTranslator.Push(L, runtimeMontageState4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.CreateMontage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayMontage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v);
				float enterNormalOffsetTime = (float)LuaRef.lua_tonumber(L, 3);
				bool autoExit = LuaRef.lua_toboolean(L, 4);
				float exitTime = (float)LuaRef.lua_tonumber(L, 5);
				float exitDuration = (float)LuaRef.lua_tonumber(L, 6);
				playableAnimator.PlayMontage(v, enterNormalOffsetTime, autoExit, exitTime, exitDuration);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v2);
				float enterNormalOffsetTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool autoExit2 = LuaRef.lua_toboolean(L, 4);
				float exitTime2 = (float)LuaRef.lua_tonumber(L, 5);
				playableAnimator.PlayMontage(v2, enterNormalOffsetTime2, autoExit2, exitTime2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v3);
				float enterNormalOffsetTime3 = (float)LuaRef.lua_tonumber(L, 3);
				bool autoExit3 = LuaRef.lua_toboolean(L, 4);
				playableAnimator.PlayMontage(v3, enterNormalOffsetTime3, autoExit3);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v4);
				float enterNormalOffsetTime4 = (float)LuaRef.lua_tonumber(L, 3);
				playableAnimator.PlayMontage(v4, enterNormalOffsetTime4);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<RuntimeMontageState>(L, 2))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v5);
				playableAnimator.PlayMontage(v5);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string[] clipPaths = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime5 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit4 = LuaRef.lua_toboolean(L, 5);
				float exitTime3 = (float)LuaRef.lua_tonumber(L, 6);
				float exitDuration2 = (float)LuaRef.lua_tonumber(L, 7);
				RuntimeMontageState runtimeMontageState = playableAnimator.PlayMontage(clipPaths, rootMotion, enterNormalOffsetTime5, autoExit4, exitTime3, exitDuration2);
				objectTranslator.Push(L, runtimeMontageState);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string[] clipPaths2 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion2 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime6 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit5 = LuaRef.lua_toboolean(L, 5);
				float exitTime4 = (float)LuaRef.lua_tonumber(L, 6);
				RuntimeMontageState runtimeMontageState2 = playableAnimator.PlayMontage(clipPaths2, rootMotion2, enterNormalOffsetTime6, autoExit5, exitTime4);
				objectTranslator.Push(L, runtimeMontageState2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string[] clipPaths3 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion3 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime7 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit6 = LuaRef.lua_toboolean(L, 5);
				RuntimeMontageState runtimeMontageState3 = playableAnimator.PlayMontage(clipPaths3, rootMotion3, enterNormalOffsetTime7, autoExit6);
				objectTranslator.Push(L, runtimeMontageState3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string[] clipPaths4 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion4 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime8 = (float)LuaRef.lua_tonumber(L, 4);
				RuntimeMontageState runtimeMontageState4 = playableAnimator.PlayMontage(clipPaths4, rootMotion4, enterNormalOffsetTime8);
				objectTranslator.Push(L, runtimeMontageState4);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				string[] clipPaths5 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion5 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState5 = playableAnimator.PlayMontage(clipPaths5, rootMotion5);
				objectTranslator.Push(L, runtimeMontageState5);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<string[]>(L, 2))
			{
				string[] clipPaths6 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				RuntimeMontageState runtimeMontageState6 = playableAnimator.PlayMontage(clipPaths6);
				objectTranslator.Push(L, runtimeMontageState6);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				AnimationClip[] clips = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion6 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime9 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit7 = LuaRef.lua_toboolean(L, 5);
				float exitTime5 = (float)LuaRef.lua_tonumber(L, 6);
				float exitDuration3 = (float)LuaRef.lua_tonumber(L, 7);
				RuntimeMontageState runtimeMontageState7 = playableAnimator.PlayMontage(clips, rootMotion6, enterNormalOffsetTime9, autoExit7, exitTime5, exitDuration3);
				objectTranslator.Push(L, runtimeMontageState7);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				AnimationClip[] clips2 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion7 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime10 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit8 = LuaRef.lua_toboolean(L, 5);
				float exitTime6 = (float)LuaRef.lua_tonumber(L, 6);
				RuntimeMontageState runtimeMontageState8 = playableAnimator.PlayMontage(clips2, rootMotion7, enterNormalOffsetTime10, autoExit8, exitTime6);
				objectTranslator.Push(L, runtimeMontageState8);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				AnimationClip[] clips3 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion8 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime11 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit9 = LuaRef.lua_toboolean(L, 5);
				RuntimeMontageState runtimeMontageState9 = playableAnimator.PlayMontage(clips3, rootMotion8, enterNormalOffsetTime11, autoExit9);
				objectTranslator.Push(L, runtimeMontageState9);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				AnimationClip[] clips4 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion9 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime12 = (float)LuaRef.lua_tonumber(L, 4);
				RuntimeMontageState runtimeMontageState10 = playableAnimator.PlayMontage(clips4, rootMotion9, enterNormalOffsetTime12);
				objectTranslator.Push(L, runtimeMontageState10);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				AnimationClip[] clips5 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion10 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState11 = playableAnimator.PlayMontage(clips5, rootMotion10);
				objectTranslator.Push(L, runtimeMontageState11);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<AnimationClip[]>(L, 2))
			{
				AnimationClip[] clips6 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				RuntimeMontageState runtimeMontageState12 = playableAnimator.PlayMontage(clips6);
				objectTranslator.Push(L, runtimeMontageState12);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.PlayMontage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFadeMontage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v);
				float enterNormalOffsetTime = (float)LuaRef.lua_tonumber(L, 3);
				float enterDuration = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit = LuaRef.lua_toboolean(L, 5);
				float exitNormalTime = (float)LuaRef.lua_tonumber(L, 6);
				float exitDuration = (float)LuaRef.lua_tonumber(L, 7);
				playableAnimator.CrossFadeMontage(v, enterNormalOffsetTime, enterDuration, autoExit, exitNormalTime, exitDuration);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v2);
				float enterNormalOffsetTime2 = (float)LuaRef.lua_tonumber(L, 3);
				float enterDuration2 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit2 = LuaRef.lua_toboolean(L, 5);
				float exitNormalTime2 = (float)LuaRef.lua_tonumber(L, 6);
				playableAnimator.CrossFadeMontage(v2, enterNormalOffsetTime2, enterDuration2, autoExit2, exitNormalTime2);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v3);
				float enterNormalOffsetTime3 = (float)LuaRef.lua_tonumber(L, 3);
				float enterDuration3 = (float)LuaRef.lua_tonumber(L, 4);
				bool autoExit3 = LuaRef.lua_toboolean(L, 5);
				playableAnimator.CrossFadeMontage(v3, enterNormalOffsetTime3, enterDuration3, autoExit3);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v4);
				float enterNormalOffsetTime4 = (float)LuaRef.lua_tonumber(L, 3);
				float enterDuration4 = (float)LuaRef.lua_tonumber(L, 4);
				playableAnimator.CrossFadeMontage(v4, enterNormalOffsetTime4, enterDuration4);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RuntimeMontageState>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v5);
				float enterNormalOffsetTime5 = (float)LuaRef.lua_tonumber(L, 3);
				playableAnimator.CrossFadeMontage(v5, enterNormalOffsetTime5);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<RuntimeMontageState>(L, 2))
			{
				objectTranslator.Get(L, 2, out RuntimeMontageState v6);
				playableAnimator.CrossFadeMontage(v6);
				return 0;
			}
			if (num == 8 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8))
			{
				string[] clipPaths = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime6 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration5 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit4 = LuaRef.lua_toboolean(L, 6);
				float exitTime = (float)LuaRef.lua_tonumber(L, 7);
				float exitDuration2 = (float)LuaRef.lua_tonumber(L, 8);
				RuntimeMontageState runtimeMontageState = playableAnimator.CrossFadeMontage(clipPaths, rootMotion, enterNormalOffsetTime6, enterDuration5, autoExit4, exitTime, exitDuration2);
				objectTranslator.Push(L, runtimeMontageState);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string[] clipPaths2 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion2 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime7 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration6 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit5 = LuaRef.lua_toboolean(L, 6);
				float exitTime2 = (float)LuaRef.lua_tonumber(L, 7);
				RuntimeMontageState runtimeMontageState2 = playableAnimator.CrossFadeMontage(clipPaths2, rootMotion2, enterNormalOffsetTime7, enterDuration6, autoExit5, exitTime2);
				objectTranslator.Push(L, runtimeMontageState2);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string[] clipPaths3 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion3 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime8 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration7 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit6 = LuaRef.lua_toboolean(L, 6);
				RuntimeMontageState runtimeMontageState3 = playableAnimator.CrossFadeMontage(clipPaths3, rootMotion3, enterNormalOffsetTime8, enterDuration7, autoExit6);
				objectTranslator.Push(L, runtimeMontageState3);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string[] clipPaths4 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion4 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime9 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration8 = (float)LuaRef.lua_tonumber(L, 5);
				RuntimeMontageState runtimeMontageState4 = playableAnimator.CrossFadeMontage(clipPaths4, rootMotion4, enterNormalOffsetTime9, enterDuration8);
				objectTranslator.Push(L, runtimeMontageState4);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string[] clipPaths5 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion5 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime10 = (float)LuaRef.lua_tonumber(L, 4);
				RuntimeMontageState runtimeMontageState5 = playableAnimator.CrossFadeMontage(clipPaths5, rootMotion5, enterNormalOffsetTime10);
				objectTranslator.Push(L, runtimeMontageState5);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				string[] clipPaths6 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion6 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState6 = playableAnimator.CrossFadeMontage(clipPaths6, rootMotion6);
				objectTranslator.Push(L, runtimeMontageState6);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<string[]>(L, 2))
			{
				string[] clipPaths7 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				RuntimeMontageState runtimeMontageState7 = playableAnimator.CrossFadeMontage(clipPaths7);
				objectTranslator.Push(L, runtimeMontageState7);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8))
			{
				AnimationClip[] clips = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion7 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime11 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration9 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit7 = LuaRef.lua_toboolean(L, 6);
				float exitTime3 = (float)LuaRef.lua_tonumber(L, 7);
				float exitDuration3 = (float)LuaRef.lua_tonumber(L, 8);
				RuntimeMontageState runtimeMontageState8 = playableAnimator.CrossFadeMontage(clips, rootMotion7, enterNormalOffsetTime11, enterDuration9, autoExit7, exitTime3, exitDuration3);
				objectTranslator.Push(L, runtimeMontageState8);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				AnimationClip[] clips2 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion8 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime12 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration10 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit8 = LuaRef.lua_toboolean(L, 6);
				float exitTime4 = (float)LuaRef.lua_tonumber(L, 7);
				RuntimeMontageState runtimeMontageState9 = playableAnimator.CrossFadeMontage(clips2, rootMotion8, enterNormalOffsetTime12, enterDuration10, autoExit8, exitTime4);
				objectTranslator.Push(L, runtimeMontageState9);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				AnimationClip[] clips3 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion9 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime13 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration11 = (float)LuaRef.lua_tonumber(L, 5);
				bool autoExit9 = LuaRef.lua_toboolean(L, 6);
				RuntimeMontageState runtimeMontageState10 = playableAnimator.CrossFadeMontage(clips3, rootMotion9, enterNormalOffsetTime13, enterDuration11, autoExit9);
				objectTranslator.Push(L, runtimeMontageState10);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				AnimationClip[] clips4 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion10 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime14 = (float)LuaRef.lua_tonumber(L, 4);
				float enterDuration12 = (float)LuaRef.lua_tonumber(L, 5);
				RuntimeMontageState runtimeMontageState11 = playableAnimator.CrossFadeMontage(clips4, rootMotion10, enterNormalOffsetTime14, enterDuration12);
				objectTranslator.Push(L, runtimeMontageState11);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				AnimationClip[] clips5 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion11 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				float enterNormalOffsetTime15 = (float)LuaRef.lua_tonumber(L, 4);
				RuntimeMontageState runtimeMontageState12 = playableAnimator.CrossFadeMontage(clips5, rootMotion11, enterNormalOffsetTime15);
				objectTranslator.Push(L, runtimeMontageState12);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<AnimationClip[]>(L, 2) && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion>(L, 3))
			{
				AnimationClip[] clips6 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion12 = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion));
				RuntimeMontageState runtimeMontageState13 = playableAnimator.CrossFadeMontage(clips6, rootMotion12);
				objectTranslator.Push(L, runtimeMontageState13);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<AnimationClip[]>(L, 2))
			{
				AnimationClip[] clips7 = (AnimationClip[])objectTranslator.GetObject(L, 2, typeof(AnimationClip[]));
				RuntimeMontageState runtimeMontageState14 = playableAnimator.CrossFadeMontage(clips7);
				objectTranslator.Push(L, runtimeMontageState14);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.CrossFadeMontage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.animator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speed(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, playableAnimator.speed);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.rootMotionController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blackBoard(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.blackBoard);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockState(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.lockState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_applyRootMotion(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.applyRootMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cullingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.cullingMode);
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
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.updateMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.avatar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useLod(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.useLod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationNotifyEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.animationNotifyEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateNotify(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.stateNotify);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRunning(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.isRunning);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasRun(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.hasRunBattle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasEngage(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.HasEngage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasEngageF(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.HasEngageF);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultAnimatorController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.defaultAnimatorController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runtimeAnimatorController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.runtimeAnimatorController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freshBonesCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableAnimator.freshBonesCallBack);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lodDistances(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, PlayableAnimator.lodDistances);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lodFrameFrequencyCounts(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, PlayableAnimator.lodFrameFrequencyCounts);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameFrequencyCount(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playableAnimator.frameFrequencyCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOpenStackDebug(IntPtr L)
	{
		try
		{
			PlayableAnimator playableAnimator = (PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableAnimator.isOpenStackDebug);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speed(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = (float)LuaRef.lua_tonumber(L, 2);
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
			((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).rootMotionController = (RootMotionController)objectTranslator.GetObject(L, 2, typeof(RootMotionController));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blackBoard(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).blackBoard = (PlayableDataCenter)objectTranslator.GetObject(L, 2, typeof(PlayableDataCenter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockState(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lockState = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_applyRootMotion(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).applyRootMotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cullingMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AnimatorCullingMode v);
			playableAnimator.cullingMode = v;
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
			PlayableAnimator playableAnimator = (PlayableAnimator)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableAnimator.UpdateMode v);
			playableAnimator.updateMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).avatar = (Avatar)objectTranslator.GetObject(L, 2, typeof(Avatar));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useLod(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useLod = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultAnimatorController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).defaultAnimatorController = (AnimatorController)objectTranslator.GetObject(L, 2, typeof(AnimatorController));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_freshBonesCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayableAnimator)objectTranslator.FastGetCSObj(L, 1)).freshBonesCallBack = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lodDistances(IntPtr L)
	{
		try
		{
			PlayableAnimator.lodDistances = (float[])ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(float[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lodFrameFrequencyCounts(IntPtr L)
	{
		try
		{
			PlayableAnimator.lodFrameFrequencyCounts = (int[])ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(int[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameFrequencyCount(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).frameFrequencyCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isOpenStackDebug(IntPtr L)
	{
		try
		{
			((PlayableAnimator)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOpenStackDebug = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
