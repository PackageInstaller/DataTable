using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Home;
using Lens.Gameplay.Home.Crop;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_InteractWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Interact);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 16, 16);
		Utils.RegisterFunc(L, -3, "GetPlayerRelativeGridPos", _m_GetPlayerRelativeGridPos);
		Utils.RegisterFunc(L, -3, "GetPlayerRelativeGridId", _m_GetPlayerRelativeGridId);
		Utils.RegisterFunc(L, -3, "SetHomeMainModeDirty", _m_SetHomeMainModeDirty);
		Utils.RegisterFunc(L, -3, "GetIsInteractingBuild", _m_GetIsInteractingBuild);
		Utils.RegisterFunc(L, -3, "ResetInteractData", _m_ResetInteractData);
		Utils.RegisterFunc(L, -3, "ResetHeroWateringData", _m_ResetHeroWateringData);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractBlockId", _m_GetCurrentInteractBlockId);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractGridId", _m_GetCurrentInteractGridId);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractBuildGuid", _m_GetCurrentInteractBuildGuid);
		Utils.RegisterFunc(L, -3, "IsCurrentInteractPet", _m_IsCurrentInteractPet);
		Utils.RegisterFunc(L, -3, "ClearCurrentInteract", _m_ClearCurrentInteract);
		Utils.RegisterFunc(L, -3, "GetCurrentHomeMainMode", _m_GetCurrentHomeMainMode);
		Utils.RegisterFunc(L, -3, "ReqLocateBuilding", _m_ReqLocateBuilding);
		Utils.RegisterFunc(L, -3, "DoHomeWorkEvent", _m_DoHomeWorkEvent);
		Utils.RegisterFunc(L, -3, "TryInvokePlow", _m_TryInvokePlow);
		Utils.RegisterFunc(L, -3, "OnPlowingField", _m_OnPlowingField);
		Utils.RegisterFunc(L, -3, "InvokePlow", _m_InvokePlow);
		Utils.RegisterFunc(L, -3, "TryInvokeRetireFarmland", _m_TryInvokeRetireFarmland);
		Utils.RegisterFunc(L, -3, "InvokeRetireFarmland", _m_InvokeRetireFarmland);
		Utils.RegisterFunc(L, -3, "CastHomeSkillOfSwingHoe", _m_CastHomeSkillOfSwingHoe);
		Utils.RegisterFunc(L, -3, "FastPlowForGm", _m_FastPlowForGm);
		Utils.RegisterFunc(L, -3, "FastPlantForGm", _m_FastPlantForGm);
		Utils.RegisterFunc(L, -3, "SetFarmLandSelectGridIsActive", _m_SetFarmLandSelectGridIsActive);
		Utils.RegisterFunc(L, -3, "SetFarmLandSelectGridPosAndSize", _m_SetFarmLandSelectGridPosAndSize);
		Utils.RegisterFunc(L, -3, "SetFarmLandSelectGridState", _m_SetFarmLandSelectGridState);
		Utils.RegisterFunc(L, -3, "AddFarmLandNxNInteractInfo", _m_AddFarmLandNxNInteractInfo);
		Utils.RegisterFunc(L, -3, "RemoveFarmLandNxNInteractInfo", _m_RemoveFarmLandNxNInteractInfo);
		Utils.RegisterFunc(L, -3, "GetFarmlandBuildGuidByBuildNode2DPos", _m_GetFarmlandBuildGuidByBuildNode2DPos);
		Utils.RegisterFunc(L, -3, "GetFollowerBuildGuidList", _m_GetFollowerBuildGuidList);
		Utils.RegisterFunc(L, -2, "lastInteractBlockIdWithPlayer", _g_get_lastInteractBlockIdWithPlayer);
		Utils.RegisterFunc(L, -2, "currInteractBuildGuid", _g_get_currInteractBuildGuid);
		Utils.RegisterFunc(L, -2, "currInteractIsPet", _g_get_currInteractIsPet);
		Utils.RegisterFunc(L, -2, "CropBuildGuidOfCropInteract", _g_get_CropBuildGuidOfCropInteract);
		Utils.RegisterFunc(L, -2, "SeedItemIdOfCropInteract", _g_get_SeedItemIdOfCropInteract);
		Utils.RegisterFunc(L, -2, "selectSeedItemId", _g_get_selectSeedItemId);
		Utils.RegisterFunc(L, -2, "buildGuildOfWaterInteract", _g_get_buildGuildOfWaterInteract);
		Utils.RegisterFunc(L, -2, "targetOperationBuildGuid", _g_get_targetOperationBuildGuid);
		Utils.RegisterFunc(L, -2, "targetOperationBlockId", _g_get_targetOperationBlockId);
		Utils.RegisterFunc(L, -2, "targetOperationGridId", _g_get_targetOperationGridId);
		Utils.RegisterFunc(L, -2, "curHomeMainMode", _g_get_curHomeMainMode);
		Utils.RegisterFunc(L, -2, "ShowBlockLight", _g_get_ShowBlockLight);
		Utils.RegisterFunc(L, -2, "followerBuildGuidListOfCropInteract", _g_get_followerBuildGuidListOfCropInteract);
		Utils.RegisterFunc(L, -2, "targetPlowFieldTypeId", _g_get_targetPlowFieldTypeId);
		Utils.RegisterFunc(L, -2, "isNxNFarmLandConditionMet", _g_get_isNxNFarmLandConditionMet);
		Utils.RegisterFunc(L, -2, "nxnFarmLandConditionNotMetReason", _g_get_nxnFarmLandConditionNotMetReason);
		Utils.RegisterFunc(L, -1, "lastInteractBlockIdWithPlayer", _s_set_lastInteractBlockIdWithPlayer);
		Utils.RegisterFunc(L, -1, "currInteractBuildGuid", _s_set_currInteractBuildGuid);
		Utils.RegisterFunc(L, -1, "currInteractIsPet", _s_set_currInteractIsPet);
		Utils.RegisterFunc(L, -1, "CropBuildGuidOfCropInteract", _s_set_CropBuildGuidOfCropInteract);
		Utils.RegisterFunc(L, -1, "SeedItemIdOfCropInteract", _s_set_SeedItemIdOfCropInteract);
		Utils.RegisterFunc(L, -1, "selectSeedItemId", _s_set_selectSeedItemId);
		Utils.RegisterFunc(L, -1, "buildGuildOfWaterInteract", _s_set_buildGuildOfWaterInteract);
		Utils.RegisterFunc(L, -1, "targetOperationBuildGuid", _s_set_targetOperationBuildGuid);
		Utils.RegisterFunc(L, -1, "targetOperationBlockId", _s_set_targetOperationBlockId);
		Utils.RegisterFunc(L, -1, "targetOperationGridId", _s_set_targetOperationGridId);
		Utils.RegisterFunc(L, -1, "curHomeMainMode", _s_set_curHomeMainMode);
		Utils.RegisterFunc(L, -1, "ShowBlockLight", _s_set_ShowBlockLight);
		Utils.RegisterFunc(L, -1, "followerBuildGuidListOfCropInteract", _s_set_followerBuildGuidListOfCropInteract);
		Utils.RegisterFunc(L, -1, "targetPlowFieldTypeId", _s_set_targetPlowFieldTypeId);
		Utils.RegisterFunc(L, -1, "isNxNFarmLandConditionMet", _s_set_isNxNFarmLandConditionMet);
		Utils.RegisterFunc(L, -1, "nxnFarmLandConditionNotMetReason", _s_set_nxnFarmLandConditionNotMetReason);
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
				HomeModule_Interact o = new HomeModule_Interact();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Interact constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerRelativeGridPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offsetForward = LuaRef.xlua_tointeger(L, 2);
				Vector2 playerRelativeGridPos = homeModule_Interact.GetPlayerRelativeGridPos(offsetForward);
				objectTranslator.PushUnityEngineVector2(L, playerRelativeGridPos);
				return 1;
			}
			if (num == 1)
			{
				Vector2 playerRelativeGridPos2 = homeModule_Interact.GetPlayerRelativeGridPos();
				objectTranslator.PushUnityEngineVector2(L, playerRelativeGridPos2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Interact.GetPlayerRelativeGridPos!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerRelativeGridId(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offsetForward = LuaRef.xlua_tointeger(L, 2);
				uint playerRelativeGridId = homeModule_Interact.GetPlayerRelativeGridId(offsetForward);
				LuaRef.xlua_pushuint(L, playerRelativeGridId);
				return 1;
			}
			if (num == 1)
			{
				uint playerRelativeGridId2 = homeModule_Interact.GetPlayerRelativeGridId();
				LuaRef.xlua_pushuint(L, playerRelativeGridId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Interact.GetPlayerRelativeGridId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomeMainModeDirty(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHomeMainModeDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsInteractingBuild(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			bool isInteractingBuild = homeModule_Interact.GetIsInteractingBuild(guid);
			LuaRef.lua_pushboolean(L, isInteractingBuild);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetInteractData(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetInteractData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetHeroWateringData(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetHeroWateringData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentInteractBlockId(IntPtr L)
	{
		try
		{
			uint currentInteractBlockId = ((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractBlockId();
			LuaRef.xlua_pushuint(L, currentInteractBlockId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentInteractGridId(IntPtr L)
	{
		try
		{
			uint currentInteractGridId = ((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractGridId();
			LuaRef.xlua_pushuint(L, currentInteractGridId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentInteractBuildGuid(IntPtr L)
	{
		try
		{
			uint currentInteractBuildGuid = ((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractBuildGuid();
			LuaRef.xlua_pushuint(L, currentInteractBuildGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentInteractPet(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsCurrentInteractPet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCurrentInteract(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCurrentInteract();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentHomeMainMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeMainMode currentHomeMainMode = ((HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1)).GetCurrentHomeMainMode();
			objectTranslator.Push(L, currentHomeMainMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLocateBuilding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			uint buildId = LuaRef.xlua_touint(L, 3);
			uint blockId = LuaRef.xlua_touint(L, 4);
			uint anchor = LuaRef.xlua_touint(L, 5);
			uint direction = LuaRef.xlua_touint(L, 6);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 7);
			homeModule_Interact.ReqLocateBuilding(guid, buildId, blockId, anchor, direction, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoHomeWorkEvent(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerHomeSkillEffectKeyFrameValue = LuaRef.xlua_tointeger(L, 2);
			homeModule_Interact.DoHomeWorkEvent(playerHomeSkillEffectKeyFrameValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryInvokePlow(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryInvokePlow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlowingField(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			uint gridId = LuaRef.xlua_touint(L, 3);
			homeModule_Interact.OnPlowingField(blockId, gridId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokePlow(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvokePlow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryInvokeRetireFarmland(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryInvokeRetireFarmland();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeRetireFarmland(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvokeRetireFarmland();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CastHomeSkillOfSwingHoe(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CastHomeSkillOfSwingHoe();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastPlowForGm(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FastPlowForGm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FastPlantForGm(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint seedId = LuaRef.xlua_touint(L, 2);
				homeModule_Interact.FastPlantForGm(seedId);
				return 0;
			}
			if (num == 1)
			{
				homeModule_Interact.FastPlantForGm();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Interact.FastPlantForGm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFarmLandSelectGridIsActive(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool farmLandSelectGridIsActive = LuaRef.lua_toboolean(L, 2);
			homeModule_Interact.SetFarmLandSelectGridIsActive(farmLandSelectGridIsActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFarmLandSelectGridPosAndSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			int width = LuaRef.xlua_tointeger(L, 3);
			int height = LuaRef.xlua_tointeger(L, 4);
			homeModule_Interact.SetFarmLandSelectGridPosAndSize(val, width, height);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFarmLandSelectGridState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeFarmLandSelectGrid.Status v);
			homeModule_Interact.SetFarmLandSelectGridState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFarmLandNxNInteractInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			uint buildGuid = LuaRef.xlua_touint(L, 3);
			homeModule_Interact.AddFarmLandNxNInteractInfo(val, buildGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveFarmLandNxNInteractInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			uint buildGuid = LuaRef.xlua_touint(L, 3);
			homeModule_Interact.RemoveFarmLandNxNInteractInfo(val, buildGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFarmlandBuildGuidByBuildNode2DPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			uint farmlandBuildGuidByBuildNode2DPos = homeModule_Interact.GetFarmlandBuildGuidByBuildNode2DPos(val);
			LuaRef.xlua_pushuint(L, farmlandBuildGuidByBuildNode2DPos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFollowerBuildGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<uint> followerBuildGuidList = ((HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1)).GetFollowerBuildGuidList();
			objectTranslator.Push(L, followerBuildGuidList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastInteractBlockIdWithPlayer(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.lastInteractBlockIdWithPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currInteractBuildGuid(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.currInteractBuildGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currInteractIsPet(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Interact.currInteractIsPet);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CropBuildGuidOfCropInteract(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.CropBuildGuidOfCropInteract);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SeedItemIdOfCropInteract(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.SeedItemIdOfCropInteract);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectSeedItemId(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.selectSeedItemId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buildGuildOfWaterInteract(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.buildGuildOfWaterInteract);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetOperationBuildGuid(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.targetOperationBuildGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetOperationBlockId(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.targetOperationBlockId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetOperationGridId(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeModule_Interact.targetOperationGridId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curHomeMainMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Interact.curHomeMainMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ShowBlockLight(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Interact.ShowBlockLight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followerBuildGuidListOfCropInteract(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Interact.followerBuildGuidListOfCropInteract);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetPlowFieldTypeId(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeModule_Interact.targetPlowFieldTypeId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNxNFarmLandConditionMet(IntPtr L)
	{
		try
		{
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Interact.isNxNFarmLandConditionMet);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nxnFarmLandConditionNotMetReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Interact.nxnFarmLandConditionNotMetReason);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastInteractBlockIdWithPlayer(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastInteractBlockIdWithPlayer = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currInteractBuildGuid(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).currInteractBuildGuid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currInteractIsPet(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).currInteractIsPet = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CropBuildGuidOfCropInteract(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CropBuildGuidOfCropInteract = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SeedItemIdOfCropInteract(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeedItemIdOfCropInteract = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selectSeedItemId(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectSeedItemId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_buildGuildOfWaterInteract(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).buildGuildOfWaterInteract = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetOperationBuildGuid(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetOperationBuildGuid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetOperationBlockId(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetOperationBlockId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetOperationGridId(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetOperationGridId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_curHomeMainMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeMainMode v);
			homeModule_Interact.curHomeMainMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ShowBlockLight(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowBlockLight = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followerBuildGuidListOfCropInteract(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1)).followerBuildGuidListOfCropInteract = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetPlowFieldTypeId(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetPlowFieldTypeId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNxNFarmLandConditionMet(IntPtr L)
	{
		try
		{
			((HomeModule_Interact)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNxNFarmLandConditionMet = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nxnFarmLandConditionNotMetReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Interact homeModule_Interact = (HomeModule_Interact)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeModule_Interact.ENxNFarmLandConditionNotMetReason v);
			homeModule_Interact.nxnFarmLandConditionNotMetReason = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
