using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class KiboExpressionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KiboExpression);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 12, 10);
		Utils.RegisterFunc(L, -3, "GetEyeIndex", _m_GetEyeIndex);
		Utils.RegisterFunc(L, -3, "GetMouthIndex", _m_GetMouthIndex);
		Utils.RegisterFunc(L, -3, "SetEyeAndMouth", _m_SetEyeAndMouth);
		Utils.RegisterFunc(L, -3, "RemoveEyeAndMouthLayer", _m_RemoveEyeAndMouthLayer);
		Utils.RegisterFunc(L, -3, "SetEye", _m_SetEye);
		Utils.RegisterFunc(L, -3, "RemoveEyeLayer", _m_RemoveEyeLayer);
		Utils.RegisterFunc(L, -3, "SetMouth", _m_SetMouth);
		Utils.RegisterFunc(L, -3, "RemoveMouthLayer", _m_RemoveMouthLayer);
		Utils.RegisterFunc(L, -3, "SetControl", _m_SetControl);
		Utils.RegisterFunc(L, -3, "CancelControl", _m_CancelControl);
		Utils.RegisterFunc(L, -3, "SetEyeControl", _m_SetEyeControl);
		Utils.RegisterFunc(L, -3, "CancelEyeControl", _m_CancelEyeControl);
		Utils.RegisterFunc(L, -3, "SetMouthControl", _m_SetMouthControl);
		Utils.RegisterFunc(L, -3, "CancelMouthControl", _m_CancelMouthControl);
		Utils.RegisterFunc(L, -3, "AutoFindRenderer", _m_AutoFindRenderer);
		Utils.RegisterFunc(L, -3, "ManualUpdate", _m_ManualUpdate);
		Utils.RegisterFunc(L, -2, "hadSetMouth", _g_get_hadSetMouth);
		Utils.RegisterFunc(L, -2, "LockExpression", _g_get_LockExpression);
		Utils.RegisterFunc(L, -2, "ClassName", _g_get_ClassName);
		Utils.RegisterFunc(L, -2, "UpdateInterval", _g_get_UpdateInterval);
		Utils.RegisterFunc(L, -2, "eyeRenderer", _g_get_eyeRenderer);
		Utils.RegisterFunc(L, -2, "EyeIndexNew", _g_get_EyeIndexNew);
		Utils.RegisterFunc(L, -2, "EyeIndex", _g_get_EyeIndex);
		Utils.RegisterFunc(L, -2, "mouthRenderer", _g_get_mouthRenderer);
		Utils.RegisterFunc(L, -2, "MouthIndexNew", _g_get_MouthIndexNew);
		Utils.RegisterFunc(L, -2, "faceRenderer", _g_get_faceRenderer);
		Utils.RegisterFunc(L, -2, "EnalbeExpressionMaskColor", _g_get_EnalbeExpressionMaskColor);
		Utils.RegisterFunc(L, -2, "ExpressionMaskIntensity", _g_get_ExpressionMaskIntensity);
		Utils.RegisterFunc(L, -1, "LockExpression", _s_set_LockExpression);
		Utils.RegisterFunc(L, -1, "UpdateInterval", _s_set_UpdateInterval);
		Utils.RegisterFunc(L, -1, "eyeRenderer", _s_set_eyeRenderer);
		Utils.RegisterFunc(L, -1, "EyeIndexNew", _s_set_EyeIndexNew);
		Utils.RegisterFunc(L, -1, "EyeIndex", _s_set_EyeIndex);
		Utils.RegisterFunc(L, -1, "mouthRenderer", _s_set_mouthRenderer);
		Utils.RegisterFunc(L, -1, "MouthIndexNew", _s_set_MouthIndexNew);
		Utils.RegisterFunc(L, -1, "faceRenderer", _s_set_faceRenderer);
		Utils.RegisterFunc(L, -1, "EnalbeExpressionMaskColor", _s_set_EnalbeExpressionMaskColor);
		Utils.RegisterFunc(L, -1, "ExpressionMaskIntensity", _s_set_ExpressionMaskIntensity);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				KiboExpression o = new KiboExpression();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to KiboExpression constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEyeIndex(IntPtr L)
	{
		try
		{
			int eyeIndex = ((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetEyeIndex();
			LuaRef.xlua_pushinteger(L, eyeIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMouthIndex(IntPtr L)
	{
		try
		{
			int mouthIndex = ((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMouthIndex();
			LuaRef.xlua_pushinteger(L, mouthIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEyeAndMouth(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<KiboExpression.EEmoteLayer>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out KiboExpression.EEmoteLayer v);
				kiboExpression.SetEyeAndMouth(index, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				kiboExpression.SetEyeAndMouth(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to KiboExpression.SetEyeAndMouth!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEyeAndMouthLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.EEmoteLayer v);
			kiboExpression.RemoveEyeAndMouthLayer(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEye(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<KiboExpression.EEmoteLayer>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out KiboExpression.EEmoteLayer v);
				kiboExpression.SetEye(index, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				kiboExpression.SetEye(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to KiboExpression.SetEye!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEyeLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.EEmoteLayer v);
			kiboExpression.RemoveEyeLayer(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMouth(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<KiboExpression.EEmoteLayer>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out KiboExpression.EEmoteLayer v);
				kiboExpression.SetMouth(index, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				kiboExpression.SetMouth(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to KiboExpression.SetMouth!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMouthLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.EEmoteLayer v);
			kiboExpression.RemoveMouthLayer(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			bool result = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out KiboExpression.ELayer v);
			kiboExpression.SetControl(result, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.ELayer v);
			kiboExpression.CancelControl(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEyeControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			bool result = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out KiboExpression.ELayer v);
			kiboExpression.SetEyeControl(result, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelEyeControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.ELayer v);
			kiboExpression.CancelEyeControl(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMouthControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			bool result = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out KiboExpression.ELayer v);
			kiboExpression.SetMouthControl(result, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelMouthControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out KiboExpression.ELayer v);
			kiboExpression.CancelMouthControl(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AutoFindRenderer(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AutoFindRenderer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualUpdate(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ManualUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hadSetMouth(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, kiboExpression.hadSetMouth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LockExpression(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, kiboExpression.LockExpression);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ClassName(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, kiboExpression.ClassName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UpdateInterval(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, kiboExpression.UpdateInterval);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eyeRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiboExpression.eyeRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EyeIndexNew(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiboExpression.EyeIndexNew);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EyeIndex(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, kiboExpression.EyeIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mouthRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiboExpression.mouthRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MouthIndexNew(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiboExpression.MouthIndexNew);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiboExpression.faceRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnalbeExpressionMaskColor(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, kiboExpression.EnalbeExpressionMaskColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ExpressionMaskIntensity(IntPtr L)
	{
		try
		{
			KiboExpression kiboExpression = (KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, kiboExpression.ExpressionMaskIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LockExpression(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LockExpression = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UpdateInterval(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateInterval = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eyeRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiboExpression)objectTranslator.FastGetCSObj(L, 1)).eyeRenderer = (Renderer)objectTranslator.GetObject(L, 2, typeof(Renderer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EyeIndexNew(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EmoteIndexType v);
			kiboExpression.EyeIndexNew = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EyeIndex(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EyeIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mouthRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiboExpression)objectTranslator.FastGetCSObj(L, 1)).mouthRenderer = (Renderer)objectTranslator.GetObject(L, 2, typeof(Renderer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MouthIndexNew(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiboExpression kiboExpression = (KiboExpression)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EmoteIndexType v);
			kiboExpression.MouthIndexNew = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiboExpression)objectTranslator.FastGetCSObj(L, 1)).faceRenderer = (Renderer)objectTranslator.GetObject(L, 2, typeof(Renderer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EnalbeExpressionMaskColor(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnalbeExpressionMaskColor = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ExpressionMaskIntensity(IntPtr L)
	{
		try
		{
			((KiboExpression)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExpressionMaskIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
