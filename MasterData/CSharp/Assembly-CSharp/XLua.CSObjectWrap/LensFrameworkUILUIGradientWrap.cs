using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILUIGradientWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LUIGradient);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 11, 11);
		Utils.RegisterFunc(L, -3, "ModifyMesh", _m_ModifyMesh);
		Utils.RegisterFunc(L, -3, "ForceUpdateGraphic", _m_ForceUpdateGraphic);
		Utils.RegisterFunc(L, -2, "BlendMode", _g_get_BlendMode);
		Utils.RegisterFunc(L, -2, "Intensity", _g_get_Intensity);
		Utils.RegisterFunc(L, -2, "GradientType", _g_get_GradientType);
		Utils.RegisterFunc(L, -2, "LinearColor1", _g_get_LinearColor1);
		Utils.RegisterFunc(L, -2, "LinearColor2", _g_get_LinearColor2);
		Utils.RegisterFunc(L, -2, "CornerColorUpperLeft", _g_get_CornerColorUpperLeft);
		Utils.RegisterFunc(L, -2, "CornerColorUpperRight", _g_get_CornerColorUpperRight);
		Utils.RegisterFunc(L, -2, "CornerColorLowerRight", _g_get_CornerColorLowerRight);
		Utils.RegisterFunc(L, -2, "CornerColorLowerLeft", _g_get_CornerColorLowerLeft);
		Utils.RegisterFunc(L, -2, "Angle", _g_get_Angle);
		Utils.RegisterFunc(L, -2, "LinearGradient", _g_get_LinearGradient);
		Utils.RegisterFunc(L, -1, "BlendMode", _s_set_BlendMode);
		Utils.RegisterFunc(L, -1, "Intensity", _s_set_Intensity);
		Utils.RegisterFunc(L, -1, "GradientType", _s_set_GradientType);
		Utils.RegisterFunc(L, -1, "LinearColor1", _s_set_LinearColor1);
		Utils.RegisterFunc(L, -1, "LinearColor2", _s_set_LinearColor2);
		Utils.RegisterFunc(L, -1, "CornerColorUpperLeft", _s_set_CornerColorUpperLeft);
		Utils.RegisterFunc(L, -1, "CornerColorUpperRight", _s_set_CornerColorUpperRight);
		Utils.RegisterFunc(L, -1, "CornerColorLowerRight", _s_set_CornerColorLowerRight);
		Utils.RegisterFunc(L, -1, "CornerColorLowerLeft", _s_set_CornerColorLowerLeft);
		Utils.RegisterFunc(L, -1, "Angle", _s_set_Angle);
		Utils.RegisterFunc(L, -1, "LinearGradient", _s_set_LinearGradient);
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
				LUIGradient o = new LUIGradient();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LUIGradient constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ModifyMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			VertexHelper vh = (VertexHelper)objectTranslator.GetObject(L, 2, typeof(VertexHelper));
			lUIGradient.ModifyMesh(vh);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceUpdateGraphic(IntPtr L)
	{
		try
		{
			((LUIGradient)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceUpdateGraphic();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlendMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lUIGradient.BlendMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Intensity(IntPtr L)
	{
		try
		{
			LUIGradient lUIGradient = (LUIGradient)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lUIGradient.Intensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GradientType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lUIGradient.GradientType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LinearColor1(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.LinearColor1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LinearColor2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.LinearColor2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CornerColorUpperLeft(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.CornerColorUpperLeft);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CornerColorUpperRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.CornerColorUpperRight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CornerColorLowerRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.CornerColorLowerRight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CornerColorLowerLeft(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lUIGradient.CornerColorLowerLeft);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Angle(IntPtr L)
	{
		try
		{
			LUIGradient lUIGradient = (LUIGradient)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lUIGradient.Angle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LinearGradient(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lUIGradient.LinearGradient);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BlendMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LUIGradient.UIGradientBlendMode v);
			lUIGradient.BlendMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Intensity(IntPtr L)
	{
		try
		{
			((LUIGradient)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Intensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GradientType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LUIGradient.UIGradientType v);
			lUIGradient.GradientType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LinearColor1(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.LinearColor1 = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LinearColor2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.LinearColor2 = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CornerColorUpperLeft(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.CornerColorUpperLeft = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CornerColorUpperRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.CornerColorUpperRight = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CornerColorLowerRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.CornerColorLowerRight = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CornerColorLowerLeft(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LUIGradient lUIGradient = (LUIGradient)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lUIGradient.CornerColorLowerLeft = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Angle(IntPtr L)
	{
		try
		{
			((LUIGradient)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Angle = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LinearGradient(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LUIGradient)objectTranslator.FastGetCSObj(L, 1)).LinearGradient = (Gradient)objectTranslator.GetObject(L, 2, typeof(Gradient));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
