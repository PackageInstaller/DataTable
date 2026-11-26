using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SceneUICuterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SceneUICuter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 5, 5);
		Utils.RegisterFunc(L, -3, "OnDestroy", _m_OnDestroy);
		Utils.RegisterFunc(L, -3, "StartSceneCutIn", _m_StartSceneCutIn);
		Utils.RegisterFunc(L, -3, "StartSceneCutOutAndCapture", _m_StartSceneCutOutAndCapture);
		Utils.RegisterFunc(L, -3, "StartSceneCutOut", _m_StartSceneCutOut);
		Utils.RegisterFunc(L, -3, "ContinueSceneCut", _m_ContinueSceneCut);
		Utils.RegisterFunc(L, -3, "RenderScreenTexture", _m_RenderScreenTexture);
		Utils.RegisterFunc(L, -2, "cutInMaterial", _g_get_cutInMaterial);
		Utils.RegisterFunc(L, -2, "cutOutMaterial", _g_get_cutOutMaterial);
		Utils.RegisterFunc(L, -2, "phaseTime1", _g_get_phaseTime1);
		Utils.RegisterFunc(L, -2, "phaseTime2", _g_get_phaseTime2);
		Utils.RegisterFunc(L, -2, "m_currentImg", _g_get_m_currentImg);
		Utils.RegisterFunc(L, -1, "cutInMaterial", _s_set_cutInMaterial);
		Utils.RegisterFunc(L, -1, "cutOutMaterial", _s_set_cutOutMaterial);
		Utils.RegisterFunc(L, -1, "phaseTime1", _s_set_phaseTime1);
		Utils.RegisterFunc(L, -1, "phaseTime2", _s_set_phaseTime2);
		Utils.RegisterFunc(L, -1, "m_currentImg", _s_set_m_currentImg);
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
				SceneUICuter o = new SceneUICuter();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to SceneUICuter constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDestroy(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartSceneCutIn(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartSceneCutIn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartSceneCutOutAndCapture(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartSceneCutOutAndCapture();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartSceneCutOut(IntPtr L)
	{
		try
		{
			SceneUICuter sceneUICuter = (SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float time = (float)LuaRef.lua_tonumber(L, 2);
				sceneUICuter.StartSceneCutOut(time);
				return 0;
			}
			if (num == 1)
			{
				sceneUICuter.StartSceneCutOut();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to SceneUICuter.StartSceneCutOut!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContinueSceneCut(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContinueSceneCut();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RenderScreenTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D o = ((SceneUICuter)objectTranslator.FastGetCSObj(L, 1)).RenderScreenTexture();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cutInMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SceneUICuter sceneUICuter = (SceneUICuter)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sceneUICuter.cutInMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cutOutMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SceneUICuter sceneUICuter = (SceneUICuter)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sceneUICuter.cutOutMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_phaseTime1(IntPtr L)
	{
		try
		{
			SceneUICuter sceneUICuter = (SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, sceneUICuter.phaseTime1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_phaseTime2(IntPtr L)
	{
		try
		{
			SceneUICuter sceneUICuter = (SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, sceneUICuter.phaseTime2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_currentImg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SceneUICuter sceneUICuter = (SceneUICuter)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sceneUICuter.m_currentImg);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cutInMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SceneUICuter)objectTranslator.FastGetCSObj(L, 1)).cutInMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cutOutMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SceneUICuter)objectTranslator.FastGetCSObj(L, 1)).cutOutMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_phaseTime1(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).phaseTime1 = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_phaseTime2(IntPtr L)
	{
		try
		{
			((SceneUICuter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).phaseTime2 = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_currentImg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SceneUICuter)objectTranslator.FastGetCSObj(L, 1)).m_currentImg = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
