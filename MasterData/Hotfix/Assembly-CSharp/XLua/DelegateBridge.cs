using System;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.WorldModule;
using XLua.LuaDLL;

namespace XLua;

public class DelegateBridge : DelegateBridgeBase
{
	internal static DelegateBridge[] DelegateBridgeList;

	public static bool Gen_Flag;

	public int __Gen_Delegate_Imp0()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		int result = Lua.xlua_tointeger(rawL, num + 1);
		Lua.lua_settop(rawL, num - 1);
		return result;
	}

	public bool __Gen_Delegate_Imp1()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		bool result = Lua.lua_toboolean(rawL, num + 1);
		Lua.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp2()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 0, num);
		Lua.lua_settop(rawL, num - 1);
	}

	public string __Gen_Delegate_Imp3()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		string result = Lua.lua_tostring(rawL, num + 1);
		Lua.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp4(object p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushAny(rawL, p0);
		PCall(rawL, 1, 0, num);
		Lua.lua_settop(rawL, num - 1);
	}

	static DelegateBridge()
	{
		DelegateBridgeList = new DelegateBridge[0];
		Gen_Flag = false;
		Gen_Flag = true;
	}

	public override Delegate GetDelegateByType(Type type)
	{
		if (type == typeof(GameLogic.GameModules.WorldModule.LuaCalcHarm))
		{
			return new GameLogic.GameModules.WorldModule.LuaCalcHarm(__Gen_Delegate_Imp0);
		}
		if (type == typeof(GameLogic.GameModules.CombatModule.LuaCalcHarm))
		{
			return new GameLogic.GameModules.CombatModule.LuaCalcHarm(__Gen_Delegate_Imp0);
		}
		if (type == typeof(GameLogic.GameModules.WorldModule.LuaCalcCheck))
		{
			return new GameLogic.GameModules.WorldModule.LuaCalcCheck(__Gen_Delegate_Imp1);
		}
		if (type == typeof(GameLogic.GameModules.CombatModule.LuaCalcCheck))
		{
			return new GameLogic.GameModules.CombatModule.LuaCalcCheck(__Gen_Delegate_Imp1);
		}
		if (type == typeof(GameLogic.GameModules.WorldModule.LuaCustomAction))
		{
			return new GameLogic.GameModules.WorldModule.LuaCustomAction(__Gen_Delegate_Imp2);
		}
		if (type == typeof(GameLogic.GameModules.CombatModule.LuaCustomAction))
		{
			return new GameLogic.GameModules.CombatModule.LuaCustomAction(__Gen_Delegate_Imp2);
		}
		if (type == typeof(GameLogic.GameModules.WorldModule.LuaCustomActionString))
		{
			return new GameLogic.GameModules.WorldModule.LuaCustomActionString(__Gen_Delegate_Imp3);
		}
		if (type == typeof(GameLogic.GameModules.CombatModule.LuaCustomActionString))
		{
			return new GameLogic.GameModules.CombatModule.LuaCustomActionString(__Gen_Delegate_Imp3);
		}
		if (type == typeof(LuaCustomActionObj))
		{
			return new LuaCustomActionObj(__Gen_Delegate_Imp4);
		}
		return null;
	}

	public DelegateBridge(int reference, LuaEnv luaenv)
		: base(reference, luaenv)
	{
	}

	public void PCall(IntPtr L, int nArgs, int nResults, int errFunc)
	{
		if (Lua.lua_pcall(L, nArgs, nResults, errFunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(errFunc - 1);
		}
	}

	public void Action()
	{
		IntPtr l = luaEnv.L;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (Lua.lua_pcall(l, 0, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		Lua.lua_settop(l, num);
	}

	public void Action<T1>(T1 p1)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		if (Lua.lua_pcall(l, 1, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		Lua.lua_settop(l, num);
	}

	public void Action<T1, T2>(T1 p1, T2 p2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		if (Lua.lua_pcall(l, 2, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		Lua.lua_settop(l, num);
	}

	public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		if (Lua.lua_pcall(l, 3, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		Lua.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		translator.PushByType(l, p4);
		if (Lua.lua_pcall(l, 4, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		Lua.lua_settop(l, num);
	}

	public TResult Func<TResult>()
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (Lua.lua_pcall(l, 0, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Lua.lua_settop(l, num);
		}
	}

	public TResult Func<T1, TResult>(T1 p1)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		if (Lua.lua_pcall(l, 1, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Lua.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, TResult>(T1 p1, T2 p2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		if (Lua.lua_pcall(l, 2, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Lua.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		if (Lua.lua_pcall(l, 3, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Lua.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = Lua.lua_gettop(l);
		int errfunc = Lua.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		translator.PushByType(l, p4);
		if (Lua.lua_pcall(l, 4, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Lua.lua_settop(l, num);
		}
	}
}
