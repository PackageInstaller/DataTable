using System;
using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 65, 0, 0);
		Utils.RegisterFunc(L, -4, "GridId2Pos", _m_GridId2Pos_xlua_st_);
		Utils.RegisterFunc(L, -4, "Pos2GridId", _m_Pos2GridId_xlua_st_);
		Utils.RegisterFunc(L, -4, "RotId2Vector2", _m_RotId2Vector2_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAABBExpandSize", _m_GetAABBExpandSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRectMinMaxY", _m_GetRectMinMaxY_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLineSegMinMaxY", _m_GetLineSegMinMaxY_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckAABBOverlap", _m_CheckAABBOverlap_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckBuildOverlap", _m_CheckBuildOverlap_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckBuildCompletelyOverlap", _m_CheckBuildCompletelyOverlap_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomeBuildPutStateByGridInfoWhilePut", _m_GetHomeBuildPutStateByGridInfoWhilePut_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildTypeByBuildId", _m_GetBuildTypeByBuildId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildGrids", _m_GetBuildGrids_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildData", _m_GetBuildData_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckIsCollectBuildingGuid", _m_CheckIsCollectBuildingGuid_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllBuildGuidByGroupId", _m_GetAllBuildGuidByGroupId_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnCheckPosIsInBlockArea", _m_OnCheckPosIsInBlockArea_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnCheckGridPosIsInBlockArea", _m_OnCheckGridPosIsInBlockArea_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnGetPlayerGridPos", _m_OnGetPlayerGridPos_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnCheckIsUnLockHomePlowLand", _m_OnCheckIsUnLockHomePlowLand_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenHomeTechnology", _m_OpenHomeTechnology_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenHomeTechPointTip", _m_OpenHomeTechPointTip_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildingCount", _m_GetBuildingCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBasicCountByHomeLevel", _m_GetBasicCountByHomeLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomeCollectionWorkingLimit", _m_GetHomeCollectionWorkingLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetStationedWorkingLimit", _m_GetPetStationedWorkingLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRanchWorkingLimit", _m_GetRanchWorkingLimit_xlua_st_);
		Utils.RegisterFunc(L, -4, "ToList_HomeProductCombineLink", _m_ToList_HomeProductCombineLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "Push_HomeProductCombineLink", _m_Push_HomeProductCombineLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "Remove_HomeProductCombineLink", _m_Remove_HomeProductCombineLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "Clear_HomeProductCombineLink", _m_Clear_HomeProductCombineLink_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomeLevel", _m_GetHomeLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomeLevelColor", _m_GetHomeLevelColor_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentHomeLevelIcon", _m_GetCurrentHomeLevelIcon_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnHandleShowReapRewardsPanel", _m_OnHandleShowReapRewardsPanel_xlua_st_);
		Utils.RegisterFunc(L, -4, "SortCropRewards", _m_SortCropRewards_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExtractHomeLevelExp", _m_ExtractHomeLevelExp_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckLevel", _m_CheckLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildingPageName", _m_GetBuildingPageName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMaxproduceQueueNum", _m_GetMaxproduceQueueNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnGetDefaultPetTableTrough", _m_OnGetDefaultPetTableTrough_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnHandleShowHomeReward", _m_OnHandleShowHomeReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnHandleShowHomeRewardShowType", _m_OnHandleShowHomeRewardShowType_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsHomeLevelExp", _m_IsHomeLevelExp_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCurrencyExceed", _m_CheckCurrencyExceed_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConfirmIfCurrencyExceed", _m_ConfirmIfCurrencyExceed_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsFieldBuild", _m_IsFieldBuild_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInHome", _m_IsInHome_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckStartBuildingGuide", _m_CheckStartBuildingGuide_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsBlockUnlock", _m_GetIsBlockUnlock_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsAccessoryProductBuild", _m_IsAccessoryProductBuild_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBuildingType", _m_GetBuildingType_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckFieldHouseAbleToPut", _m_CheckFieldHouseAbleToPut_xlua_st_);
		Utils.RegisterFunc(L, -4, "LeaveHome", _m_LeaveHome_xlua_st_);
		Utils.RegisterFunc(L, -4, "SwitchInOutHome", _m_SwitchInOutHome_xlua_st_);
		Utils.RegisterFunc(L, -4, "FocusBuild", _m_FocusBuild_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowOrHideEntityNode", _m_ShowOrHideEntityNode_xlua_st_);
		Utils.RegisterFunc(L, -4, "FocusBuildWithCustomHideList", _m_FocusBuildWithCustomHideList_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitFocusBuildAndRevertCustomHideNodeList", _m_ExitFocusBuildAndRevertCustomHideNodeList_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowOrHideEntityNodeWithCustomNodeList", _m_ShowOrHideEntityNodeWithCustomNodeList_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckBuildCanProduct", _m_CheckBuildCanProduct_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckProductInQueue", _m_CheckProductInQueue_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogDebug", _m_LogDebug_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogError", _m_LogError_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogInfo", _m_LogInfo_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Home.HomeUtil does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GridId2Pos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 val = HomeUtil.GridId2Pos(LuaRef.xlua_touint(L, 1));
			objectTranslator.PushUnityEngineVector2(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Pos2GridId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int x = LuaRef.xlua_tointeger(L, 1);
				int y = LuaRef.xlua_tointeger(L, 2);
				uint value = HomeUtil.Pos2GridId(x, y);
				LuaRef.xlua_pushuint(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector2>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				uint value2 = HomeUtil.Pos2GridId(val);
				LuaRef.xlua_pushuint(L, value2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val2);
				uint value3 = HomeUtil.Pos2GridId(val2);
				LuaRef.xlua_pushuint(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.Pos2GridId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RotId2Vector2_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 val = HomeUtil.RotId2Vector2(LuaRef.xlua_touint(L, 1));
			objectTranslator.PushUnityEngineVector2(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAABBExpandSize_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float rotY = (float)LuaRef.lua_tonumber(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			Vector2 aABBExpandSize = HomeUtil.GetAABBExpandSize(rotY, val);
			objectTranslator.PushUnityEngineVector2(L, aABBExpandSize);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRectMinMaxY_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float xMin = (float)LuaRef.lua_tonumber(L, 1);
			float xMax = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out Vector2 val);
			objectTranslator.Get(L, 4, out Vector2 val2);
			objectTranslator.Get(L, 5, out Vector2 val3);
			objectTranslator.Get(L, 6, out Vector2 val4);
			Vector2 rectMinMaxY = HomeUtil.GetRectMinMaxY(xMin, xMax, val, val2, val3, val4);
			objectTranslator.PushUnityEngineVector2(L, rectMinMaxY);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLineSegMinMaxY_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float xMin = (float)LuaRef.lua_tonumber(L, 1);
			float xMax = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out Vector2 val);
			objectTranslator.Get(L, 4, out Vector2 val2);
			Vector2 lineSegMinMaxY = HomeUtil.GetLineSegMinMaxY(xMin, xMax, val, val2);
			objectTranslator.PushUnityEngineVector2(L, lineSegMinMaxY);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAABBOverlap_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector2 val);
			objectTranslator.Get(L, 2, out Vector2 val2);
			objectTranslator.Get(L, 3, out Vector2 val3);
			objectTranslator.Get(L, 4, out Vector2 val4);
			bool value = HomeUtil.CheckAABBOverlap(val, val2, val3, val4);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckBuildOverlap_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild build = (BaseHomeBuild)objectTranslator.GetObject(L, 1, typeof(BaseHomeBuild));
			BaseHomeBuild build2 = (BaseHomeBuild)objectTranslator.GetObject(L, 2, typeof(BaseHomeBuild));
			bool value = HomeUtil.CheckBuildOverlap(build, build2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckBuildCompletelyOverlap_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild build = (BaseHomeBuild)objectTranslator.GetObject(L, 1, typeof(BaseHomeBuild));
			BaseHomeBuild build2 = (BaseHomeBuild)objectTranslator.GetObject(L, 2, typeof(BaseHomeBuild));
			bool value = HomeUtil.CheckBuildCompletelyOverlap(build, build2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuildPutStateByGridInfoWhilePut_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildBlock homeBuildBlock = (HomeBuildBlock)objectTranslator.GetObject(L, 1, typeof(HomeBuildBlock));
			objectTranslator.Get(L, 2, out Vector2 val);
			objectTranslator.Get(L, 3, out Vector2 val2);
			HomeBuildPutState homeBuildPutStateByGridInfoWhilePut = HomeUtil.GetHomeBuildPutStateByGridInfoWhilePut(homeBuildBlock, val, val2);
			objectTranslator.Push(L, homeBuildPutStateByGridInfoWhilePut);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildTypeByBuildId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldMapBuildType buildTypeByBuildId = HomeUtil.GetBuildTypeByBuildId(LuaRef.xlua_touint(L, 1));
			objectTranslator.Push(L, buildTypeByBuildId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildGrids_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseHomeBuild>(L, 1) && objectTranslator.Assignable<List<uint>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				BaseHomeBuild build = (BaseHomeBuild)objectTranslator.GetObject(L, 1, typeof(BaseHomeBuild));
				List<uint> grids = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				uint expand = LuaRef.xlua_touint(L, 3);
				HomeUtil.GetBuildGrids(build, grids, expand);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseHomeBuild>(L, 1) && objectTranslator.Assignable<List<uint>>(L, 2))
			{
				BaseHomeBuild build2 = (BaseHomeBuild)objectTranslator.GetObject(L, 1, typeof(BaseHomeBuild));
				List<uint> grids2 = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				HomeUtil.GetBuildGrids(build2, grids2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.GetBuildGrids!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData buildData = HomeUtil.GetBuildData(LuaRef.xlua_touint(L, 1));
			objectTranslator.Push(L, buildData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsCollectBuildingGuid_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = HomeUtil.CheckIsCollectBuildingGuid(LuaRef.xlua_touint(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBuildGuidByGroupId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> allBuildGuidByGroupId = HomeUtil.GetAllBuildGuidByGroupId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, allBuildGuidByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckPosIsInBlockArea_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector2 val2);
				objectTranslator.Get(L, 3, out Vector2 val3);
				int offset = LuaRef.xlua_tointeger(L, 4);
				bool value = HomeUtil.OnCheckPosIsInBlockArea(val, val2, val3, offset);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				objectTranslator.Get(L, 2, out Vector2 val5);
				objectTranslator.Get(L, 3, out Vector2 val6);
				bool value2 = HomeUtil.OnCheckPosIsInBlockArea(val4, val5, val6);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.OnCheckPosIsInBlockArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckGridPosIsInBlockArea_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<HomeBuildBlockConfig.BlockLayer>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint gridId = LuaRef.xlua_touint(L, 1);
				HomeBuildBlockConfig.BlockLayer buildBlockLayer = (HomeBuildBlockConfig.BlockLayer)objectTranslator.GetObject(L, 2, typeof(HomeBuildBlockConfig.BlockLayer));
				int offset = LuaRef.xlua_tointeger(L, 3);
				bool value = HomeUtil.OnCheckGridPosIsInBlockArea(gridId, buildBlockLayer, offset);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<HomeBuildBlockConfig.BlockLayer>(L, 2))
			{
				uint gridId2 = LuaRef.xlua_touint(L, 1);
				HomeBuildBlockConfig.BlockLayer buildBlockLayer2 = (HomeBuildBlockConfig.BlockLayer)objectTranslator.GetObject(L, 2, typeof(HomeBuildBlockConfig.BlockLayer));
				bool value2 = HomeUtil.OnCheckGridPosIsInBlockArea(gridId2, buildBlockLayer2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<HomeBuildBlockConfig.BlockLayer>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				HomeBuildBlockConfig.BlockLayer buildBlockLayer3 = (HomeBuildBlockConfig.BlockLayer)objectTranslator.GetObject(L, 2, typeof(HomeBuildBlockConfig.BlockLayer));
				int offset2 = LuaRef.xlua_tointeger(L, 3);
				bool value3 = HomeUtil.OnCheckGridPosIsInBlockArea(val, buildBlockLayer3, offset2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<HomeBuildBlockConfig.BlockLayer>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector2 val2);
				HomeBuildBlockConfig.BlockLayer buildBlockLayer4 = (HomeBuildBlockConfig.BlockLayer)objectTranslator.GetObject(L, 2, typeof(HomeBuildBlockConfig.BlockLayer));
				bool value4 = HomeUtil.OnCheckGridPosIsInBlockArea(val2, buildBlockLayer4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				uint gridId3 = LuaRef.xlua_touint(L, 1);
				objectTranslator.Get(L, 2, out Vector2 val3);
				objectTranslator.Get(L, 3, out Vector2 val4);
				bool value5 = HomeUtil.OnCheckGridPosIsInBlockArea(offset: LuaRef.xlua_tointeger(L, 4), gridId: gridId3, blockStartPos: val3, blockEndPos: val4);
				LuaRef.lua_pushboolean(L, value5);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
			{
				uint gridId4 = LuaRef.xlua_touint(L, 1);
				objectTranslator.Get(L, 2, out Vector2 val5);
				objectTranslator.Get(L, 3, out Vector2 val6);
				bool value6 = HomeUtil.OnCheckGridPosIsInBlockArea(gridId4, val5, val6);
				LuaRef.lua_pushboolean(L, value6);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector2 val7);
				objectTranslator.Get(L, 2, out Vector2 val8);
				objectTranslator.Get(L, 3, out Vector2 val9);
				int offset3 = LuaRef.xlua_tointeger(L, 4);
				bool value7 = HomeUtil.OnCheckGridPosIsInBlockArea(val7, val8, val9, offset3);
				LuaRef.lua_pushboolean(L, value7);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector2 val10);
				objectTranslator.Get(L, 2, out Vector2 val11);
				objectTranslator.Get(L, 3, out Vector2 val12);
				bool value8 = HomeUtil.OnCheckGridPosIsInBlockArea(val10, val11, val12);
				LuaRef.lua_pushboolean(L, value8);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.OnCheckGridPosIsInBlockArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetPlayerGridPos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 val = HomeUtil.OnGetPlayerGridPos();
			objectTranslator.PushUnityEngineVector2(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckIsUnLockHomePlowLand_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = HomeUtil.OnCheckIsUnLockHomePlowLand();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenHomeTechnology_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action<bool>>(L, 2))
			{
				bool isTopLayer = LuaRef.lua_toboolean(L, 1);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 2);
				HomeUtil.OpenHomeTechnology(isTopLayer, callback);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				HomeUtil.OpenHomeTechnology(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 0)
			{
				HomeUtil.OpenHomeTechnology();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.OpenHomeTechnology!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenHomeTechPointTip_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.OpenHomeTechPointTip();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingCount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				int buildingCount = HomeUtil.GetBuildingCount(LuaRef.xlua_tointeger(L, 1));
				LuaRef.xlua_pushinteger(L, buildingCount);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EHomeBuildGroupType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EHomeBuildGroupType v);
				int buildingCount2 = HomeUtil.GetBuildingCount(v);
				LuaRef.xlua_pushinteger(L, buildingCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.GetBuildingCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBasicCountByHomeLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EHomeLevelPropertyType v);
			int basicCountByHomeLevel = HomeUtil.GetBasicCountByHomeLevel(v);
			LuaRef.xlua_pushinteger(L, basicCountByHomeLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeCollectionWorkingLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int homeCollectionWorkingLimit = HomeUtil.GetHomeCollectionWorkingLimit();
			LuaRef.xlua_pushinteger(L, homeCollectionWorkingLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetStationedWorkingLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int petStationedWorkingLimit = HomeUtil.GetPetStationedWorkingLimit();
			LuaRef.xlua_pushinteger(L, petStationedWorkingLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRanchWorkingLimit_xlua_st_(IntPtr L)
	{
		try
		{
			int ranchWorkingLimit = HomeUtil.GetRanchWorkingLimit();
			LuaRef.xlua_pushinteger(L, ranchWorkingLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToList_HomeProductCombineLink_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<ProductCombineLinkNode> o = HomeUtil.ToList_HomeProductCombineLink();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Push_HomeProductCombineLink_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.Push_HomeProductCombineLink((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove_HomeProductCombineLink_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LuaTable table = (LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable));
				bool includeSelf = LuaRef.lua_toboolean(L, 2);
				HomeUtil.Remove_HomeProductCombineLink(table, includeSelf);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TTABLE))
			{
				HomeUtil.Remove_HomeProductCombineLink((LuaTable)objectTranslator.GetObject(L, 1, typeof(LuaTable)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.Remove_HomeProductCombineLink!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear_HomeProductCombineLink_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.Clear_HomeProductCombineLink();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeLevel_xlua_st_(IntPtr L)
	{
		try
		{
			int homeLevel = HomeUtil.GetHomeLevel();
			LuaRef.xlua_pushinteger(L, homeLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeLevelColor_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string[] homeLevelColor = HomeUtil.GetHomeLevelColor(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, homeLevelColor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentHomeLevelIcon_xlua_st_(IntPtr L)
	{
		try
		{
			int level = LuaRef.xlua_tointeger(L, 1);
			bool useSmall = LuaRef.lua_toboolean(L, 2);
			string currentHomeLevelIcon = HomeUtil.GetCurrentHomeLevelIcon(level, useSmall);
			Lua.lua_pushstring(L, currentHomeLevelIcon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHandleShowReapRewardsPanel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			uint oldLevel = LuaRef.xlua_touint(L, 1);
			uint oldExp = LuaRef.xlua_touint(L, 2);
			object msgData = objectTranslator.GetObject(L, 3, typeof(object));
			objectTranslator.Get(L, 4, out WorldMapBuildType v);
			HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, msgData, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SortCropRewards_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<Lens.Gameplay.UI.CommonItem> o = HomeUtil.SortCropRewards((List<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Lens.Gameplay.UI.CommonItem>)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExtractHomeLevelExp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<IList<Protocal.Cs.CommonItem>>(L, 1))
			{
				long n = HomeUtil.ExtractHomeLevelExp((IList<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(IList<Protocal.Cs.CommonItem>)));
				LuaRef.lua_pushint64(L, n);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<IList<Lens.Gameplay.UI.CommonItem>>(L, 1))
			{
				long n2 = HomeUtil.ExtractHomeLevelExp((IList<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 1, typeof(IList<Lens.Gameplay.UI.CommonItem>)));
				LuaRef.lua_pushint64(L, n2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.ExtractHomeLevelExp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeReapRewardsOptions op = (HomeReapRewardsOptions)objectTranslator.GetObject(L, 1, typeof(HomeReapRewardsOptions));
			bool value = HomeUtil.CheckLevel(ref op);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, op);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingPageName_xlua_st_(IntPtr L)
	{
		try
		{
			int buildingId = LuaRef.xlua_tointeger(L, 1);
			int buildingType = LuaRef.xlua_tointeger(L, 2);
			string buildingPageName = HomeUtil.GetBuildingPageName(buildingId, buildingType);
			Lua.lua_pushstring(L, buildingPageName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxproduceQueueNum_xlua_st_(IntPtr L)
	{
		try
		{
			int maxproduceQueueNum = HomeUtil.GetMaxproduceQueueNum(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, maxproduceQueueNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDefaultPetTableTrough_xlua_st_(IntPtr L)
	{
		try
		{
			int value = HomeUtil.OnGetDefaultPetTableTrough();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHandleShowHomeReward_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int errCode = LuaRef.xlua_tointeger(L, 1);
			object o = objectTranslator.GetObject(L, 2, typeof(object));
			HomeUtil.OnHandleShowHomeReward(errCode, o);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHandleShowHomeRewardShowType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int errCode = LuaRef.xlua_tointeger(L, 1);
				object o = objectTranslator.GetObject(L, 2, typeof(object));
				int showType = LuaRef.xlua_tointeger(L, 3);
				string title = Lua.lua_tostring(L, 4);
				bool needCombine = LuaRef.lua_toboolean(L, 5);
				HomeUtil.OnHandleShowHomeRewardShowType(errCode, o, showType, title, needCombine);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				int errCode2 = LuaRef.xlua_tointeger(L, 1);
				object o2 = objectTranslator.GetObject(L, 2, typeof(object));
				int showType2 = LuaRef.xlua_tointeger(L, 3);
				string title2 = Lua.lua_tostring(L, 4);
				HomeUtil.OnHandleShowHomeRewardShowType(errCode2, o2, showType2, title2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int errCode3 = LuaRef.xlua_tointeger(L, 1);
				object o3 = objectTranslator.GetObject(L, 2, typeof(object));
				int showType3 = LuaRef.xlua_tointeger(L, 3);
				HomeUtil.OnHandleShowHomeRewardShowType(errCode3, o3, showType3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.OnHandleShowHomeRewardShowType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHomeLevelExp_xlua_st_(IntPtr L)
	{
		try
		{
			uint itemType = LuaRef.xlua_touint(L, 1);
			uint itemId = LuaRef.xlua_touint(L, 2);
			bool value = HomeUtil.IsHomeLevelExp(itemType, itemId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCurrencyExceed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<IList<Lens.Gameplay.UI.CommonItem>>(L, 1))
			{
				bool value = HomeUtil.CheckCurrencyExceed((IList<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 1, typeof(IList<Lens.Gameplay.UI.CommonItem>)));
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<IList<HomeWorldCollectItem>>(L, 1))
			{
				bool value2 = HomeUtil.CheckCurrencyExceed((IList<HomeWorldCollectItem>)objectTranslator.GetObject(L, 1, typeof(IList<HomeWorldCollectItem>)));
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<IList<Lens.Gameplay.UI.CommonItem>>(L, 1) && objectTranslator.Assignable<Dictionary<int, long>>(L, 2))
			{
				IList<Lens.Gameplay.UI.CommonItem> items = (IList<Lens.Gameplay.UI.CommonItem>)objectTranslator.GetObject(L, 1, typeof(IList<Lens.Gameplay.UI.CommonItem>));
				Dictionary<int, long> currencyCache = (Dictionary<int, long>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, long>));
				bool value3 = HomeUtil.CheckCurrencyExceed(items, currencyCache);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<IList<HomeWorldCollectItem>>(L, 1) && objectTranslator.Assignable<Dictionary<int, long>>(L, 2))
			{
				IList<HomeWorldCollectItem> items2 = (IList<HomeWorldCollectItem>)objectTranslator.GetObject(L, 1, typeof(IList<HomeWorldCollectItem>));
				Dictionary<int, long> currencyCache2 = (Dictionary<int, long>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, long>));
				bool value4 = HomeUtil.CheckCurrencyExceed(items2, currencyCache2);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.CheckCurrencyExceed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConfirmIfCurrencyExceed_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool hasExceed = LuaRef.lua_toboolean(L, 1);
			Action onConfirm = objectTranslator.GetDelegate<Action>(L, 2);
			HomeUtil.ConfirmIfCurrencyExceed(hasExceed, onConfirm);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFieldBuild_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = HomeUtil.IsFieldBuild(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInHome_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = HomeUtil.IsInHome();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckStartBuildingGuide_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.CheckStartBuildingGuide(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsBlockUnlock_xlua_st_(IntPtr L)
	{
		try
		{
			bool isBlockUnlock = HomeUtil.GetIsBlockUnlock(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, isBlockUnlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAccessoryProductBuild_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = HomeUtil.IsAccessoryProductBuild(LuaRef.xlua_touint(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingType_xlua_st_(IntPtr L)
	{
		try
		{
			int buildingType = HomeUtil.GetBuildingType(LuaRef.xlua_touint(L, 1));
			LuaRef.xlua_pushinteger(L, buildingType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFieldHouseAbleToPut_xlua_st_(IntPtr L)
	{
		try
		{
			BaseHomeBlock block = (BaseHomeBlock)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(BaseHomeBlock));
			int buildingId = LuaRef.xlua_tointeger(L, 2);
			int exceptBuildGuid = LuaRef.xlua_tointeger(L, 3);
			bool value = HomeUtil.CheckFieldHouseAbleToPut(block, buildingId, exceptBuildGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LeaveHome_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.LeaveHome();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchInOutHome_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.SwitchInOutHome();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FocusBuild_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint guid = LuaRef.xlua_touint(L, 1);
				int focusType = LuaRef.xlua_tointeger(L, 2);
				HomeUtil.FocusBuild(guid, focusType);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				HomeUtil.FocusBuild(LuaRef.xlua_touint(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeUtil.FocusBuild!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowOrHideEntityNode_xlua_st_(IntPtr L)
	{
		try
		{
			bool isShow = LuaRef.lua_toboolean(L, 1);
			string node = Lua.lua_tostring(L, 2);
			HomeUtil.ShowOrHideEntityNode(isShow, node);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FocusBuildWithCustomHideList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			uint guid = LuaRef.xlua_touint(L, 1);
			int focusType = LuaRef.xlua_tointeger(L, 2);
			List<string> hideNodeList = (List<string>)objectTranslator.GetObject(L, 3, typeof(List<string>));
			string hideSourceKey = Lua.lua_tostring(L, 4);
			HomeUtil.FocusBuildWithCustomHideList(guid, focusType, hideNodeList, hideSourceKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitFocusBuildAndRevertCustomHideNodeList_xlua_st_(IntPtr L)
	{
		try
		{
			List<string> hideNodeList = (List<string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<string>));
			string hideSourceKey = Lua.lua_tostring(L, 2);
			HomeUtil.ExitFocusBuildAndRevertCustomHideNodeList(hideNodeList, hideSourceKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowOrHideEntityNodeWithCustomNodeList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool isShow = LuaRef.lua_toboolean(L, 1);
			List<string> nodeList = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
			string hideSourceKey = Lua.lua_tostring(L, 3);
			HomeUtil.ShowOrHideEntityNodeWithCustomNodeList(isShow, nodeList, hideSourceKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckBuildCanProduct_xlua_st_(IntPtr L)
	{
		try
		{
			uint guid = LuaRef.xlua_touint(L, 1);
			int productId = LuaRef.xlua_tointeger(L, 2);
			bool value = HomeUtil.CheckBuildCanProduct(guid, productId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckProductInQueue_xlua_st_(IntPtr L)
	{
		try
		{
			int productId = LuaRef.xlua_tointeger(L, 1);
			bool useRewardId = LuaRef.lua_toboolean(L, 2);
			bool value = HomeUtil.CheckProductInQueue(productId, useRewardId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogDebug_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.LogDebug(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogError_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.LogError(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogInfo_xlua_st_(IntPtr L)
	{
		try
		{
			HomeUtil.LogInfo(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
