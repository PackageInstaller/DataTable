using System;
using DataSizeUnits;
using Lens.Gameplay.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class DataSizeUnitsDataSizeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DataSize);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 7, 7, 2, 2);
		Utils.RegisterFunc(L, -4, "__lt", __LTMeta);
		Utils.RegisterFunc(L, -4, "__le", __LEMeta);
		Utils.RegisterFunc(L, -4, "__add", __AddMeta);
		Utils.RegisterFunc(L, -4, "__sub", __SubMeta);
		Utils.RegisterFunc(L, -4, "__mul", __MulMeta);
		Utils.RegisterFunc(L, -4, "__div", __DivMeta);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "Normalize", _m_Normalize);
		Utils.RegisterFunc(L, -3, "ConvertToUnit", _m_ConvertToUnit);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -3, "CompareTo", _m_CompareTo);
		Utils.RegisterFunc(L, -3, "CustomToString", _m_CustomToString);
		Utils.RegisterFunc(L, -2, "Quantity", _g_get_Quantity);
		Utils.RegisterFunc(L, -2, "Unit", _g_get_Unit);
		Utils.RegisterFunc(L, -1, "Quantity", _s_set_Quantity);
		Utils.RegisterFunc(L, -1, "Unit", _s_set_Unit);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "ParseUnit", _m_ParseUnit_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Unit>(L, 3))
			{
				double quantity = LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out Unit v);
				DataSize dataSize = new DataSize(quantity, v);
				objectTranslator.Push(L, dataSize);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				long bytes = LuaRef.lua_toint64(L, 2);
				DataSize dataSize2 = new DataSize(bytes);
				objectTranslator.Push(L, dataSize2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(DataSize));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to DataSizeUnits.DataSize constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __LTMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				objectTranslator.Get(L, 2, out DataSize v2);
				LuaRef.lua_pushboolean(L, v < v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of < operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __LEMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				objectTranslator.Get(L, 2, out DataSize v2);
				LuaRef.lua_pushboolean(L, v <= v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of <= operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __AddMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				objectTranslator.Get(L, 2, out DataSize v2);
				objectTranslator.Push(L, v + v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of + operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __SubMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				objectTranslator.Get(L, 2, out DataSize v2);
				objectTranslator.Push(L, v - v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of - operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __MulMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				double num = LuaRef.lua_tonumber(L, 2);
				objectTranslator.Push(L, v * num);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of * operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __DivMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				double num = LuaRef.lua_tonumber(L, 2);
				objectTranslator.Push(L, v / num);
				return 1;
			}
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v2);
				objectTranslator.Get(L, 2, out DataSize v3);
				LuaRef.lua_pushnumber(L, v2 / v3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of / operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<DataSize>(L, 1) && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 1, out DataSize v);
				objectTranslator.Get(L, 2, out DataSize v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need DataSizeUnits.DataSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Normalize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool useBitsInsteadOfBytes = LuaRef.lua_toboolean(L, 2);
				DataSize dataSize = v.Normalize(useBitsInsteadOfBytes);
				objectTranslator.Push(L, dataSize);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 1)
			{
				DataSize dataSize2 = v.Normalize();
				objectTranslator.Push(L, dataSize2);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to DataSizeUnits.DataSize.Normalize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertToUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			objectTranslator.Get(L, 2, out Unit v2);
			DataSize dataSize = v.ConvertToUnit(v2);
			objectTranslator.Push(L, dataSize);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseUnit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Unit unit = DataSize.ParseUnit(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, unit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
			{
				string str2 = v.ToString();
				Lua.lua_pushstring(L, str2);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			case 3:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Unit>(L, 3))
				{
					int num2 = LuaRef.xlua_tointeger(L, 2);
					objectTranslator.Get(L, 3, out Unit v2);
					string str = v.ToString(num2, v2);
					Lua.lua_pushstring(L, str);
					objectTranslator.Update(L, 1, v);
					return 1;
				}
				break;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<IFormatProvider>(L, 4))
			{
				int num3 = LuaRef.xlua_tointeger(L, 2);
				bool flag = LuaRef.lua_toboolean(L, 3);
				IFormatProvider formatProvider = (IFormatProvider)objectTranslator.GetObject(L, 4, typeof(IFormatProvider));
				string str3 = v.ToString(num3, flag, formatProvider);
				Lua.lua_pushstring(L, str3);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int num4 = LuaRef.xlua_tointeger(L, 2);
				bool flag2 = LuaRef.lua_toboolean(L, 3);
				string str4 = v.ToString(num4, flag2);
				Lua.lua_pushstring(L, str4);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int num5 = LuaRef.xlua_tointeger(L, 2);
				string str5 = v.ToString(num5);
				Lua.lua_pushstring(L, str5);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IFormatProvider>(L, 3))
			{
				string text = Lua.lua_tostring(L, 2);
				IFormatProvider formatProvider2 = (IFormatProvider)objectTranslator.GetObject(L, 3, typeof(IFormatProvider));
				string str6 = v.ToString(text, formatProvider2);
				Lua.lua_pushstring(L, str6);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string text2 = Lua.lua_tostring(L, 2);
				string str7 = v.ToString(text2);
				Lua.lua_pushstring(L, str7);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to DataSizeUnits.DataSize.ToString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<DataSize>(L, 2))
			{
				objectTranslator.Get(L, 2, out DataSize v2);
				bool value = v.Equals(v2);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				bool value2 = v.Equals(obj);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to DataSizeUnits.DataSize.Equals!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			int hashCode = v.GetHashCode();
			LuaRef.xlua_pushinteger(L, hashCode);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompareTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			objectTranslator.Get(L, 2, out DataSize v2);
			int value = v.CompareTo(v2);
			LuaRef.xlua_pushinteger(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CustomToString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			string str = v.CustomToString();
			Lua.lua_pushstring(L, str);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Quantity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DataSize v);
			LuaRef.lua_pushnumber(L, v.Quantity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Unit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			objectTranslator.Push(L, v.Unit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Quantity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			v.Quantity = LuaRef.lua_tonumber(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Unit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DataSize v);
			objectTranslator.Get(L, 2, out Unit v2);
			v.Unit = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
