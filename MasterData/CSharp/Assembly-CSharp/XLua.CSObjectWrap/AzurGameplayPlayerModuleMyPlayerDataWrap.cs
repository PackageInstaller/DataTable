using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMyPlayerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MyPlayerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 28, 7);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ResetUnitData", _m_ResetUnitData);
		Utils.RegisterFunc(L, -3, "GetIsNewPlayer", _m_GetIsNewPlayer);
		Utils.RegisterFunc(L, -3, "GetFormationHero", _m_GetFormationHero);
		Utils.RegisterFunc(L, -3, "GetPetEntity", _m_GetPetEntity);
		Utils.RegisterFunc(L, -3, "GetHeroEntity", _m_GetHeroEntity);
		Utils.RegisterFunc(L, -3, "GetPlayerMainControl", _m_GetPlayerMainControl);
		Utils.RegisterFunc(L, -3, "GetPlayerIsRidingMount", _m_GetPlayerIsRidingMount);
		Utils.RegisterFunc(L, -3, "GetPlayerIsInRidingFlow", _m_GetPlayerIsInRidingFlow);
		Utils.RegisterFunc(L, -3, "TryGetMountSpeed", _m_TryGetMountSpeed);
		Utils.RegisterFunc(L, -3, "GetIsSwimming", _m_GetIsSwimming);
		Utils.RegisterFunc(L, -3, "GetIsIdle", _m_GetIsIdle);
		Utils.RegisterFunc(L, -3, "GetIsReviveStatus", _m_GetIsReviveStatus);
		Utils.RegisterFunc(L, -3, "GetCurrencyNum", _m_GetCurrencyNum);
		Utils.RegisterFunc(L, -3, "GetActCurrencyNum", _m_GetActCurrencyNum);
		Utils.RegisterFunc(L, -3, "GetElementCurrencyMaxNum", _m_GetElementCurrencyMaxNum);
		Utils.RegisterFunc(L, -3, "SetUnbelievableTime", _m_SetUnbelievableTime);
		Utils.RegisterFunc(L, -3, "IsUnbelievable", _m_IsUnbelievable);
		Utils.RegisterFunc(L, -3, "GetIsSwitchInCd", _m_GetIsSwitchInCd);
		Utils.RegisterFunc(L, -3, "CheckMyPlayerIsMountCD", _m_CheckMyPlayerIsMountCD);
		Utils.RegisterFunc(L, -3, "GetMyPlayerMountCDTime", _m_GetMyPlayerMountCDTime);
		Utils.RegisterFunc(L, -3, "CheckCanSwitchHero", _m_CheckCanSwitchHero);
		Utils.RegisterFunc(L, -3, "IsFormationAce", _m_IsFormationAce);
		Utils.RegisterFunc(L, -3, "GetNextAliveHeroIndex", _m_GetNextAliveHeroIndex);
		Utils.RegisterFunc(L, -3, "ClearSpawnPositionCache", _m_ClearSpawnPositionCache);
		Utils.RegisterFunc(L, -3, "SyncPlayerAttrInfo", _m_SyncPlayerAttrInfo);
		Utils.RegisterFunc(L, -3, "SyncPlayerWardrobeInfo", _m_SyncPlayerWardrobeInfo);
		Utils.RegisterFunc(L, -3, "SyncClothesInfo", _m_SyncClothesInfo);
		Utils.RegisterFunc(L, -3, "GetPlayerWardrobeDataBySex", _m_GetPlayerWardrobeDataBySex);
		Utils.RegisterFunc(L, -3, "SyncHeroAttrInfo", _m_SyncHeroAttrInfo);
		Utils.RegisterFunc(L, -3, "SyncPlayerMapData", _m_SyncPlayerMapData);
		Utils.RegisterFunc(L, -3, "SyncHeroCharData", _m_SyncHeroCharData);
		Utils.RegisterFunc(L, -3, "SyncOneHeroBaseInfo", _m_SyncOneHeroBaseInfo);
		Utils.RegisterFunc(L, -3, "SyncFormationGroupData", _m_SyncFormationGroupData);
		Utils.RegisterFunc(L, -2, "mainControlPosition", _g_get_mainControlPosition);
		Utils.RegisterFunc(L, -2, "mainControlRotation", _g_get_mainControlRotation);
		Utils.RegisterFunc(L, -2, "lastConfirmedPosition", _g_get_lastConfirmedPosition);
		Utils.RegisterFunc(L, -2, "lastConfirmedRotation", _g_get_lastConfirmedRotation);
		Utils.RegisterFunc(L, -2, "playerBirthPos", _g_get_playerBirthPos);
		Utils.RegisterFunc(L, -2, "playerBirthRot", _g_get_playerBirthRot);
		Utils.RegisterFunc(L, -2, "mainControlType", _g_get_mainControlType);
		Utils.RegisterFunc(L, -2, "mainControlEntityId", _g_get_mainControlEntityId);
		Utils.RegisterFunc(L, -2, "formationMainControlIndex", _g_get_formationMainControlIndex);
		Utils.RegisterFunc(L, -2, "isKiBoTransformMainControl", _g_get_isKiBoTransformMainControl);
		Utils.RegisterFunc(L, -2, "isMountMainControl", _g_get_isMountMainControl);
		Utils.RegisterFunc(L, -2, "isFormationMainControl", _g_get_isFormationMainControl);
		Utils.RegisterFunc(L, -2, "isSandTableMainControl", _g_get_isSandTableMainControl);
		Utils.RegisterFunc(L, -2, "reviveStatus", _g_get_reviveStatus);
		Utils.RegisterFunc(L, -2, "petData", _g_get_petData);
		Utils.RegisterFunc(L, -2, "mountData", _g_get_mountData);
		Utils.RegisterFunc(L, -2, "formationHeroes", _g_get_formationHeroes);
		Utils.RegisterFunc(L, -2, "heroDataIds", _g_get_heroDataIds);
		Utils.RegisterFunc(L, -2, "formationSwitchCD", _g_get_formationSwitchCD);
		Utils.RegisterFunc(L, -2, "unbelievableTime", _g_get_unbelievableTime);
		Utils.RegisterFunc(L, -2, "kiBoTransformData", _g_get_kiBoTransformData);
		Utils.RegisterFunc(L, -2, "baseInfoData", _g_get_baseInfoData);
		Utils.RegisterFunc(L, -2, "attData", _g_get_attData);
		Utils.RegisterFunc(L, -2, "avatarData", _g_get_avatarData);
		Utils.RegisterFunc(L, -2, "unlockedClothes", _g_get_unlockedClothes);
		Utils.RegisterFunc(L, -2, "lastSexAvatarData", _g_get_lastSexAvatarData);
		Utils.RegisterFunc(L, -2, "heroData", _g_get_heroData);
		Utils.RegisterFunc(L, -2, "formationData", _g_get_formationData);
		Utils.RegisterFunc(L, -1, "formationMainControlIndex", _s_set_formationMainControlIndex);
		Utils.RegisterFunc(L, -1, "reviveStatus", _s_set_reviveStatus);
		Utils.RegisterFunc(L, -1, "formationHeroes", _s_set_formationHeroes);
		Utils.RegisterFunc(L, -1, "heroDataIds", _s_set_heroDataIds);
		Utils.RegisterFunc(L, -1, "formationSwitchCD", _s_set_formationSwitchCD);
		Utils.RegisterFunc(L, -1, "unbelievableTime", _s_set_unbelievableTime);
		Utils.RegisterFunc(L, -1, "kiBoTransformData", _s_set_kiBoTransformData);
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
				MyPlayerData o = new MyPlayerData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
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
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetUnitData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsNewPlayer(IntPtr L)
	{
		try
		{
			bool isNewPlayer = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsNewPlayer();
			LuaRef.lua_pushboolean(L, isNewPlayer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
			{
				FormationHero formationHero2 = myPlayerData.GetFormationHero();
				objectTranslator.Push(L, formationHero2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int index = LuaRef.xlua_tointeger(L, 2);
					FormationHero formationHero = myPlayerData.GetFormationHero(index);
					objectTranslator.Push(L, formationHero);
					return 1;
				}
				break;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guid = LuaRef.lua_touint64(L, 2);
				FormationHero formationHero3 = myPlayerData.GetFormationHero(guid);
				objectTranslator.Push(L, formationHero3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData.GetFormationHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				EntityHandle petEntity2 = myPlayerData.GetPetEntity();
				objectTranslator.Push(L, petEntity2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int index = LuaRef.xlua_tointeger(L, 2);
					EntityHandle petEntity = myPlayerData.GetPetEntity(index);
					objectTranslator.Push(L, petEntity);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData.GetPetEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				EntityHandle heroEntity2 = myPlayerData.GetHeroEntity();
				objectTranslator.Push(L, heroEntity2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int index = LuaRef.xlua_tointeger(L, 2);
					EntityHandle heroEntity = myPlayerData.GetHeroEntity(index);
					objectTranslator.Push(L, heroEntity);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData.GetHeroEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isMainHero = LuaRef.lua_toboolean(L, 2);
				EntityHandle playerMainControl = myPlayerData.GetPlayerMainControl(isMainHero);
				objectTranslator.Push(L, playerMainControl);
				return 1;
			}
			if (num == 1)
			{
				EntityHandle playerMainControl2 = myPlayerData.GetPlayerMainControl();
				objectTranslator.Push(L, playerMainControl2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData.GetPlayerMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerIsRidingMount(IntPtr L)
	{
		try
		{
			bool playerIsRidingMount = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPlayerIsRidingMount();
			LuaRef.lua_pushboolean(L, playerIsRidingMount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerIsInRidingFlow(IntPtr L)
	{
		try
		{
			bool playerIsInRidingFlow = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPlayerIsInRidingFlow();
			LuaRef.lua_pushboolean(L, playerIsInRidingFlow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetMountSpeed(IntPtr L)
	{
		try
		{
			bool value = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryGetMountSpeed(out var speed);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.lua_pushnumber(L, speed);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSwimming(IntPtr L)
	{
		try
		{
			bool isSwimming = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsSwimming();
			LuaRef.lua_pushboolean(L, isSwimming);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsIdle(IntPtr L)
	{
		try
		{
			bool isIdle = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsIdle();
			LuaRef.lua_pushboolean(L, isIdle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsReviveStatus(IntPtr L)
	{
		try
		{
			bool isReviveStatus = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsReviveStatus();
			LuaRef.lua_pushboolean(L, isReviveStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrencyNum(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int currencyId = LuaRef.xlua_tointeger(L, 2);
			long currencyNum = myPlayerData.GetCurrencyNum(currencyId);
			LuaRef.lua_pushint64(L, currencyNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActCurrencyNum(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int eventId = LuaRef.xlua_tointeger(L, 2);
			int currencyId = LuaRef.xlua_tointeger(L, 3);
			long actCurrencyNum = myPlayerData.GetActCurrencyNum(eventId, currencyId);
			LuaRef.lua_pushint64(L, actCurrencyNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElementCurrencyMaxNum(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int currencyId = LuaRef.xlua_tointeger(L, 2);
			long elementCurrencyMaxNum = myPlayerData.GetElementCurrencyMaxNum(currencyId);
			LuaRef.lua_pushint64(L, elementCurrencyMaxNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUnbelievableTime(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetUnbelievableTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsUnbelievable(IntPtr L)
	{
		try
		{
			bool value = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsUnbelievable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSwitchInCd(IntPtr L)
	{
		try
		{
			bool isSwitchInCd = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsSwitchInCd();
			LuaRef.lua_pushboolean(L, isSwitchInCd);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMyPlayerIsMountCD(IntPtr L)
	{
		try
		{
			bool value = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckMyPlayerIsMountCD();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMyPlayerMountCDTime(IntPtr L)
	{
		try
		{
			double myPlayerMountCDTime = ((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMyPlayerMountCDTime();
			LuaRef.lua_pushnumber(L, myPlayerMountCDTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanSwitchHero(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nextPosIndex = LuaRef.xlua_tointeger(L, 2);
			bool value = myPlayerData.CheckCanSwitchHero(nextPosIndex);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFormationAce(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int ignoreEntityId = LuaRef.xlua_tointeger(L, 2);
				bool value = myPlayerData.IsFormationAce(ignoreEntityId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = myPlayerData.IsFormationAce();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerData.IsFormationAce!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextAliveHeroIndex(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong uid = LuaRef.lua_touint64(L, 2);
			int nextAliveHeroIndex = myPlayerData.GetNextAliveHeroIndex(uid);
			LuaRef.xlua_pushinteger(L, nextAliveHeroIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearSpawnPositionCache(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearSpawnPositionCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerAttrInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			PlayerAttrInfo dataAttrInfos = (PlayerAttrInfo)objectTranslator.GetObject(L, 2, typeof(PlayerAttrInfo));
			myPlayerData.SyncPlayerAttrInfo(dataAttrInfos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerWardrobeInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			PlayerBasicInfo basicInfo = (PlayerBasicInfo)objectTranslator.GetObject(L, 2, typeof(PlayerBasicInfo));
			myPlayerData.SyncPlayerWardrobeInfo(basicInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncClothesInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			SCClothesInfo clothesInfo = (SCClothesInfo)objectTranslator.GetObject(L, 2, typeof(SCClothesInfo));
			myPlayerData.SyncClothesInfo(clothesInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerWardrobeDataBySex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			PlayerWardrobeData playerWardrobeDataBySex = myPlayerData.GetPlayerWardrobeDataBySex(sex);
			objectTranslator.Push(L, playerWardrobeDataBySex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncHeroAttrInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			HeroAttrInfo heroInfo = (HeroAttrInfo)objectTranslator.GetObject(L, 2, typeof(HeroAttrInfo));
			myPlayerData.SyncHeroAttrInfo(heroInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerMapData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			WorldMapPlayer data = (WorldMapPlayer)objectTranslator.GetObject(L, 2, typeof(WorldMapPlayer));
			myPlayerData.SyncPlayerMapData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncHeroCharData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			SCCharDataRsp msgData = (SCCharDataRsp)objectTranslator.GetObject(L, 2, typeof(SCCharDataRsp));
			myPlayerData.SyncHeroCharData(msgData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncOneHeroBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			HeroItemInfo heroInfo = (HeroItemInfo)objectTranslator.GetObject(L, 2, typeof(HeroItemInfo));
			myPlayerData.SyncOneHeroBaseInfo(heroInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncFormationGroupData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			List<GroupManager> data = (List<GroupManager>)objectTranslator.GetObject(L, 2, typeof(List<GroupManager>));
			myPlayerData.SyncFormationGroupData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, myPlayerData.mainControlPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, myPlayerData.mainControlRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastConfirmedPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, myPlayerData.lastConfirmedPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastConfirmedRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, myPlayerData.lastConfirmedRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerBirthPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, myPlayerData.playerBirthPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerBirthRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, myPlayerData.playerBirthRot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.mainControlType);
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
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, myPlayerData.mainControlEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formationMainControlIndex(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, myPlayerData.formationMainControlIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isKiBoTransformMainControl(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, myPlayerData.isKiBoTransformMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMountMainControl(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, myPlayerData.isMountMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFormationMainControl(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, myPlayerData.isFormationMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isSandTableMainControl(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, myPlayerData.isSandTableMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_reviveStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.reviveStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.petData);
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
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.mountData);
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
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.formationHeroes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroDataIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.heroDataIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formationSwitchCD(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, myPlayerData.formationSwitchCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unbelievableTime(IntPtr L)
	{
		try
		{
			MyPlayerData myPlayerData = (MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, myPlayerData.unbelievableTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoTransformData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.kiBoTransformData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseInfoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.baseInfoData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.attData);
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
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.avatarData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unlockedClothes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.unlockedClothes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastSexAvatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.lastSexAvatarData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.heroData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formationData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerData.formationData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_formationMainControlIndex(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).formationMainControlIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_reviveStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerData myPlayerData = (MyPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerReviveStatus v);
			myPlayerData.reviveStatus = v;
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
			((MyPlayerData)objectTranslator.FastGetCSObj(L, 1)).formationHeroes = (Dictionary<int, FormationHero>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, FormationHero>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroDataIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MyPlayerData)objectTranslator.FastGetCSObj(L, 1)).heroDataIds = (List<PlayerFormationDatas>)objectTranslator.GetObject(L, 2, typeof(List<PlayerFormationDatas>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_formationSwitchCD(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).formationSwitchCD = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_unbelievableTime(IntPtr L)
	{
		try
		{
			((MyPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).unbelievableTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoTransformData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MyPlayerData)objectTranslator.FastGetCSObj(L, 1)).kiBoTransformData = (PlayerTransformKiBo)objectTranslator.GetObject(L, 2, typeof(PlayerTransformKiBo));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
