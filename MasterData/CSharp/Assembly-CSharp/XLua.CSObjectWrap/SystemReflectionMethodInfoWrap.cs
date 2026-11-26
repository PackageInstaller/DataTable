using System;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemReflectionMethodInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MethodInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 7, 4, 0);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetGenericArguments", _m_GetGenericArguments);
		Utils.RegisterFunc(L, -3, "GetGenericMethodDefinition", _m_GetGenericMethodDefinition);
		Utils.RegisterFunc(L, -3, "MakeGenericMethod", _m_MakeGenericMethod);
		Utils.RegisterFunc(L, -3, "GetBaseDefinition", _m_GetBaseDefinition);
		Utils.RegisterFunc(L, -3, "CreateDelegate", _m_CreateDelegate);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -2, "MemberType", _g_get_MemberType);
		Utils.RegisterFunc(L, -2, "ReturnParameter", _g_get_ReturnParameter);
		Utils.RegisterFunc(L, -2, "ReturnType", _g_get_ReturnType);
		Utils.RegisterFunc(L, -2, "ReturnTypeCustomAttributes", _g_get_ReturnTypeCustomAttributes);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "System.Reflection.MethodInfo does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MethodInfo>(L, 1) && objectTranslator.Assignable<MethodInfo>(L, 2))
			{
				MethodInfo methodInfo = (MethodInfo)objectTranslator.GetObject(L, 1, typeof(MethodInfo));
				MethodInfo methodInfo2 = (MethodInfo)objectTranslator.GetObject(L, 2, typeof(MethodInfo));
				LuaRef.lua_pushboolean(L, methodInfo == methodInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need System.Reflection.MethodInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGenericArguments(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Type[] genericArguments = ((MethodInfo)objectTranslator.FastGetCSObj(L, 1)).GetGenericArguments();
			objectTranslator.Push(L, genericArguments);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGenericMethodDefinition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo genericMethodDefinition = ((MethodInfo)objectTranslator.FastGetCSObj(L, 1)).GetGenericMethodDefinition();
			objectTranslator.Push(L, genericMethodDefinition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MakeGenericMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			Type[] typeArguments = objectTranslator.GetParams<Type>(L, 2);
			MethodInfo o = methodInfo.MakeGenericMethod(typeArguments);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseDefinition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo baseDefinition = ((MethodInfo)objectTranslator.FastGetCSObj(L, 1)).GetBaseDefinition();
			objectTranslator.Push(L, baseDefinition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
			{
				Type delegateType = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				Delegate o = methodInfo.CreateDelegate(delegateType);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				Type delegateType2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				object target = objectTranslator.GetObject(L, 3, typeof(object));
				Delegate o2 = methodInfo.CreateDelegate(delegateType2, target);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.MethodInfo.CreateDelegate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = methodInfo.Equals(obj);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			int hashCode = ((MethodInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
			LuaRef.xlua_pushinteger(L, hashCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MemberType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodInfo.MemberType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ReturnParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodInfo.ReturnParameter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ReturnType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodInfo.ReturnType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ReturnTypeCustomAttributes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodInfo methodInfo = (MethodInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, methodInfo.ReturnTypeCustomAttributes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
