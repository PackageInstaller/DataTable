using System;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityLookAtFinalIKLookAtIKWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LookAtIK);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 1, 1);
		Utils.RegisterFunc(L, -3, "GetIKSolver", _m_GetIKSolver);
		Utils.RegisterFunc(L, -2, "solver", _g_get_solver);
		Utils.RegisterFunc(L, -1, "solver", _s_set_solver);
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
				LookAtIK o = new LookAtIK();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIKSolver(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IKSolver iKSolver = ((LookAtIK)objectTranslator.FastGetCSObj(L, 1)).GetIKSolver();
			objectTranslator.Push(L, iKSolver);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_solver(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtIK lookAtIK = (LookAtIK)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lookAtIK.solver);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_solver(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LookAtIK)objectTranslator.FastGetCSObj(L, 1)).solver = (IKSolverLookAt)objectTranslator.GetObject(L, 2, typeof(IKSolverLookAt));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
