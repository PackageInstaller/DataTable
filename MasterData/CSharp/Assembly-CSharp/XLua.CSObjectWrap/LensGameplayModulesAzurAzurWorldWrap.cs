using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurAzurWorldWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AzurWorld);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 13, 2);
		Utils.RegisterFunc(L, -3, "CreateWorld", _m_CreateWorld);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -3, "Exit", _m_Exit);
		Utils.RegisterFunc(L, -3, "GetWorldNode", _m_GetWorldNode);
		Utils.RegisterFunc(L, -3, "GetAzurNode", _m_GetAzurNode);
		Utils.RegisterFunc(L, -3, "SetEntityAttachToNode", _m_SetEntityAttachToNode);
		Utils.RegisterFunc(L, -3, "SetWorldInstanceAttachToNode", _m_SetWorldInstanceAttachToNode);
		Utils.RegisterFunc(L, -3, "SetGameObjectAttachToNode", _m_SetGameObjectAttachToNode);
		Utils.RegisterFunc(L, -3, "SetEntityDeattach", _m_SetEntityDeattach);
		Utils.RegisterFunc(L, -3, "SetWorldInstanceDetachFrom", _m_SetWorldInstanceDetachFrom);
		Utils.RegisterFunc(L, -3, "SetGameobjectDeattach", _m_SetGameobjectDeattach);
		Utils.RegisterFunc(L, -3, "SetNodeVisible", _m_SetNodeVisible);
		Utils.RegisterFunc(L, -3, "SetAllNodeVisible", _m_SetAllNodeVisible);
		Utils.RegisterFunc(L, -3, "PauseWorld", _m_PauseWorld);
		Utils.RegisterFunc(L, -3, "ResumeWorld", _m_ResumeWorld);
		Utils.RegisterFunc(L, -2, "RootNode", _g_get_RootNode);
		Utils.RegisterFunc(L, -2, "inGame", _g_get_inGame);
		Utils.RegisterFunc(L, -2, "worldTimer", _g_get_worldTimer);
		Utils.RegisterFunc(L, -2, "CurWorldId", _g_get_CurWorldId);
		Utils.RegisterFunc(L, -2, "PreWorldId", _g_get_PreWorldId);
		Utils.RegisterFunc(L, -2, "WorldStarted", _g_get_WorldStarted);
		Utils.RegisterFunc(L, -2, "OnlineMode", _g_get_OnlineMode);
		Utils.RegisterFunc(L, -2, "IsMulitPlayerOnlineMode", _g_get_IsMulitPlayerOnlineMode);
		Utils.RegisterFunc(L, -2, "IsWorldmapObjectNeedSync", _g_get_IsWorldmapObjectNeedSync);
		Utils.RegisterFunc(L, -2, "m_bFirstEnterGame", _g_get_m_bFirstEnterGame);
		Utils.RegisterFunc(L, -2, "Play", _g_get_Play);
		Utils.RegisterFunc(L, -1, "m_bFirstEnterGame", _s_set_m_bFirstEnterGame);
		Utils.RegisterFunc(L, -1, "Play", _s_set_Play);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 135, 0);
		Utils.RegisterFunc(L, -4, "Create", _m_Create_xlua_st_);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
		Utils.RegisterFunc(L, -2, "WorldCreated", _g_get_WorldCreated);
		Utils.RegisterFunc(L, -2, "IsExiting", _g_get_IsExiting);
		Utils.RegisterFunc(L, -2, "proxyCenter", _g_get_proxyCenter);
		Utils.RegisterFunc(L, -2, "service", _g_get_service);
		Utils.RegisterFunc(L, -2, "unitMatrix", _g_get_unitMatrix);
		Utils.RegisterFunc(L, -2, "WorldElapseMgr", _g_get_WorldElapseMgr);
		Utils.RegisterFunc(L, -2, "GraphOwnerMgr", _g_get_GraphOwnerMgr);
		Utils.RegisterFunc(L, -2, "EngineFunctionWrapMgr", _g_get_EngineFunctionWrapMgr);
		Utils.RegisterFunc(L, -2, "AbsMgr", _g_get_AbsMgr);
		Utils.RegisterFunc(L, -2, "GamePermission", _g_get_GamePermission);
		Utils.RegisterFunc(L, -2, "HUDMgr", _g_get_HUDMgr);
		Utils.RegisterFunc(L, -2, "screenHudMgr", _g_get_screenHudMgr);
		Utils.RegisterFunc(L, -2, "WorldCameraMgr", _g_get_WorldCameraMgr);
		Utils.RegisterFunc(L, -2, "MontageMgr", _g_get_MontageMgr);
		Utils.RegisterFunc(L, -2, "WorldInstanceMgr", _g_get_WorldInstanceMgr);
		Utils.RegisterFunc(L, -2, "AOI", _g_get_AOI);
		Utils.RegisterFunc(L, -2, "worldUnitMgr", _g_get_worldUnitMgr);
		Utils.RegisterFunc(L, -2, "breakableItemMgr", _g_get_breakableItemMgr);
		Utils.RegisterFunc(L, -2, "WorldMapMgr", _g_get_WorldMapMgr);
		Utils.RegisterFunc(L, -2, "worldNpcMgr", _g_get_worldNpcMgr);
		Utils.RegisterFunc(L, -2, "AirWallRepatriateMgr", _g_get_AirWallRepatriateMgr);
		Utils.RegisterFunc(L, -2, "actWaitMgr", _g_get_actWaitMgr);
		Utils.RegisterFunc(L, -2, "processMgr", _g_get_processMgr);
		Utils.RegisterFunc(L, -2, "playerMgr", _g_get_playerMgr);
		Utils.RegisterFunc(L, -2, "visbleMgr", _g_get_visbleMgr);
		Utils.RegisterFunc(L, -2, "avatarMgr", _g_get_avatarMgr);
		Utils.RegisterFunc(L, -2, "formationMgr", _g_get_formationMgr);
		Utils.RegisterFunc(L, -2, "mountMgr", _g_get_mountMgr);
		Utils.RegisterFunc(L, -2, "positionMgr", _g_get_positionMgr);
		Utils.RegisterFunc(L, -2, "heroMgr", _g_get_heroMgr);
		Utils.RegisterFunc(L, -2, "petMgr", _g_get_petMgr);
		Utils.RegisterFunc(L, -2, "buffMgr", _g_get_buffMgr);
		Utils.RegisterFunc(L, -2, "PuzzleMgr", _g_get_PuzzleMgr);
		Utils.RegisterFunc(L, -2, "TaskMgr", _g_get_TaskMgr);
		Utils.RegisterFunc(L, -2, "JourneyMgr", _g_get_JourneyMgr);
		Utils.RegisterFunc(L, -2, "HomeMgr", _g_get_HomeMgr);
		Utils.RegisterFunc(L, -2, "HomeDormMgr", _g_get_HomeDormMgr);
		Utils.RegisterFunc(L, -2, "HomeDormPlayMgr", _g_get_HomeDormPlayMgr);
		Utils.RegisterFunc(L, -2, "ActivityManager", _g_get_ActivityManager);
		Utils.RegisterFunc(L, -2, "EcologyMgr", _g_get_EcologyMgr);
		Utils.RegisterFunc(L, -2, "StaminaChestMgr", _g_get_StaminaChestMgr);
		Utils.RegisterFunc(L, -2, "BossFirstChestMgr", _g_get_BossFirstChestMgr);
		Utils.RegisterFunc(L, -2, "DungeonMgr", _g_get_DungeonMgr);
		Utils.RegisterFunc(L, -2, "ChallengeMgr", _g_get_ChallengeMgr);
		Utils.RegisterFunc(L, -2, "RVOMgr", _g_get_RVOMgr);
		Utils.RegisterFunc(L, -2, "CommonActionFactory", _g_get_CommonActionFactory);
		Utils.RegisterFunc(L, -2, "STPMgr", _g_get_STPMgr);
		Utils.RegisterFunc(L, -2, "EMPMgr", _g_get_EMPMgr);
		Utils.RegisterFunc(L, -2, "EEPMgr", _g_get_EEPMgr);
		Utils.RegisterFunc(L, -2, "EnemyGroupMgr", _g_get_EnemyGroupMgr);
		Utils.RegisterFunc(L, -2, "DropItemMgr", _g_get_DropItemMgr);
		Utils.RegisterFunc(L, -2, "ItemCdMgr", _g_get_ItemCdMgr);
		Utils.RegisterFunc(L, -2, "SceneEffectHelper", _g_get_SceneEffectHelper);
		Utils.RegisterFunc(L, -2, "ConditionMgr", _g_get_ConditionMgr);
		Utils.RegisterFunc(L, -2, "StatisticPointMgr", _g_get_StatisticPointMgr);
		Utils.RegisterFunc(L, -2, "FeatureControlMgr", _g_get_FeatureControlMgr);
		Utils.RegisterFunc(L, -2, "ShortcutGuidePcMgr", _g_get_ShortcutGuidePcMgr);
		Utils.RegisterFunc(L, -2, "RewardMsgMgr", _g_get_RewardMsgMgr);
		Utils.RegisterFunc(L, -2, "PlayableUnitMgr", _g_get_PlayableUnitMgr);
		Utils.RegisterFunc(L, -2, "ScanMgr", _g_get_ScanMgr);
		Utils.RegisterFunc(L, -2, "RedDotMgr", _g_get_RedDotMgr);
		Utils.RegisterFunc(L, -2, "RandomEvtMgr", _g_get_RandomEvtMgr);
		Utils.RegisterFunc(L, -2, "photoMgr", _g_get_photoMgr);
		Utils.RegisterFunc(L, -2, "fishingMgr", _g_get_fishingMgr);
		Utils.RegisterFunc(L, -2, "PamiMgr", _g_get_PamiMgr);
		Utils.RegisterFunc(L, -2, "ScreenGuideMgr", _g_get_ScreenGuideMgr);
		Utils.RegisterFunc(L, -2, "StoryMgr", _g_get_StoryMgr);
		Utils.RegisterFunc(L, -2, "OnLookTimelineMgr", _g_get_OnLookTimelineMgr);
		Utils.RegisterFunc(L, -2, "NpcDialogMgr", _g_get_NpcDialogMgr);
		Utils.RegisterFunc(L, -2, "DormProcessMgr", _g_get_DormProcessMgr);
		Utils.RegisterFunc(L, -2, "UIBattleDataMgr", _g_get_UIBattleDataMgr);
		Utils.RegisterFunc(L, -2, "FreedomDialogMgr", _g_get_FreedomDialogMgr);
		Utils.RegisterFunc(L, -2, "InsertionDialogueCoordinator", _g_get_InsertionDialogueCoordinator);
		Utils.RegisterFunc(L, -2, "WeatherMgr", _g_get_WeatherMgr);
		Utils.RegisterFunc(L, -2, "InteractMgr", _g_get_InteractMgr);
		Utils.RegisterFunc(L, -2, "ScreenUIMgr", _g_get_ScreenUIMgr);
		Utils.RegisterFunc(L, -2, "KiBoDuelSceneMgr", _g_get_KiBoDuelSceneMgr);
		Utils.RegisterFunc(L, -2, "KiboDuelArenaMgr", _g_get_KiboDuelArenaMgr);
		Utils.RegisterFunc(L, -2, "NestCoopKiboDuelMgr", _g_get_NestCoopKiboDuelMgr);
		Utils.RegisterFunc(L, -2, "kiboRingSimulatorSceneMgr", _g_get_kiboRingSimulatorSceneMgr);
		Utils.RegisterFunc(L, -2, "FunctionModuleForbidMgr", _g_get_FunctionModuleForbidMgr);
		Utils.RegisterFunc(L, -2, "MapMgr", _g_get_MapMgr);
		Utils.RegisterFunc(L, -2, "PetCatchManagerMgr", _g_get_PetCatchManagerMgr);
		Utils.RegisterFunc(L, -2, "rogueMgr", _g_get_rogueMgr);
		Utils.RegisterFunc(L, -2, "traceMgr", _g_get_traceMgr);
		Utils.RegisterFunc(L, -2, "AreaTriggerBuffMgr", _g_get_AreaTriggerBuffMgr);
		Utils.RegisterFunc(L, -2, "AreaTriggerActionMgr", _g_get_AreaTriggerActionMgr);
		Utils.RegisterFunc(L, -2, "WorldUnitGroupManager", _g_get_WorldUnitGroupManager);
		Utils.RegisterFunc(L, -2, "MultipleDungeonMgr", _g_get_MultipleDungeonMgr);
		Utils.RegisterFunc(L, -2, "MusicGameMgr", _g_get_MusicGameMgr);
		Utils.RegisterFunc(L, -2, "UIRestoreMgr", _g_get_UIRestoreMgr);
		Utils.RegisterFunc(L, -2, "uiCommonDataMgr", _g_get_uiCommonDataMgr);
		Utils.RegisterFunc(L, -2, "AreaCheckMgr", _g_get_AreaCheckMgr);
		Utils.RegisterFunc(L, -2, "DialogueInteractMgr", _g_get_DialogueInteractMgr);
		Utils.RegisterFunc(L, -2, "KiboDuelSystemMgr", _g_get_KiboDuelSystemMgr);
		Utils.RegisterFunc(L, -2, "KiboDuelSystemSceneMgr", _g_get_KiboDuelSystemSceneMgr);
		Utils.RegisterFunc(L, -2, "NestCoopMgr", _g_get_NestCoopMgr);
		Utils.RegisterFunc(L, -2, "MultiTeamMgr", _g_get_MultiTeamMgr);
		Utils.RegisterFunc(L, -2, "IntegrateMgr", _g_get_IntegrateMgr);
		Utils.RegisterFunc(L, -2, "BagMgr", _g_get_BagMgr);
		Utils.RegisterFunc(L, -2, "SoulEssenceMgr", _g_get_SoulEssenceMgr);
		Utils.RegisterFunc(L, -2, "AccessoryMgr", _g_get_AccessoryMgr);
		Utils.RegisterFunc(L, -2, "ItemMgr", _g_get_ItemMgr);
		Utils.RegisterFunc(L, -2, "PriorityQueueManager", _g_get_PriorityQueueManager);
		Utils.RegisterFunc(L, -2, "FlymsgManager", _g_get_FlymsgManager);
		Utils.RegisterFunc(L, -2, "MythicalPetFlymsgMgr", _g_get_MythicalPetFlymsgMgr);
		Utils.RegisterFunc(L, -2, "ChatMgr", _g_get_ChatMgr);
		Utils.RegisterFunc(L, -2, "areaManager", _g_get_areaManager);
		Utils.RegisterFunc(L, -2, "popperPartyMgr", _g_get_popperPartyMgr);
		Utils.RegisterFunc(L, -2, "SpecialMonsterHudManager", _g_get_SpecialMonsterHudManager);
		Utils.RegisterFunc(L, -2, "abbysManager", _g_get_abbysManager);
		Utils.RegisterFunc(L, -2, "GachaMgr", _g_get_GachaMgr);
		Utils.RegisterFunc(L, -2, "KiboArenaSystemMgr", _g_get_KiboArenaSystemMgr);
		Utils.RegisterFunc(L, -2, "scenarioManager", _g_get_scenarioManager);
		Utils.RegisterFunc(L, -2, "CommonTimeManager", _g_get_CommonTimeManager);
		Utils.RegisterFunc(L, -2, "RewardManager", _g_get_RewardManager);
		Utils.RegisterFunc(L, -2, "PlayTimerManager", _g_get_PlayTimerManager);
		Utils.RegisterFunc(L, -2, "DungeonEntrustManager", _g_get_DungeonEntrustManager);
		Utils.RegisterFunc(L, -2, "abyssMgr", _g_get_abyssMgr);
		Utils.RegisterFunc(L, -2, "culTrialMgr", _g_get_culTrialMgr);
		Utils.RegisterFunc(L, -2, "QuickItemMgr", _g_get_QuickItemMgr);
		Utils.RegisterFunc(L, -2, "giftMgr", _g_get_giftMgr);
		Utils.RegisterFunc(L, -2, "guideMgr", _g_get_guideMgr);
		Utils.RegisterFunc(L, -2, "MultiPlayerCityMgr", _g_get_MultiPlayerCityMgr);
		Utils.RegisterFunc(L, -2, "MallMgr", _g_get_MallMgr);
		Utils.RegisterFunc(L, -2, "ManagedBattleMgr", _g_get_ManagedBattleMgr);
		Utils.RegisterFunc(L, -2, "SettingManager", _g_get_SettingManager);
		Utils.RegisterFunc(L, -2, "JumpMgr", _g_get_JumpMgr);
		Utils.RegisterFunc(L, -2, "FriendManager", _g_get_FriendManager);
		Utils.RegisterFunc(L, -2, "LeftHudFocusMgr", _g_get_LeftHudFocusMgr);
		Utils.RegisterFunc(L, -2, "AnniversaryManager", _g_get_AnniversaryManager);
		Utils.RegisterFunc(L, -2, "kiboFollowManager", _g_get_kiboFollowManager);
		Utils.RegisterFunc(L, -2, "KiboAreaManager", _g_get_KiboAreaManager);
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
				AzurWorld o = new AzurWorld();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld o = AzurWorld.Create();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorld(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateWorld();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Exit(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			string nodeName = Lua.lua_tostring(L, 2);
			Transform worldNode = azurWorld.GetWorldNode(nodeName);
			objectTranslator.Push(L, worldNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAzurNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			string nodeName = Lua.lua_tostring(L, 2);
			AzurNode azurNode = azurWorld.GetAzurNode(nodeName);
			objectTranslator.Push(L, azurNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityAttachToNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string nodeName = Lua.lua_tostring(L, 3);
				bool setParent = LuaRef.lua_toboolean(L, 4);
				azurWorld.SetEntityAttachToNode(handle, nodeName, setParent);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				EntityHandle handle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string nodeName2 = Lua.lua_tostring(L, 3);
				azurWorld.SetEntityAttachToNode(handle2, nodeName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetEntityAttachToNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInstanceAttachToNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<WorldInstance>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				WorldInstance worldInstance = (WorldInstance)objectTranslator.GetObject(L, 2, typeof(WorldInstance));
				string nodeName = Lua.lua_tostring(L, 3);
				bool setParent = LuaRef.lua_toboolean(L, 4);
				azurWorld.SetWorldInstanceAttachToNode(worldInstance, nodeName, setParent);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<WorldInstance>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				WorldInstance worldInstance2 = (WorldInstance)objectTranslator.GetObject(L, 2, typeof(WorldInstance));
				string nodeName2 = Lua.lua_tostring(L, 3);
				azurWorld.SetWorldInstanceAttachToNode(worldInstance2, nodeName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetWorldInstanceAttachToNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGameObjectAttachToNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<GameObject>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				string nodeName = Lua.lua_tostring(L, 3);
				bool setParent = LuaRef.lua_toboolean(L, 4);
				azurWorld.SetGameObjectAttachToNode(go, nodeName, setParent);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				GameObject go2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				string nodeName2 = Lua.lua_tostring(L, 3);
				azurWorld.SetGameObjectAttachToNode(go2, nodeName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetGameObjectAttachToNode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityDeattach(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int entityId = LuaRef.xlua_tointeger(L, 2);
				string nodeName = Lua.lua_tostring(L, 3);
				bool refresh = LuaRef.lua_toboolean(L, 4);
				azurWorld.SetEntityDeattach(entityId, nodeName, refresh);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				int entityId2 = LuaRef.xlua_tointeger(L, 2);
				string nodeName2 = Lua.lua_tostring(L, 3);
				azurWorld.SetEntityDeattach(entityId2, nodeName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetEntityDeattach!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInstanceDetachFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<WorldInstance>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				WorldInstance worldInstance = (WorldInstance)objectTranslator.GetObject(L, 2, typeof(WorldInstance));
				string nodeName = Lua.lua_tostring(L, 3);
				bool refresh = LuaRef.lua_toboolean(L, 4);
				azurWorld.SetWorldInstanceDetachFrom(worldInstance, nodeName, refresh);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<WorldInstance>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				WorldInstance worldInstance2 = (WorldInstance)objectTranslator.GetObject(L, 2, typeof(WorldInstance));
				string nodeName2 = Lua.lua_tostring(L, 3);
				azurWorld.SetWorldInstanceDetachFrom(worldInstance2, nodeName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetWorldInstanceDetachFrom!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGameobjectDeattach(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			string nodeName = Lua.lua_tostring(L, 3);
			azurWorld.SetGameobjectDeattach(go, nodeName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNodeVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string nodeName = Lua.lua_tostring(L, 2);
				bool visible = LuaRef.lua_toboolean(L, 3);
				int nodeType = LuaRef.xlua_tointeger(L, 4);
				azurWorld.SetNodeVisible(nodeName, visible, nodeType);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<WorldConst.EAzurWorldNodeHideType>(L, 4))
			{
				string nodeName2 = Lua.lua_tostring(L, 2);
				bool visible2 = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out WorldConst.EAzurWorldNodeHideType v);
				azurWorld.SetNodeVisible(nodeName2, visible2, v);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string nodeName3 = Lua.lua_tostring(L, 2);
				bool visible3 = LuaRef.lua_toboolean(L, 3);
				azurWorld.SetNodeVisible(nodeName3, visible3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetNodeVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllNodeVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<WorldConst.EAzurWorldNodeHideType>(L, 3))
			{
				bool visible = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out WorldConst.EAzurWorldNodeHideType v);
				azurWorld.SetAllNodeVisible(visible, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool visible2 = LuaRef.lua_toboolean(L, 2);
				azurWorld.SetAllNodeVisible(visible2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.AzurWorld.SetAllNodeVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PauseWorld(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PauseWorld();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeWorld(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResumeWorld();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldCreated(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AzurWorld.WorldCreated);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsExiting(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AzurWorld.IsExiting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RootNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurWorld.RootNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inGame(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurWorld.inGame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldTimer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurWorld.worldTimer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurWorldId(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, azurWorld.CurWorldId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PreWorldId(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, azurWorld.PreWorldId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldStarted(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurWorld.WorldStarted);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnlineMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurWorld.OnlineMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsMulitPlayerOnlineMode(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurWorld.IsMulitPlayerOnlineMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsWorldmapObjectNeedSync(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurWorld.IsWorldmapObjectNeedSync);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_proxyCenter(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.proxyCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_service(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.service);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitMatrix(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.unitMatrix);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldElapseMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WorldElapseMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GraphOwnerMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.GraphOwnerMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EngineFunctionWrapMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.EngineFunctionWrapMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AbsMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AbsMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GamePermission(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.GamePermission);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HUDMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.HUDMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_screenHudMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.screenHudMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldCameraMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WorldCameraMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MontageMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MontageMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldInstanceMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WorldInstanceMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOI(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AOI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldUnitMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.worldUnitMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakableItemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.breakableItemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldMapMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WorldMapMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldNpcMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.worldNpcMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AirWallRepatriateMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AirWallRepatriateMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_actWaitMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.actWaitMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_processMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.processMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.playerMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_visbleMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.visbleMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.avatarMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formationMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.formationMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.mountMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_positionMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.positionMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.heroMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.petMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buffMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.buffMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PuzzleMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PuzzleMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TaskMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.TaskMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_JourneyMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.JourneyMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.HomeMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeDormMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.HomeDormMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeDormPlayMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.HomeDormPlayMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActivityManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ActivityManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EcologyMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.EcologyMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StaminaChestMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.StaminaChestMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BossFirstChestMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.BossFirstChestMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DungeonMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.DungeonMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ChallengeMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ChallengeMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RVOMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.RVOMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CommonActionFactory(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.CommonActionFactory);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_STPMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.STPMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EMPMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.EMPMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EEPMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.EEPMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnemyGroupMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.EnemyGroupMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DropItemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.DropItemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ItemCdMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ItemCdMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SceneEffectHelper(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.SceneEffectHelper);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ConditionMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ConditionMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StatisticPointMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.StatisticPointMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FeatureControlMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.FeatureControlMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ShortcutGuidePcMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ShortcutGuidePcMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RewardMsgMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.RewardMsgMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayableUnitMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PlayableUnitMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ScanMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ScanMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RedDotMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.RedDotMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RandomEvtMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.RandomEvtMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_photoMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.photoMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fishingMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.fishingMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PamiMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PamiMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ScreenGuideMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ScreenGuideMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StoryMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.StoryMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnLookTimelineMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.OnLookTimelineMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NpcDialogMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.NpcDialogMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DormProcessMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.DormProcessMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UIBattleDataMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.UIBattleDataMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FreedomDialogMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.FreedomDialogMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InsertionDialogueCoordinator(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.InsertionDialogueCoordinator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WeatherMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WeatherMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InteractMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.InteractMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ScreenUIMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ScreenUIMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiBoDuelSceneMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiBoDuelSceneMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiboDuelArenaMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiboDuelArenaMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NestCoopKiboDuelMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.NestCoopKiboDuelMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiboRingSimulatorSceneMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.kiboRingSimulatorSceneMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FunctionModuleForbidMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.FunctionModuleForbidMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MapMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MapMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetCatchManagerMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PetCatchManagerMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rogueMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.rogueMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_traceMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.traceMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AreaTriggerBuffMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AreaTriggerBuffMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AreaTriggerActionMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AreaTriggerActionMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldUnitGroupManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.WorldUnitGroupManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultipleDungeonMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MultipleDungeonMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MusicGameMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MusicGameMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UIRestoreMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.UIRestoreMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiCommonDataMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.uiCommonDataMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AreaCheckMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AreaCheckMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DialogueInteractMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.DialogueInteractMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiboDuelSystemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiboDuelSystemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiboDuelSystemSceneMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiboDuelSystemSceneMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NestCoopMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.NestCoopMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultiTeamMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MultiTeamMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IntegrateMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.IntegrateMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BagMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.BagMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SoulEssenceMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.SoulEssenceMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AccessoryMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AccessoryMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ItemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ItemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PriorityQueueManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PriorityQueueManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FlymsgManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.FlymsgManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MythicalPetFlymsgMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MythicalPetFlymsgMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ChatMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ChatMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_areaManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.areaManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_popperPartyMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.popperPartyMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SpecialMonsterHudManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.SpecialMonsterHudManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_abbysManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.abbysManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GachaMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.GachaMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiboArenaSystemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiboArenaSystemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scenarioManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.scenarioManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CommonTimeManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.CommonTimeManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RewardManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.RewardManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayTimerManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.PlayTimerManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DungeonEntrustManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.DungeonEntrustManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_abyssMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.abyssMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_culTrialMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.culTrialMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_QuickItemMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.QuickItemMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_giftMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.giftMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guideMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.guideMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultiPlayerCityMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MultiPlayerCityMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MallMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.MallMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ManagedBattleMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.ManagedBattleMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SettingManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.SettingManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_JumpMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.JumpMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FriendManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.FriendManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LeftHudFocusMgr(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.LeftHudFocusMgr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AnniversaryManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.AnniversaryManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiboFollowManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.kiboFollowManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KiboAreaManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AzurWorld.KiboAreaManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_bFirstEnterGame(IntPtr L)
	{
		try
		{
			AzurWorld azurWorld = (AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurWorld.m_bFirstEnterGame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Play(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurWorld azurWorld = (AzurWorld)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurWorld.Play);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_bFirstEnterGame(IntPtr L)
	{
		try
		{
			((AzurWorld)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_bFirstEnterGame = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Play(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AzurWorld)objectTranslator.FastGetCSObj(L, 1)).Play = (AzurPlay)objectTranslator.GetObject(L, 2, typeof(AzurPlay));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
