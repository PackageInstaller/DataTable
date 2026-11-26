using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMyFloatWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MyFloat);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 9, 8, 2, 1);
		Utils.RegisterFunc(L, -4, "__add", __AddMeta);
		Utils.RegisterFunc(L, -4, "__sub", __SubMeta);
		Utils.RegisterFunc(L, -4, "__mul", __MulMeta);
		Utils.RegisterFunc(L, -4, "__div", __DivMeta);
		Utils.RegisterFunc(L, -4, "__mod", __ModMeta);
		Utils.RegisterFunc(L, -4, "__unm", __UnmMeta);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -4, "__lt", __LTMeta);
		Utils.RegisterFunc(L, -4, "__le", __LEMeta);
		Utils.RegisterFunc(L, -3, "ToFloat", _m_ToFloat);
		Utils.RegisterFunc(L, -3, "ToLong", _m_ToLong);
		Utils.RegisterFunc(L, -3, "ToInt", _m_ToInt);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -3, "CompareTo", _m_CompareTo);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "ToStrF2", _m_ToStrF2);
		Utils.RegisterFunc(L, -2, "RawValue", _g_get_RawValue);
		Utils.RegisterFunc(L, -2, "_serializedValue", _g_get__serializedValue);
		Utils.RegisterFunc(L, -1, "_serializedValue", _s_set__serializedValue);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 30, 29, 0);
		Utils.RegisterFunc(L, -4, "Sign", _m_Sign_xlua_st_);
		Utils.RegisterFunc(L, -4, "Abs", _m_Abs_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastAbs", _m_FastAbs_xlua_st_);
		Utils.RegisterFunc(L, -4, "Floor", _m_Floor_xlua_st_);
		Utils.RegisterFunc(L, -4, "Ceiling", _m_Ceiling_xlua_st_);
		Utils.RegisterFunc(L, -4, "Round", _m_Round_xlua_st_);
		Utils.RegisterFunc(L, -4, "OverflowAdd", _m_OverflowAdd_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastAdd", _m_FastAdd_xlua_st_);
		Utils.RegisterFunc(L, -4, "OverflowSub", _m_OverflowSub_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastSub", _m_FastSub_xlua_st_);
		Utils.RegisterFunc(L, -4, "OverflowMul", _m_OverflowMul_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastMul", _m_FastMul_xlua_st_);
		Utils.RegisterFunc(L, -4, "CountLeadingZeroes", _m_CountLeadingZeroes_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastMod", _m_FastMod_xlua_st_);
		Utils.RegisterFunc(L, -4, "Sqrt", _m_Sqrt_xlua_st_);
		Utils.RegisterFunc(L, -4, "Sin", _m_Sin_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastSin", _m_FastSin_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClampSinValue", _m_ClampSinValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "Cos", _m_Cos_xlua_st_);
		Utils.RegisterFunc(L, -4, "FastCos", _m_FastCos_xlua_st_);
		Utils.RegisterFunc(L, -4, "Tan", _m_Tan_xlua_st_);
		Utils.RegisterFunc(L, -4, "Atan", _m_Atan_xlua_st_);
		Utils.RegisterFunc(L, -4, "Atan2", _m_Atan2_xlua_st_);
		Utils.RegisterFunc(L, -4, "Asin", _m_Asin_xlua_st_);
		Utils.RegisterFunc(L, -4, "Acos", _m_Acos_xlua_st_);
		Utils.RegisterFunc(L, -4, "Pow", _m_Pow_xlua_st_);
		Utils.RegisterFunc(L, -4, "FromFloat", _m_FromFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInfinity", _m_IsInfinity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsNaN", _m_IsNaN_xlua_st_);
		Utils.RegisterFunc(L, -2, "Precision", _g_get_Precision);
		Utils.RegisterFunc(L, -2, "RVO_EPSILON", _g_get_RVO_EPSILON);
		Utils.RegisterFunc(L, -2, "EPSILON", _g_get_EPSILON);
		Utils.RegisterFunc(L, -2, "MaxValue", _g_get_MaxValue);
		Utils.RegisterFunc(L, -2, "MinValue", _g_get_MinValue);
		Utils.RegisterFunc(L, -2, "One", _g_get_One);
		Utils.RegisterFunc(L, -2, "NegOne", _g_get_NegOne);
		Utils.RegisterFunc(L, -2, "Ten", _g_get_Ten);
		Utils.RegisterFunc(L, -2, "Half", _g_get_Half);
		Utils.RegisterFunc(L, -2, "Zero", _g_get_Zero);
		Utils.RegisterFunc(L, -2, "PositiveInfinity", _g_get_PositiveInfinity);
		Utils.RegisterFunc(L, -2, "NegativeInfinity", _g_get_NegativeInfinity);
		Utils.RegisterFunc(L, -2, "NaN", _g_get_NaN);
		Utils.RegisterFunc(L, -2, "EN1", _g_get_EN1);
		Utils.RegisterFunc(L, -2, "EN2", _g_get_EN2);
		Utils.RegisterFunc(L, -2, "EN3", _g_get_EN3);
		Utils.RegisterFunc(L, -2, "EN4", _g_get_EN4);
		Utils.RegisterFunc(L, -2, "EN5", _g_get_EN5);
		Utils.RegisterFunc(L, -2, "Epsilon", _g_get_Epsilon);
		Utils.RegisterFunc(L, -2, "Hundred", _g_get_Hundred);
		Utils.RegisterFunc(L, -2, "Thousand", _g_get_Thousand);
		Utils.RegisterFunc(L, -2, "Pi", _g_get_Pi);
		Utils.RegisterFunc(L, -2, "PiOver2", _g_get_PiOver2);
		Utils.RegisterFunc(L, -2, "PiTimes2", _g_get_PiTimes2);
		Utils.RegisterFunc(L, -2, "PiInv", _g_get_PiInv);
		Utils.RegisterFunc(L, -2, "PiOver2Inv", _g_get_PiOver2Inv);
		Utils.RegisterFunc(L, -2, "Deg2Rad", _g_get_Deg2Rad);
		Utils.RegisterFunc(L, -2, "Rad2Deg", _g_get_Rad2Deg);
		Utils.RegisterFunc(L, -2, "LutInterval", _g_get_LutInterval);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				long rawValue = LuaRef.lua_toint64(L, 2);
				MyFloat myFloat = new MyFloat(rawValue);
				objectTranslator.Push(L, myFloat);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				bool isRaw = LuaRef.lua_toboolean(L, 2);
				long val = LuaRef.lua_toint64(L, 3);
				MyFloat myFloat2 = new MyFloat(isRaw, val);
				objectTranslator.Push(L, myFloat2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float value = (float)LuaRef.lua_tonumber(L, 2);
				MyFloat myFloat3 = new MyFloat(value);
				objectTranslator.Push(L, myFloat3);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				double value2 = LuaRef.lua_tonumber(L, 2);
				MyFloat myFloat4 = new MyFloat(value2);
				objectTranslator.Push(L, myFloat4);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int value3 = LuaRef.xlua_tointeger(L, 2);
				MyFloat myFloat5 = new MyFloat(value3);
				objectTranslator.Push(L, myFloat5);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(MyFloat));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MyFloat constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __AddMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				objectTranslator.Push(L, v + v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of + operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __SubMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				objectTranslator.Push(L, v - v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of - operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __MulMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				objectTranslator.Push(L, v * v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of * operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __DivMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				objectTranslator.Push(L, v / v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of / operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __ModMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				objectTranslator.Push(L, v % v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of % operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __UnmMeta(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		try
		{
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Push(L, -v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __LTMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				LuaRef.lua_pushboolean(L, v < v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of < operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __LEMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<MyFloat>(L, 1) && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 1, out MyFloat v);
				objectTranslator.Get(L, 2, out MyFloat v2);
				LuaRef.lua_pushboolean(L, v <= v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of <= operator, need Lens.Gameplay.Modules.BigWorld.MyFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Sign_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MyFloat v);
			int value = MyFloat.Sign(v);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Abs_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Abs(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastAbs_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.FastAbs(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Floor_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Floor(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ceiling_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Ceiling(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Round_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Round(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OverflowAdd_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.OverflowAdd(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastAdd_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.FastAdd(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OverflowSub_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.OverflowSub(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastSub_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.FastSub(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OverflowMul_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.OverflowMul(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastMul_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.FastMul(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CountLeadingZeroes_xlua_st_(IntPtr L)
	{
		try
		{
			int value = MyFloat.CountLeadingZeroes(LuaRef.lua_touint64(L, 1));
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastMod_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.FastMod(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Sqrt_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Sqrt(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Sin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Sin(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastSin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.FastSin(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClampSinValue_xlua_st_(IntPtr L)
	{
		try
		{
			long n = MyFloat.ClampSinValue(LuaRef.lua_toint64(L, 1), out var flipHorizontal, out var flipVertical);
			LuaRef.lua_pushint64(L, n);
			LuaRef.lua_pushboolean(L, flipHorizontal);
			LuaRef.lua_pushboolean(L, flipVertical);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Cos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Cos(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastCos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.FastCos(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Tan_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Tan(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Atan_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Atan(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Atan2_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.Atan2(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Asin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Asin(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Acos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			MyFloat myFloat = MyFloat.Acos(v);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Pow_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
			MyFloat myFloat = MyFloat.Pow(v, v2);
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			float num = v.ToFloat();
			LuaRef.lua_pushnumber(L, num);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToLong(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			long n = v.ToLong();
			LuaRef.lua_pushint64(L, n);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToInt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			int value = v.ToInt();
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
	private static int _m_FromFloat_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyFloat myFloat = MyFloat.FromFloat((float)LuaRef.lua_tonumber(L, 1));
			objectTranslator.Push(L, myFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInfinity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MyFloat v);
			bool value = MyFloat.IsInfinity(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNaN_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MyFloat v);
			bool value = MyFloat.IsNaN(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				bool value = v.Equals(obj);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<MyFloat>(L, 2))
			{
				objectTranslator.Get(L, 2, out MyFloat v2);
				bool value2 = v.Equals(v2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MyFloat.Equals!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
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
			objectTranslator.Get(L, 1, out MyFloat v);
			objectTranslator.Get(L, 2, out MyFloat v2);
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
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			string str = v.ToString();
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
	private static int _m_ToStrF2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			string str = v.ToStrF2();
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
	private static int _g_get_Precision(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushDecimal(L, MyFloat.Precision);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RVO_EPSILON(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.RVO_EPSILON);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EPSILON(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EPSILON);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxValue(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.MaxValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MinValue(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.MinValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_One(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.One);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NegOne(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.NegOne);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Ten(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Ten);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Half(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Half);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Zero(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Zero);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PositiveInfinity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.PositiveInfinity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NegativeInfinity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.NegativeInfinity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NaN(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.NaN);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EN1(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EN1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EN2(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EN2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EN3(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EN3);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EN4(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EN4);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EN5(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.EN5);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Epsilon(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Epsilon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Hundred(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Hundred);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Thousand(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Thousand);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Pi(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Pi);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PiOver2(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.PiOver2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PiTimes2(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.PiTimes2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PiInv(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.PiInv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PiOver2Inv(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.PiOver2Inv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Deg2Rad(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Deg2Rad);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Rad2Deg(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.Rad2Deg);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LutInterval(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MyFloat.LutInterval);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RawValue(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MyFloat v);
			LuaRef.lua_pushint64(L, v.RawValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__serializedValue(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out MyFloat v);
			LuaRef.lua_pushint64(L, v._serializedValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__serializedValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out MyFloat v);
			v._serializedValue = LuaRef.lua_toint64(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
