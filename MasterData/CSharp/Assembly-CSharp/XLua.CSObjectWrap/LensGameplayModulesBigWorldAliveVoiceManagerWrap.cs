using System;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAliveVoiceManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AliveVoiceManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "StopAll", _m_StopAll);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "InitializeVoiceEvent", _m_InitializeVoiceEvent);
		Utils.RegisterFunc(L, -3, "ClearVoiceEvent", _m_ClearVoiceEvent);
		Utils.RegisterFunc(L, -3, "OnEventVoiceCommonEvent", _m_OnEventVoiceCommonEvent);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 23, 2, 1);
		Utils.RegisterFunc(L, -4, "AddGroupID", _m_AddGroupID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGroupIndex", _m_GetGroupIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryToReset", _m_TryToReset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVoiceUnitRule", _m_GetVoiceUnitRule_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddVoiceListener", _m_AddVoiceListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddVoiceUnitRuleListener", _m_AddVoiceUnitRuleListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveVoiceListener", _m_RemoveVoiceListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddVoiceAllStopListener", _m_AddVoiceAllStopListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveVoiceAllStopListener", _m_RemoveVoiceAllStopListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveVoiceUnitRuleListener", _m_RemoveVoiceUnitRuleListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatcherListener", _m_DispatcherListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatcherUnitRuleListener", _m_DispatcherUnitRuleListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayVoice", _m_PlayVoice_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddGlobalGroup", _m_AddGlobalGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActivateGlobalGroup", _m_ActivateGlobalGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeactivateGlobalGroup", _m_DeactivateGlobalGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInGlobalGroup", _m_IsInGlobalGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayOtherEntityVoice", _m_PlayOtherEntityVoice_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayWorldVoice", _m_PlayWorldVoice_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayEntityVoice", _m_PlayEntityVoice_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckPlay", _m_CheckPlay_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVoiceEsencialParam", _m_GetVoiceEsencialParam_xlua_st_);
		Utils.RegisterFunc(L, -2, "EnableVoice", _g_get_EnableVoice);
		Utils.RegisterFunc(L, -2, "lastBattleResult", _g_get_lastBattleResult);
		Utils.RegisterFunc(L, -1, "EnableVoice", _s_set_EnableVoice);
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
				AliveVoiceManager o = new AliveVoiceManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddGroupID_xlua_st_(IntPtr L)
	{
		try
		{
			uint groupID = LuaRef.xlua_touint(L, 1);
			uint randomIndex = LuaRef.xlua_touint(L, 2);
			AliveVoiceManager.AddGroupID(groupID, randomIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGroupIndex_xlua_st_(IntPtr L)
	{
		try
		{
			int groupIndex = AliveVoiceManager.GetGroupIndex(LuaRef.xlua_touint(L, 1));
			LuaRef.xlua_pushinteger(L, groupIndex);
			return 1;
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
			AliveVoiceManager aliveVoiceManager = (AliveVoiceManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<AliveVoiceManager>.Options>(L, 2))
			{
				Singleton<AliveVoiceManager>.Options options = (Singleton<AliveVoiceManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<AliveVoiceManager>.Options));
				aliveVoiceManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				aliveVoiceManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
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
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryToReset_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.TryToReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVoiceUnitRule_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out AliveVoiceManager.VoiceType v);
			TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(v);
			objectTranslator.Push(L, voiceUnitRule);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVoiceListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.AddVoiceListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AliveVoiceManager.VoiceCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVoiceUnitRuleListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.AddVoiceUnitRuleListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AliveVoiceManager.VoiceUnitRuleCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveVoiceListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.RemoveVoiceListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AliveVoiceManager.VoiceCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAll(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVoiceAllStopListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.AddVoiceAllStopListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveVoiceAllStopListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.RemoveVoiceAllStopListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveVoiceUnitRuleListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.RemoveVoiceUnitRuleListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<AliveVoiceManager.VoiceUnitRuleCallback>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatcherListener_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.DispatcherListener(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatcherUnitRuleListener_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				ulong uUID = LuaRef.lua_touint64(L, 1);
				int type = LuaRef.xlua_tointeger(L, 2);
				int tagID = LuaRef.xlua_tointeger(L, 3);
				string dynamicText = Lua.lua_tostring(L, 4);
				AliveVoiceManager.DispatcherUnitRuleListener(uUID, type, tagID, dynamicText);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				ulong uUID2 = LuaRef.lua_touint64(L, 1);
				int type2 = LuaRef.xlua_tointeger(L, 2);
				int tagID2 = LuaRef.xlua_tointeger(L, 3);
				AliveVoiceManager.DispatcherUnitRuleListener(uUID2, type2, tagID2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.DispatcherUnitRuleListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayVoice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				bool value = AliveVoiceManager.PlayVoice(LuaRef.xlua_tointeger(L, 1));
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<AliveVoiceManager.VoiceType>(L, 1))
			{
				objectTranslator.Get(L, 1, out AliveVoiceManager.VoiceType v);
				bool value2 = AliveVoiceManager.PlayVoice(v);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				int voiceId = LuaRef.xlua_tointeger(L, 1);
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				bool value3 = AliveVoiceManager.PlayVoice(voiceId, gameObject);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string voiceKey = Lua.lua_tostring(L, 1);
				int voiceIndex = LuaRef.xlua_tointeger(L, 2);
				bool timerControl = LuaRef.lua_toboolean(L, 3);
				int entityCfgId = LuaRef.xlua_tointeger(L, 4);
				AudioSourceWrap audioSourceWrap = AliveVoiceManager.PlayVoice(voiceKey, voiceIndex, timerControl, entityCfgId);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string voiceKey2 = Lua.lua_tostring(L, 1);
				int voiceIndex2 = LuaRef.xlua_tointeger(L, 2);
				bool timerControl2 = LuaRef.lua_toboolean(L, 3);
				AudioSourceWrap audioSourceWrap2 = AliveVoiceManager.PlayVoice(voiceKey2, voiceIndex2, timerControl2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string voiceKey3 = Lua.lua_tostring(L, 1);
				int voiceIndex3 = LuaRef.xlua_tointeger(L, 2);
				AudioSourceWrap audioSourceWrap3 = AliveVoiceManager.PlayVoice(voiceKey3, voiceIndex3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap4 = AliveVoiceManager.PlayVoice(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<AliveVoiceManager.VoiceType>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out AliveVoiceManager.VoiceType v2);
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string dynamicText = Lua.lua_tostring(L, 3);
				bool forcePlay = LuaRef.lua_toboolean(L, 4);
				bool value4 = AliveVoiceManager.PlayVoice(v2, entity, dynamicText, forcePlay);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<AliveVoiceManager.VoiceType>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 1, out AliveVoiceManager.VoiceType v3);
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string dynamicText2 = Lua.lua_tostring(L, 3);
				bool value5 = AliveVoiceManager.PlayVoice(v3, entity2, dynamicText2);
				LuaRef.lua_pushboolean(L, value5);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<AliveVoiceManager.VoiceType>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				objectTranslator.Get(L, 1, out AliveVoiceManager.VoiceType v4);
				EntityHandle entity3 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value6 = AliveVoiceManager.PlayVoice(v4, entity3);
				LuaRef.lua_pushboolean(L, value6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.PlayVoice!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddGlobalGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int entityId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out TDBattleMessageUnitrule v);
			string sfxPath = Lua.lua_tostring(L, 3);
			string dynamicText = Lua.lua_tostring(L, 4);
			AliveVoiceManager.AddGlobalGroup(entityId, v, sfxPath, dynamicText);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivateGlobalGroup_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.ActivateGlobalGroup(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeactivateGlobalGroup_xlua_st_(IntPtr L)
	{
		try
		{
			AliveVoiceManager.DeactivateGlobalGroup(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInGlobalGroup_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = AliveVoiceManager.IsInGlobalGroup(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayOtherEntityVoice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 2, typeof(ITransmitArgs));
			AliveVoiceManager.PlayOtherEntityVoice(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayWorldVoice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string voiceKey = Lua.lua_tostring(L, 1);
				GameObject gameObject = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				int voiceIndex = LuaRef.xlua_tointeger(L, 3);
				bool timerControl = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap = AliveVoiceManager.PlayWorldVoice(voiceKey, gameObject, voiceIndex, timerControl);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string voiceKey2 = Lua.lua_tostring(L, 1);
				GameObject gameObject2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				int voiceIndex2 = LuaRef.xlua_tointeger(L, 3);
				AudioSourceWrap audioSourceWrap2 = AliveVoiceManager.PlayWorldVoice(voiceKey2, gameObject2, voiceIndex2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				string voiceKey3 = Lua.lua_tostring(L, 1);
				GameObject gameObject3 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				AudioSourceWrap audioSourceWrap3 = AliveVoiceManager.PlayWorldVoice(voiceKey3, gameObject3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.PlayWorldVoice!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayEntityVoice_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string voiceKey = Lua.lua_tostring(L, 1);
				bool isDefaultHero = LuaRef.lua_toboolean(L, 2);
				int voiceIndex = LuaRef.xlua_tointeger(L, 3);
				bool timerControl = LuaRef.lua_toboolean(L, 4);
				int entityCfgId = LuaRef.xlua_tointeger(L, 5);
				AudioSourceWrap audioSourceWrap = AliveVoiceManager.PlayEntityVoice(voiceKey, isDefaultHero, voiceIndex, timerControl, entityCfgId);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string voiceKey2 = Lua.lua_tostring(L, 1);
				bool isDefaultHero2 = LuaRef.lua_toboolean(L, 2);
				int voiceIndex2 = LuaRef.xlua_tointeger(L, 3);
				bool timerControl2 = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap2 = AliveVoiceManager.PlayEntityVoice(voiceKey2, isDefaultHero2, voiceIndex2, timerControl2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string voiceKey3 = Lua.lua_tostring(L, 1);
				bool isDefaultHero3 = LuaRef.lua_toboolean(L, 2);
				int voiceIndex3 = LuaRef.xlua_tointeger(L, 3);
				AudioSourceWrap audioSourceWrap3 = AliveVoiceManager.PlayEntityVoice(voiceKey3, isDefaultHero3, voiceIndex3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string voiceKey4 = Lua.lua_tostring(L, 1);
				bool isDefaultHero4 = LuaRef.lua_toboolean(L, 2);
				AudioSourceWrap audioSourceWrap4 = AliveVoiceManager.PlayEntityVoice(voiceKey4, isDefaultHero4);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				AudioSourceWrap audioSourceWrap5 = AliveVoiceManager.PlayEntityVoice(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, audioSourceWrap5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.PlayEntityVoice!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPlay_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string voiceKey = Lua.lua_tostring(L, 1);
				bool timerControl = LuaRef.lua_toboolean(L, 2);
				bool value = AliveVoiceManager.CheckPlay(voiceKey, timerControl);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool value2 = AliveVoiceManager.CheckPlay(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveVoiceManager.CheckPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ctor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeVoiceEvent(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitializeVoiceEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearVoiceEvent(IntPtr L)
	{
		try
		{
			((AliveVoiceManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearVoiceEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventVoiceCommonEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveVoiceManager aliveVoiceManager = (AliveVoiceManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AliveVoiceManager.VoiceType v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			aliveVoiceManager.OnEventVoiceCommonEvent(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVoiceEsencialParam_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out AliveVoiceManager.VoiceType v);
			int voiceEsencialParam = AliveVoiceManager.GetVoiceEsencialParam(v);
			LuaRef.xlua_pushinteger(L, voiceEsencialParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableVoice(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, AliveVoiceManager.EnableVoice);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastBattleResult(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AliveVoiceManager.lastBattleResult);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EnableVoice(IntPtr L)
	{
		try
		{
			AliveVoiceManager.EnableVoice = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
