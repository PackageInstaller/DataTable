using System;
using Azur.Gameplay.Core;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreVarListWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(VarList);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 36, 1, 0);
		Utils.RegisterFunc(L, -4, "__lt", __LTMeta);
		Utils.RegisterFunc(L, -3, "Clone", _m_Clone);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Insert", _m_Insert);
		Utils.RegisterFunc(L, -3, "SetVar", _m_SetVar);
		Utils.RegisterFunc(L, -3, "RemoveAt", _m_RemoveAt);
		Utils.RegisterFunc(L, -3, "AddVar", _m_AddVar);
		Utils.RegisterFunc(L, -3, "AddBool", _m_AddBool);
		Utils.RegisterFunc(L, -3, "AddInt", _m_AddInt);
		Utils.RegisterFunc(L, -3, "AddUint", _m_AddUint);
		Utils.RegisterFunc(L, -3, "AddLong", _m_AddLong);
		Utils.RegisterFunc(L, -3, "AddULong", _m_AddULong);
		Utils.RegisterFunc(L, -3, "AddFloat", _m_AddFloat);
		Utils.RegisterFunc(L, -3, "AddDouble", _m_AddDouble);
		Utils.RegisterFunc(L, -3, "AddV2", _m_AddV2);
		Utils.RegisterFunc(L, -3, "AddV3", _m_AddV3);
		Utils.RegisterFunc(L, -3, "AddQuaternion", _m_AddQuaternion);
		Utils.RegisterFunc(L, -3, "AddString", _m_AddString);
		Utils.RegisterFunc(L, -3, "AddBinary", _m_AddBinary);
		Utils.RegisterFunc(L, -3, "AddObject", _m_AddObject);
		Utils.RegisterFunc(L, -3, "AddVarList", _m_AddVarList);
		Utils.RegisterFunc(L, -3, "GetVarType", _m_GetVarType);
		Utils.RegisterFunc(L, -3, "GetVar", _m_GetVar);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "GetInt", _m_GetInt);
		Utils.RegisterFunc(L, -3, "GetUint", _m_GetUint);
		Utils.RegisterFunc(L, -3, "GetLong", _m_GetLong);
		Utils.RegisterFunc(L, -3, "GetUlong", _m_GetUlong);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "GetDouble", _m_GetDouble);
		Utils.RegisterFunc(L, -3, "GetV2", _m_GetV2);
		Utils.RegisterFunc(L, -3, "GetV3", _m_GetV3);
		Utils.RegisterFunc(L, -3, "GetQuaternion", _m_GetQuaternion);
		Utils.RegisterFunc(L, -3, "GetString", _m_GetString);
		Utils.RegisterFunc(L, -3, "GetBinary", _m_GetBinary);
		Utils.RegisterFunc(L, -3, "GetObject", _m_GetObject);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -2, "count", _g_get_count);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 0);
		Utils.RegisterFunc(L, -4, "Get", _m_Get_xlua_st_);
		Utils.RegisterFunc(L, -4, "AutoRelease", _m_AutoRelease_xlua_st_);
		Utils.RegisterFunc(L, -2, "empty", _g_get_empty);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Core.VarList does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __LTMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<Var>(L, 2))
			{
				VarList varList = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				objectTranslator.Get(L, 2, out Var v);
				objectTranslator.Push(L, varList < v);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				VarList varList2 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				bool flag = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Push(L, varList2 < flag);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				VarList varList3 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				int num = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Push(L, varList3 < num);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				VarList varList4 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				uint num2 = LuaRef.xlua_touint(L, 2);
				objectTranslator.Push(L, varList4 < num2);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				VarList varList5 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				long num3 = LuaRef.lua_toint64(L, 2);
				objectTranslator.Push(L, varList5 < num3);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				VarList varList6 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				float num4 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Push(L, varList6 < num4);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				VarList varList7 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				ulong num5 = LuaRef.lua_touint64(L, 2);
				objectTranslator.Push(L, varList7 < num5);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				VarList varList8 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				double num6 = LuaRef.lua_tonumber(L, 2);
				objectTranslator.Push(L, varList8 < num6);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
			{
				VarList varList9 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				objectTranslator.Get(L, 2, out Vector2 val);
				objectTranslator.Push(L, varList9 < val);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
			{
				VarList varList10 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				objectTranslator.Get(L, 2, out Vector3 val2);
				objectTranslator.Push(L, varList10 < val2);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<Quaternion>(L, 2))
			{
				VarList varList11 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				objectTranslator.Get(L, 2, out Quaternion val3);
				objectTranslator.Push(L, varList11 < val3);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				VarList varList12 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				string text = Lua.lua_tostring(L, 2);
				objectTranslator.Push(L, varList12 < text);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				VarList varList13 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				byte[] array = Lua.lua_tobytes(L, 2);
				objectTranslator.Push(L, varList13 < array);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<IVarList>(L, 2))
			{
				VarList varList14 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				IVarList varList15 = (IVarList)objectTranslator.GetObject(L, 2, typeof(IVarList));
				objectTranslator.Push(L, varList14 < varList15);
				return 1;
			}
			if (objectTranslator.Assignable<VarList>(L, 1) && objectTranslator.Assignable<object>(L, 2))
			{
				VarList varList16 = (VarList)objectTranslator.GetObject(L, 1, typeof(VarList));
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				objectTranslator.Push(L, varList16 < obj);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of < operator, need Azur.Gameplay.Core.VarList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList o = VarList.Get();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AutoRelease_xlua_st_(IntPtr L)
	{
		try
		{
			VarList.AutoRelease();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IVarList o = ((VarList)objectTranslator.FastGetCSObj(L, 1)).Clone();
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Insert(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Var v);
			bool value = varList.Insert(index, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Var v);
			bool value = varList.SetVar(index, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAt(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			varList.RemoveAt(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Var v);
			VarList o = varList.AddVar(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBool(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			bool value = LuaRef.lua_toboolean(L, 2);
			VarList o = varList.AddBool(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddInt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int value = LuaRef.xlua_tointeger(L, 2);
			VarList o = varList.AddInt(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddUint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			uint value = LuaRef.xlua_touint(L, 2);
			VarList o = varList.AddUint(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLong(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			long value = LuaRef.lua_toint64(L, 2);
			VarList o = varList.AddLong(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddULong(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			ulong value = LuaRef.lua_touint64(L, 2);
			VarList o = varList.AddULong(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			VarList o = varList.AddFloat(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDouble(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			double value = LuaRef.lua_tonumber(L, 2);
			VarList o = varList.AddDouble(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddV2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			VarList o = varList.AddV2(val);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddV3(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			VarList o = varList.AddV3(val);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddQuaternion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			VarList o = varList.AddQuaternion(val);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			string value = Lua.lua_tostring(L, 2);
			VarList o = varList.AddString(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBinary(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			byte[] value = Lua.lua_tobytes(L, 2);
			varList.AddBinary(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			object value = objectTranslator.GetObject(L, 2, typeof(object));
			VarList o = varList.AddObject(value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVarList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			IVarList varList2 = (IVarList)objectTranslator.GetObject(L, 2, typeof(IVarList));
			VarList o = varList.AddVarList(varList2);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVarType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			VarType varType = varList.GetVarType(index);
			objectTranslator.Push(L, varType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Var var = varList.GetVar(index);
			objectTranslator.Push(L, var);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBool(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = varList.GetBool(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInt(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int value = varList.GetInt(index);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUint(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			uint value = varList.GetUint(index);
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLong(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			long n = varList.GetLong(index);
			LuaRef.lua_pushint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUlong(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			ulong n = varList.GetUlong(index);
			LuaRef.lua_pushuint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloat(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			float num = varList.GetFloat(index);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDouble(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			double number = varList.GetDouble(index);
			LuaRef.lua_pushnumber(L, number);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetV2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Vector2 v = varList.GetV2(index);
			objectTranslator.PushUnityEngineVector2(L, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetV3(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Vector3 v = varList.GetV3(index);
			objectTranslator.PushUnityEngineVector3(L, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetQuaternion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Quaternion quaternion = varList.GetQuaternion(index);
			objectTranslator.PushUnityEngineQuaternion(L, quaternion);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetString(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string str = varList.GetString(index);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBinary(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			byte[] binary = varList.GetBinary(index);
			Lua.lua_pushstring(L, binary);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VarList varList = (VarList)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			object o = varList.GetObject(index);
			objectTranslator.PushAny(L, o);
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
			string str = ((VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_empty(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, VarList.empty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_count(IntPtr L)
	{
		try
		{
			VarList varList = (VarList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, varList.count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
