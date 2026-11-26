using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleOtherPlayerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(OtherPlayerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 10, 13);
		Utils.RegisterFunc(L, -3, "GetNowPlayerHeroData", _m_GetNowPlayerHeroData);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ResetUnitData", _m_ResetUnitData);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -2, "mainControlFormationHero", _g_get_mainControlFormationHero);
		Utils.RegisterFunc(L, -2, "mainControlEntityId", _g_get_mainControlEntityId);
		Utils.RegisterFunc(L, -2, "position", _g_get_position);
		Utils.RegisterFunc(L, -2, "rotation", _g_get_rotation);
		Utils.RegisterFunc(L, -2, "playerStatus", _g_get_playerStatus);
		Utils.RegisterFunc(L, -2, "playerName", _g_get_playerName);
		Utils.RegisterFunc(L, -2, "formationHeroes", _g_get_formationHeroes);
		Utils.RegisterFunc(L, -2, "mountData", _g_get_mountData);
		Utils.RegisterFunc(L, -2, "switchInfoData", _g_get_switchInfoData);
		Utils.RegisterFunc(L, -2, "avatarData", _g_get_avatarData);
		Utils.RegisterFunc(L, -1, "mainControlFormationHero", _s_set_mainControlFormationHero);
		Utils.RegisterFunc(L, -1, "mainControlEntityId", _s_set_mainControlEntityId);
		Utils.RegisterFunc(L, -1, "position", _s_set_position);
		Utils.RegisterFunc(L, -1, "rotation", _s_set_rotation);
		Utils.RegisterFunc(L, -1, "petUuid", _s_set_petUuid);
		Utils.RegisterFunc(L, -1, "mountUuid", _s_set_mountUuid);
		Utils.RegisterFunc(L, -1, "mountSkinId", _s_set_mountSkinId);
		Utils.RegisterFunc(L, -1, "playerStatus", _s_set_playerStatus);
		Utils.RegisterFunc(L, -1, "mountStatus", _s_set_mountStatus);
		Utils.RegisterFunc(L, -1, "playerName", _s_set_playerName);
		Utils.RegisterFunc(L, -1, "formationHeroes", _s_set_formationHeroes);
		Utils.RegisterFunc(L, -1, "switchInfoData", _s_set_switchInfoData);
		Utils.RegisterFunc(L, -1, "avatarData", _s_set_avatarData);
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
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				OtherPlayerData o = new OtherPlayerData(LuaRef.xlua_touint(L, 2));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.OtherPlayerData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowPlayerHeroData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			List<PlayerFormationDatas> result = (List<PlayerFormationDatas>)objectTranslator.GetObject(L, 2, typeof(List<PlayerFormationDatas>));
			otherPlayerData.GetNowPlayerHeroData(result);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetUnitData(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetUnitData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Populate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			MapViewOtherPlayerInfo info = (MapViewOtherPlayerInfo)objectTranslator.GetObject(L, 2, typeof(MapViewOtherPlayerInfo));
			otherPlayerData.Populate(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlFormationHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.mainControlFormationHero);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlEntityId(IntPtr L)
	{
		try
		{
			OtherPlayerData otherPlayerData = (OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, otherPlayerData.mainControlEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, otherPlayerData.position);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, otherPlayerData.rotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.playerStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerName(IntPtr L)
	{
		try
		{
			OtherPlayerData otherPlayerData = (OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, otherPlayerData.playerName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formationHeroes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.formationHeroes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.mountData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchInfoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.switchInfoData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, otherPlayerData.avatarData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mainControlFormationHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((OtherPlayerData)objectTranslator.FastGetCSObj(L, 1)).mainControlFormationHero = (OtherPlayerFormationHero)objectTranslator.GetObject(L, 2, typeof(OtherPlayerFormationHero));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mainControlEntityId(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mainControlEntityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			otherPlayerData.position = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			otherPlayerData.rotation = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petUuid(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petUuid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountUuid(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mountUuid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountSkinId(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mountSkinId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playerStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerStatus v);
			otherPlayerData.playerStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OtherPlayerData otherPlayerData = (OtherPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			otherPlayerData.mountStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playerName(IntPtr L)
	{
		try
		{
			((OtherPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playerName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_formationHeroes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((OtherPlayerData)objectTranslator.FastGetCSObj(L, 1)).formationHeroes = (Dictionary<ulong, OtherPlayerFormationHero>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, OtherPlayerFormationHero>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchInfoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((OtherPlayerData)objectTranslator.FastGetCSObj(L, 1)).switchInfoData = (HeroSwitchInfoData)objectTranslator.GetObject(L, 2, typeof(HeroSwitchInfoData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((OtherPlayerData)objectTranslator.FastGetCSObj(L, 1)).avatarData = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
