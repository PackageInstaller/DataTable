using System;
using Lens.Gameplay.Story;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayStoryFreedomDialogManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FreedomDialogManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "OnGameReconnected", _m_OnGameReconnected);
		Utils.RegisterFunc(L, -3, "IsPlayFreedom", _m_IsPlayFreedom);
		Utils.RegisterFunc(L, -3, "IsPlayStoryFreedom", _m_IsPlayStoryFreedom);
		Utils.RegisterFunc(L, -3, "PlayFreedomDialog", _m_PlayFreedomDialog);
		Utils.RegisterFunc(L, -3, "CheckFreedomDialogIsNew", _m_CheckFreedomDialogIsNew);
		Utils.RegisterFunc(L, -3, "TryPlayFreedomDialogStory", _m_TryPlayFreedomDialogStory);
		Utils.RegisterFunc(L, -3, "StopFreedomDialog", _m_StopFreedomDialog);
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
				FreedomDialogManager o = new FreedomDialogManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.FreedomDialogManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGameReconnected(IntPtr L)
	{
		try
		{
			((FreedomDialogManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGameReconnected();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPlayFreedom(IntPtr L)
	{
		try
		{
			bool value = ((FreedomDialogManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlayFreedom();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPlayStoryFreedom(IntPtr L)
	{
		try
		{
			bool value = ((FreedomDialogManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlayStoryFreedom();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayFreedomDialog(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FreedomDialogManager freedomDialogManager = (FreedomDialogManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IExternalCallbackParam>(L, 3))
			{
				int freedomDialogConfigId = LuaRef.xlua_tointeger(L, 2);
				IExternalCallbackParam externalCbParam = (IExternalCallbackParam)objectTranslator.GetObject(L, 3, typeof(IExternalCallbackParam));
				bool value = freedomDialogManager.PlayFreedomDialog(freedomDialogConfigId, externalCbParam);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int freedomDialogConfigId2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = freedomDialogManager.PlayFreedomDialog(freedomDialogConfigId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.FreedomDialogManager.PlayFreedomDialog!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFreedomDialogIsNew(IntPtr L)
	{
		try
		{
			FreedomDialogManager freedomDialogManager = (FreedomDialogManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int freedomDialogConfigId = LuaRef.xlua_tointeger(L, 2);
			bool value = freedomDialogManager.CheckFreedomDialogIsNew(freedomDialogConfigId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryPlayFreedomDialogStory(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FreedomDialogManager freedomDialogManager = (FreedomDialogManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 6))
			{
				int storyId = LuaRef.xlua_tointeger(L, 2);
				int storyType = LuaRef.xlua_tointeger(L, 3);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 4);
				Action<StoryReturnParam> sectionBeginCb = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				Action<StoryReturnParam> sectionEndCb = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 6);
				bool value = freedomDialogManager.TryPlayFreedomDialogStory(storyId, storyType, storyRealEndCallback, sectionBeginCb, sectionEndCb);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 4) && objectTranslator.Assignable<Action<StoryReturnParam>>(L, 5))
			{
				int storyId2 = LuaRef.xlua_tointeger(L, 2);
				int storyType2 = LuaRef.xlua_tointeger(L, 3);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback2 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 4);
				Action<StoryReturnParam> sectionBeginCb2 = objectTranslator.GetDelegate<Action<StoryReturnParam>>(L, 5);
				bool value2 = freedomDialogManager.TryPlayFreedomDialogStory(storyId2, storyType2, storyRealEndCallback2, sectionBeginCb2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool, StoryRealEndCallbackParam>>(L, 4))
			{
				int storyId3 = LuaRef.xlua_tointeger(L, 2);
				int storyType3 = LuaRef.xlua_tointeger(L, 3);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback3 = objectTranslator.GetDelegate<Action<bool, StoryRealEndCallbackParam>>(L, 4);
				bool value3 = freedomDialogManager.TryPlayFreedomDialogStory(storyId3, storyType3, storyRealEndCallback3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int storyId4 = LuaRef.xlua_tointeger(L, 2);
				int storyType4 = LuaRef.xlua_tointeger(L, 3);
				bool value4 = freedomDialogManager.TryPlayFreedomDialogStory(storyId4, storyType4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.FreedomDialogManager.TryPlayFreedomDialogStory!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFreedomDialog(IntPtr L)
	{
		try
		{
			FreedomDialogManager freedomDialogManager = (FreedomDialogManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				bool value2 = freedomDialogManager.StopFreedomDialog();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int freedomDialogueConfigId = LuaRef.xlua_tointeger(L, 2);
					bool value = freedomDialogManager.StopFreedomDialog(freedomDialogueConfigId);
					LuaRef.lua_pushboolean(L, value);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Story.FreedomDialogManager.StopFreedomDialog!");
	}
}
