using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua;

public class ObjectCasters
{
	private Dictionary<Type, ObjectCast> castersMap = new Dictionary<Type, ObjectCast>();

	private ObjectTranslator translator;

	public ObjectCasters(ObjectTranslator translator)
	{
		this.translator = translator;
		castersMap.set_Item(typeof(char), (ObjectCast)charCaster);
		castersMap.set_Item(typeof(sbyte), (ObjectCast)sbyteCaster);
		castersMap.set_Item(typeof(byte), (ObjectCast)byteCaster);
		castersMap.set_Item(typeof(short), (ObjectCast)shortCaster);
		castersMap.set_Item(typeof(ushort), (ObjectCast)ushortCaster);
		castersMap.set_Item(typeof(int), (ObjectCast)intCaster);
		castersMap.set_Item(typeof(uint), (ObjectCast)uintCaster);
		castersMap.set_Item(typeof(long), (ObjectCast)longCaster);
		castersMap.set_Item(typeof(ulong), (ObjectCast)ulongCaster);
		castersMap.set_Item(typeof(double), (ObjectCast)getDouble);
		castersMap.set_Item(typeof(float), (ObjectCast)floatCaster);
		castersMap.set_Item(typeof(decimal), (ObjectCast)decimalCaster);
		castersMap.set_Item(typeof(bool), (ObjectCast)getBoolean);
		castersMap.set_Item(typeof(string), (ObjectCast)getString);
		castersMap.set_Item(typeof(object), (ObjectCast)getObject);
		castersMap.set_Item(typeof(byte[]), (ObjectCast)getBytes);
		castersMap.set_Item(typeof(IntPtr), (ObjectCast)getIntptr);
		castersMap.set_Item(typeof(LuaTable), (ObjectCast)getLuaTable);
		castersMap.set_Item(typeof(LuaFunction), (ObjectCast)getLuaFunction);
	}

	private static object charCaster(IntPtr L, int idx, object target)
	{
		return (char)LuaRef.xlua_tointeger(L, idx);
	}

	private static object sbyteCaster(IntPtr L, int idx, object target)
	{
		return (sbyte)LuaRef.xlua_tointeger(L, idx);
	}

	private static object byteCaster(IntPtr L, int idx, object target)
	{
		return (byte)LuaRef.xlua_tointeger(L, idx);
	}

	private static object shortCaster(IntPtr L, int idx, object target)
	{
		return (short)LuaRef.xlua_tointeger(L, idx);
	}

	private static object ushortCaster(IntPtr L, int idx, object target)
	{
		return (ushort)LuaRef.xlua_tointeger(L, idx);
	}

	private static object intCaster(IntPtr L, int idx, object target)
	{
		return LuaRef.xlua_tointeger(L, idx);
	}

	private static object uintCaster(IntPtr L, int idx, object target)
	{
		return LuaRef.xlua_touint(L, idx);
	}

	private static object longCaster(IntPtr L, int idx, object target)
	{
		return LuaRef.lua_toint64(L, idx);
	}

	private static object ulongCaster(IntPtr L, int idx, object target)
	{
		return LuaRef.lua_touint64(L, idx);
	}

	private static object getDouble(IntPtr L, int idx, object target)
	{
		return LuaRef.lua_tonumber(L, idx);
	}

	private static object floatCaster(IntPtr L, int idx, object target)
	{
		return (float)LuaRef.lua_tonumber(L, idx);
	}

	private object decimalCaster(IntPtr L, int idx, object target)
	{
		translator.Get(L, idx, out decimal val);
		return val;
	}

	private static object getBoolean(IntPtr L, int idx, object target)
	{
		return LuaRef.lua_toboolean(L, idx);
	}

	private static object getString(IntPtr L, int idx, object target)
	{
		return Lua.lua_tostring(L, idx);
	}

	private object getBytes(IntPtr L, int idx, object target)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TSTRING)
		{
			return translator.SafeGetCSObj(L, idx) as byte[];
		}
		return Lua.lua_tobytes(L, idx);
	}

	private object getIntptr(IntPtr L, int idx, object target)
	{
		return LuaRef.lua_touserdata(L, idx);
	}

	private object getObject(IntPtr L, int idx, object target)
	{
		switch (LuaRef.lua_type(L, idx))
		{
		case LuaTypes.LUA_TNUMBER:
			if (LuaRef.lua_isint64(L, idx))
			{
				return LuaRef.lua_toint64(L, idx);
			}
			if (LuaRef.lua_isinteger(L, idx))
			{
				return LuaRef.xlua_tointeger(L, idx);
			}
			return LuaRef.lua_tonumber(L, idx);
		case LuaTypes.LUA_TSTRING:
			return Lua.lua_tostring(L, idx);
		case LuaTypes.LUA_TBOOLEAN:
			return LuaRef.lua_toboolean(L, idx);
		case LuaTypes.LUA_TTABLE:
			return getLuaTable(L, idx, null);
		case LuaTypes.LUA_TFUNCTION:
			return getLuaFunction(L, idx, null);
		case LuaTypes.LUA_TUSERDATA:
		{
			if (LuaRef.lua_isint64(L, idx))
			{
				return LuaRef.lua_toint64(L, idx);
			}
			if (LuaRef.lua_isuint64(L, idx))
			{
				return LuaRef.lua_touint64(L, idx);
			}
			object obj = translator.SafeGetCSObj(L, idx);
			if (!(obj is RawObject))
			{
				return obj;
			}
			return (obj as RawObject).Target;
		}
		default:
			return null;
		}
	}

	private object getLuaTable(IntPtr L, int idx, object target)
	{
		if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
		{
			object obj = translator.SafeGetCSObj(L, idx);
			if (obj == null || !(obj is LuaTable))
			{
				return null;
			}
			return obj;
		}
		if (!Lua.lua_istable(L, idx))
		{
			return null;
		}
		LuaRef.lua_pushvalue(L, idx);
		return new LuaTable(Lua.luaL_ref(L), translator.luaEnv);
	}

	private object getLuaFunction(IntPtr L, int idx, object target)
	{
		if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
		{
			object obj = translator.SafeGetCSObj(L, idx);
			if (obj == null || !(obj is LuaFunction))
			{
				return null;
			}
			return obj;
		}
		if (!Lua.lua_isfunction(L, idx))
		{
			return null;
		}
		LuaRef.lua_pushvalue(L, idx);
		return new LuaFunction(Lua.luaL_ref(L), translator.luaEnv);
	}

	public void AddCaster(Type type, ObjectCast oc)
	{
		castersMap.set_Item(type, oc);
	}

	private ObjectCast genCaster(Type type)
	{
		ObjectCast fixTypeGetter = (IntPtr L, int idx, object target) =>
		{
			if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				object obj = translator.SafeGetCSObj(L, idx);
				if (obj == null || !type.IsAssignableFrom(obj.GetType()))
				{
					return (object)null;
				}
				return obj;
			}
			return (object)null;
		};
		if (typeof(Delegate).IsAssignableFrom(type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!Lua.lua_isfunction(L, idx)) ? null : translator.CreateDelegateBridge(L, type, idx);
			};
		}
		if (typeof(DelegateBridgeBase).IsAssignableFrom(type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!Lua.lua_isfunction(L, idx)) ? null : translator.CreateDelegateBridge(L, null, idx);
			};
		}
		if (TypeExtensions.IsInterface(type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				return (!Lua.lua_istable(L, idx)) ? null : translator.CreateInterfaceBridge(L, type, idx);
			};
		}
		if (TypeExtensions.IsEnum(type))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				return (obj != null) ? obj : (LuaRef.lua_type(L, idx) switch
				{
					LuaTypes.LUA_TSTRING => Enum.Parse(type, Lua.lua_tostring(L, idx)), 
					LuaTypes.LUA_TNUMBER => Enum.ToObject(type, LuaRef.xlua_tointeger(L, idx)), 
					_ => throw new InvalidCastException("invalid value for enum " + type), 
				});
			};
		}
		if (type.IsArray)
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!Lua.lua_istable(L, idx))
				{
					return (object)null;
				}
				uint num = LuaRef.xlua_objlen(L, idx);
				int num2 = LuaRef.lua_gettop(L);
				idx = ((idx > 0) ? idx : (LuaRef.lua_gettop(L) + idx + 1));
				Type elementType2 = type.GetElementType();
				ObjectCast caster = GetCaster(elementType2);
				Array array = ((target == null) ? Array.CreateInstance(elementType2, (int)num) : (target as Array));
				if (!LuaRef.lua_checkstack(L, 1))
				{
					throw new Exception("stack overflow while cast to Array");
				}
				for (int i = 0; i < num; i++)
				{
					LuaRef.lua_pushnumber(L, i + 1);
					LuaRef.lua_rawget(L, idx);
					if (TypeExtensions.IsPrimitive(elementType2))
					{
						if (!StaticLuaCallbacks.TryPrimitiveArraySet(type, L, array, i, num2 + 1))
						{
							array.SetValue(caster(L, num2 + 1, null), i);
						}
					}
					else if (InternalGlobals.genTryArraySetPtr == null || !InternalGlobals.genTryArraySetPtr(type, L, translator, array, i, num2 + 1))
					{
						array.SetValue(caster(L, num2 + 1, null), i);
					}
					Lua.lua_pop(L, 1);
				}
				return array;
			};
		}
		if (typeof(IList).IsAssignableFrom(type) && TypeExtensions.IsGenericType(type))
		{
			Type elementType = type.GetGenericArguments()[0];
			ObjectCast elementCaster = GetCaster(elementType);
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!Lua.lua_istable(L, idx))
				{
					return (object)null;
				}
				obj = ((target == null) ? Activator.CreateInstance(type) : target);
				int num = LuaRef.lua_gettop(L);
				idx = ((idx > 0) ? idx : (LuaRef.lua_gettop(L) + idx + 1));
				IList list = obj as IList;
				uint num2 = LuaRef.xlua_objlen(L, idx);
				if (!LuaRef.lua_checkstack(L, 1))
				{
					throw new Exception("stack overflow while cast to IList");
				}
				for (int i = 0; i < num2; i++)
				{
					LuaRef.lua_pushnumber(L, i + 1);
					LuaRef.lua_rawget(L, idx);
					if (i < list.Count && target != null)
					{
						if (translator.Assignable(L, num + 1, elementType))
						{
							list.set_Item(i, elementCaster(L, num + 1, list.get_Item(i)));
						}
					}
					else if (translator.Assignable(L, num + 1, elementType))
					{
						list.Add(elementCaster(L, num + 1, null));
					}
					Lua.lua_pop(L, 1);
				}
				return obj;
			};
		}
		if (typeof(IDictionary).IsAssignableFrom(type) && TypeExtensions.IsGenericType(type))
		{
			Type keyType = type.GetGenericArguments()[0];
			ObjectCast keyCaster = GetCaster(keyType);
			Type valueType = type.GetGenericArguments()[1];
			ObjectCast valueCaster = GetCaster(valueType);
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!Lua.lua_istable(L, idx))
				{
					return (object)null;
				}
				IDictionary dictionary = ((target == null) ? Activator.CreateInstance(type) : target) as IDictionary;
				int num = LuaRef.lua_gettop(L);
				idx = ((idx > 0) ? idx : (LuaRef.lua_gettop(L) + idx + 1));
				LuaRef.lua_pushnil(L);
				if (!LuaRef.lua_checkstack(L, 1))
				{
					throw new Exception("stack overflow while cast to IDictionary");
				}
				while (LuaRef.lua_next(L, idx) != 0)
				{
					if (translator.Assignable(L, num + 1, keyType) && translator.Assignable(L, num + 2, valueType))
					{
						object key = keyCaster(L, num + 1, null);
						dictionary.set_Item(key, valueCaster(L, num + 2, (!dictionary.Contains(key)) ? null : dictionary.get_Item(key)));
					}
					Lua.lua_pop(L, 1);
				}
				return dictionary;
			};
		}
		if ((TypeExtensions.IsClass(type) && type.GetConstructor(Type.EmptyTypes) != null) || (TypeExtensions.IsValueType(type) && !TypeExtensions.IsEnum(type)))
		{
			return (IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj != null)
				{
					return obj;
				}
				if (!Lua.lua_istable(L, idx))
				{
					return (object)null;
				}
				obj = ((target == null) ? Activator.CreateInstance(type) : target);
				int num = LuaRef.lua_gettop(L);
				idx = ((idx > 0) ? idx : (LuaRef.lua_gettop(L) + idx + 1));
				if (!LuaRef.lua_checkstack(L, 1))
				{
					throw new Exception("stack overflow while cast to " + type);
				}
				FieldInfo[] fields = type.GetFields();
				foreach (FieldInfo fieldInfo in fields)
				{
					Lua.xlua_pushasciistring(L, fieldInfo.Name);
					LuaRef.lua_rawget(L, idx);
					if (!Lua.lua_isnil(L, -1))
					{
						try
						{
							fieldInfo.SetValue(obj, GetCaster(fieldInfo.FieldType)(L, num + 1, (target == null || TypeExtensions.IsPrimitive(fieldInfo.FieldType) || fieldInfo.FieldType == typeof(string)) ? null : fieldInfo.GetValue(obj)));
						}
						catch (Exception ex)
						{
							throw new Exception("exception in tran " + fieldInfo.Name + ", msg=" + ex.Message);
						}
					}
					Lua.lua_pop(L, 1);
				}
				return obj;
			};
		}
		return fixTypeGetter;
	}

	private ObjectCast genNullableCaster(ObjectCast oc)
	{
		return (IntPtr L, int idx, object target) => Lua.lua_isnil(L, idx) ? null : oc(L, idx, target);
	}

	public ObjectCast GetCaster(Type type)
	{
		if (type.IsByRef)
		{
			type = type.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(type);
		if (underlyingType != null)
		{
			return genNullableCaster(GetCaster(underlyingType));
		}
		if (!castersMap.TryGetValue(type, out var value))
		{
			value = genCaster(type);
			castersMap.Add(type, value);
		}
		return value;
	}
}
