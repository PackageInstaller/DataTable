using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AKWwiseAudioManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AudioManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "LoadConfig", _m_LoadConfig);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 49, 2, 1);
		Utils.RegisterFunc(L, -4, "CreateInstance", _m_CreateInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyInstance", _m_DestroyInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReLoadConfig", _m_ReLoadConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAuxBusID", _m_GetAuxBusID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStateGroupID", _m_GetStateGroupID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStateNameID", _m_GetStateNameID_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGameObjectAuxSendValues", _m_SetGameObjectAuxSendValues_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSwitchState", _m_SetSwitchState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetState", _m_SetState_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSwitchIDByName", _m_GetSwitchIDByName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSwitchNameById", _m_GetSwitchNameById_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetRTPCValue", _m_SetRTPCValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddDefaultAudioListener", _m_AddDefaultAudioListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "Play", _m_Play_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayBackground", _m_PlayBackground_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopBackground", _m_StopBackground_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackToLast", _m_BackToLast_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearBackgroundHistory", _m_ClearBackgroundHistory_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSource", _m_CreateSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "FreeSource", _m_FreeSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAudioLanguage", _m_SetAudioLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentLanguage", _m_GetCurrentLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAudioLengthByPlayEventName", _m_GetAudioLengthByPlayEventName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEventInfo", _m_GetEventInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEventInfoIndex", _m_GetEventInfoIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDefaultListener", _m_GetDefaultListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartProfilerCapture", _m_StartProfilerCapture_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopProfilerCapture", _m_StopProfilerCapture_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDefaultListenerTransformation", _m_SetDefaultListenerTransformation_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetListenerAkGameObjectID", _m_GetListenerAkGameObjectID_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResetDefaultListenerTransformation", _m_ResetDefaultListenerTransformation_xlua_st_);
		Utils.RegisterFunc(L, -4, "Get3rdPersonCam", _m_Get3rdPersonCam_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllLanguages", _m_GetAllLanguages_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBankNameByEventName", _m_GetBankNameByEventName_xlua_st_);
		Utils.RegisterFunc(L, -4, "FreeAllLoopAudioEffect", _m_FreeAllLoopAudioEffect_xlua_st_);
		Utils.RegisterFunc(L, -4, "ListenerPosInterpolation", _m_ListenerPosInterpolation_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddOcclusionCheckTransform", _m_AddOcclusionCheckTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveOcclusionCheckTransform", _m_RemoveOcclusionCheckTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetOcclusionCheckTransform", _m_GetOcclusionCheckTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "StaticDispose", _m_StaticDispose_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRTPCInfos", _m_GetRTPCInfos_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllGetEventInfo", _m_GetAllGetEventInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllAuxBusNameList", _m_GetAllAuxBusNameList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllGroupNameList", _m_GetAllGroupNameList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSwitchNameList", _m_GetSwitchNameList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStateInfoByGroup", _m_GetStateInfoByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearCache", _m_ClearCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeUpdateInterval", _m_ChangeUpdateInterval_xlua_st_);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
		Utils.RegisterFunc(L, -2, "manualDispose", _g_get_manualDispose);
		Utils.RegisterFunc(L, -1, "manualDispose", _s_set_manualDispose);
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
				AudioManager o = new AudioManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<AudioManager>>(L, 1))
			{
				AudioManager o = AudioManager.CreateInstance(objectTranslator.GetDelegate<Action<AudioManager>>(L, 1));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 0)
			{
				AudioManager o2 = AudioManager.CreateInstance();
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.CreateInstance!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyInstance_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.DestroyInstance();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AudioManager audioManager = (AudioManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<AudioManager>>(L, 2))
			{
				Action<AudioManager> onInitialized = objectTranslator.GetDelegate<Action<AudioManager>>(L, 2);
				audioManager.Initialize(onInitialized);
				return 0;
			}
			if (num == 1)
			{
				audioManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UniTask uniTask = ((AudioManager)objectTranslator.FastGetCSObj(L, 1)).LoadConfig();
			objectTranslator.Push(L, uniTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((AudioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReLoadConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UniTask uniTask = AudioManager.ReLoadConfig();
			objectTranslator.Push(L, uniTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAuxBusID_xlua_st_(IntPtr L)
	{
		try
		{
			uint auxBusID = AudioManager.GetAuxBusID(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushuint(L, auxBusID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateGroupID_xlua_st_(IntPtr L)
	{
		try
		{
			uint stateGroupID = AudioManager.GetStateGroupID(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushuint(L, stateGroupID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateNameID_xlua_st_(IntPtr L)
	{
		try
		{
			uint stateNameID = AudioManager.GetStateNameID(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushuint(L, stateNameID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGameObjectAuxSendValues_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AkAuxSendArray in_aAuxSendValues = (AkAuxSendArray)objectTranslator.GetObject(L, 1, typeof(AkAuxSendArray));
			uint in_uNumSendValues = LuaRef.xlua_touint(L, 2);
			AKRESULT aKRESULT = AudioManager.SetGameObjectAuxSendValues(in_aAuxSendValues, in_uNumSendValues);
			objectTranslator.Push(L, aKRESULT);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSwitchState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)))
			{
				string switchGroup = Lua.lua_tostring(L, 1);
				string switchState = Lua.lua_tostring(L, 2);
				ulong gameObjectID = LuaRef.lua_touint64(L, 3);
				AKRESULT aKRESULT = AudioManager.SetSwitchState(switchGroup, switchState, gameObjectID);
				objectTranslator.Push(L, aKRESULT);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				string switchGroup2 = Lua.lua_tostring(L, 1);
				string switchState2 = Lua.lua_tostring(L, 2);
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				AKRESULT aKRESULT2 = AudioManager.SetSwitchState(switchGroup2, switchState2, gameObject);
				objectTranslator.Push(L, aKRESULT2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.SetSwitchState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint groupID = LuaRef.xlua_touint(L, 1);
				uint stateNameID = LuaRef.xlua_touint(L, 2);
				AKRESULT aKRESULT = AudioManager.SetState(groupID, stateNameID);
				objectTranslator.Push(L, aKRESULT);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string groupName = Lua.lua_tostring(L, 1);
				string stateName = Lua.lua_tostring(L, 2);
				AKRESULT aKRESULT2 = AudioManager.SetState(groupName, stateName);
				objectTranslator.Push(L, aKRESULT2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.SetState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSwitchIDByName_xlua_st_(IntPtr L)
	{
		try
		{
			uint switchIDByName = AudioManager.GetSwitchIDByName(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushuint(L, switchIDByName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSwitchNameById_xlua_st_(IntPtr L)
	{
		try
		{
			string switchNameById = AudioManager.GetSwitchNameById(LuaRef.xlua_touint(L, 1));
			Lua.lua_pushstring(L, switchNameById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRTPCValue_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)))
			{
				string rtpc = Lua.lua_tostring(L, 1);
				float volume = (float)LuaRef.lua_tonumber(L, 2);
				ulong gameObjectID = LuaRef.lua_touint64(L, 3);
				AudioManager.SetRTPCValue(rtpc, volume, gameObjectID);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string rtpc2 = Lua.lua_tostring(L, 1);
				float volume2 = (float)LuaRef.lua_tonumber(L, 2);
				AudioManager.SetRTPCValue(rtpc2, volume2, 0uL);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				string rtpc3 = Lua.lua_tostring(L, 1);
				float volume3 = (float)LuaRef.lua_tonumber(L, 2);
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				AudioManager.SetRTPCValue(rtpc3, volume3, gameObject);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.SetRTPCValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDefaultAudioListener_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.AddDefaultAudioListener((GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string eventName = Lua.lua_tostring(L, 1);
				GameObject positionTarget = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallBack = objectTranslator.GetDelegate<EventCallback>(L, 3);
				bool loadAsync = LuaRef.lua_toboolean(L, 4);
				bool isAutoRelease = LuaRef.lua_toboolean(L, 5);
				AudioSourceWrap audioSourceWrap = AudioManager.Play(eventName, positionTarget, endCallBack, loadAsync, isAutoRelease);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string eventName2 = Lua.lua_tostring(L, 1);
				GameObject positionTarget2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallBack2 = objectTranslator.GetDelegate<EventCallback>(L, 3);
				bool loadAsync2 = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap2 = AudioManager.Play(eventName2, positionTarget2, endCallBack2, loadAsync2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<EventCallback>(L, 3))
			{
				string eventName3 = Lua.lua_tostring(L, 1);
				GameObject positionTarget3 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				EventCallback endCallBack3 = objectTranslator.GetDelegate<EventCallback>(L, 3);
				AudioSourceWrap audioSourceWrap3 = AudioManager.Play(eventName3, positionTarget3, endCallBack3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				string eventName4 = Lua.lua_tostring(L, 1);
				GameObject positionTarget4 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				AudioSourceWrap audioSourceWrap4 = AudioManager.Play(eventName4, positionTarget4);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap5 = AudioManager.Play(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap5);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string eventName5 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Vector3 val2);
				objectTranslator.Get(L, 4, out Vector3 val3);
				AudioSourceWrap audioSourceWrap6 = AudioManager.Play(loadAsync: LuaRef.lua_toboolean(L, 5), isAutoRelease: LuaRef.lua_toboolean(L, 6), eventName: eventName5, worldPos: val, forward: val2, up: val3);
				objectTranslator.Push(L, audioSourceWrap6);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string eventName6 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out Vector3 val4);
				objectTranslator.Get(L, 3, out Vector3 val5);
				objectTranslator.Get(L, 4, out Vector3 val6);
				AudioSourceWrap audioSourceWrap7 = AudioManager.Play(loadAsync: LuaRef.lua_toboolean(L, 5), eventName: eventName6, worldPos: val4, forward: val5, up: val6);
				objectTranslator.Push(L, audioSourceWrap7);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				string eventName7 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out Vector3 val7);
				objectTranslator.Get(L, 3, out Vector3 val8);
				objectTranslator.Get(L, 4, out Vector3 val9);
				AudioSourceWrap audioSourceWrap8 = AudioManager.Play(eventName7, val7, val8, val9);
				objectTranslator.Push(L, audioSourceWrap8);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayBackground_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string eventName = Lua.lua_tostring(L, 1);
				long startTimeMs = LuaRef.lua_toint64(L, 2);
				bool force = LuaRef.lua_toboolean(L, 3);
				AudioManager.PlayBackground(eventName, startTimeMs, force);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				string eventName2 = Lua.lua_tostring(L, 1);
				long startTimeMs2 = LuaRef.lua_toint64(L, 2);
				AudioManager.PlayBackground(eventName2, startTimeMs2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioManager.PlayBackground(Lua.lua_tostring(L, 1), 0L);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<VString>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out VString v);
				long startTimeMs3 = LuaRef.lua_toint64(L, 2);
				bool force2 = LuaRef.lua_toboolean(L, 3);
				AudioManager.PlayBackground(v, startTimeMs3, force2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<VString>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				objectTranslator.Get(L, 1, out VString v2);
				long startTimeMs4 = LuaRef.lua_toint64(L, 2);
				AudioManager.PlayBackground(v2, startTimeMs4);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<VString>(L, 1))
			{
				objectTranslator.Get(L, 1, out VString v3);
				AudioManager.PlayBackground(v3, 0L);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.PlayBackground!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopBackground_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.StopBackground();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackToLast_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.BackToLast();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBackgroundHistory_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.ClearBackgroundHistory();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSource_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<VString>(L, 1))
			{
				objectTranslator.Get(L, 1, out VString v);
				AudioSourceWrap audioSourceWrap2 = AudioManager.CreateSource(v);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.CreateSource!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreeSource_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AudioSourceWrap v);
			AudioManager.FreeSource(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAudioLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.SetAudioLanguage(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			string currentLanguage = AudioManager.GetCurrentLanguage();
			Lua.lua_pushstring(L, currentLanguage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAudioLengthByPlayEventName_xlua_st_(IntPtr L)
	{
		try
		{
			float audioLengthByPlayEventName = AudioManager.GetAudioLengthByPlayEventName(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushnumber(L, audioLengthByPlayEventName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEventInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventInfoRuntime eventInfo = AudioManager.GetEventInfo(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, eventInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEventInfoIndex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int eventInfoIndex = AudioManager.GetEventInfoIndex(Lua.lua_tostring(L, 1));
				LuaRef.xlua_pushinteger(L, eventInfoIndex);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<VString>(L, 1))
			{
				objectTranslator.Get(L, 1, out VString v);
				int eventInfoIndex2 = AudioManager.GetEventInfoIndex(v);
				LuaRef.xlua_pushinteger(L, eventInfoIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to AK.Wwise.AudioManager.GetEventInfoIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AkAudioListener defaultListener = AudioManager.GetDefaultListener();
			objectTranslator.Push(L, defaultListener);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartProfilerCapture_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.StartProfilerCapture();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopProfilerCapture_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.StopProfilerCapture();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDefaultListenerTransformation_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			objectTranslator.Get(L, 2, out Vector3 val2);
			objectTranslator.Get(L, 3, out Vector3 val3);
			AudioManager.SetDefaultListenerTransformation(val, val2, val3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListenerAkGameObjectID_xlua_st_(IntPtr L)
	{
		try
		{
			ulong listenerAkGameObjectID = AudioManager.GetListenerAkGameObjectID();
			LuaRef.lua_pushuint64(L, listenerAkGameObjectID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDefaultListenerTransformation_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.ResetDefaultListenerTransformation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get3rdPersonCam_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AkGameObj3rdPersonCam o = AudioManager.Get3rdPersonCam();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllLanguages_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<WwiseLanguage> allLanguages = AudioManager.GetAllLanguages();
			objectTranslator.Push(L, allLanguages);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBankNameByEventName_xlua_st_(IntPtr L)
	{
		try
		{
			string bankNameByEventName = AudioManager.GetBankNameByEventName(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, bankNameByEventName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreeAllLoopAudioEffect_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.FreeAllLoopAudioEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ListenerPosInterpolation_xlua_st_(IntPtr L)
	{
		try
		{
			float num = AudioManager.ListenerPosInterpolation();
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOcclusionCheckTransform_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.AddOcclusionCheckTransform((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOcclusionCheckTransform_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.RemoveOcclusionCheckTransform((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOcclusionCheckTransform_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform occlusionCheckTransform = AudioManager.GetOcclusionCheckTransform();
			objectTranslator.Push(L, occlusionCheckTransform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StaticDispose_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.StaticDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRTPCInfos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> rTPCInfos = AudioManager.GetRTPCInfos();
			objectTranslator.Push(L, rTPCInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllGetEventInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventInfoRuntime[] allGetEventInfo = AudioManager.GetAllGetEventInfo();
			objectTranslator.Push(L, allGetEventInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllAuxBusNameList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> allAuxBusNameList = AudioManager.GetAllAuxBusNameList();
			objectTranslator.Push(L, allAuxBusNameList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllGroupNameList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> allGroupNameList = AudioManager.GetAllGroupNameList();
			objectTranslator.Push(L, allGroupNameList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSwitchNameList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> switchNameList = AudioManager.GetSwitchNameList(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, switchNameList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateInfoByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> stateInfoByGroup = AudioManager.GetStateInfoByGroup(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, stateInfoByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCache_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.ClearCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeUpdateInterval_xlua_st_(IntPtr L)
	{
		try
		{
			AudioManager.ChangeUpdateInterval(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AudioManager.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_manualDispose(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AudioManager.manualDispose);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_manualDispose(IntPtr L)
	{
		try
		{
			AudioManager.manualDispose = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
