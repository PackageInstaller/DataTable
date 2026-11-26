using System;
using System.Collections.Generic;
using Gameplay.Tools.TimelineSplitTool.Pet;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayToolsTimelineSplitToolPetTimelinePetStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelinePetState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 3, 3);
		Utils.RegisterFunc(L, -3, "SetDirectorBinding", _m_SetDirectorBinding);
		Utils.RegisterFunc(L, -3, "OnSetCamera", _m_OnSetCamera);
		Utils.RegisterFunc(L, -2, "onSubDirectorStart", _g_get_onSubDirectorStart);
		Utils.RegisterFunc(L, -2, "petActorInfo", _g_get_petActorInfo);
		Utils.RegisterFunc(L, -2, "loopTime", _g_get_loopTime);
		Utils.RegisterFunc(L, -1, "onSubDirectorStart", _s_set_onSubDirectorStart);
		Utils.RegisterFunc(L, -1, "petActorInfo", _s_set_petActorInfo);
		Utils.RegisterFunc(L, -1, "loopTime", _s_set_loopTime);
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
				TimelinePetState o = new TimelinePetState();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.Pet.TimelinePetState constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirectorBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelinePetState timelinePetState = (TimelinePetState)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			GameObject bindGO = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
			timelinePetState.SetDirectorBinding(path, bindGO);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelinePetState timelinePetState = (TimelinePetState)objectTranslator.FastGetCSObj(L, 1);
			Camera camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			timelinePetState.OnSetCamera(camera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onSubDirectorStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelinePetState timelinePetState = (TimelinePetState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelinePetState.onSubDirectorStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petActorInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelinePetState timelinePetState = (TimelinePetState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, timelinePetState.petActorInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loopTime(IntPtr L)
	{
		try
		{
			TimelinePetState timelinePetState = (TimelinePetState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, timelinePetState.loopTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onSubDirectorStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelinePetState)objectTranslator.FastGetCSObj(L, 1)).onSubDirectorStart = objectTranslator.GetDelegate<Action<int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petActorInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TimelinePetState)objectTranslator.FastGetCSObj(L, 1)).petActorInfo = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loopTime(IntPtr L)
	{
		try
		{
			((TimelinePetState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).loopTime = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
