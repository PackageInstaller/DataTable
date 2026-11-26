using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMediaPackUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MediaPackUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 40, 1, 1);
		Utils.RegisterFunc(L, -4, "MediaPackPlayAudioByMediaPack", _m_MediaPackPlayAudioByMediaPack_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackPlayAudioByAudioPack", _m_MediaPackPlayAudioByAudioPack_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSourceWrapBySFXName", _m_CreateSourceWrapBySFXName_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackPlay", _m_MediaPackPlay_xlua_st_);
		Utils.RegisterFunc(L, -4, "CustomMediaPackPlay", _m_CustomMediaPackPlay_xlua_st_);
		Utils.RegisterFunc(L, -4, "AnimatorTimelineEvaluate", _m_AnimatorTimelineEvaluate_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayEffectEnterWater", _m_PlayEffectEnterWater_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackPlayOnPosition", _m_MediaPackPlayOnPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackPlayWithCustomParam", _m_MediaPackPlayWithCustomParam_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackRemove", _m_MediaPackRemove_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackExit", _m_MediaPackExit_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackRebind", _m_MediaPackRebind_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeEffectSpeed", _m_ChangeEffectSpeed_xlua_st_);
		Utils.RegisterFunc(L, -4, "MediaPackRemoveImmediately", _m_MediaPackRemoveImmediately_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "pre_world_effect_fire", "22_0005");
		Utils.RegisterObject(L, translator, -4, "pre_player_swimming_walk_01", "pre_player_swimming_walk_01");
		Utils.RegisterObject(L, translator, -4, "pre_player_swiming_run", "pre_player_swiming_run");
		Utils.RegisterObject(L, translator, -4, "pre_player_swiming_run_shuihua", "pre_player_swiming_run_shuihua");
		Utils.RegisterObject(L, translator, -4, "pre_common_monster_birth", "pre_common_monster_birth");
		Utils.RegisterObject(L, translator, -4, "pre_rideoff_g_diss", "pre_rideoff_g_diss");
		Utils.RegisterObject(L, translator, -4, "pre_kibo_dead", "pre_kibo_dead");
		Utils.RegisterObject(L, translator, -4, "pre_kibo_dead2", "pre_kibo_dead2");
		Utils.RegisterObject(L, translator, -4, "pre_world_active_chest_wood", "pre_world_active_chest_wood");
		Utils.RegisterObject(L, translator, -4, "pre_home_build_upgrade", "pre_home_build_upgrade");
		Utils.RegisterObject(L, translator, -4, "pre_forward_f_ride_jll_water", "pre_forward_f_ride_jll_water");
		Utils.RegisterObject(L, translator, -4, "pre_camera_water", "pre_camera_water");
		Utils.RegisterObject(L, translator, -4, "pre_world_active_chest_silver", "pre_world_active_chest_silver");
		Utils.RegisterObject(L, translator, -4, "pre_world_active_break_guanmu", "pre_world_active_break_guanmu");
		Utils.RegisterObject(L, translator, -4, "pre_world_effect_common_arrive", "22_0002");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_bomb_start_01", "pre_popperparty_bomb_start_01");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_bomb_loop_01", "pre_popperparty_bomb_loop_01");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_bomb_loop_02", "pre_popperparty_bomb_loop_02");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_bomb_loop_03", "pre_popperparty_bomb_loop_03");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_bomb_end_01", "pre_popperparty_bomb_end_01");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_ball", "pre_popperparty_ball");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_ribbon_loop_01", "pre_popperparty_ribbon_loop_01");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_char_dead_01", "pre_popperparty_char_dead_01");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_paopao", "pre_popperparty_paopao");
		Utils.RegisterObject(L, translator, -4, "pre_popperparty_paopao_end", "pre_popperparty_paopao_end");
		Utils.RegisterFunc(L, -2, "s_AudioPack2CDMap", _g_get_s_AudioPack2CDMap);
		Utils.RegisterFunc(L, -1, "s_AudioPack2CDMap", _s_set_s_AudioPack2CDMap);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.BigWorld.MediaPackUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackPlayAudioByMediaPack_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				GameObject node = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string mediaPackName = Lua.lua_tostring(L, 2);
				Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				bool isLocal = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap = MediaPackUtility.MediaPackPlayAudioByMediaPack(node, mediaPackName, transform, isLocal);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3))
			{
				GameObject node2 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string mediaPackName2 = Lua.lua_tostring(L, 2);
				Transform transform2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				AudioSourceWrap audioSourceWrap2 = MediaPackUtility.MediaPackPlayAudioByMediaPack(node2, mediaPackName2, transform2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<TDMediaPack>(L, 2) && objectTranslator.Assignable<Transform>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				GameObject node3 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				objectTranslator.Get(L, 2, out TDMediaPack v);
				AudioSourceWrap audioSourceWrap3 = MediaPackUtility.MediaPackPlayAudioByMediaPack(transform: (Transform)objectTranslator.GetObject(L, 3, typeof(Transform)), isLocal: LuaRef.lua_toboolean(L, 4), node: node3, mediaPack: v);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<TDMediaPack>(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
			{
				GameObject node4 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				objectTranslator.Get(L, 2, out TDMediaPack v2);
				AudioSourceWrap audioSourceWrap4 = MediaPackUtility.MediaPackPlayAudioByMediaPack(transform: (Transform)objectTranslator.GetObject(L, 3, typeof(Transform)), node: node4, mediaPack: v2);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.MediaPackPlayAudioByMediaPack!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackPlayAudioByAudioPack_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				GameObject node = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string audioPackName = Lua.lua_tostring(L, 2);
				Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				bool isLocal = LuaRef.lua_toboolean(L, 4);
				AudioSourceWrap audioSourceWrap = MediaPackUtility.MediaPackPlayAudioByAudioPack(node, audioPackName, transform, isLocal);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3))
			{
				GameObject node2 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string audioPackName2 = Lua.lua_tostring(L, 2);
				Transform transform2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				AudioSourceWrap audioSourceWrap2 = MediaPackUtility.MediaPackPlayAudioByAudioPack(node2, audioPackName2, transform2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<TDAudioPack>(L, 2) && objectTranslator.Assignable<Transform>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				GameObject node3 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				objectTranslator.Get(L, 2, out TDAudioPack v);
				AudioSourceWrap audioSourceWrap3 = MediaPackUtility.MediaPackPlayAudioByAudioPack(transform: (Transform)objectTranslator.GetObject(L, 3, typeof(Transform)), isLocal: LuaRef.lua_toboolean(L, 4), node: node3, audioPack: v);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<TDAudioPack>(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
			{
				GameObject node4 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				objectTranslator.Get(L, 2, out TDAudioPack v2);
				AudioSourceWrap audioSourceWrap4 = MediaPackUtility.MediaPackPlayAudioByAudioPack(transform: (Transform)objectTranslator.GetObject(L, 3, typeof(Transform)), node: node4, audioPack: v2);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.MediaPackPlayAudioByAudioPack!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSourceWrapBySFXName_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				GameObject node = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string sfxName = Lua.lua_tostring(L, 2);
				Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				objectTranslator.Get(L, 4, out Vector3 val);
				AudioSourceWrap audioSourceWrap = MediaPackUtility.CreateSourceWrapBySFXName(autoRelease: LuaRef.lua_toboolean(L, 5), node: node, sfxName: sfxName, transform: transform, pos: val);
				objectTranslator.Push(L, audioSourceWrap);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				GameObject node2 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string sfxName2 = Lua.lua_tostring(L, 2);
				Transform transform2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				objectTranslator.Get(L, 4, out Vector3 val2);
				AudioSourceWrap audioSourceWrap2 = MediaPackUtility.CreateSourceWrapBySFXName(node2, sfxName2, transform2, val2);
				objectTranslator.Push(L, audioSourceWrap2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3))
			{
				GameObject node3 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string sfxName3 = Lua.lua_tostring(L, 2);
				Transform transform3 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				AudioSourceWrap audioSourceWrap3 = MediaPackUtility.CreateSourceWrapBySFXName(node3, sfxName3, transform3);
				objectTranslator.Push(L, audioSourceWrap3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				GameObject node4 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				string sfxName4 = Lua.lua_tostring(L, 2);
				AudioSourceWrap audioSourceWrap4 = MediaPackUtility.CreateSourceWrapBySFXName(node4, sfxName4);
				objectTranslator.Push(L, audioSourceWrap4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.CreateSourceWrapBySFXName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackPlay_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<MediaPackOption>(L, 1))
			{
				objectTranslator.Get(L, 1, out MediaPackOption v);
				int value = MediaPackUtility.MediaPackPlay(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 8 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && objectTranslator.Assignable<EEffectRotateType>(L, 5) && objectTranslator.Assignable<Vector3>(L, 6) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<Vector3>(L, 8))
			{
				string mediaPackName = Lua.lua_tostring(L, 1);
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int time = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v2);
				objectTranslator.Get(L, 5, out EEffectRotateType v3);
				objectTranslator.Get(L, 6, out Vector3 val);
				objectTranslator.Get(L, 7, out Vector3 val2);
				objectTranslator.Get(L, 8, out Vector3 val3);
				int value2 = MediaPackUtility.MediaPackPlay(mediaPackName, entity, time, v2, "", v3, val, val2, val3);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 10 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 6) && objectTranslator.Assignable<EEffectBindTarget>(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && objectTranslator.Assignable<Vector3>(L, 9) && objectTranslator.Assignable<Vector3?>(L, 10))
			{
				string mediaPackName2 = Lua.lua_tostring(L, 1);
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v4);
				string bindPoint = Lua.lua_tostring(L, 5);
				objectTranslator.Get(L, 6, out Vector3 val4);
				objectTranslator.Get(L, 7, out EEffectBindTarget v5);
				bool isUseWorldEffectScale = LuaRef.lua_toboolean(L, 8);
				objectTranslator.Get(L, 9, out Vector3 val5);
				objectTranslator.Get(L, 10, out Vector3? v6);
				int value3 = MediaPackUtility.MediaPackPlay(mediaPackName2, entity2, timeInSeconds, v4, bindPoint, val4, v5, isUseWorldEffectScale, val5, v6);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 9 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 6) && objectTranslator.Assignable<EEffectBindTarget>(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && objectTranslator.Assignable<Vector3>(L, 9))
			{
				string mediaPackName3 = Lua.lua_tostring(L, 1);
				EntityHandle entity3 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds2 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v7);
				string bindPoint2 = Lua.lua_tostring(L, 5);
				objectTranslator.Get(L, 6, out Vector3 val6);
				objectTranslator.Get(L, 7, out EEffectBindTarget v8);
				bool isUseWorldEffectScale2 = LuaRef.lua_toboolean(L, 8);
				objectTranslator.Get(L, 9, out Vector3 val7);
				int value4 = MediaPackUtility.MediaPackPlay(mediaPackName3, entity3, timeInSeconds2, v7, bindPoint2, val6, v8, isUseWorldEffectScale2, val7);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 8 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 6) && objectTranslator.Assignable<EEffectBindTarget>(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				string mediaPackName4 = Lua.lua_tostring(L, 1);
				EntityHandle entity4 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds3 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v9);
				string bindPoint3 = Lua.lua_tostring(L, 5);
				objectTranslator.Get(L, 6, out Vector3 val8);
				objectTranslator.Get(L, 7, out EEffectBindTarget v10);
				int value5 = MediaPackUtility.MediaPackPlay(isUseWorldEffectScale: LuaRef.lua_toboolean(L, 8), mediaPackName: mediaPackName4, entity: entity4, timeInSeconds: timeInSeconds3, bindType: v9, bindPoint: bindPoint3, pos: val8, target: v10);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 6) && objectTranslator.Assignable<EEffectBindTarget>(L, 7))
			{
				string mediaPackName5 = Lua.lua_tostring(L, 1);
				EntityHandle entity5 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds4 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v11);
				string bindPoint4 = Lua.lua_tostring(L, 5);
				objectTranslator.Get(L, 6, out Vector3 val9);
				objectTranslator.Get(L, 7, out EEffectBindTarget v12);
				int value6 = MediaPackUtility.MediaPackPlay(mediaPackName5, entity5, timeInSeconds4, v11, bindPoint4, val9, v12);
				LuaRef.xlua_pushinteger(L, value6);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 6))
			{
				string mediaPackName6 = Lua.lua_tostring(L, 1);
				EntityHandle entity6 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds5 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v13);
				string bindPoint5 = Lua.lua_tostring(L, 5);
				objectTranslator.Get(L, 6, out Vector3 val10);
				int value7 = MediaPackUtility.MediaPackPlay(mediaPackName6, entity6, timeInSeconds5, v13, bindPoint5, val10);
				LuaRef.xlua_pushinteger(L, value7);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string mediaPackName7 = Lua.lua_tostring(L, 1);
				EntityHandle entity7 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds6 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v14);
				int value8 = MediaPackUtility.MediaPackPlay(bindPoint: Lua.lua_tostring(L, 5), mediaPackName: mediaPackName7, entity: entity7, timeInSeconds: timeInSeconds6, bindType: v14);
				LuaRef.xlua_pushinteger(L, value8);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4))
			{
				string mediaPackName8 = Lua.lua_tostring(L, 1);
				EntityHandle entity8 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds7 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out EEffectBindType v15);
				int value9 = MediaPackUtility.MediaPackPlay(mediaPackName8, entity8, timeInSeconds7, v15);
				LuaRef.xlua_pushinteger(L, value9);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string mediaPackName9 = Lua.lua_tostring(L, 1);
				EntityHandle entity9 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float timeInSeconds8 = (float)LuaRef.lua_tonumber(L, 3);
				int value10 = MediaPackUtility.MediaPackPlay(mediaPackName9, entity9, timeInSeconds8);
				LuaRef.xlua_pushinteger(L, value10);
				return 1;
			}
			if (num == 12 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<EffectSourceInfo>(L, 10) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 11) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 12))
			{
				string mediaPackName10 = Lua.lua_tostring(L, 1);
				EntityHandle entity10 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time2 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val11);
				objectTranslator.Get(L, 5, out EEffectBindType v16);
				string bindPoint6 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val12);
				objectTranslator.Get(L, 8, out EEffectBindTarget v17);
				bool isUseWorldEffectScale3 = LuaRef.lua_toboolean(L, 9);
				objectTranslator.Get(L, 10, out EffectSourceInfo v18);
				int value11 = MediaPackUtility.MediaPackPlay(playSpeedRatio: (float)LuaRef.lua_tonumber(L, 11), playAudio: LuaRef.lua_toboolean(L, 12), mediaPackName: mediaPackName10, entity: entity10, time: time2, euler: val11, bindType: v16, bindPoint: bindPoint6, pos: val12, target: v17, isUseWorldEffectScale: isUseWorldEffectScale3, effectSourceInfo: v18);
				LuaRef.xlua_pushinteger(L, value11);
				return 1;
			}
			if (num == 11 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<EffectSourceInfo>(L, 10) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 11))
			{
				string mediaPackName11 = Lua.lua_tostring(L, 1);
				EntityHandle entity11 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time3 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val13);
				objectTranslator.Get(L, 5, out EEffectBindType v19);
				string bindPoint7 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val14);
				objectTranslator.Get(L, 8, out EEffectBindTarget v20);
				bool isUseWorldEffectScale4 = LuaRef.lua_toboolean(L, 9);
				objectTranslator.Get(L, 10, out EffectSourceInfo v21);
				int value12 = MediaPackUtility.MediaPackPlay(playSpeedRatio: (float)LuaRef.lua_tonumber(L, 11), mediaPackName: mediaPackName11, entity: entity11, time: time3, euler: val13, bindType: v19, bindPoint: bindPoint7, pos: val14, target: v20, isUseWorldEffectScale: isUseWorldEffectScale4, effectSourceInfo: v21);
				LuaRef.xlua_pushinteger(L, value12);
				return 1;
			}
			if (num == 10 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<EffectSourceInfo>(L, 10))
			{
				string mediaPackName12 = Lua.lua_tostring(L, 1);
				EntityHandle entity12 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time4 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val15);
				objectTranslator.Get(L, 5, out EEffectBindType v22);
				string bindPoint8 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val16);
				objectTranslator.Get(L, 8, out EEffectBindTarget v23);
				bool isUseWorldEffectScale5 = LuaRef.lua_toboolean(L, 9);
				objectTranslator.Get(L, 10, out EffectSourceInfo v24);
				int value13 = MediaPackUtility.MediaPackPlay(mediaPackName12, entity12, time4, val15, v22, bindPoint8, val16, v23, isUseWorldEffectScale5, v24);
				LuaRef.xlua_pushinteger(L, value13);
				return 1;
			}
			if (num == 9 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				string mediaPackName13 = Lua.lua_tostring(L, 1);
				EntityHandle entity13 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time5 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val17);
				objectTranslator.Get(L, 5, out EEffectBindType v25);
				string bindPoint9 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val18);
				objectTranslator.Get(L, 8, out EEffectBindTarget v26);
				int value14 = MediaPackUtility.MediaPackPlay(isUseWorldEffectScale: LuaRef.lua_toboolean(L, 9), mediaPackName: mediaPackName13, entity: entity13, time: time5, euler: val17, bindType: v25, bindPoint: bindPoint9, pos: val18, target: v26);
				LuaRef.xlua_pushinteger(L, value14);
				return 1;
			}
			if (num == 8 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8))
			{
				string mediaPackName14 = Lua.lua_tostring(L, 1);
				EntityHandle entity14 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time6 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val19);
				objectTranslator.Get(L, 5, out EEffectBindType v27);
				string bindPoint10 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val20);
				objectTranslator.Get(L, 8, out EEffectBindTarget v28);
				int value15 = MediaPackUtility.MediaPackPlay(mediaPackName14, entity14, time6, val19, v27, bindPoint10, val20, v28);
				LuaRef.xlua_pushinteger(L, value15);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7))
			{
				string mediaPackName15 = Lua.lua_tostring(L, 1);
				EntityHandle entity15 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time7 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val21);
				objectTranslator.Get(L, 5, out EEffectBindType v29);
				string bindPoint11 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val22);
				int value16 = MediaPackUtility.MediaPackPlay(mediaPackName15, entity15, time7, val21, v29, bindPoint11, val22);
				LuaRef.xlua_pushinteger(L, value16);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string mediaPackName16 = Lua.lua_tostring(L, 1);
				EntityHandle entity16 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time8 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val23);
				objectTranslator.Get(L, 5, out EEffectBindType v30);
				int value17 = MediaPackUtility.MediaPackPlay(bindPoint: Lua.lua_tostring(L, 6), mediaPackName: mediaPackName16, entity: entity16, time: time8, euler: val23, bindType: v30);
				LuaRef.xlua_pushinteger(L, value17);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5))
			{
				string mediaPackName17 = Lua.lua_tostring(L, 1);
				EntityHandle entity17 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time9 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val24);
				objectTranslator.Get(L, 5, out EEffectBindType v31);
				int value18 = MediaPackUtility.MediaPackPlay(mediaPackName17, entity17, time9, val24, v31);
				LuaRef.xlua_pushinteger(L, value18);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				string mediaPackName18 = Lua.lua_tostring(L, 1);
				EntityHandle entity18 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time10 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val25);
				int value19 = MediaPackUtility.MediaPackPlay(mediaPackName18, entity18, time10, val25);
				LuaRef.xlua_pushinteger(L, value19);
				return 1;
			}
			if (num == 13 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 13))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v32);
				EntityHandle entity19 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time11 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val26);
				objectTranslator.Get(L, 5, out EEffectBindType v33);
				string bindPoint12 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val27);
				objectTranslator.Get(L, 8, out EEffectBindTarget v34);
				bool isUseWorldEffectScale6 = LuaRef.lua_toboolean(L, 9);
				Action<IEffect> callback = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v35);
				float playSpeedRatio = (float)LuaRef.lua_tonumber(L, 12);
				bool playAudio = LuaRef.lua_toboolean(L, 13);
				int value20 = MediaPackUtility.MediaPackPlay(v32, entity19, time11, val26, v33, bindPoint12, val27, v34, isUseWorldEffectScale6, callback, v35, playSpeedRatio, playAudio);
				LuaRef.xlua_pushinteger(L, value20);
				return 1;
			}
			if (num == 12 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v36);
				EntityHandle entity20 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time12 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val28);
				objectTranslator.Get(L, 5, out EEffectBindType v37);
				string bindPoint13 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val29);
				objectTranslator.Get(L, 8, out EEffectBindTarget v38);
				bool isUseWorldEffectScale7 = LuaRef.lua_toboolean(L, 9);
				Action<IEffect> callback2 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v39);
				float playSpeedRatio2 = (float)LuaRef.lua_tonumber(L, 12);
				int value21 = MediaPackUtility.MediaPackPlay(v36, entity20, time12, val28, v37, bindPoint13, val29, v38, isUseWorldEffectScale7, callback2, v39, playSpeedRatio2);
				LuaRef.xlua_pushinteger(L, value21);
				return 1;
			}
			if (num == 11 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v40);
				EntityHandle entity21 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time13 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val30);
				objectTranslator.Get(L, 5, out EEffectBindType v41);
				string bindPoint14 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val31);
				objectTranslator.Get(L, 8, out EEffectBindTarget v42);
				bool isUseWorldEffectScale8 = LuaRef.lua_toboolean(L, 9);
				Action<IEffect> callback3 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v43);
				int value22 = MediaPackUtility.MediaPackPlay(v40, entity21, time13, val30, v41, bindPoint14, val31, v42, isUseWorldEffectScale8, callback3, v43);
				LuaRef.xlua_pushinteger(L, value22);
				return 1;
			}
			if (num == 10 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v44);
				EntityHandle entity22 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time14 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val32);
				objectTranslator.Get(L, 5, out EEffectBindType v45);
				string bindPoint15 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val33);
				objectTranslator.Get(L, 8, out EEffectBindTarget v46);
				bool isUseWorldEffectScale9 = LuaRef.lua_toboolean(L, 9);
				Action<IEffect> callback4 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				int value23 = MediaPackUtility.MediaPackPlay(v44, entity22, time14, val32, v45, bindPoint15, val33, v46, isUseWorldEffectScale9, callback4);
				LuaRef.xlua_pushinteger(L, value23);
				return 1;
			}
			if (num == 9 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v47);
				EntityHandle entity23 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time15 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val34);
				objectTranslator.Get(L, 5, out EEffectBindType v48);
				string bindPoint16 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val35);
				objectTranslator.Get(L, 8, out EEffectBindTarget v49);
				bool isUseWorldEffectScale10 = LuaRef.lua_toboolean(L, 9);
				int value24 = MediaPackUtility.MediaPackPlay(v47, entity23, time15, val34, v48, bindPoint16, val35, v49, isUseWorldEffectScale10);
				LuaRef.xlua_pushinteger(L, value24);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7) && objectTranslator.Assignable<EEffectBindTarget>(L, 8))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v50);
				EntityHandle entity24 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time16 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val36);
				objectTranslator.Get(L, 5, out EEffectBindType v51);
				string bindPoint17 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val37);
				objectTranslator.Get(L, 8, out EEffectBindTarget v52);
				int value25 = MediaPackUtility.MediaPackPlay(v50, entity24, time16, val36, v51, bindPoint17, val37, v52);
				LuaRef.xlua_pushinteger(L, value25);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 7))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v53);
				EntityHandle entity25 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time17 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val38);
				objectTranslator.Get(L, 5, out EEffectBindType v54);
				string bindPoint18 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out Vector3 val39);
				int value26 = MediaPackUtility.MediaPackPlay(v53, entity25, time17, val38, v54, bindPoint18, val39);
				LuaRef.xlua_pushinteger(L, value26);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v55);
				EntityHandle entity26 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time18 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val40);
				objectTranslator.Get(L, 5, out EEffectBindType v56);
				string bindPoint19 = Lua.lua_tostring(L, 6);
				int value27 = MediaPackUtility.MediaPackPlay(v55, entity26, time18, val40, v56, bindPoint19);
				LuaRef.xlua_pushinteger(L, value27);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<EEffectBindType>(L, 5))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v57);
				EntityHandle entity27 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time19 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val41);
				objectTranslator.Get(L, 5, out EEffectBindType v58);
				int value28 = MediaPackUtility.MediaPackPlay(v57, entity27, time19, val41, v58);
				LuaRef.xlua_pushinteger(L, value28);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v59);
				EntityHandle entity28 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time20 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val42);
				int value29 = MediaPackUtility.MediaPackPlay(v59, entity28, time20, val42);
				LuaRef.xlua_pushinteger(L, value29);
				return 1;
			}
			if (num == 13 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8) && objectTranslator.Assignable<EEffectBindTarget>(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 13))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v60);
				EntityHandle entity29 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time21 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val43);
				objectTranslator.Get(L, 5, out Vector3 val44);
				objectTranslator.Get(L, 6, out EEffectBindType v61);
				string bindPoint20 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val45);
				objectTranslator.Get(L, 9, out EEffectBindTarget v62);
				Action<IEffect> callback5 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v63);
				float playSpeedRatio3 = (float)LuaRef.lua_tonumber(L, 12);
				bool playAudio2 = LuaRef.lua_toboolean(L, 13);
				int value30 = MediaPackUtility.MediaPackPlay(v60, entity29, time21, val43, val44, v61, bindPoint20, val45, v62, callback5, v63, playSpeedRatio3, playAudio2);
				LuaRef.xlua_pushinteger(L, value30);
				return 1;
			}
			if (num == 12 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8) && objectTranslator.Assignable<EEffectBindTarget>(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 12))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v64);
				EntityHandle entity30 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time22 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val46);
				objectTranslator.Get(L, 5, out Vector3 val47);
				objectTranslator.Get(L, 6, out EEffectBindType v65);
				string bindPoint21 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val48);
				objectTranslator.Get(L, 9, out EEffectBindTarget v66);
				Action<IEffect> callback6 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v67);
				float playSpeedRatio4 = (float)LuaRef.lua_tonumber(L, 12);
				int value31 = MediaPackUtility.MediaPackPlay(v64, entity30, time22, val46, val47, v65, bindPoint21, val48, v66, callback6, v67, playSpeedRatio4);
				LuaRef.xlua_pushinteger(L, value31);
				return 1;
			}
			if (num == 11 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8) && objectTranslator.Assignable<EEffectBindTarget>(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10) && objectTranslator.Assignable<EffectSourceInfo>(L, 11))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v68);
				EntityHandle entity31 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time23 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val49);
				objectTranslator.Get(L, 5, out Vector3 val50);
				objectTranslator.Get(L, 6, out EEffectBindType v69);
				string bindPoint22 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val51);
				objectTranslator.Get(L, 9, out EEffectBindTarget v70);
				Action<IEffect> callback7 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				objectTranslator.Get(L, 11, out EffectSourceInfo v71);
				int value32 = MediaPackUtility.MediaPackPlay(v68, entity31, time23, val49, val50, v69, bindPoint22, val51, v70, callback7, v71);
				LuaRef.xlua_pushinteger(L, value32);
				return 1;
			}
			if (num == 10 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8) && objectTranslator.Assignable<EEffectBindTarget>(L, 9) && objectTranslator.Assignable<Action<IEffect>>(L, 10))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v72);
				EntityHandle entity32 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time24 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val52);
				objectTranslator.Get(L, 5, out Vector3 val53);
				objectTranslator.Get(L, 6, out EEffectBindType v73);
				string bindPoint23 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val54);
				objectTranslator.Get(L, 9, out EEffectBindTarget v74);
				Action<IEffect> callback8 = objectTranslator.GetDelegate<Action<IEffect>>(L, 10);
				int value33 = MediaPackUtility.MediaPackPlay(v72, entity32, time24, val52, val53, v73, bindPoint23, val54, v74, callback8);
				LuaRef.xlua_pushinteger(L, value33);
				return 1;
			}
			if (num == 9 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8) && objectTranslator.Assignable<EEffectBindTarget>(L, 9))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v75);
				EntityHandle entity33 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time25 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val55);
				objectTranslator.Get(L, 5, out Vector3 val56);
				objectTranslator.Get(L, 6, out EEffectBindType v76);
				string bindPoint24 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val57);
				objectTranslator.Get(L, 9, out EEffectBindTarget v77);
				int value34 = MediaPackUtility.MediaPackPlay(v75, entity33, time25, val55, val56, v76, bindPoint24, val57, v77);
				LuaRef.xlua_pushinteger(L, value34);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Vector3>(L, 8))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v78);
				EntityHandle entity34 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time26 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val58);
				objectTranslator.Get(L, 5, out Vector3 val59);
				objectTranslator.Get(L, 6, out EEffectBindType v79);
				string bindPoint25 = Lua.lua_tostring(L, 7);
				objectTranslator.Get(L, 8, out Vector3 val60);
				int value35 = MediaPackUtility.MediaPackPlay(v78, entity34, time26, val58, val59, v79, bindPoint25, val60);
				LuaRef.xlua_pushinteger(L, value35);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v80);
				EntityHandle entity35 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time27 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val61);
				objectTranslator.Get(L, 5, out Vector3 val62);
				objectTranslator.Get(L, 6, out EEffectBindType v81);
				string bindPoint26 = Lua.lua_tostring(L, 7);
				int value36 = MediaPackUtility.MediaPackPlay(v80, entity35, time27, val61, val62, v81, bindPoint26);
				LuaRef.xlua_pushinteger(L, value36);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5) && objectTranslator.Assignable<EEffectBindType>(L, 6))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v82);
				EntityHandle entity36 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time28 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val63);
				objectTranslator.Get(L, 5, out Vector3 val64);
				objectTranslator.Get(L, 6, out EEffectBindType v83);
				int value37 = MediaPackUtility.MediaPackPlay(v82, entity36, time28, val63, val64, v83);
				LuaRef.xlua_pushinteger(L, value37);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<TDMediaPack>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Vector3>(L, 5))
			{
				objectTranslator.Get(L, 1, out TDMediaPack v84);
				EntityHandle entity37 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				float time29 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out Vector3 val65);
				objectTranslator.Get(L, 5, out Vector3 val66);
				int value38 = MediaPackUtility.MediaPackPlay(v84, entity37, time29, val65, val66);
				LuaRef.xlua_pushinteger(L, value38);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.MediaPackPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CustomMediaPackPlay_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EMediaPackBattleEvent>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				objectTranslator.Get(L, 2, out EMediaPackBattleEvent v);
				objectTranslator.Get(L, 3, out Vector3 val);
				int value = MediaPackUtility.CustomMediaPackPlay(entity, v, val);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EMediaPackBattleEvent>(L, 2))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				objectTranslator.Get(L, 2, out EMediaPackBattleEvent v2);
				int value2 = MediaPackUtility.CustomMediaPackPlay(entity2, v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.CustomMediaPackPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AnimatorTimelineEvaluate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				MediaPackUtility.AnimatorTimelineEvaluate(entity, deltaTime);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				MediaPackUtility.AnimatorTimelineEvaluate((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.AnimatorTimelineEvaluate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayEffectEnterWater_xlua_st_(IntPtr L)
	{
		try
		{
			MediaPackUtility.PlayEffectEnterWater((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackPlayOnPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string mediaPackName = Lua.lua_tostring(L, 1);
			float time = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			objectTranslator.Get(L, 4, out Quaternion val2);
			MediaPackUtility.MediaPackPlayOnPosition(mediaPackName, time, val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackPlayWithCustomParam_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string mediaPackName = Lua.lua_tostring(L, 1);
			float time = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			objectTranslator.Get(L, 4, out Vector3 val2);
			objectTranslator.Get(L, 5, out Vector3 val3);
			MediaPackUtility.MediaPackPlayWithCustomParam(mediaPackName, time, val, val2, val3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackRemove_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int effectId = LuaRef.xlua_tointeger(L, 2);
			MediaPackUtility.MediaPackRemove(entity, effectId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackExit_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle handle = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int effectId = LuaRef.xlua_tointeger(L, 2);
			MediaPackUtility.MediaPackExit(handle, effectId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackRebind_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int effectId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out EEffectBindType v);
				MediaPackUtility.MediaPackRebind(bindPoint: Lua.lua_tostring(L, 5), entity: entity, effectId: effectId, pos: val, bindType: v);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<EEffectBindType>(L, 4))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int effectId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val2);
				objectTranslator.Get(L, 4, out EEffectBindType v2);
				MediaPackUtility.MediaPackRebind(entity2, effectId2, val2, v2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				EntityHandle entity3 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int effectId3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				MediaPackUtility.MediaPackRebind(entity3, effectId3, val3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.MediaPackRebind!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeEffectSpeed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				float speed = (float)LuaRef.lua_tonumber(L, 2);
				bool resume = LuaRef.lua_toboolean(L, 3);
				MediaPackUtility.ChangeEffectSpeed(entity, speed, resume);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				float speed2 = (float)LuaRef.lua_tonumber(L, 2);
				MediaPackUtility.ChangeEffectSpeed(entity2, speed2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MediaPackUtility.ChangeEffectSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MediaPackRemoveImmediately_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int effectId = LuaRef.xlua_tointeger(L, 2);
			MediaPackUtility.MediaPackRemoveImmediately(entity, effectId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_AudioPack2CDMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MediaPackUtility.s_AudioPack2CDMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_s_AudioPack2CDMap(IntPtr L)
	{
		try
		{
			MediaPackUtility.s_AudioPack2CDMap = (Dictionary<int, double>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<int, double>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
