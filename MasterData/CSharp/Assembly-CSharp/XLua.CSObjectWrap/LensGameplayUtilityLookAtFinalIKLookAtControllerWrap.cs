using System;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityLookAtFinalIKLookAtControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LookAtController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 21, 20);
		Utils.RegisterFunc(L, -3, "ChangeTarget", _m_ChangeTarget);
		Utils.RegisterFunc(L, -3, "TurnToTargetImmediately", _m_TurnToTargetImmediately);
		Utils.RegisterFunc(L, -3, "StartLookingTarget", _m_StartLookingTarget);
		Utils.RegisterFunc(L, -3, "ResumeLookingTarget", _m_ResumeLookingTarget);
		Utils.RegisterFunc(L, -3, "StopLookingTarget", _m_StopLookingTarget);
		Utils.RegisterFunc(L, -2, "target", _g_get_target);
		Utils.RegisterFunc(L, -2, "IsStopping", _g_get_IsStopping);
		Utils.RegisterFunc(L, -2, "ik", _g_get_ik);
		Utils.RegisterFunc(L, -2, "lookAtAngleLimit", _g_get_lookAtAngleLimit);
		Utils.RegisterFunc(L, -2, "rotateAngleLimit", _g_get_rotateAngleLimit);
		Utils.RegisterFunc(L, -2, "testTarget", _g_get_testTarget);
		Utils.RegisterFunc(L, -2, "weight", _g_get_weight);
		Utils.RegisterFunc(L, -2, "offset", _g_get_offset);
		Utils.RegisterFunc(L, -2, "targetSwitchSmoothTime", _g_get_targetSwitchSmoothTime);
		Utils.RegisterFunc(L, -2, "weightSmoothTime", _g_get_weightSmoothTime);
		Utils.RegisterFunc(L, -2, "smoothTurnTowardsTarget", _g_get_smoothTurnTowardsTarget);
		Utils.RegisterFunc(L, -2, "maxRadiansDelta", _g_get_maxRadiansDelta);
		Utils.RegisterFunc(L, -2, "maxMagnitudeDelta", _g_get_maxMagnitudeDelta);
		Utils.RegisterFunc(L, -2, "slerpSpeed", _g_get_slerpSpeed);
		Utils.RegisterFunc(L, -2, "pivotOffsetFromRoot", _g_get_pivotOffsetFromRoot);
		Utils.RegisterFunc(L, -2, "minDistance", _g_get_minDistance);
		Utils.RegisterFunc(L, -2, "maxRootAngle", _g_get_maxRootAngle);
		Utils.RegisterFunc(L, -2, "lastTarget", _g_get_lastTarget);
		Utils.RegisterFunc(L, -2, "eyeL", _g_get_eyeL);
		Utils.RegisterFunc(L, -2, "eyeR", _g_get_eyeR);
		Utils.RegisterFunc(L, -2, "newTarget", _g_get_newTarget);
		Utils.RegisterFunc(L, -1, "target", _s_set_target);
		Utils.RegisterFunc(L, -1, "ik", _s_set_ik);
		Utils.RegisterFunc(L, -1, "lookAtAngleLimit", _s_set_lookAtAngleLimit);
		Utils.RegisterFunc(L, -1, "rotateAngleLimit", _s_set_rotateAngleLimit);
		Utils.RegisterFunc(L, -1, "testTarget", _s_set_testTarget);
		Utils.RegisterFunc(L, -1, "weight", _s_set_weight);
		Utils.RegisterFunc(L, -1, "offset", _s_set_offset);
		Utils.RegisterFunc(L, -1, "targetSwitchSmoothTime", _s_set_targetSwitchSmoothTime);
		Utils.RegisterFunc(L, -1, "weightSmoothTime", _s_set_weightSmoothTime);
		Utils.RegisterFunc(L, -1, "smoothTurnTowardsTarget", _s_set_smoothTurnTowardsTarget);
		Utils.RegisterFunc(L, -1, "maxRadiansDelta", _s_set_maxRadiansDelta);
		Utils.RegisterFunc(L, -1, "maxMagnitudeDelta", _s_set_maxMagnitudeDelta);
		Utils.RegisterFunc(L, -1, "slerpSpeed", _s_set_slerpSpeed);
		Utils.RegisterFunc(L, -1, "pivotOffsetFromRoot", _s_set_pivotOffsetFromRoot);
		Utils.RegisterFunc(L, -1, "minDistance", _s_set_minDistance);
		Utils.RegisterFunc(L, -1, "maxRootAngle", _s_set_maxRootAngle);
		Utils.RegisterFunc(L, -1, "lastTarget", _s_set_lastTarget);
		Utils.RegisterFunc(L, -1, "eyeL", _s_set_eyeL);
		Utils.RegisterFunc(L, -1, "eyeR", _s_set_eyeR);
		Utils.RegisterFunc(L, -1, "newTarget", _s_set_newTarget);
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
				LookAtController o = new LookAtController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.LookAtController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeTarget(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeTarget();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TurnToTargetImmediately(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TurnToTargetImmediately();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartLookingTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				float fadeTime = (float)LuaRef.lua_tonumber(L, 3);
				lookAtController.StartLookingTarget(target, fadeTime);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
			{
				Transform target2 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				lookAtController.StartLookingTarget(target2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.LookAtController.StartLookingTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeLookingTarget(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResumeLookingTarget();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopLookingTarget(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float fadeTime = (float)LuaRef.lua_tonumber(L, 2);
				lookAtController.StopLookingTarget(fadeTime);
				return 0;
			}
			if (num == 1)
			{
				lookAtController.StopLookingTarget();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.LookAtController.StopLookingTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.target);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsStopping(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lookAtController.IsStopping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ik(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.ik);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtAngleLimit(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.lookAtAngleLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotateAngleLimit(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.rotateAngleLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_testTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.testTarget);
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
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.weight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_offset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, lookAtController.offset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetSwitchSmoothTime(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.targetSwitchSmoothTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weightSmoothTime(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.weightSmoothTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_smoothTurnTowardsTarget(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lookAtController.smoothTurnTowardsTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxRadiansDelta(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.maxRadiansDelta);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxMagnitudeDelta(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.maxMagnitudeDelta);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slerpSpeed(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.slerpSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pivotOffsetFromRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, lookAtController.pivotOffsetFromRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minDistance(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.minDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxRootAngle(IntPtr L)
	{
		try
		{
			LookAtController lookAtController = (LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lookAtController.maxRootAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.lastTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyeL(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.eyeL);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyeR(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.eyeR);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtController.newTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ik(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).ik = (LookAtIK)objectTranslator.GetObject(L, 2, typeof(LookAtIK));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtAngleLimit(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lookAtAngleLimit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotateAngleLimit(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rotateAngleLimit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_testTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).testTarget = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_weight(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).weight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_offset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			lookAtController.offset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetSwitchSmoothTime(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetSwitchSmoothTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_weightSmoothTime(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).weightSmoothTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_smoothTurnTowardsTarget(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).smoothTurnTowardsTarget = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxRadiansDelta(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxRadiansDelta = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxMagnitudeDelta(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxMagnitudeDelta = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_slerpSpeed(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).slerpSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pivotOffsetFromRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtController lookAtController = (LookAtController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			lookAtController.pivotOffsetFromRoot = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_minDistance(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxRootAngle(IntPtr L)
	{
		try
		{
			((LookAtController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxRootAngle = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).lastTarget = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyeL(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).eyeL = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyeR(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).eyeR = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtController)objectTranslator.FastGetCSObj(L, 1)).newTarget = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
