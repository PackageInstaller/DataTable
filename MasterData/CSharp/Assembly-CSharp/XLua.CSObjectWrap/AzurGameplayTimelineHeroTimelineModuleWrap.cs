using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Timeline;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTimelineHeroTimelineModuleWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HeroTimelineModule);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 0, 0);
		Utils.RegisterFunc(L, -3, "InitHeroTimeline", _m_InitHeroTimeline);
		Utils.RegisterFunc(L, -3, "InitScreenshotTimeline", _m_InitScreenshotTimeline);
		Utils.RegisterFunc(L, -3, "SetActorPositionAndRotation", _m_SetActorPositionAndRotation);
		Utils.RegisterFunc(L, -3, "SetActorScale", _m_SetActorScale);
		Utils.RegisterFunc(L, -3, "SetTimelineVisible", _m_SetTimelineVisible);
		Utils.RegisterFunc(L, -3, "PlayState", _m_PlayState);
		Utils.RegisterFunc(L, -3, "RestartPlayback", _m_RestartPlayback);
		Utils.RegisterFunc(L, -3, "StopPlayback", _m_StopPlayback);
		Utils.RegisterFunc(L, -3, "IsTimelineLoading", _m_IsTimelineLoading);
		Utils.RegisterFunc(L, -3, "IsTimelineReady", _m_IsTimelineReady);
		Utils.RegisterFunc(L, -3, "Release", _m_Release);
		Utils.RegisterFunc(L, -3, "GetCurrentHeroActor", _m_GetCurrentHeroActor);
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
				HeroTimelineModule o = new HeroTimelineModule();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Timeline.HeroTimelineModule constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitHeroTimeline(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroTimelineModule heroTimelineModule = (HeroTimelineModule)objectTranslator.FastGetCSObj(L, 1);
			string timelinePath = Lua.lua_tostring(L, 2);
			string scenePath = Lua.lua_tostring(L, 3);
			string initState = Lua.lua_tostring(L, 4);
			string[] excludedStateIds = (string[])objectTranslator.GetObject(L, 5, typeof(string[]));
			objectTranslator.Get(L, 6, out ActorLoadSpec v);
			int weaponSkinId = LuaRef.xlua_tointeger(L, 7);
			bool forceLoop = LuaRef.lua_toboolean(L, 8);
			Action onLoaded = objectTranslator.GetDelegate<Action>(L, 9);
			heroTimelineModule.InitHeroTimeline(timelinePath, scenePath, initState, excludedStateIds, v, weaponSkinId, forceLoop, onLoaded);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitScreenshotTimeline(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroTimelineModule heroTimelineModule = (HeroTimelineModule)objectTranslator.FastGetCSObj(L, 1);
			string timelinePath = Lua.lua_tostring(L, 2);
			int heroConfigId = LuaRef.xlua_tointeger(L, 3);
			AvatarData customAvatarData = (AvatarData)objectTranslator.GetObject(L, 4, typeof(AvatarData));
			Action onLoaded = objectTranslator.GetDelegate<Action>(L, 5);
			heroTimelineModule.InitScreenshotTimeline(timelinePath, heroConfigId, customAvatarData, onLoaded);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActorPositionAndRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroTimelineModule heroTimelineModule = (HeroTimelineModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			heroTimelineModule.SetActorPositionAndRotation(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActorScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroTimelineModule heroTimelineModule = (HeroTimelineModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			heroTimelineModule.SetActorScale(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimelineVisible(IntPtr L)
	{
		try
		{
			((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetTimelineVisible(LuaRef.lua_toboolean(L, 2));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayState(IntPtr L)
	{
		try
		{
			((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayState(Lua.lua_tostring(L, 2), LuaRef.lua_toboolean(L, 3));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RestartPlayback(IntPtr L)
	{
		try
		{
			((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RestartPlayback();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopPlayback(IntPtr L)
	{
		try
		{
			((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopPlayback();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTimelineLoading(IntPtr L)
	{
		try
		{
			bool value = ((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsTimelineLoading();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTimelineReady(IntPtr L)
	{
		try
		{
			bool value = ((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsTimelineReady();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Release(IntPtr L)
	{
		try
		{
			((HeroTimelineModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Release();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentHeroActor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject currentHeroActor = ((HeroTimelineModule)objectTranslator.FastGetCSObj(L, 1)).GetCurrentHeroActor();
			objectTranslator.Push(L, currentHeroActor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
