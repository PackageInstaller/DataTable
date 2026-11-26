using System;
using System.Collections.Generic;
using XLua.LuaDLL;

namespace XLua;

public class ObjectCheckers
{
	private Dictionary<Type, ObjectCheck> checkersMap = new Dictionary<Type, ObjectCheck>();

	private ObjectTranslator translator;

	public ObjectCheckers(ObjectTranslator translator)
	{
		this.translator = translator;
		checkersMap.set_Item(typeof(sbyte), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(byte), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(short), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(ushort), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(int), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(uint), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(long), (ObjectCheck)int64Check);
		checkersMap.set_Item(typeof(ulong), (ObjectCheck)uint64Check);
		checkersMap.set_Item(typeof(double), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(char), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(float), (ObjectCheck)numberCheck);
		checkersMap.set_Item(typeof(decimal), (ObjectCheck)decimalCheck);
		checkersMap.set_Item(typeof(bool), (ObjectCheck)boolCheck);
		checkersMap.set_Item(typeof(string), (ObjectCheck)strCheck);
		checkersMap.set_Item(typeof(object), (ObjectCheck)objectCheck);
		checkersMap.set_Item(typeof(byte[]), (ObjectCheck)bytesCheck);
		checkersMap.set_Item(typeof(IntPtr), (ObjectCheck)intptrCheck);
		checkersMap.set_Item(typeof(LuaTable), (ObjectCheck)luaTableCheck);
		checkersMap.set_Item(typeof(LuaFunction), (ObjectCheck)luaFunctionCheck);
	}

	private static bool objectCheck(IntPtr L, int idx)
	{
		return true;
	}

	private bool luaTableCheck(IntPtr L, int idx)
	{
		if (!Lua.lua_isnil(L, idx) && !Lua.lua_istable(L, idx))
		{
			if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				return translator.SafeGetCSObj(L, idx) is LuaTable;
			}
			return false;
		}
		return true;
	}

	private bool numberCheck(IntPtr L, int idx)
	{
		return LuaRef.lua_type(L, idx) == LuaTypes.LUA_TNUMBER;
	}

	private bool decimalCheck(IntPtr L, int idx)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TNUMBER)
		{
			return translator.IsDecimal(L, idx);
		}
		return true;
	}

	private bool strCheck(IntPtr L, int idx)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TSTRING)
		{
			return Lua.lua_isnil(L, idx);
		}
		return true;
	}

	private bool bytesCheck(IntPtr L, int idx)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TSTRING && !Lua.lua_isnil(L, idx))
		{
			if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				return translator.SafeGetCSObj(L, idx) is byte[];
			}
			return false;
		}
		return true;
	}

	private bool boolCheck(IntPtr L, int idx)
	{
		return LuaRef.lua_type(L, idx) == LuaTypes.LUA_TBOOLEAN;
	}

	private bool int64Check(IntPtr L, int idx)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TNUMBER)
		{
			return LuaRef.lua_isint64(L, idx);
		}
		return true;
	}

	private bool uint64Check(IntPtr L, int idx)
	{
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TNUMBER)
		{
			return LuaRef.lua_isuint64(L, idx);
		}
		return true;
	}

	private bool luaFunctionCheck(IntPtr L, int idx)
	{
		if (!Lua.lua_isnil(L, idx) && !Lua.lua_isfunction(L, idx))
		{
			if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				return translator.SafeGetCSObj(L, idx) is LuaFunction;
			}
			return false;
		}
		return true;
	}

	private bool intptrCheck(IntPtr L, int idx)
	{
		return LuaRef.lua_type(L, idx) == LuaTypes.LUA_TLIGHTUSERDATA;
	}

	private ObjectCheck genChecker(Type type)
	{
		ObjectCheck fixTypeCheck = (IntPtr L, int idx) =>
		{
			if (LuaRef.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				object obj = translator.SafeGetCSObj(L, idx);
				if (obj != null)
				{
					return type.IsAssignableFrom(obj.GetType());
				}
				Type typeOf = translator.GetTypeOf(L, idx);
				if (typeOf != null)
				{
					return type.IsAssignableFrom(typeOf);
				}
			}
			return false;
		};
		if (!TypeExtensions.IsAbstract(type) && typeof(Delegate).IsAssignableFrom(type))
		{
			return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || Lua.lua_isfunction(L, idx) || fixTypeCheck(L, idx);
		}
		if (TypeExtensions.IsEnum(type))
		{
			return fixTypeCheck;
		}
		if (TypeExtensions.IsInterface(type))
		{
			return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
		}
		if (TypeExtensions.IsClass(type) && type.GetConstructor(Type.EmptyTypes) != null)
		{
			return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
		}
		if (TypeExtensions.IsValueType(type))
		{
			return (IntPtr L, int idx) => Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
		}
		if (type.IsArray)
		{
			return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
		}
		return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || fixTypeCheck(L, idx);
	}

	public ObjectCheck genNullableChecker(ObjectCheck oc)
	{
		return (IntPtr L, int idx) => Lua.lua_isnil(L, idx) || oc(L, idx);
	}

	public ObjectCheck GetChecker(Type type)
	{
		if (type.IsByRef)
		{
			type = type.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(type);
		if (underlyingType != null)
		{
			return genNullableChecker(GetChecker(underlyingType));
		}
		if (!checkersMap.TryGetValue(type, out var value))
		{
			value = genChecker(type);
			checkersMap.Add(type, value);
		}
		return value;
	}
}
