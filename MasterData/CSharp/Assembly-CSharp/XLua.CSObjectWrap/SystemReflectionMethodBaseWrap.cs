using System;
using System.Globalization;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemReflectionMethodBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MethodBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 7, 24, 0);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetParameters", _m_GetParameters);
		Utils.RegisterFunc(L, -3, "GetMethodImplementationFlags", _m_GetMethodImplementationFlags);
		Utils.RegisterFunc(L, -3, "GetMethodBody", _m_GetMethodBody);
		Utils.RegisterFunc(L, -3, "GetGenericArguments", _m_GetGenericArguments);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -2, "Attributes", _g_get_Attributes);
		Utils.RegisterFunc(L, -2, "MethodImplementationFlags", _g_get_MethodImplementationFlags);
		Utils.RegisterFunc(L, -2, "CallingConvention", _g_get_CallingConvention);
		Utils.RegisterFunc(L, -2, "IsAbstract", _g_get_IsAbstract);
		Utils.RegisterFunc(L, -2, "IsConstructor", _g_get_IsConstructor);
		Utils.RegisterFunc(L, -2, "IsFinal", _g_get_IsFinal);
		Utils.RegisterFunc(L, -2, "IsHideBySig", _g_get_IsHideBySig);
		Utils.RegisterFunc(L, -2, "IsSpecialName", _g_get_IsSpecialName);
		Utils.RegisterFunc(L, -2, "IsStatic", _g_get_IsStatic);
		Utils.RegisterFunc(L, -2, "IsVirtual", _g_get_IsVirtual);
		Utils.RegisterFunc(L, -2, "IsAssembly", _g_get_IsAssembly);
		Utils.RegisterFunc(L, -2, "IsFamily", _g_get_IsFamily);
		Utils.RegisterFunc(L, -2, "IsFamilyAndAssembly", _g_get_IsFamilyAndAssembly);
		Utils.RegisterFunc(L, -2, "IsFamilyOrAssembly", _g_get_IsFamilyOrAssembly);
		Utils.RegisterFunc(L, -2, "IsPrivate", _g_get_IsPrivate);
		Utils.RegisterFunc(L, -2, "IsPublic", _g_get_IsPublic);
		Utils.RegisterFunc(L, -2, "IsConstructedGenericMethod", _g_get_IsConstructedGenericMethod);
		Utils.RegisterFunc(L, -2, "IsGenericMethod", _g_get_IsGenericMethod);
		Utils.RegisterFunc(L, -2, "IsGenericMethodDefinition", _g_get_IsGenericMethodDefinition);
		Utils.RegisterFunc(L, -2, "ContainsGenericParameters", _g_get_ContainsGenericParameters);
		Utils.RegisterFunc(L, -2, "MethodHandle", _g_get_MethodHandle);
		Utils.RegisterFunc(L, -2, "IsSecurityCritical", _g_get_IsSecurityCritical);
		Utils.RegisterFunc(L, -2, "IsSecuritySafeCritical", _g_get_IsSecuritySafeCritical);
		Utils.RegisterFunc(L, -2, "IsSecurityTransparent", _g_get_IsSecurityTransparent);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "GetMethodFromHandle", _m_GetMethodFromHandle_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentMethod", _m_GetCurrentMethod_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "System.Reflection.MethodBase does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MethodBase>(L, 1) && objectTranslator.Assignable<MethodBase>(L, 2))
			{
				MethodBase methodBase = (MethodBase)objectTranslator.GetObject(L, 1, typeof(MethodBase));
				MethodBase methodBase2 = (MethodBase)objectTranslator.GetObject(L, 2, typeof(MethodBase));
				LuaRef.lua_pushboolean(L, methodBase == methodBase2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need System.Reflection.MethodBase!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ParameterInfo[] parameters = ((MethodBase)objectTranslator.FastGetCSObj(L, 1)).GetParameters();
			objectTranslator.Push(L, parameters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMethodImplementationFlags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodImplAttributes methodImplementationFlags = ((MethodBase)objectTranslator.FastGetCSObj(L, 1)).GetMethodImplementationFlags();
			objectTranslator.Push(L, methodImplementationFlags);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMethodBody(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBody methodBody = ((MethodBase)objectTranslator.FastGetCSObj(L, 1)).GetMethodBody();
			objectTranslator.Push(L, methodBody);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGenericArguments(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Type[] genericArguments = ((MethodBase)objectTranslator.FastGetCSObj(L, 1)).GetGenericArguments();
			objectTranslator.Push(L, genericArguments);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object[]>(L, 3))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				object[] parameters = (object[])objectTranslator.GetObject(L, 3, typeof(object[]));
				object o = methodBase.Invoke(obj, parameters);
				objectTranslator.PushAny(L, o);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<BindingFlags>(L, 3) && objectTranslator.Assignable<Binder>(L, 4) && objectTranslator.Assignable<object[]>(L, 5) && objectTranslator.Assignable<CultureInfo>(L, 6))
			{
				object obj2 = objectTranslator.GetObject(L, 2, typeof(object));
				objectTranslator.Get(L, 3, out BindingFlags v);
				Binder binder = (Binder)objectTranslator.GetObject(L, 4, typeof(Binder));
				object[] parameters2 = (object[])objectTranslator.GetObject(L, 5, typeof(object[]));
				CultureInfo culture = (CultureInfo)objectTranslator.GetObject(L, 6, typeof(CultureInfo));
				object o2 = methodBase.Invoke(obj2, v, binder, parameters2, culture);
				objectTranslator.PushAny(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.MethodBase.Invoke!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = methodBase.Equals(obj);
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
			int hashCode = ((MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
			LuaRef.xlua_pushinteger(L, hashCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMethodFromHandle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<RuntimeMethodHandle>(L, 1))
			{
				objectTranslator.Get(L, 1, out RuntimeMethodHandle v);
				MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(v);
				objectTranslator.Push(L, methodFromHandle);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RuntimeMethodHandle>(L, 1) && objectTranslator.Assignable<RuntimeTypeHandle>(L, 2))
			{
				objectTranslator.Get(L, 1, out RuntimeMethodHandle v2);
				objectTranslator.Get(L, 2, out RuntimeTypeHandle v3);
				MethodBase methodFromHandle2 = MethodBase.GetMethodFromHandle(v2, v3);
				objectTranslator.Push(L, methodFromHandle2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.MethodBase.GetMethodFromHandle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMethod_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase currentMethod = MethodBase.GetCurrentMethod();
			objectTranslator.Push(L, currentMethod);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Attributes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodBase.Attributes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MethodImplementationFlags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodBase.MethodImplementationFlags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CallingConvention(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodBase.CallingConvention);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAbstract(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsAbstract);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsConstructor(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsConstructor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFinal(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsFinal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsHideBySig(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsHideBySig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSpecialName(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsSpecialName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsStatic(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsStatic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsVirtual(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsVirtual);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAssembly(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsAssembly);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFamily(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsFamily);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFamilyAndAssembly(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsFamilyAndAssembly);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFamilyOrAssembly(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsFamilyOrAssembly);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPrivate(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsPrivate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPublic(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsPublic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsConstructedGenericMethod(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsConstructedGenericMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGenericMethod(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsGenericMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGenericMethodDefinition(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsGenericMethodDefinition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ContainsGenericParameters(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.ContainsGenericParameters);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MethodHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MethodBase methodBase = (MethodBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, methodBase.MethodHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSecurityCritical(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsSecurityCritical);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSecuritySafeCritical(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsSecuritySafeCritical);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSecurityTransparent(IntPtr L)
	{
		try
		{
			MethodBase methodBase = (MethodBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, methodBase.IsSecurityTransparent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
