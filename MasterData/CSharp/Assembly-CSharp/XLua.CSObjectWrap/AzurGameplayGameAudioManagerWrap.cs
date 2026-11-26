using System;
using AK.Wwise;
using Azur.Gameplay;
using Lens.Framework.Core;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayGameAudioManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameAudioManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 21, 1, 0);
		Utils.RegisterFunc(L, -4, "IsErrorEvent", _m_IsErrorEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayBgm", _m_PlayBgm_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopBgm", _m_StopBgm_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBgmVolume", _m_SetBgmVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBgmLength", _m_GetBgmLength_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlaySound", _m_PlaySound_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayVoiceSound", _m_PlayVoiceSound_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopSound", _m_StopSound_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSoundLength", _m_GetSoundLength_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlaySESound", _m_PlaySESound_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPlayerState", _m_SetPlayerState_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerState", _m_GetPlayerState_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePlayerState", _m_RemovePlayerState_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCategoryVolume", _m_GetCategoryVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCategoryVolume", _m_SetCategoryVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "PauseCategory", _m_PauseCategory_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCategoryPaused", _m_IsCategoryPaused_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCategoryVolumeBgm", _m_SetCategoryVolumeBgm_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCategoryVolumeSound", _m_SetCategoryVolumeSound_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCategoryVolumeVoice", _m_SetCategoryVolumeVoice_xlua_st_);
		Utils.RegisterFunc(L, -2, "curBgmEventName", _g_get_curBgmEventName);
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
				GameAudioManager o = new GameAudioManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameAudioManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameAudioManager gameAudioManager = (GameAudioManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<GameAudioManager>.Options>(L, 2))
			{
				Singleton<GameAudioManager>.Options options = (Singleton<GameAudioManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<GameAudioManager>.Options));
				gameAudioManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				gameAudioManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameAudioManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((GameAudioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsErrorEvent_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameAudioManager.IsErrorEvent(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayBgm_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				string eventName = Lua.lua_tostring(L, 1);
				long fadeTime = LuaRef.lua_toint64(L, 2);
				GameAudioManager.PlayBgm(eventName, fadeTime);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				GameAudioManager.PlayBgm(Lua.lua_tostring(L, 1), 0L);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameAudioManager.PlayBgm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopBgm_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.StopBgm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBgmVolume_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.SetBgmVolume(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBgmLength_xlua_st_(IntPtr L)
	{
		try
		{
			long bgmLength = GameAudioManager.GetBgmLength(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushint64(L, bgmLength);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySound_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string eventName = Lua.lua_tostring(L, 1);
				GameObject target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallback = objectTranslator.GetDelegate<EventCallback>(L, 3);
				bool loadAsync = LuaRef.lua_toboolean(L, 4);
				bool autoRelease = LuaRef.lua_toboolean(L, 5);
				AudioSourceWrap audioSourceWrap = GameAudioManager.PlaySound(eventName, target, endCallback, loadAsync, autoRelease);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string eventName2 = Lua.lua_tostring(L, 1);
				GameObject target2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallback2 = objectTranslator.GetDelegate<EventCallback>(L, 3);
				bool loadAsync2 = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap2 = GameAudioManager.PlaySound(eventName2, target2, endCallback2, loadAsync2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3))
			{
				string eventName3 = Lua.lua_tostring(L, 1);
				GameObject target3 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallback3 = objectTranslator.GetDelegate<EventCallback>(L, 3);
				AudioSourceWrap audioSourceWrap3 = GameAudioManager.PlaySound(eventName3, target3, endCallback3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				string eventName4 = Lua.lua_tostring(L, 1);
				GameObject target4 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				AudioSourceWrap audioSourceWrap4 = GameAudioManager.PlaySound(eventName4, target4);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap5 = GameAudioManager.PlaySound(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameAudioManager.PlaySound!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayVoiceSound_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string eventName = Lua.lua_tostring(L, 1);
				GameObject target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				bool loop = LuaRef.lua_toboolean(L, 3);
				bool autoRelease = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap = GameAudioManager.PlayVoiceSound(eventName, target, loop, autoRelease);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string eventName2 = Lua.lua_tostring(L, 1);
				GameObject target2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				bool loop2 = LuaRef.lua_toboolean(L, 3);
				AudioSourceWrap audioSourceWrap2 = GameAudioManager.PlayVoiceSound(eventName2, target2, loop2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				string eventName3 = Lua.lua_tostring(L, 1);
				GameObject target3 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				AudioSourceWrap audioSourceWrap3 = GameAudioManager.PlayVoiceSound(eventName3, target3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap4 = GameAudioManager.PlayVoiceSound(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameAudioManager.PlayVoiceSound!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopSound_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			GameAudioManager.StopSound(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSoundLength_xlua_st_(IntPtr L)
	{
		try
		{
			float soundLength = GameAudioManager.GetSoundLength(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushnumber(L, soundLength);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySESound_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.PlaySESound(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string state = Lua.lua_tostring(L, 1);
			object token = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = GameAudioManager.SetPlayerState(state, token);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AudioState playerState = GameAudioManager.GetPlayerState();
			objectTranslator.Push(L, playerState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayerState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string state = Lua.lua_tostring(L, 1);
			object token = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = GameAudioManager.RemovePlayerState(state, token);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCategoryVolume_xlua_st_(IntPtr L)
	{
		try
		{
			long categoryVolume = GameAudioManager.GetCategoryVolume(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushint64(L, categoryVolume);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCategoryVolume_xlua_st_(IntPtr L)
	{
		try
		{
			string categoryName = Lua.lua_tostring(L, 1);
			long volume = LuaRef.lua_toint64(L, 2);
			GameAudioManager.SetCategoryVolume(categoryName, volume);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PauseCategory_xlua_st_(IntPtr L)
	{
		try
		{
			string categoryName = Lua.lua_tostring(L, 1);
			bool isPause = LuaRef.lua_toboolean(L, 2);
			GameAudioManager.PauseCategory(categoryName, isPause);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCategoryPaused_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameAudioManager.IsCategoryPaused(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCategoryVolumeBgm_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.SetCategoryVolumeBgm(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCategoryVolumeSound_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.SetCategoryVolumeSound(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCategoryVolumeVoice_xlua_st_(IntPtr L)
	{
		try
		{
			GameAudioManager.SetCategoryVolumeVoice(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curBgmEventName(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, GameAudioManager.curBgmEventName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
