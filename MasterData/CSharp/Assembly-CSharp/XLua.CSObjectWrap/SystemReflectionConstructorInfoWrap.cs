using System;
using System.Globalization;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemReflectionConstructorInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ConstructorInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 3, 1, 0);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -2, "MemberType", _g_get_MemberType);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "ConstructorName", ConstructorInfo.ConstructorName);
		Utils.RegisterObject(L, translator, -4, "TypeConstructorName", ConstructorInfo.TypeConstructorName);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "System.Reflection.ConstructorInfo does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<ConstructorInfo>(L, 1) && objectTranslator.Assignable<ConstructorInfo>(L, 2))
			{
				ConstructorInfo constructorInfo = (ConstructorInfo)objectTranslator.GetObject(L, 1, typeof(ConstructorInfo));
				ConstructorInfo constructorInfo2 = (ConstructorInfo)objectTranslator.GetObject(L, 2, typeof(ConstructorInfo));
				LuaRef.lua_pushboolean(L, constructorInfo == constructorInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need System.Reflection.ConstructorInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ConstructorInfo constructorInfo = (ConstructorInfo)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<object[]>(L, 2))
			{
				object[] parameters = (object[])objectTranslator.GetObject(L, 2, typeof(object[]));
				object o = constructorInfo.Invoke(parameters);
				objectTranslator.PushAny(L, o);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<BindingFlags>(L, 2) && objectTranslator.Assignable<Binder>(L, 3) && objectTranslator.Assignable<object[]>(L, 4) && objectTranslator.Assignable<CultureInfo>(L, 5))
			{
				objectTranslator.Get(L, 2, out BindingFlags v);
				Binder binder = (Binder)objectTranslator.GetObject(L, 3, typeof(Binder));
				object[] parameters2 = (object[])objectTranslator.GetObject(L, 4, typeof(object[]));
				CultureInfo culture = (CultureInfo)objectTranslator.GetObject(L, 5, typeof(CultureInfo));
				object o2 = constructorInfo.Invoke(v, binder, parameters2, culture);
				objectTranslator.PushAny(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Reflection.ConstructorInfo.Invoke!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ConstructorInfo constructorInfo = (ConstructorInfo)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = constructorInfo.Equals(obj);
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
			int hashCode = ((ConstructorInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
			ConstructorInfo constructorInfo = (ConstructorInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, constructorInfo.MemberType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
