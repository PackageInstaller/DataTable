using System;
using AK.Wwise;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AKWwiseAudioSourceWrapWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AudioSourceWrap);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 11, 0);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -3, "IsValid", _m_IsValid);
		Utils.RegisterFunc(L, -3, "InitData", _m_InitData);
		Utils.RegisterFunc(L, -3, "ManualFree", _m_ManualFree);
		Utils.RegisterFunc(L, -3, "ChangeLanguage", _m_ChangeLanguage);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "StopByEventName", _m_StopByEventName);
		Utils.RegisterFunc(L, -3, "SetStopTransitionDuration", _m_SetStopTransitionDuration);
		Utils.RegisterFunc(L, -3, "SetAudioGameObject", _m_SetAudioGameObject);
		Utils.RegisterFunc(L, -3, "SetPositionTransform", _m_SetPositionTransform);
		Utils.RegisterFunc(L, -3, "SetEndCallBack", _m_SetEndCallBack);
		Utils.RegisterFunc(L, -3, "SetAutoRelease", _m_SetAutoRelease);
		Utils.RegisterFunc(L, -3, "UpdateSourceWorldPositionOnce", _m_UpdateSourceWorldPositionOnce);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "ToFree", _m_ToFree);
		Utils.RegisterFunc(L, -3, "SetPostFlag", _m_SetPostFlag);
		Utils.RegisterFunc(L, -3, "SetOutSideCallback", _m_SetOutSideCallback);
		Utils.RegisterFunc(L, -3, "SeekOnEvent", _m_SeekOnEvent);
		Utils.RegisterFunc(L, -3, "SetSeekStatus", _m_SetSeekStatus);
		Utils.RegisterFunc(L, -3, "IsPostedEvent", _m_IsPostedEvent);
		Utils.RegisterFunc(L, -3, "IsSeek", _m_IsSeek);
		Utils.RegisterFunc(L, -3, "SetMultiplePositions", _m_SetMultiplePositions);
		Utils.RegisterFunc(L, -3, "SetPositionUpdateFrame", _m_SetPositionUpdateFrame);
		Utils.RegisterFunc(L, -3, "SetObstructData", _m_SetObstructData);
		Utils.RegisterFunc(L, -3, "SetAkGameObj3rdPersonCam", _m_SetAkGameObj3rdPersonCam);
		Utils.RegisterFunc(L, -2, "Version", _g_get_Version);
		Utils.RegisterFunc(L, -2, "GameObjectID", _g_get_GameObjectID);
		Utils.RegisterFunc(L, -2, "EntityVersion", _g_get_EntityVersion);
		Utils.RegisterFunc(L, -2, "MaxAttenuationDistance", _g_get_MaxAttenuationDistance);
		Utils.RegisterFunc(L, -2, "EventIsEnd", _g_get_EventIsEnd);
		Utils.RegisterFunc(L, -2, "IsAutoRelease", _g_get_IsAutoRelease);
		Utils.RegisterFunc(L, -2, "EventEndTime", _g_get_EventEndTime);
		Utils.RegisterFunc(L, -2, "IsManualRelease", _g_get_IsManualRelease);
		Utils.RegisterFunc(L, -2, "SourceEntity", _g_get_SourceEntity);
		Utils.RegisterFunc(L, -2, "PlayLanguage", _g_get_PlayLanguage);
		Utils.RegisterFunc(L, -2, "IsLoop", _g_get_IsLoop);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<AudioSourceEntity>(L, 2))
			{
				AudioSourceEntity sourceEntity = (AudioSourceEntity)objectTranslator.GetObject(L, 2, typeof(AudioSourceEntity));
				AudioSourceWrap audioSourceWrap = new AudioSourceWrap(sourceEntity);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(AudioSourceWrap));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioSourceWrap constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AudioSourceWrap>(L, 2))
			{
				objectTranslator.Get(L, 2, out AudioSourceWrap v2);
				bool value = v.Equals(v2);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				bool value2 = v.Equals(obj);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.Update(L, 1, v);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioSourceWrap.Equals!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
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
	private static int _m_IsValid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			bool value = v.IsValid();
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			int index = LuaRef.xlua_tointeger(L, 2);
			AudioCollectionRuntime audioCollection = (AudioCollectionRuntime)objectTranslator.GetObject(L, 3, typeof(AudioCollectionRuntime));
			v.InitData(index, audioCollection);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualFree(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			v.ManualFree();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			objectTranslator.Get(L, 2, out WwiseLanguage v2);
			v.ChangeLanguage(v2);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool loadAsync = LuaRef.lua_toboolean(L, 2);
				v.Play(loadAsync);
				objectTranslator.Update(L, 1, v);
				return 0;
			}
			if (num == 1)
			{
				v.Play();
				objectTranslator.Update(L, 1, v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioSourceWrap.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			v.Stop();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopByEventName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			v.StopByEventName();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStopTransitionDuration(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			int stopTransitionDuration = LuaRef.xlua_tointeger(L, 2);
			v.SetStopTransitionDuration(stopTransitionDuration);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAudioGameObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			GameObject audioGameObject = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			v.SetAudioGameObject(audioGameObject);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPositionTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			Transform positionTransform = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			v.SetPositionTransform(positionTransform);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEndCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			EventCallback endCallBack = objectTranslator.GetDelegate<EventCallback>(L, 2);
			v.SetEndCallBack(endCallBack);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAutoRelease(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			bool autoRelease = LuaRef.lua_toboolean(L, 2);
			v.SetAutoRelease(autoRelease);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateSourceWorldPositionOnce(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			objectTranslator.Get(L, 4, out Vector3 val3);
			v.UpdateSourceWorldPositionOnce(val, val2, val3);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			v.Update();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToFree(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			v.ToFree();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPostFlag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			uint postFlag = LuaRef.xlua_touint(L, 2);
			v.SetPostFlag(postFlag);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOutSideCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			AkCallbackManager.EventCallback outSideCallback = objectTranslator.GetDelegate<AkCallbackManager.EventCallback>(L, 2);
			v.SetOutSideCallback(outSideCallback);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SeekOnEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			float proportionalTime = (float)LuaRef.lua_tonumber(L, 2);
			v.SeekOnEvent(proportionalTime);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSeekStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			bool seekStatus = LuaRef.lua_toboolean(L, 2);
			v.SetSeekStatus(seekStatus);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPostedEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			bool value = v.IsPostedEvent();
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSeek(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			bool value = v.IsSeek();
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMultiplePositions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			SoundMultiData[] soundDataList = (SoundMultiData[])objectTranslator.GetObject(L, 2, typeof(SoundMultiData[]));
			objectTranslator.Get(L, 3, out AkMultiPositionType v2);
			AKRESULT aKRESULT = v.SetMultiplePositions(soundDataList, v2);
			objectTranslator.Push(L, aKRESULT);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPositionUpdateFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			int positionUpdateFrame = LuaRef.xlua_tointeger(L, 2);
			v.SetPositionUpdateFrame(positionUpdateFrame);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetObstructData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			float fadeTime = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out LayerMask v2);
			float maxDistance = (float)LuaRef.lua_tonumber(L, 4);
			float refreshInterval = (float)LuaRef.lua_tonumber(L, 5);
			objectTranslator.Get(L, 6, out WwiseObstructionType v3);
			v.SetObstructData(fadeTime, v2, maxDistance, refreshInterval, v3);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAkGameObj3rdPersonCam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			AkGameObj3rdPersonCam akGameObj3rdPersonCam = (AkGameObj3rdPersonCam)objectTranslator.GetObject(L, 2, typeof(AkGameObj3rdPersonCam));
			v.SetAkGameObj3rdPersonCam(akGameObj3rdPersonCam);
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Version(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.xlua_pushinteger(L, v.Version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameObjectID(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushuint64(L, v.GameObjectID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntityVersion(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.xlua_pushinteger(L, v.EntityVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxAttenuationDistance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushnumber(L, v.MaxAttenuationDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EventIsEnd(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushboolean(L, v.EventIsEnd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAutoRelease(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushboolean(L, v.IsAutoRelease);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EventEndTime(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushnumber(L, v.EventEndTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsManualRelease(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushboolean(L, v.IsManualRelease);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SourceEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			objectTranslator.Push(L, v.SourceEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AudioSourceWrap v);
			objectTranslator.Push(L, v.PlayLanguage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsLoop(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			LuaRef.lua_pushboolean(L, v.IsLoop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
