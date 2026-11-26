using System;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityLookAtFinalIKIKSolverLookAtWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(IKSolverLookAt);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 23, 23);
		Utils.RegisterFunc(L, -3, "SetLookAtWeight", _m_SetLookAtWeight);
		Utils.RegisterFunc(L, -3, "InitDefaultLocalState", _m_InitDefaultLocalState);
		Utils.RegisterFunc(L, -3, "StoreDefaultLocalState", _m_StoreDefaultLocalState);
		Utils.RegisterFunc(L, -3, "SetDirty", _m_SetDirty);
		Utils.RegisterFunc(L, -3, "FixTransforms", _m_FixTransforms);
		Utils.RegisterFunc(L, -3, "IsValid", _m_IsValid);
		Utils.RegisterFunc(L, -3, "GetPoints", _m_GetPoints);
		Utils.RegisterFunc(L, -3, "GetPoint", _m_GetPoint);
		Utils.RegisterFunc(L, -3, "SetChain", _m_SetChain);
		Utils.RegisterFunc(L, -3, "SetForStory", _m_SetForStory);
		Utils.RegisterFunc(L, -3, "SetUseOverrideEyesWeight", _m_SetUseOverrideEyesWeight);
		Utils.RegisterFunc(L, -3, "SetOverrideEyesWeight", _m_SetOverrideEyesWeight);
		Utils.RegisterFunc(L, -2, "checkTarget", _g_get_checkTarget);
		Utils.RegisterFunc(L, -2, "directionYWeight", _g_get_directionYWeight);
		Utils.RegisterFunc(L, -2, "target", _g_get_target);
		Utils.RegisterFunc(L, -2, "spine", _g_get_spine);
		Utils.RegisterFunc(L, -2, "head", _g_get_head);
		Utils.RegisterFunc(L, -2, "eyes", _g_get_eyes);
		Utils.RegisterFunc(L, -2, "bodyWeight", _g_get_bodyWeight);
		Utils.RegisterFunc(L, -2, "headWeight", _g_get_headWeight);
		Utils.RegisterFunc(L, -2, "eyesWeight", _g_get_eyesWeight);
		Utils.RegisterFunc(L, -2, "clampWeight", _g_get_clampWeight);
		Utils.RegisterFunc(L, -2, "clampWeightHead", _g_get_clampWeightHead);
		Utils.RegisterFunc(L, -2, "clampWeightEyes", _g_get_clampWeightEyes);
		Utils.RegisterFunc(L, -2, "clampSmoothing", _g_get_clampSmoothing);
		Utils.RegisterFunc(L, -2, "eyeAngleLimit", _g_get_eyeAngleLimit);
		Utils.RegisterFunc(L, -2, "eyeAngleLimitPitch", _g_get_eyeAngleLimitPitch);
		Utils.RegisterFunc(L, -2, "lookatIkDistance", _g_get_lookatIkDistance);
		Utils.RegisterFunc(L, -2, "YAngle", _g_get_YAngle);
		Utils.RegisterFunc(L, -2, "bodyRotThreshold", _g_get_bodyRotThreshold);
		Utils.RegisterFunc(L, -2, "bodyRotCurve", _g_get_bodyRotCurve);
		Utils.RegisterFunc(L, -2, "spineWeightCurve", _g_get_spineWeightCurve);
		Utils.RegisterFunc(L, -2, "spineTargetOffset", _g_get_spineTargetOffset);
		Utils.RegisterFunc(L, -2, "useBodyWeight", _g_get_useBodyWeight);
		Utils.RegisterFunc(L, -2, "headAngleDetect", _g_get_headAngleDetect);
		Utils.RegisterFunc(L, -1, "checkTarget", _s_set_checkTarget);
		Utils.RegisterFunc(L, -1, "directionYWeight", _s_set_directionYWeight);
		Utils.RegisterFunc(L, -1, "target", _s_set_target);
		Utils.RegisterFunc(L, -1, "spine", _s_set_spine);
		Utils.RegisterFunc(L, -1, "head", _s_set_head);
		Utils.RegisterFunc(L, -1, "eyes", _s_set_eyes);
		Utils.RegisterFunc(L, -1, "bodyWeight", _s_set_bodyWeight);
		Utils.RegisterFunc(L, -1, "headWeight", _s_set_headWeight);
		Utils.RegisterFunc(L, -1, "eyesWeight", _s_set_eyesWeight);
		Utils.RegisterFunc(L, -1, "clampWeight", _s_set_clampWeight);
		Utils.RegisterFunc(L, -1, "clampWeightHead", _s_set_clampWeightHead);
		Utils.RegisterFunc(L, -1, "clampWeightEyes", _s_set_clampWeightEyes);
		Utils.RegisterFunc(L, -1, "clampSmoothing", _s_set_clampSmoothing);
		Utils.RegisterFunc(L, -1, "eyeAngleLimit", _s_set_eyeAngleLimit);
		Utils.RegisterFunc(L, -1, "eyeAngleLimitPitch", _s_set_eyeAngleLimitPitch);
		Utils.RegisterFunc(L, -1, "lookatIkDistance", _s_set_lookatIkDistance);
		Utils.RegisterFunc(L, -1, "YAngle", _s_set_YAngle);
		Utils.RegisterFunc(L, -1, "bodyRotThreshold", _s_set_bodyRotThreshold);
		Utils.RegisterFunc(L, -1, "bodyRotCurve", _s_set_bodyRotCurve);
		Utils.RegisterFunc(L, -1, "spineWeightCurve", _s_set_spineWeightCurve);
		Utils.RegisterFunc(L, -1, "spineTargetOffset", _s_set_spineTargetOffset);
		Utils.RegisterFunc(L, -1, "useBodyWeight", _s_set_useBodyWeight);
		Utils.RegisterFunc(L, -1, "headAngleDetect", _s_set_headAngleDetect);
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
				IKSolverLookAt o = new IKSolverLookAt();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float lookAtWeight = (float)LuaRef.lua_tonumber(L, 2);
				iKSolverLookAt.SetLookAtWeight(lookAtWeight);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float weight = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight = (float)LuaRef.lua_tonumber(L, 3);
				iKSolverLookAt.SetLookAtWeight(weight, bodyWeight);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				float weight2 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight2 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight = (float)LuaRef.lua_tonumber(L, 4);
				iKSolverLookAt.SetLookAtWeight(weight2, bodyWeight2, headWeight);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				float weight3 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight3 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight2 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight = (float)LuaRef.lua_tonumber(L, 5);
				iKSolverLookAt.SetLookAtWeight(weight3, bodyWeight3, headWeight2, eyesWeight);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				float weight4 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight4 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight3 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight2 = (float)LuaRef.lua_tonumber(L, 5);
				float clampWeight = (float)LuaRef.lua_tonumber(L, 6);
				iKSolverLookAt.SetLookAtWeight(weight4, bodyWeight4, headWeight3, eyesWeight2, clampWeight);
				return 0;
			}
			if (num == 8 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8))
			{
				float weight5 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight5 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight4 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight3 = (float)LuaRef.lua_tonumber(L, 5);
				float clampWeight2 = (float)LuaRef.lua_tonumber(L, 6);
				float clampWeightHead = (float)LuaRef.lua_tonumber(L, 7);
				float clampWeightEyes = (float)LuaRef.lua_tonumber(L, 8);
				iKSolverLookAt.SetLookAtWeight(weight5, bodyWeight5, headWeight4, eyesWeight3, clampWeight2, clampWeightHead, clampWeightEyes);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				float weight6 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight6 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight5 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight4 = (float)LuaRef.lua_tonumber(L, 5);
				float clampWeight3 = (float)LuaRef.lua_tonumber(L, 6);
				float clampWeightHead2 = (float)LuaRef.lua_tonumber(L, 7);
				iKSolverLookAt.SetLookAtWeight(weight6, bodyWeight6, headWeight5, eyesWeight4, clampWeight3, clampWeightHead2);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				float weight7 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight7 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight6 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight5 = (float)LuaRef.lua_tonumber(L, 5);
				float clampWeight4 = (float)LuaRef.lua_tonumber(L, 6);
				iKSolverLookAt.SetLookAtWeight(weight7, bodyWeight7, headWeight6, eyesWeight5, clampWeight4);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				float weight8 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight8 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight7 = (float)LuaRef.lua_tonumber(L, 4);
				float eyesWeight6 = (float)LuaRef.lua_tonumber(L, 5);
				iKSolverLookAt.SetLookAtWeight(weight8, bodyWeight8, headWeight7, eyesWeight6);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				float weight9 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight9 = (float)LuaRef.lua_tonumber(L, 3);
				float headWeight8 = (float)LuaRef.lua_tonumber(L, 4);
				iKSolverLookAt.SetLookAtWeight(weight9, bodyWeight9, headWeight8);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float weight10 = (float)LuaRef.lua_tonumber(L, 2);
				float bodyWeight10 = (float)LuaRef.lua_tonumber(L, 3);
				iKSolverLookAt.SetLookAtWeight(weight10, bodyWeight10);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float lookAtWeight2 = (float)LuaRef.lua_tonumber(L, 2);
				iKSolverLookAt.SetLookAtWeight(lookAtWeight2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.SetLookAtWeight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitDefaultLocalState(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitDefaultLocalState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoreDefaultLocalState(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StoreDefaultLocalState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirty(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FixTransforms(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FixTransforms();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsValid(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string message = Lua.lua_tostring(L, 2);
			bool value = iKSolverLookAt.IsValid(ref message);
			LuaRef.lua_pushboolean(L, value);
			Lua.lua_pushstring(L, message);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPoints(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolver.Point[] points = ((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).GetPoints();
			objectTranslator.Push(L, points);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			Transform transform = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			IKSolver.Point point = iKSolverLookAt.GetPoint(transform);
			objectTranslator.Push(L, point);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChain(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			Transform[] spine = (Transform[])objectTranslator.GetObject(L, 2, typeof(Transform[]));
			Transform head = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			Transform[] eyes = (Transform[])objectTranslator.GetObject(L, 4, typeof(Transform[]));
			Transform root = (Transform)objectTranslator.GetObject(L, 5, typeof(Transform));
			bool value = iKSolverLookAt.SetChain(spine, head, eyes, root);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForStory(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool forStory = LuaRef.lua_toboolean(L, 2);
			iKSolverLookAt.SetForStory(forStory);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUseOverrideEyesWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool useOverrideEyesWeight = LuaRef.lua_toboolean(L, 2);
			iKSolverLookAt.SetUseOverrideEyesWeight(useOverrideEyesWeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOverrideEyesWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float overrideEyesWeight = (float)LuaRef.lua_tonumber(L, 2);
			iKSolverLookAt.SetOverrideEyesWeight(overrideEyesWeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_checkTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.checkTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_directionYWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.directionYWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.target);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.spine);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_head(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.head);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.eyes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bodyWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.bodyWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_headWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.headWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyesWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.eyesWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clampWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.clampWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clampWeightHead(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.clampWeightHead);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clampWeightEyes(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.clampWeightEyes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clampSmoothing(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, iKSolverLookAt.clampSmoothing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyeAngleLimit(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.eyeAngleLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyeAngleLimitPitch(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.eyeAngleLimitPitch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookatIkDistance(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.lookatIkDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_YAngle(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.YAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bodyRotThreshold(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, iKSolverLookAt.bodyRotThreshold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bodyRotCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.bodyRotCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spineWeightCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, iKSolverLookAt.spineWeightCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spineTargetOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, iKSolverLookAt.spineTargetOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useBodyWeight(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, iKSolverLookAt.useBodyWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_headAngleDetect(IntPtr L)
	{
		try
		{
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, iKSolverLookAt.headAngleDetect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_checkTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).checkTarget = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_directionYWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).directionYWeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).spine = (IKSolverLookAt.LookAtBone[])objectTranslator.GetObject(L, 2, typeof(IKSolverLookAt.LookAtBone[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_head(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).head = (IKSolverLookAt.LookAtBone)objectTranslator.GetObject(L, 2, typeof(IKSolverLookAt.LookAtBone));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).eyes = (IKSolverLookAt.LookAtBone[])objectTranslator.GetObject(L, 2, typeof(IKSolverLookAt.LookAtBone[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bodyWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bodyWeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_headWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).headWeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyesWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).eyesWeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clampWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clampWeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clampWeightHead(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clampWeightHead = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clampWeightEyes(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clampWeightEyes = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clampSmoothing(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clampSmoothing = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyeAngleLimit(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).eyeAngleLimit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyeAngleLimitPitch(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).eyeAngleLimitPitch = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookatIkDistance(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lookatIkDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_YAngle(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).YAngle = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bodyRotThreshold(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bodyRotThreshold = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bodyRotCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).bodyRotCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spineWeightCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1)).spineWeightCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spineTargetOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt iKSolverLookAt = (IKSolverLookAt)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			iKSolverLookAt.spineTargetOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useBodyWeight(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useBodyWeight = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_headAngleDetect(IntPtr L)
	{
		try
		{
			((IKSolverLookAt)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).headAngleDetect = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
