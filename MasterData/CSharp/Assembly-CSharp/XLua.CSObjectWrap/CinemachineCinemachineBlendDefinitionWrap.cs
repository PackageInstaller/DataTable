using System;
using Cinemachine;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CinemachineCinemachineBlendDefinitionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CinemachineBlendDefinition);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 5, 3);
		Utils.RegisterFunc(L, -2, "BlendTime", _g_get_BlendTime);
		Utils.RegisterFunc(L, -2, "BlendCurve", _g_get_BlendCurve);
		Utils.RegisterFunc(L, -2, "m_Style", _g_get_m_Style);
		Utils.RegisterFunc(L, -2, "m_Time", _g_get_m_Time);
		Utils.RegisterFunc(L, -2, "m_CustomCurve", _g_get_m_CustomCurve);
		Utils.RegisterFunc(L, -1, "m_Style", _s_set_m_Style);
		Utils.RegisterFunc(L, -1, "m_Time", _s_set_m_Time);
		Utils.RegisterFunc(L, -1, "m_CustomCurve", _s_set_m_CustomCurve);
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
			if (LuaRef.lua_gettop(L) == 3 && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out CinemachineBlendDefinition.Style v);
				float time = (float)LuaRef.lua_tonumber(L, 3);
				CinemachineBlendDefinition cinemachineBlendDefinition = new CinemachineBlendDefinition(v, time);
				objectTranslator.Push(L, cinemachineBlendDefinition);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(CinemachineBlendDefinition));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Cinemachine.CinemachineBlendDefinition constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlendTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out CinemachineBlendDefinition v);
			LuaRef.lua_pushnumber(L, v.BlendTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlendCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			objectTranslator.Push(L, v.BlendCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			objectTranslator.Push(L, v.m_Style);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Time(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out CinemachineBlendDefinition v);
			LuaRef.lua_pushnumber(L, v.m_Time);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_CustomCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			objectTranslator.Push(L, v.m_CustomCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			objectTranslator.Get(L, 2, out CinemachineBlendDefinition.Style v2);
			v.m_Style = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Time(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			v.m_Time = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_CustomCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out CinemachineBlendDefinition v);
			v.m_CustomCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
