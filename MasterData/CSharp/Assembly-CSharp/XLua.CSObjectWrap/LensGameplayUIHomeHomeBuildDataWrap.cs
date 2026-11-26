using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeBuildDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeBuildData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 13, 12);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -3, "OnCheckBuildPosChange", _m_OnCheckBuildPosChange);
		Utils.RegisterFunc(L, -3, "IsPausing", _m_IsPausing);
		Utils.RegisterFunc(L, -3, "IsProducting", _m_IsProducting);
		Utils.RegisterFunc(L, -3, "CanReward", _m_CanReward);
		Utils.RegisterFunc(L, -3, "GetBuildConfig", _m_GetBuildConfig);
		Utils.RegisterFunc(L, -3, "GetGroupConfig", _m_GetGroupConfig);
		Utils.RegisterFunc(L, -3, "GetBuildType", _m_GetBuildType);
		Utils.RegisterFunc(L, -3, "IsFieldBuild", _m_IsFieldBuild);
		Utils.RegisterFunc(L, -3, "IsFieldHouseBuild", _m_IsFieldHouseBuild);
		Utils.RegisterFunc(L, -3, "GetBuildGroupId", _m_GetBuildGroupId);
		Utils.RegisterFunc(L, -3, "GetBuildingConfigId", _m_GetBuildingConfigId);
		Utils.RegisterFunc(L, -3, "GetBuildingGuid", _m_GetBuildingGuid);
		Utils.RegisterFunc(L, -3, "GetStationedPetGuidList", _m_GetStationedPetGuidList);
		Utils.RegisterFunc(L, -3, "GetHomeDormHeroGuidList", _m_GetHomeDormHeroGuidList);
		Utils.RegisterFunc(L, -3, "GetHeroIndex", _m_GetHeroIndex);
		Utils.RegisterFunc(L, -3, "GetHomeDormName", _m_GetHomeDormName);
		Utils.RegisterFunc(L, -3, "GetFirstQueueProductState", _m_GetFirstQueueProductState);
		Utils.RegisterFunc(L, -3, "GetCropBuildMainGuid", _m_GetCropBuildMainGuid);
		Utils.RegisterFunc(L, -2, "HomeDormIndex2HeroGuid", _g_get_HomeDormIndex2HeroGuid);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "buildId", _g_get_buildId);
		Utils.RegisterFunc(L, -2, "blockId", _g_get_blockId);
		Utils.RegisterFunc(L, -2, "groupType", _g_get_groupType);
		Utils.RegisterFunc(L, -2, "gridId", _g_get_gridId);
		Utils.RegisterFunc(L, -2, "rot", _g_get_rot);
		Utils.RegisterFunc(L, -2, "status", _g_get_status);
		Utils.RegisterFunc(L, -2, "products", _g_get_products);
		Utils.RegisterFunc(L, -2, "crop", _g_get_crop);
		Utils.RegisterFunc(L, -2, "auto", _g_get_auto);
		Utils.RegisterFunc(L, -2, "petGuid", _g_get_petGuid);
		Utils.RegisterFunc(L, -2, "stationedPetGuidList", _g_get_stationedPetGuidList);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "buildId", _s_set_buildId);
		Utils.RegisterFunc(L, -1, "blockId", _s_set_blockId);
		Utils.RegisterFunc(L, -1, "groupType", _s_set_groupType);
		Utils.RegisterFunc(L, -1, "gridId", _s_set_gridId);
		Utils.RegisterFunc(L, -1, "rot", _s_set_rot);
		Utils.RegisterFunc(L, -1, "status", _s_set_status);
		Utils.RegisterFunc(L, -1, "products", _s_set_products);
		Utils.RegisterFunc(L, -1, "crop", _s_set_crop);
		Utils.RegisterFunc(L, -1, "auto", _s_set_auto);
		Utils.RegisterFunc(L, -1, "petGuid", _s_set_petGuid);
		Utils.RegisterFunc(L, -1, "stationedPetGuidList", _s_set_stationedPetGuidList);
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
				HomeBuildData o = new HomeBuildData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeBuildData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Populate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			WorldMapHomeBuild sBuild = (WorldMapHomeBuild)objectTranslator.GetObject(L, 2, typeof(WorldMapHomeBuild));
			homeBuildData.Populate(sBuild);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckBuildPosChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			WorldMapHomeBuild sBuild = (WorldMapHomeBuild)objectTranslator.GetObject(L, 2, typeof(WorldMapHomeBuild));
			bool value = homeBuildData.OnCheckBuildPosChange(sBuild);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPausing(IntPtr L)
	{
		try
		{
			bool value = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPausing();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsProducting(IntPtr L)
	{
		try
		{
			bool value = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsProducting();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanReward(IntPtr L)
	{
		try
		{
			bool value = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanReward();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDHomeBuilding buildConfig = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetBuildConfig();
			objectTranslator.Push(L, buildConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGroupConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDHomeBuildingGroup groupConfig = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetGroupConfig();
			objectTranslator.Push(L, groupConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldMapBuildType buildType = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetBuildType();
			objectTranslator.Push(L, buildType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFieldBuild(IntPtr L)
	{
		try
		{
			bool value = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFieldBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFieldHouseBuild(IntPtr L)
	{
		try
		{
			bool value = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFieldHouseBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildGroupId(IntPtr L)
	{
		try
		{
			int buildGroupId = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBuildGroupId();
			LuaRef.xlua_pushinteger(L, buildGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingConfigId(IntPtr L)
	{
		try
		{
			uint buildingConfigId = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBuildingConfigId();
			LuaRef.xlua_pushuint(L, buildingConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuildingGuid(IntPtr L)
	{
		try
		{
			uint buildingGuid = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBuildingGuid();
			LuaRef.xlua_pushuint(L, buildingGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStationedPetGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<ulong> stationedPetGuidList = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetStationedPetGuidList();
			objectTranslator.Push(L, stationedPetGuidList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeDormHeroGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<ulong> homeDormHeroGuidList = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetHomeDormHeroGuidList();
			objectTranslator.Push(L, homeDormHeroGuidList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroIndex(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			uint heroIndex = homeBuildData.GetHeroIndex(guid);
			LuaRef.xlua_pushuint(L, heroIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeDormName(IntPtr L)
	{
		try
		{
			string homeDormName = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHomeDormName();
			Lua.lua_pushstring(L, homeDormName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstQueueProductState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildProductState firstQueueProductState = ((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).GetFirstQueueProductState();
			objectTranslator.Push(L, firstQueueProductState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCropBuildMainGuid(IntPtr L)
	{
		try
		{
			uint cropBuildMainGuid = ((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCropBuildMainGuid();
			LuaRef.xlua_pushuint(L, cropBuildMainGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeDormIndex2HeroGuid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.HomeDormIndex2HeroGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buildId(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.buildId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blockId(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.blockId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groupType(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.groupType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gridId(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.gridId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rot(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeBuildData.rot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.status);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_products(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.products);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_crop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.crop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_auto(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.auto);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petGuid(IntPtr L)
	{
		try
		{
			HomeBuildData homeBuildData = (HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, homeBuildData.petGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stationedPetGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeBuildData.stationedPetGuidList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_buildId(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).buildId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blockId(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).blockId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groupType(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groupType = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gridId(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).gridId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rot(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rot = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData homeBuildData = (HomeBuildData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapBuildStatusType v);
			homeBuildData.status = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_products(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).products = (List<HomeBuildProductData>)objectTranslator.GetObject(L, 2, typeof(List<HomeBuildProductData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_crop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).crop = (HomeBuildCropData)objectTranslator.GetObject(L, 2, typeof(HomeBuildCropData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_auto(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).auto = (HomeBuildAutoData)objectTranslator.GetObject(L, 2, typeof(HomeBuildAutoData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petGuid(IntPtr L)
	{
		try
		{
			((HomeBuildData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petGuid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stationedPetGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeBuildData)objectTranslator.FastGetCSObj(L, 1)).stationedPetGuidList = (List<ulong>)objectTranslator.GetObject(L, 2, typeof(List<ulong>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
