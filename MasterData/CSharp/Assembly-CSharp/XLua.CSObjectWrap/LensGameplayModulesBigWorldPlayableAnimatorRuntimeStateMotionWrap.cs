using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Playables;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayableAnimatorRuntimeStateMotionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RuntimeStateMotion);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 25, 16, 2);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetLayerMotion", _m_SetLayerMotion);
		Utils.RegisterFunc(L, -3, "GetBestFit", _m_GetBestFit);
		Utils.RegisterFunc(L, -3, "OnEnter", _m_OnEnter);
		Utils.RegisterFunc(L, -3, "OnExit", _m_OnExit);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaPosition", _m_GetCurrentDeltaPosition);
		Utils.RegisterFunc(L, -3, "GetDeltaPosition", _m_GetDeltaPosition);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaVelocity", _m_GetCurrentDeltaVelocity);
		Utils.RegisterFunc(L, -3, "GetCurrentDeltaRotation", _m_GetCurrentDeltaRotation);
		Utils.RegisterFunc(L, -3, "GetRootMotionAverageSpeed", _m_GetRootMotionAverageSpeed);
		Utils.RegisterFunc(L, -3, "StartReady", _m_StartReady);
		Utils.RegisterFunc(L, -3, "StopReady", _m_StopReady);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "CanToDestinationState", _m_CanToDestinationState);
		Utils.RegisterFunc(L, -3, "SetWeight", _m_SetWeight);
		Utils.RegisterFunc(L, -3, "SetSpeed", _m_SetSpeed);
		Utils.RegisterFunc(L, -3, "SetTime", _m_SetTime);
		Utils.RegisterFunc(L, -3, "DestroyAllPlayable", _m_DestroyAllPlayable);
		Utils.RegisterFunc(L, -3, "RebuildPlayable", _m_RebuildPlayable);
		Utils.RegisterFunc(L, -3, "DisconnectPlayable", _m_DisconnectPlayable);
		Utils.RegisterFunc(L, -3, "DisconnectAllPlayable", _m_DisconnectAllPlayable);
		Utils.RegisterFunc(L, -3, "GetPlayable", _m_GetPlayable);
		Utils.RegisterFunc(L, -3, "UpdatePlayable", _m_UpdatePlayable);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "DataStr", _m_DataStr);
		Utils.RegisterFunc(L, -2, "stateName", _g_get_stateName);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "playableStatus", _g_get_playableStatus);
		Utils.RegisterFunc(L, -2, "length", _g_get_length);
		Utils.RegisterFunc(L, -2, "isPlayableRunning", _g_get_isPlayableRunning);
		Utils.RegisterFunc(L, -2, "isLooping", _g_get_isLooping);
		Utils.RegisterFunc(L, -2, "weight", _g_get_weight);
		Utils.RegisterFunc(L, -2, "time", _g_get_time);
		Utils.RegisterFunc(L, -2, "prevTime", _g_get_prevTime);
		Utils.RegisterFunc(L, -2, "normalizedTime", _g_get_normalizedTime);
		Utils.RegisterFunc(L, -2, "isRunning", _g_get_isRunning);
		Utils.RegisterFunc(L, -2, "runtimeMotion", _g_get_runtimeMotion);
		Utils.RegisterFunc(L, -2, "state", _g_get_state);
		Utils.RegisterFunc(L, -2, "m_layerRuntimeMotion", _g_get_m_layerRuntimeMotion);
		Utils.RegisterFunc(L, -2, "m_layerIndexToListIndex", _g_get_m_layerIndexToListIndex);
		Utils.RegisterFunc(L, -1, "m_layerRuntimeMotion", _s_set_m_layerRuntimeMotion);
		Utils.RegisterFunc(L, -1, "m_layerIndexToListIndex", _s_set_m_layerIndexToListIndex);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "New", _m_New_xlua_st_);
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
				RuntimeStateMotion o = new RuntimeStateMotion();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeStateMotion constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_New_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			State state = (State)objectTranslator.GetObject(L, 1, typeof(State));
			RuntimeAnimatorControllerLayer controllerLayer = (RuntimeAnimatorControllerLayer)objectTranslator.GetObject(L, 2, typeof(RuntimeAnimatorControllerLayer));
			PlayableDataCenter blackBoard = (PlayableDataCenter)objectTranslator.GetObject(L, 3, typeof(PlayableDataCenter));
			RuntimeStateMotion o = RuntimeStateMotion.New(state, controllerLayer, blackBoard);
			objectTranslator.Push(L, o);
			return 1;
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			State state = (State)objectTranslator.GetObject(L, 2, typeof(State));
			RuntimeAnimatorControllerLayer layer = (RuntimeAnimatorControllerLayer)objectTranslator.GetObject(L, 3, typeof(RuntimeAnimatorControllerLayer));
			PlayableDataCenter blackBoard = (PlayableDataCenter)objectTranslator.GetObject(L, 4, typeof(PlayableDataCenter));
			runtimeStateMotion.Initialize(state, layer, blackBoard);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayerMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion motion = (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)objectTranslator.GetObject(L, 3, typeof(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion));
			runtimeStateMotion.SetLayerMotion(layerIndex, motion);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBestFit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool force = LuaRef.lua_toboolean(L, 2);
				bool bestFit = runtimeStateMotion.GetBestFit(out var poseFitData, force);
				LuaRef.lua_pushboolean(L, bestFit);
				objectTranslator.Push(L, poseFitData);
				return 2;
			}
			if (num == 1)
			{
				bool bestFit2 = runtimeStateMotion.GetBestFit(out var poseFitData2);
				LuaRef.lua_pushboolean(L, bestFit2);
				objectTranslator.Push(L, poseFitData2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeStateMotion.GetBestFit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnter(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float enterTime = (float)LuaRef.lua_tonumber(L, 2);
			runtimeStateMotion.OnEnter(enterTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExit(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float fadeOutDuration = (float)LuaRef.lua_tonumber(L, 2);
			runtimeStateMotion.OnExit(fadeOutDuration);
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				bool needIdentity = LuaRef.lua_toboolean(L, 3);
				Vector3 currentDeltaPosition = runtimeStateMotion.GetCurrentDeltaPosition(deltaTime, needIdentity);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool needIdentity2 = LuaRef.lua_toboolean(L, 4);
				Vector3 currentDeltaPosition2 = runtimeStateMotion.GetCurrentDeltaPosition(offsetTime, deltaTime2, needIdentity2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaPosition2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeStateMotion.GetCurrentDeltaPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDeltaPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			float time = (float)LuaRef.lua_tonumber(L, 2);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 3);
			bool needIdentity = LuaRef.lua_toboolean(L, 4);
			Vector3 deltaPosition = runtimeStateMotion.GetDeltaPosition(time, deltaTime, needIdentity);
			objectTranslator.PushUnityEngineVector3(L, deltaPosition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDeltaVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				bool needIdentity = LuaRef.lua_toboolean(L, 3);
				Vector3 currentDeltaVelocity = runtimeStateMotion.GetCurrentDeltaVelocity(deltaTime, needIdentity);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool needIdentity2 = LuaRef.lua_toboolean(L, 4);
				Vector3 currentDeltaVelocity2 = runtimeStateMotion.GetCurrentDeltaVelocity(offsetTime, deltaTime2, needIdentity2);
				objectTranslator.PushUnityEngineVector3(L, currentDeltaVelocity2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeStateMotion.GetCurrentDeltaVelocity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDeltaRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				Quaternion currentDeltaRotation = runtimeStateMotion.GetCurrentDeltaRotation(deltaTime);
				objectTranslator.PushUnityEngineQuaternion(L, currentDeltaRotation);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float offsetTime = (float)LuaRef.lua_tonumber(L, 2);
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Quaternion currentDeltaRotation2 = runtimeStateMotion.GetCurrentDeltaRotation(offsetTime, deltaTime2);
				objectTranslator.PushUnityEngineQuaternion(L, currentDeltaRotation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeStateMotion.GetCurrentDeltaRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootMotionAverageSpeed(IntPtr L)
	{
		try
		{
			_ = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_toboolean(L, 2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartReady(IntPtr L)
	{
		try
		{
			_ = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopReady(IntPtr L)
	{
		try
		{
			_ = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			float weight = (float)LuaRef.lua_tonumber(L, 3);
			runtimeStateMotion.OnUpdate(deltaTime, weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanToDestinationState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			float dValue = (float)LuaRef.lua_tonumber(L, 2);
			string destName = Lua.lua_tostring(L, 3);
			bool value = runtimeStateMotion.CanToDestinationState(out var runtimeTransition, ref dValue, ref destName);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, runtimeTransition);
			LuaRef.lua_pushnumber(L, dValue);
			Lua.lua_pushstring(L, destName);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeight(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float weight = (float)LuaRef.lua_tonumber(L, 2);
			runtimeStateMotion.SetWeight(weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSpeed(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float speed = (float)LuaRef.lua_tonumber(L, 2);
			runtimeStateMotion.SetSpeed(speed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTime(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			runtimeStateMotion.SetTime(time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAllPlayable(IntPtr L)
	{
		try
		{
			((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DestroyAllPlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RebuildPlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableGraph v);
			Playable playable = runtimeStateMotion.RebuildPlayable(v);
			objectTranslator.Push(L, playable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisconnectPlayable(IntPtr L)
	{
		try
		{
			((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisconnectPlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisconnectAllPlayable(IntPtr L)
	{
		try
		{
			((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisconnectAllPlayable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Playable playable = ((RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1)).GetPlayable();
			objectTranslator.Push(L, playable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdatePlayable(IntPtr L)
	{
		try
		{
			((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdatePlayable();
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
			((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DataStr(IntPtr L)
	{
		try
		{
			string str = ((RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DataStr();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateName(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, runtimeStateMotion.stateName);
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, runtimeStateMotion.version);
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.speed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, runtimeStateMotion.playableStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_length(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.length);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPlayableRunning(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, runtimeStateMotion.isPlayableRunning);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLooping(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, runtimeStateMotion.isLooping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weight(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.weight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_time(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.time);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_prevTime(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.prevTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalizedTime(IntPtr L)
	{
		try
		{
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, runtimeStateMotion.normalizedTime);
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
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, runtimeStateMotion.isRunning);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runtimeMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, runtimeStateMotion.runtimeMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, runtimeStateMotion.state);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_layerRuntimeMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, runtimeStateMotion.m_layerRuntimeMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_layerIndexToListIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RuntimeStateMotion runtimeStateMotion = (RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, runtimeStateMotion.m_layerIndexToListIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_layerRuntimeMotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1)).m_layerRuntimeMotion = (Dictionary<int, RuntimeMotion>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, RuntimeMotion>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_layerIndexToListIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RuntimeStateMotion)objectTranslator.FastGetCSObj(L, 1)).m_layerIndexToListIndex = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
