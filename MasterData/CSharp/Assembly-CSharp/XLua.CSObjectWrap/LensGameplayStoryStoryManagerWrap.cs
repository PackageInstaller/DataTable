using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Story;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayStoryStoryManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(StoryManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 14, 1);
		Utils.RegisterFunc(L, -3, "OptionControlEntityState", _m_OptionControlEntityState);
		Utils.RegisterFunc(L, -3, "AddStoryStateChangedCb", _m_AddStoryStateChangedCb);
		Utils.RegisterFunc(L, -3, "RemoveStoryStateChangedCb", _m_RemoveStoryStateChangedCb);
		Utils.RegisterFunc(L, -3, "DoStoryStateChanged", _m_DoStoryStateChanged);
		Utils.RegisterFunc(L, -3, "OnStoryRealEnd", _m_OnStoryRealEnd);
		Utils.RegisterFunc(L, -3, "PlayStory", _m_PlayStory);
		Utils.RegisterFunc(L, -3, "ShowSubtitle", _m_ShowSubtitle);
		Utils.RegisterFunc(L, -3, "HideSubtitle", _m_HideSubtitle);
		Utils.RegisterFunc(L, -3, "SetSkipTag", _m_SetSkipTag);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "CanSkipStory", _m_CanSkipStory);
		Utils.RegisterFunc(L, -3, "SkipStory", _m_SkipStory);
		Utils.RegisterFunc(L, -3, "PlayNextDialog", _m_PlayNextDialog);
		Utils.RegisterFunc(L, -3, "IsWaitToNextFragment", _m_IsWaitToNextFragment);
		Utils.RegisterFunc(L, -3, "GetPlayFragCnt", _m_GetPlayFragCnt);
		Utils.RegisterFunc(L, -3, "IsStoryCanPlay", _m_IsStoryCanPlay);
		Utils.RegisterFunc(L, -3, "IsAutoPlay", _m_IsAutoPlay);
		Utils.RegisterFunc(L, -3, "SetAutoPlay", _m_SetAutoPlay);
		Utils.RegisterFunc(L, -3, "SetBoradClickEnabled", _m_SetBoradClickEnabled);
		Utils.RegisterFunc(L, -3, "GetBoradClickEnabled", _m_GetBoradClickEnabled);
		Utils.RegisterFunc(L, -3, "GetCurrentStoryPlaySpeed", _m_GetCurrentStoryPlaySpeed);
		Utils.RegisterFunc(L, -3, "TryRedirectSkipAction", _m_TryRedirectSkipAction);
		Utils.RegisterFunc(L, -3, "PreloadStory", _m_PreloadStory);
		Utils.RegisterFunc(L, -3, "ClearPreloadStory", _m_ClearPreloadStory);
		Utils.RegisterFunc(L, -3, "CreatePlayerUnitAdapter", _m_CreatePlayerUnitAdapter);
		Utils.RegisterFunc(L, -3, "DisposePlayerUnitAdapter", _m_DisposePlayerUnitAdapter);
		Utils.RegisterFunc(L, -3, "SwitchCamera", _m_SwitchCamera);
		Utils.RegisterFunc(L, -2, "StoryRoot", _g_get_StoryRoot);
		Utils.RegisterFunc(L, -2, "StoryCameraRoot", _g_get_StoryCameraRoot);
		Utils.RegisterFunc(L, -2, "Section", _g_get_Section);
		Utils.RegisterFunc(L, -2, "IsNpcDialog", _g_get_IsNpcDialog);
		Utils.RegisterFunc(L, -2, "storyId", _g_get_storyId);
		Utils.RegisterFunc(L, -2, "storyType", _g_get_storyType);
		Utils.RegisterFunc(L, -2, "controller", _g_get_controller);
		Utils.RegisterFunc(L, -2, "PlayerName", _g_get_PlayerName);
		Utils.RegisterFunc(L, -2, "IsMale", _g_get_IsMale);
		Utils.RegisterFunc(L, -2, "CurrentState", _g_get_CurrentState);
		Utils.RegisterFunc(L, -2, "IsPlaying", _g_get_IsPlaying);
		Utils.RegisterFunc(L, -2, "unitAdapter", _g_get_unitAdapter);
		Utils.RegisterFunc(L, -2, "pageCommon", _g_get_pageCommon);
		Utils.RegisterFunc(L, -2, "StoryCamera", _g_get_StoryCamera);
		Utils.RegisterFunc(L, -1, "StoryCamera", _s_set_StoryCamera);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 2, 2);
		Utils.RegisterFunc(L, -4, "GetIsPlaying", _m_GetIsPlaying_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPageStory", _m_GetPageStory_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryCloseUIWindow", _m_StoryCloseUIWindow_xlua_st_);
		Utils.RegisterFunc(L, -2, "IsDebugForceCanSkip", _g_get_IsDebugForceCanSkip);
		Utils.RegisterFunc(L, -2, "IsEditingMode", _g_get_IsEditingMode);
		Utils.RegisterFunc(L, -1, "IsDebugForceCanSkip", _s_set_IsDebugForceCanSkip);
		Utils.RegisterFunc(L, -1, "IsEditingMode", _s_set_IsEditingMode);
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
				StoryManager o = new StoryManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.StoryManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OptionControlEntityState(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OptionControlEntityState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddStoryStateChangedCb(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			Action<EStoryState> callback = objectTranslator.GetDelegate<Action<EStoryState>>(L, 2);
			storyManager.AddStoryStateChangedCb(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveStoryStateChangedCb(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			Action<EStoryState> callback = objectTranslator.GetDelegate<Action<EStoryState>>(L, 2);
			storyManager.RemoveStoryStateChangedCb(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoStoryStateChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EStoryState v);
			storyManager.DoStoryStateChanged(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnStoryRealEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			StoryController controller = (StoryController)objectTranslator.GetObject(L, 2, typeof(StoryController));
			storyManager.OnStoryRealEnd(controller);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayStory(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 9 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 6) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 7) && objectTranslator.Assignable<StoryCallPlayParam>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				int storyId = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous = LuaRef.lua_toboolean(L, 4);
				Action<StoryReturnParam> loadCompleteCb = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				Action<StoryReturnParam> sectionBeginCb = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 6);
				Action<StoryReturnParam> sectionEndCb = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 7);
				StoryCallPlayParam param = (StoryCallPlayParam)objectTranslator.GetObject(L, 8, typeof(StoryCallPlayParam));
				bool ignoreCheckRepeat = LuaRef.lua_toboolean(L, 9);
				storyManager.PlayStory(storyId, storyRealEndCallback, isContinuous, loadCompleteCb, sectionBeginCb, sectionEndCb, param, ignoreCheckRepeat);
				return 0;
			}
			if (num == 8 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 6) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 7) && objectTranslator.Assignable<StoryCallPlayParam>(L, 8))
			{
				int storyId2 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback2 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous2 = LuaRef.lua_toboolean(L, 4);
				Action<StoryReturnParam> loadCompleteCb2 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				Action<StoryReturnParam> sectionBeginCb2 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 6);
				Action<StoryReturnParam> sectionEndCb2 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 7);
				StoryCallPlayParam param2 = (StoryCallPlayParam)objectTranslator.GetObject(L, 8, typeof(StoryCallPlayParam));
				storyManager.PlayStory(storyId2, storyRealEndCallback2, isContinuous2, loadCompleteCb2, sectionBeginCb2, sectionEndCb2, param2);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 6) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 7))
			{
				int storyId3 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback3 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous3 = LuaRef.lua_toboolean(L, 4);
				Action<StoryReturnParam> loadCompleteCb3 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				Action<StoryReturnParam> sectionBeginCb3 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 6);
				Action<StoryReturnParam> sectionEndCb3 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 7);
				storyManager.PlayStory(storyId3, storyRealEndCallback3, isContinuous3, loadCompleteCb3, sectionBeginCb3, sectionEndCb3);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 6))
			{
				int storyId4 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback4 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous4 = LuaRef.lua_toboolean(L, 4);
				Action<StoryReturnParam> loadCompleteCb4 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				Action<StoryReturnParam> sectionBeginCb4 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 6);
				storyManager.PlayStory(storyId4, storyRealEndCallback4, isContinuous4, loadCompleteCb4, sectionBeginCb4);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5))
			{
				int storyId5 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback5 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous5 = LuaRef.lua_toboolean(L, 4);
				Action<StoryReturnParam> loadCompleteCb5 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				storyManager.PlayStory(storyId5, storyRealEndCallback5, isContinuous5, loadCompleteCb5);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int storyId6 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback6 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				bool isContinuous6 = LuaRef.lua_toboolean(L, 4);
				storyManager.PlayStory(storyId6, storyRealEndCallback6, isContinuous6);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 3))
			{
				int storyId7 = LuaRef.xlua_tointeger(L, 2);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback7 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 3);
				storyManager.PlayStory(storyId7, storyRealEndCallback7);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int storyId8 = LuaRef.xlua_tointeger(L, 2);
				storyManager.PlayStory(storyId8);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.StoryManager.PlayStory!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowSubtitle(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			storyManager.ShowSubtitle(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideSubtitle(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HideSubtitle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkipTag(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSkipTag();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSkipStory(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanSkipStory();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SkipStory(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkipStory();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayNextDialog(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayNextDialog();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWaitToNextFragment(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWaitToNextFragment();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayFragCnt(IntPtr L)
	{
		try
		{
			int playFragCnt = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPlayFragCnt();
			LuaRef.xlua_pushinteger(L, playFragCnt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsStoryCanPlay(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int storyId = LuaRef.xlua_tointeger(L, 2);
			bool value = storyManager.IsStoryCanPlay(storyId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAutoPlay(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAutoPlay();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAutoPlay(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool autoPlay = LuaRef.lua_toboolean(L, 2);
			storyManager.SetAutoPlay(autoPlay);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBoradClickEnabled(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool boradClickEnabled = LuaRef.lua_toboolean(L, 2);
			storyManager.SetBoradClickEnabled(boradClickEnabled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBoradClickEnabled(IntPtr L)
	{
		try
		{
			bool boradClickEnabled = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBoradClickEnabled();
			LuaRef.lua_pushboolean(L, boradClickEnabled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentStoryPlaySpeed(IntPtr L)
	{
		try
		{
			float currentStoryPlaySpeed = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentStoryPlaySpeed();
			LuaRef.lua_pushnumber(L, currentStoryPlaySpeed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRedirectSkipAction(IntPtr L)
	{
		try
		{
			bool value = ((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryRedirectSkipAction();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsPlaying_xlua_st_(IntPtr L)
	{
		try
		{
			bool isPlaying = StoryManager.GetIsPlaying();
			LuaRef.lua_pushboolean(L, isPlaying);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadStory(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> storyList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
			storyManager.PreloadStory(storyList, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPreloadStory(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearPreloadStory();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayerUnitAdapter(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreatePlayerUnitAdapter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposePlayerUnitAdapter(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposePlayerUnitAdapter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageStory_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PageStory pageStory = StoryManager.GetPageStory();
			objectTranslator.Push(L, pageStory);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryCloseUIWindow_xlua_st_(IntPtr L)
	{
		try
		{
			StoryManager.StoryCloseUIWindow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchCamera(IntPtr L)
	{
		try
		{
			((StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SwitchCamera();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsDebugForceCanSkip(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, StoryManager.IsDebugForceCanSkip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StoryRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.StoryRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StoryCameraRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.StoryCameraRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Section(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.Section);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsNpcDialog(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, storyManager.IsNpcDialog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_storyId(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, storyManager.storyId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_storyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.storyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controller(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.controller);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayerName(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, storyManager.PlayerName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsMale(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, storyManager.IsMale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.CurrentState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPlaying(IntPtr L)
	{
		try
		{
			StoryManager storyManager = (StoryManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, storyManager.IsPlaying);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.unitAdapter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pageCommon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.pageCommon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEditingMode(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, StoryManager.IsEditingMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StoryCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryManager storyManager = (StoryManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, storyManager.StoryCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsDebugForceCanSkip(IntPtr L)
	{
		try
		{
			StoryManager.IsDebugForceCanSkip = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsEditingMode(IntPtr L)
	{
		try
		{
			StoryManager.IsEditingMode = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_StoryCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((StoryManager)objectTranslator.FastGetCSObj(L, 1)).StoryCamera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
