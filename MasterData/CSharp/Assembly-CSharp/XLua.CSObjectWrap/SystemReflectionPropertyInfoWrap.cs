using System;
using System.Globalization;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemReflectionPropertyInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PropertyInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 12, 8, 0);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetIndexParameters", _m_GetIndexParameters);
		Utils.RegisterFunc(L, -3, "GetAccessors", _m_GetAccessors);
		Utils.RegisterFunc(L, -3, "GetGetMethod", _m_GetGetMethod);
		Utils.RegisterFunc(L, -3, "GetSetMethod", _m_GetSetMethod);
		Utils.RegisterFunc(L, -3, "GetOptionalCustomModifiers", _m_GetOptionalCustomModifiers);
		Utils.RegisterFunc(L, -3, "GetRequiredCustomModifiers", _m_GetRequiredCustomModifiers);
		Utils.RegisterFunc(L, -3, "GetValue", _m_GetValue);
		Utils.RegisterFunc(L, -3, "GetConstantValue", _m_GetConstantValue);
		Utils.RegisterFunc(L, -3, "GetRawConstantValue", _m_GetRawConstantValue);
		Utils.RegisterFunc(L, -3, "SetValue", _m_SetValue);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -2, "MemberType", _g_get_MemberType);
		Utils.RegisterFunc(L, -2, "PropertyType", _g_get_PropertyType);
		Utils.RegisterFunc(L, -2, "Attributes", _g_get_Attributes);
		Utils.RegisterFunc(L, -2, "IsSpecialName", _g_get_IsSpecialName);
		Utils.RegisterFunc(L, -2, "CanRead", _g_get_CanRead);
		Utils.RegisterFunc(L, -2, "CanWrite", _g_get_CanWrite);
		Utils.RegisterFunc(L, -2, "GetMethod", _g_get_GetMethod);
		Utils.RegisterFunc(L, -2, "SetMethod", _g_get_SetMethod);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "System.Reflection.PropertyInfo does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<PropertyInfo>(L, 1) && objectTranslator.Assignable<PropertyInfo>(L, 2))
			{
				PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.GetObject(L, 1, typeof(PropertyInfo));
				PropertyInfo propertyInfo2 = (PropertyInfo)objectTranslator.GetObject(L, 2, typeof(PropertyInfo));
				LuaRef.lua_pushboolean(L, propertyInfo == propertyInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need System.Reflection.PropertyInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIndexParameters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ParameterInfo[] indexParameters = ((PropertyInfo)objectTranslator.FastGetCSObj(L, 1)).GetIndexParameters();
			objectTranslator.Push(L, indexParameters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAccessors(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				MethodInfo[] accessors2 = propertyInfo.GetAccessors();
				objectTranslator.Push(L, accessors2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
				{
					bool nonPublic = LuaRef.lua_toboolean(L, 2);
					MethodInfo[] accessors = propertyInfo.GetAccessors(nonPublic);
					objectTranslator.Push(L, accessors);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.PropertyInfo.GetAccessors!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGetMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				MethodInfo getMethod2 = propertyInfo.GetGetMethod();
				objectTranslator.Push(L, getMethod2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
				{
					bool nonPublic = LuaRef.lua_toboolean(L, 2);
					MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic);
					objectTranslator.Push(L, getMethod);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.PropertyInfo.GetGetMethod!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSetMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				MethodInfo setMethod2 = propertyInfo.GetSetMethod();
				objectTranslator.Push(L, setMethod2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
				{
					bool nonPublic = LuaRef.lua_toboolean(L, 2);
					MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic);
					objectTranslator.Push(L, setMethod);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.PropertyInfo.GetSetMethod!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOptionalCustomModifiers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Type[] optionalCustomModifiers = ((PropertyInfo)objectTranslator.FastGetCSObj(L, 1)).GetOptionalCustomModifiers();
			objectTranslator.Push(L, optionalCustomModifiers);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRequiredCustomModifiers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Type[] requiredCustomModifiers = ((PropertyInfo)objectTranslator.FastGetCSObj(L, 1)).GetRequiredCustomModifiers();
			objectTranslator.Push(L, requiredCustomModifiers);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				object value = propertyInfo.GetValue(obj);
				objectTranslator.PushAny(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object[]>(L, 3))
			{
				object obj2 = objectTranslator.GetObject(L, 2, typeof(object));
				object[] index = (object[])objectTranslator.GetObject(L, 3, typeof(object[]));
				object value2 = propertyInfo.GetValue(obj2, index);
				objectTranslator.PushAny(L, value2);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<BindingFlags>(L, 3) && objectTranslator.Assignable<Binder>(L, 4) && objectTranslator.Assignable<object[]>(L, 5) && objectTranslator.Assignable<CultureInfo>(L, 6))
			{
				object obj3 = objectTranslator.GetObject(L, 2, typeof(object));
				objectTranslator.Get(L, 3, out BindingFlags v);
				Binder binder = (Binder)objectTranslator.GetObject(L, 4, typeof(Binder));
				object[] index2 = (object[])objectTranslator.GetObject(L, 5, typeof(object[]));
				CultureInfo culture = (CultureInfo)objectTranslator.GetObject(L, 6, typeof(CultureInfo));
				object value3 = propertyInfo.GetValue(obj3, v, binder, index2, culture);
				objectTranslator.PushAny(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.PropertyInfo.GetValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConstantValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object constantValue = ((PropertyInfo)objectTranslator.FastGetCSObj(L, 1)).GetConstantValue();
			objectTranslator.PushAny(L, constantValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRawConstantValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object rawConstantValue = ((PropertyInfo)objectTranslator.FastGetCSObj(L, 1)).GetRawConstantValue();
			objectTranslator.PushAny(L, rawConstantValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				object value = objectTranslator.GetObject(L, 3, typeof(object));
				propertyInfo.SetValue(obj, value);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object[]>(L, 4))
			{
				object obj2 = objectTranslator.GetObject(L, 2, typeof(object));
				object value2 = objectTranslator.GetObject(L, 3, typeof(object));
				object[] index = (object[])objectTranslator.GetObject(L, 4, typeof(object[]));
				propertyInfo.SetValue(obj2, value2, index);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<BindingFlags>(L, 4) && objectTranslator.Assignable<Binder>(L, 5) && objectTranslator.Assignable<object[]>(L, 6) && objectTranslator.Assignable<CultureInfo>(L, 7))
			{
				object obj3 = objectTranslator.GetObject(L, 2, typeof(object));
				object value3 = objectTranslator.GetObject(L, 3, typeof(object));
				objectTranslator.Get(L, 4, out BindingFlags v);
				Binder binder = (Binder)objectTranslator.GetObject(L, 5, typeof(Binder));
				object[] index2 = (object[])objectTranslator.GetObject(L, 6, typeof(object[]));
				CultureInfo culture = (CultureInfo)objectTranslator.GetObject(L, 7, typeof(CultureInfo));
				propertyInfo.SetValue(obj3, value3, v, binder, index2, culture);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.PropertyInfo.SetValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = propertyInfo.Equals(obj);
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
			int hashCode = ((PropertyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, propertyInfo.MemberType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PropertyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, propertyInfo.PropertyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Attributes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, propertyInfo.Attributes);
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
			PropertyInfo propertyInfo = (PropertyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, propertyInfo.IsSpecialName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanRead(IntPtr L)
	{
		try
		{
			PropertyInfo propertyInfo = (PropertyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, propertyInfo.CanRead);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanWrite(IntPtr L)
	{
		try
		{
			PropertyInfo propertyInfo = (PropertyInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, propertyInfo.CanWrite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GetMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, propertyInfo.GetMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SetMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PropertyInfo propertyInfo = (PropertyInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, propertyInfo.SetMethod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
