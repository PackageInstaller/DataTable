using System;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityLookAtFinalIKIKSolverLookAtLookAtBoneWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(IKSolverLookAt.LookAtBone);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 3, 2);
		Utils.RegisterFunc(L, -3, "Initiate", _m_Initiate);
		Utils.RegisterFunc(L, -3, "LookAt", _m_LookAt);
		Utils.RegisterFunc(L, -3, "LookAtOut", _m_LookAtOut);
		Utils.RegisterFunc(L, -2, "forward", _g_get_forward);
		Utils.RegisterFunc(L, -2, "oriQ", _g_get_oriQ);
		Utils.RegisterFunc(L, -2, "baseForwardOffsetEuler", _g_get_baseForwardOffsetEuler);
		Utils.RegisterFunc(L, -1, "oriQ", _s_set_oriQ);
		Utils.RegisterFunc(L, -1, "baseForwardOffsetEuler", _s_set_baseForwardOffsetEuler);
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
				IKSolverLookAt.LookAtBone o = new IKSolverLookAt.LookAtBone();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<Transform>(L, 2))
			{
				IKSolverLookAt.LookAtBone o2 = new IKSolverLookAt.LookAtBone((Transform)objectTranslator.GetObject(L, 2, typeof(Transform)));
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initiate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			Transform root = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			lookAtBone.Initiate(root);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float weight = (float)LuaRef.lua_tonumber(L, 3);
				float dirYWeight = (float)LuaRef.lua_tonumber(L, 4);
				lookAtBone.LookAt(val, weight, dirYWeight);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				float weight2 = (float)LuaRef.lua_tonumber(L, 3);
				lookAtBone.LookAt(val2, weight2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone.LookAt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtOut(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float weight = (float)LuaRef.lua_tonumber(L, 3);
				float dirYWeight = (float)LuaRef.lua_tonumber(L, 4);
				Quaternion val2 = lookAtBone.LookAtOut(val, weight, dirYWeight);
				objectTranslator.PushUnityEngineQuaternion(L, val2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				float weight2 = (float)LuaRef.lua_tonumber(L, 3);
				Quaternion val4 = lookAtBone.LookAtOut(val3, weight2);
				objectTranslator.PushUnityEngineQuaternion(L, val4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone.LookAtOut!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, lookAtBone.forward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_oriQ(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, lookAtBone.oriQ);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseForwardOffsetEuler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, lookAtBone.baseForwardOffsetEuler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_oriQ(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			lookAtBone.oriQ = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseForwardOffsetEuler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolverLookAt.LookAtBone lookAtBone = (IKSolverLookAt.LookAtBone)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			lookAtBone.baseForwardOffsetEuler = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
