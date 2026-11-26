using System;
using XLua.LuaDLL;

namespace XLua;

public class LuaFunction : LuaBase
{
	public LuaFunction(int reference, LuaEnv luaenv)
		: base(reference, luaenv)
	{
	}

	public void Action()
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (LuaRef.lua_pcall(l, 0, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T>(T a)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a);
		if (LuaRef.lua_pcall(l, 1, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public TResult Func<TResult>()
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (LuaRef.lua_pcall(l, 0, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T, TResult>(T a)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a);
		if (LuaRef.lua_pcall(l, 1, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public void Action<T1, T2>(T1 a1, T2 a2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		if (LuaRef.lua_pcall(l, 2, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3>(T1 a1, T2 a2, T3 a3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		if (LuaRef.lua_pcall(l, 3, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4>(T1 a1, T2 a2, T3 a3, T4 a4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		if (LuaRef.lua_pcall(l, 4, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4, T5>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		if (LuaRef.lua_pcall(l, 5, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4, T5, T6>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5, T6 a6)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		translator.PushByType(l, a6);
		if (LuaRef.lua_pcall(l, 6, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4, T5, T6, T7>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5, T6 a6, T7 a7)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		translator.PushByType(l, a6);
		translator.PushByType(l, a7);
		if (LuaRef.lua_pcall(l, 7, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4, T5, T6, T7, T8>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5, T6 a6, T7 a7, T8 a8)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		translator.PushByType(l, a6);
		translator.PushByType(l, a7);
		translator.PushByType(l, a8);
		if (LuaRef.lua_pcall(l, 8, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public TResult Func<T1, T2, TResult>(T1 a1, T2 a2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		if (LuaRef.lua_pcall(l, 2, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, TResult>(T1 a1, T2 a2, T3 a3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		if (LuaRef.lua_pcall(l, 3, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, TResult>(T1 a1, T2 a2, T3 a3, T4 a4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		if (LuaRef.lua_pcall(l, 4, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, T5, TResult>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		if (LuaRef.lua_pcall(l, 5, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, T5, T6, TResult>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5, T6 a6)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		translator.PushByType(l, a6);
		if (LuaRef.lua_pcall(l, 6, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, T5, T6, T7, TResult>(T1 a1, T2 a2, T3 a3, T4 a4, T5 a5, T6 a6, T7 a7)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, a1);
		translator.PushByType(l, a2);
		translator.PushByType(l, a3);
		translator.PushByType(l, a4);
		translator.PushByType(l, a5);
		translator.PushByType(l, a6);
		translator.PushByType(l, a7);
		if (LuaRef.lua_pcall(l, 7, 1, errfunc) != 0)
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
			LuaRef.lua_settop(l, num);
		}
	}

	public object[] Call(object[] args, Type[] returnTypes)
	{
		int nArgs = 0;
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int oldTop = LuaRef.lua_gettop(l);
		int num = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (args != null)
		{
			nArgs = args.Length;
			for (int i = 0; i < args.Length; i++)
			{
				translator.PushAny(l, args[i]);
			}
		}
		if (LuaRef.lua_pcall(l, nArgs, -1, num) != 0)
		{
			luaEnv.ThrowExceptionFromError(oldTop);
		}
		LuaRef.lua_remove(l, num);
		if (returnTypes != null)
		{
			return translator.popValues(l, oldTop, returnTypes);
		}
		return translator.popValues(l, oldTop);
	}

	public object[] Call(params object[] args)
	{
		return Call(args, null);
	}

	public T Cast<T>()
	{
		if (!typeof(T).IsSubclassOf(typeof(Delegate)))
		{
			throw new InvalidOperationException(typeof(T).Name + " is not a delegate type");
		}
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		push(l);
		T result = (T)translator.GetObject(l, -1, typeof(T));
		Lua.lua_pop(luaEnv.L, 1);
		return result;
	}

	public void SetEnv(LuaTable env)
	{
		IntPtr l = luaEnv.L;
		int newTop = LuaRef.lua_gettop(l);
		push(l);
		env.push(l);
		LuaRef.lua_setfenv(l, -2);
		LuaRef.lua_settop(l, newTop);
	}

	public override void push(IntPtr L)
	{
		Lua.lua_getref(L, luaReference);
	}

	public override string ToString()
	{
		int num = luaReference;
		return "function :" + num;
	}
}
