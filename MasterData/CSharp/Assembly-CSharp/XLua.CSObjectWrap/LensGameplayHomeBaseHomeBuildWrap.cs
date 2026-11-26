using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeBaseHomeBuildWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BaseHomeBuild);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 58, 40, 29);
		Utils.RegisterFunc(L, -3, "UpdateCanShowOutline", _m_UpdateCanShowOutline);
		Utils.RegisterFunc(L, -3, "IsFieldBuild", _m_IsFieldBuild);
		Utils.RegisterFunc(L, -3, "IsExistBuild", _m_IsExistBuild);
		Utils.RegisterFunc(L, -3, "IsPreBuild", _m_IsPreBuild);
		Utils.RegisterFunc(L, -3, "SetShow", _m_SetShow);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "OnInitLoad", _m_OnInitLoad);
		Utils.RegisterFunc(L, -3, "IsReady", _m_IsReady);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnRefreshSelect", _m_OnRefreshSelect);
		Utils.RegisterFunc(L, -3, "Delete", _m_Delete);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "OnDelBuild", _m_OnDelBuild);
		Utils.RegisterFunc(L, -3, "CancelBuild", _m_CancelBuild);
		Utils.RegisterFunc(L, -3, "RefreshBuildFromData", _m_RefreshBuildFromData);
		Utils.RegisterFunc(L, -3, "OnAddBuild", _m_OnAddBuild);
		Utils.RegisterFunc(L, -3, "RefreshBuildState", _m_RefreshBuildState);
		Utils.RegisterFunc(L, -3, "GetStoreData", _m_GetStoreData);
		Utils.RegisterFunc(L, -3, "GetHomeBuildData", _m_GetHomeBuildData);
		Utils.RegisterFunc(L, -3, "GetHomeBuildId", _m_GetHomeBuildId);
		Utils.RegisterFunc(L, -3, "GetSize", _m_GetSize);
		Utils.RegisterFunc(L, -3, "GetOffset", _m_GetOffset);
		Utils.RegisterFunc(L, -3, "GetOffsetRotId", _m_GetOffsetRotId);
		Utils.RegisterFunc(L, -3, "GetGridInfo", _m_GetGridInfo);
		Utils.RegisterFunc(L, -3, "GetGridIdList", _m_GetGridIdList);
		Utils.RegisterFunc(L, -3, "GetNearGridIdList", _m_GetNearGridIdList);
		Utils.RegisterFunc(L, -3, "GetGridFullInfo", _m_GetGridFullInfo);
		Utils.RegisterFunc(L, -3, "SetLocate", _m_SetLocate);
		Utils.RegisterFunc(L, -3, "OnSetBgrResource", _m_OnSetBgrResource);
		Utils.RegisterFunc(L, -3, "GetPutState", _m_GetPutState);
		Utils.RegisterFunc(L, -3, "GetPetWorkPoint", _m_GetPetWorkPoint);
		Utils.RegisterFunc(L, -3, "OnUpdateGridShow", _m_OnUpdateGridShow);
		Utils.RegisterFunc(L, -3, "SetCurrBuildAnim", _m_SetCurrBuildAnim);
		Utils.RegisterFunc(L, -3, "_RefreshEntityState", _m__RefreshEntityState);
		Utils.RegisterFunc(L, -3, "PlaySmoke", _m_PlaySmoke);
		Utils.RegisterFunc(L, -3, "TrySetUsingBrgRender", _m_TrySetUsingBrgRender);
		Utils.RegisterFunc(L, -3, "TryRemoveBrgFromVisibleControl", _m_TryRemoveBrgFromVisibleControl);
		Utils.RegisterFunc(L, -3, "OnSetEditorBuildEntityActive", _m_OnSetEditorBuildEntityActive);
		Utils.RegisterFunc(L, -3, "OnUpdateSingle", _m_OnUpdateSingle);
		Utils.RegisterFunc(L, -3, "OnGetHomeBuildType", _m_OnGetHomeBuildType);
		Utils.RegisterFunc(L, -3, "OnRefreshBuildBlock", _m_OnRefreshBuildBlock);
		Utils.RegisterFunc(L, -3, "OnWorldPos", _m_OnWorldPos);
		Utils.RegisterFunc(L, -3, "OnIsHadBuild", _m_OnIsHadBuild);
		Utils.RegisterFunc(L, -3, "OnGetBuildPos", _m_OnGetBuildPos);
		Utils.RegisterFunc(L, -3, "OnGetBuildNode", _m_OnGetBuildNode);
		Utils.RegisterFunc(L, -3, "OnGetInteractionNode", _m_OnGetInteractionNode);
		Utils.RegisterFunc(L, -3, "OnSetHomeEntityVisible", _m_OnSetHomeEntityVisible);
		Utils.RegisterFunc(L, -3, "OnRefreshEffect", _m_OnRefreshEffect);
		Utils.RegisterFunc(L, -3, "OnGetAOIGroupType", _m_OnGetAOIGroupType);
		Utils.RegisterFunc(L, -3, "OnInitAOIRange", _m_OnInitAOIRange);
		Utils.RegisterFunc(L, -3, "OnEnterAOIRange", _m_OnEnterAOIRange);
		Utils.RegisterFunc(L, -3, "OnExitAOIRange", _m_OnExitAOIRange);
		Utils.RegisterFunc(L, -3, "OnCellChanged", _m_OnCellChanged);
		Utils.RegisterFunc(L, -3, "OnLodLevelChanged", _m_OnLodLevelChanged);
		Utils.RegisterFunc(L, -3, "UpdateFrame", _m_UpdateFrame);
		Utils.RegisterFunc(L, -3, "CompareTo", _m_CompareTo);
		Utils.RegisterFunc(L, -3, "GetAOIDebugInfo", _m_GetAOIDebugInfo);
		Utils.RegisterFunc(L, -3, "ForceRefreshAOIStatus", _m_ForceRefreshAOIStatus);
		Utils.RegisterFunc(L, -2, "gridId", _g_get_gridId);
		Utils.RegisterFunc(L, -2, "BlockGroupType", _g_get_BlockGroupType);
		Utils.RegisterFunc(L, -2, "BlockId", _g_get_BlockId);
		Utils.RegisterFunc(L, -2, "buildEntityHandle", _g_get_buildEntityHandle);
		Utils.RegisterFunc(L, -2, "isValid", _g_get_isValid);
		Utils.RegisterFunc(L, -2, "BuildEntityId", _g_get_BuildEntityId);
		Utils.RegisterFunc(L, -2, "CanShowOutline", _g_get_CanShowOutline);
		Utils.RegisterFunc(L, -2, "isEditing", _g_get_isEditing);
		Utils.RegisterFunc(L, -2, "HomeBuildGroupType", _g_get_HomeBuildGroupType);
		Utils.RegisterFunc(L, -2, "worldMapBuildType", _g_get_worldMapBuildType);
		Utils.RegisterFunc(L, -2, "buildId", _g_get_buildId);
		Utils.RegisterFunc(L, -2, "isVertical", _g_get_isVertical);
		Utils.RegisterFunc(L, -2, "ObjectId", _g_get_ObjectId);
		Utils.RegisterFunc(L, -2, "Position", _g_get_Position);
		Utils.RegisterFunc(L, -2, "CellPosition", _g_get_CellPosition);
		Utils.RegisterFunc(L, -2, "IsInAOIRange", _g_get_IsInAOIRange);
		Utils.RegisterFunc(L, -2, "LastUpdateFrame", _g_get_LastUpdateFrame);
		Utils.RegisterFunc(L, -2, "AOIHandler", _g_get_AOIHandler);
		Utils.RegisterFunc(L, -2, "DistanceToPlayer", _g_get_DistanceToPlayer);
		Utils.RegisterFunc(L, -2, "MaxDistanceAOI", _g_get_MaxDistanceAOI);
		Utils.RegisterFunc(L, -2, "LodLevel", _g_get_LodLevel);
		Utils.RegisterFunc(L, -2, "IsShowLog", _g_get_IsShowLog);
		Utils.RegisterFunc(L, -2, "GroupType", _g_get_GroupType);
		Utils.RegisterFunc(L, -2, "EntityType", _g_get_EntityType);
		Utils.RegisterFunc(L, -2, "parent", _g_get_parent);
		Utils.RegisterFunc(L, -2, "TdObjConfig", _g_get_TdObjConfig);
		Utils.RegisterFunc(L, -2, "gridPos", _g_get_gridPos);
		Utils.RegisterFunc(L, -2, "rotId", _g_get_rotId);
		Utils.RegisterFunc(L, -2, "lightGrid", _g_get_lightGrid);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "offsetNode", _g_get_offsetNode);
		Utils.RegisterFunc(L, -2, "buildNode", _g_get_buildNode);
		Utils.RegisterFunc(L, -2, "followUpgradeNode", _g_get_followUpgradeNode);
		Utils.RegisterFunc(L, -2, "followCenterNode", _g_get_followCenterNode);
		Utils.RegisterFunc(L, -2, "followMainUINode", _g_get_followMainUINode);
		Utils.RegisterFunc(L, -2, "buildEffect", _g_get_buildEffect);
		Utils.RegisterFunc(L, -2, "skillHitTarget", _g_get_skillHitTarget);
		Utils.RegisterFunc(L, -2, "needSmoke", _g_get_needSmoke);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "IsCustomPosModel", _g_get_IsCustomPosModel);
		Utils.RegisterFunc(L, -1, "CanShowOutline", _s_set_CanShowOutline);
		Utils.RegisterFunc(L, -1, "isEditing", _s_set_isEditing);
		Utils.RegisterFunc(L, -1, "HomeBuildGroupType", _s_set_HomeBuildGroupType);
		Utils.RegisterFunc(L, -1, "worldMapBuildType", _s_set_worldMapBuildType);
		Utils.RegisterFunc(L, -1, "buildId", _s_set_buildId);
		Utils.RegisterFunc(L, -1, "ObjectId", _s_set_ObjectId);
		Utils.RegisterFunc(L, -1, "CellPosition", _s_set_CellPosition);
		Utils.RegisterFunc(L, -1, "IsInAOIRange", _s_set_IsInAOIRange);
		Utils.RegisterFunc(L, -1, "LastUpdateFrame", _s_set_LastUpdateFrame);
		Utils.RegisterFunc(L, -1, "AOIHandler", _s_set_AOIHandler);
		Utils.RegisterFunc(L, -1, "DistanceToPlayer", _s_set_DistanceToPlayer);
		Utils.RegisterFunc(L, -1, "MaxDistanceAOI", _s_set_MaxDistanceAOI);
		Utils.RegisterFunc(L, -1, "LodLevel", _s_set_LodLevel);
		Utils.RegisterFunc(L, -1, "parent", _s_set_parent);
		Utils.RegisterFunc(L, -1, "TdObjConfig", _s_set_TdObjConfig);
		Utils.RegisterFunc(L, -1, "gridPos", _s_set_gridPos);
		Utils.RegisterFunc(L, -1, "rotId", _s_set_rotId);
		Utils.RegisterFunc(L, -1, "lightGrid", _s_set_lightGrid);
		Utils.RegisterFunc(L, -1, "root", _s_set_root);
		Utils.RegisterFunc(L, -1, "offsetNode", _s_set_offsetNode);
		Utils.RegisterFunc(L, -1, "buildNode", _s_set_buildNode);
		Utils.RegisterFunc(L, -1, "followUpgradeNode", _s_set_followUpgradeNode);
		Utils.RegisterFunc(L, -1, "followCenterNode", _s_set_followCenterNode);
		Utils.RegisterFunc(L, -1, "followMainUINode", _s_set_followMainUINode);
		Utils.RegisterFunc(L, -1, "buildEffect", _s_set_buildEffect);
		Utils.RegisterFunc(L, -1, "skillHitTarget", _s_set_skillHitTarget);
		Utils.RegisterFunc(L, -1, "needSmoke", _s_set_needSmoke);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "IsCustomPosModel", _s_set_IsCustomPosModel);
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
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint groupType = LuaRef.xlua_touint(L, 2);
				uint blockId = LuaRef.xlua_touint(L, 3);
				BaseHomeBuild o = new BaseHomeBuild(groupType, blockId);
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCanShowOutline(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool newValue = LuaRef.lua_toboolean(L, 2);
			baseHomeBuild.UpdateCanShowOutline(newValue);
			return 0;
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
			bool value = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFieldBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsExistBuild(IntPtr L)
	{
		try
		{
			bool value = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsExistBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPreBuild(IntPtr L)
	{
		try
		{
			bool value = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPreBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShow(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool state = LuaRef.lua_toboolean(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				baseHomeBuild.SetShow(state, isForce);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool state2 = LuaRef.lua_toboolean(L, 2);
				baseHomeBuild.SetShow(state2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.SetShow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInitLoad(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInitLoad();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReady(IntPtr L)
	{
		try
		{
			bool value = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsReady();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshSelect(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float delay = (float)LuaRef.lua_tonumber(L, 2);
				baseHomeBuild.OnRefreshSelect(delay);
				return 0;
			}
			if (num == 1)
			{
				baseHomeBuild.OnRefreshSelect();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.OnRefreshSelect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Delete(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Delete();
			return 0;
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
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDelBuild(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needDelay = LuaRef.lua_toboolean(L, 2);
				baseHomeBuild.OnDelBuild(needDelay);
				return 0;
			}
			if (num == 1)
			{
				baseHomeBuild.OnDelBuild();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.OnDelBuild!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelBuild(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelBuild();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshBuildFromData(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshBuildFromData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAddBuild(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAddBuild();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshBuildState(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshBuildState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStoreData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildData storeData = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).GetStoreData();
			objectTranslator.Push(L, storeData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuildData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool hadDel = LuaRef.lua_toboolean(L, 2);
				HomeBuildData homeBuildData = baseHomeBuild.GetHomeBuildData(hadDel);
				objectTranslator.Push(L, homeBuildData);
				return 1;
			}
			if (num == 1)
			{
				HomeBuildData homeBuildData2 = baseHomeBuild.GetHomeBuildData();
				objectTranslator.Push(L, homeBuildData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.GetHomeBuildData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuildId(IntPtr L)
	{
		try
		{
			int homeBuildId = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHomeBuildId();
			LuaRef.xlua_pushinteger(L, homeBuildId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<uint?>(L, 2))
			{
				objectTranslator.Get(L, 2, out uint? v);
				Vector2 size = baseHomeBuild.GetSize(v);
				objectTranslator.PushUnityEngineVector2(L, size);
				return 1;
			}
			if (num == 1)
			{
				Vector2 size2 = baseHomeBuild.GetSize();
				objectTranslator.PushUnityEngineVector2(L, size2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.GetSize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 offset = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).GetOffset();
			objectTranslator.PushUnityEngineVector2(L, offset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOffsetRotId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			Vector2 offsetRotId = baseHomeBuild.GetOffsetRotId(val);
			objectTranslator.PushUnityEngineVector2(L, offsetRotId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGridInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).GetGridInfo(out var gridPos, out var gridSize);
			objectTranslator.PushUnityEngineVector2(L, gridPos);
			objectTranslator.PushUnityEngineVector2(L, gridSize);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGridIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<List<uint>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<uint?>(L, 4))
			{
				List<uint> list = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				uint targetGridId = LuaRef.xlua_touint(L, 3);
				objectTranslator.Get(L, 4, out uint? v);
				List<uint> gridIdList = baseHomeBuild.GetGridIdList(ref list, targetGridId, v);
				objectTranslator.Push(L, gridIdList);
				objectTranslator.Push(L, list);
				return 2;
			}
			if (num == 3 && objectTranslator.Assignable<List<uint>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				List<uint> list2 = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				uint targetGridId2 = LuaRef.xlua_touint(L, 3);
				List<uint> gridIdList2 = baseHomeBuild.GetGridIdList(ref list2, targetGridId2);
				objectTranslator.Push(L, gridIdList2);
				objectTranslator.Push(L, list2);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<List<uint>>(L, 2))
			{
				List<uint> list3 = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				List<uint> gridIdList3 = baseHomeBuild.GetGridIdList(ref list3);
				objectTranslator.Push(L, gridIdList3);
				objectTranslator.Push(L, list3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.GetGridIdList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNearGridIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			List<uint> list = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
			List<uint> nearGridIdList = baseHomeBuild.GetNearGridIdList(ref list);
			objectTranslator.Push(L, nearGridIdList);
			objectTranslator.Push(L, list);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGridFullInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).GetGridFullInfo(out var gridPos, out var gridSize, out var petPos, out var petSize, out var rotY);
			objectTranslator.PushUnityEngineVector2(L, gridPos);
			objectTranslator.PushUnityEngineVector2(L, gridSize);
			objectTranslator.PushUnityEngineVector2(L, petPos);
			objectTranslator.PushUnityEngineVector2(L, petSize);
			LuaRef.lua_pushnumber(L, rotY);
			return 5;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector2 val);
				uint rot = LuaRef.xlua_touint(L, 3);
				bool force = LuaRef.lua_toboolean(L, 4);
				bool isSeverData = LuaRef.lua_toboolean(L, 5);
				baseHomeBuild.SetLocate(val, rot, force, isSeverData);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector2 val2);
				uint rot2 = LuaRef.xlua_touint(L, 3);
				bool force2 = LuaRef.lua_toboolean(L, 4);
				baseHomeBuild.SetLocate(val2, rot2, force2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector2 val3);
				uint rot3 = LuaRef.xlua_touint(L, 3);
				baseHomeBuild.SetLocate(val3, rot3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.SetLocate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetBgrResource(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetBgrResource();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPutState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildPutState putState = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).GetPutState();
			objectTranslator.Push(L, putState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetWorkPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			HomePet petObj = (HomePet)objectTranslator.GetObject(L, 2, typeof(HomePet));
			baseHomeBuild.GetPetWorkPoint(petObj, out var resPos, out var resRotY);
			objectTranslator.PushUnityEngineVector3(L, resPos);
			LuaRef.lua_pushnumber(L, resRotY);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdateGridShow(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdateGridShow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrBuildAnim(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string currBuildAnim = Lua.lua_tostring(L, 2);
			baseHomeBuild.SetCurrBuildAnim(currBuildAnim);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m__RefreshEntityState(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1))._RefreshEntityState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySmoke(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlaySmoke();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetUsingBrgRender(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool immediately = LuaRef.lua_toboolean(L, 2);
				baseHomeBuild.TrySetUsingBrgRender(immediately);
				return 0;
			}
			if (num == 1)
			{
				baseHomeBuild.TrySetUsingBrgRender();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.TrySetUsingBrgRender!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRemoveBrgFromVisibleControl(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool immediately = LuaRef.lua_toboolean(L, 2);
				baseHomeBuild.TryRemoveBrgFromVisibleControl(immediately);
				return 0;
			}
			if (num == 1)
			{
				baseHomeBuild.TryRemoveBrgFromVisibleControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.BaseHomeBuild.TryRemoveBrgFromVisibleControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetEditorBuildEntityActive(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool active = LuaRef.lua_toboolean(L, 2);
			baseHomeBuild.OnSetEditorBuildEntityActive(active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdateSingle(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdateSingle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHomeBuildType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EHomeBuildType eHomeBuildType = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnGetHomeBuildType();
			objectTranslator.Push(L, eHomeBuildType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshBuildBlock(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshBuildBlock();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 val = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnWorldPos();
			objectTranslator.PushUnityEngineVector3(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadBuild(IntPtr L)
	{
		try
		{
			bool value = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnIsHadBuild();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBuildPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 val = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnGetBuildPos();
			objectTranslator.PushUnityEngineVector3(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBuildNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject o = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnGetBuildNode();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetInteractionNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject o = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnGetInteractionNode();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetHomeEntityVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EEntityHideSource v);
			bool immediately = LuaRef.lua_toboolean(L, 4);
			baseHomeBuild.OnSetHomeEntityVisible(visible, v, immediately);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshEffect(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetAOIGroupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EAOIGroupType eAOIGroupType = ((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).OnGetAOIGroupType();
			objectTranslator.Push(L, eAOIGroupType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInitAOIRange(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInitAOIRange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterAOIRange(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterAOIRange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitAOIRange(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitAOIRange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCellChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2Int v);
			objectTranslator.Get(L, 3, out Vector2Int v2);
			baseHomeBuild.OnCellChanged(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLodLevelChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAOILodLevel v);
			objectTranslator.Get(L, 3, out EAOILodLevel v2);
			baseHomeBuild.OnLodLevelChanged(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateFrame(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int frameIndex = LuaRef.xlua_tointeger(L, 2);
			baseHomeBuild.UpdateFrame(frameIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompareTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			IHomeAOI other = (IHomeAOI)objectTranslator.GetObject(L, 2, typeof(IHomeAOI));
			int value = baseHomeBuild.CompareTo(other);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAOIDebugInfo(IntPtr L)
	{
		try
		{
			string aOIDebugInfo = ((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAOIDebugInfo();
			Lua.lua_pushstring(L, aOIDebugInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceRefreshAOIStatus(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceRefreshAOIStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gridId(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.gridId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlockGroupType(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.BlockGroupType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlockId(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.BlockId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buildEntityHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.buildEntityHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isValid(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.isValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildEntityId(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseHomeBuild.BuildEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanShowOutline(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.CanShowOutline);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isEditing(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.isEditing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeBuildGroupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.HomeBuildGroupType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldMapBuildType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.worldMapBuildType);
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
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.buildId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isVertical(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.isVertical);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ObjectId(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseHomeBuild.ObjectId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Position(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseHomeBuild.Position);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CellPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.CellPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInAOIRange(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.IsInAOIRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastUpdateFrame(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseHomeBuild.LastUpdateFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, baseHomeBuild.AOIHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DistanceToPlayer(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseHomeBuild.DistanceToPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxDistanceAOI(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseHomeBuild.MaxDistanceAOI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LodLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.LodLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsShowLog(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.IsShowLog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GroupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.GroupType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.EntityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.parent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TdObjConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.TdObjConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gridPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, baseHomeBuild.gridPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotId(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.rotId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lightGrid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.lightGrid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_offsetNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.offsetNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buildNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.buildNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followUpgradeNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.followUpgradeNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followCenterNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.followCenterNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followMainUINode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.followMainUINode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buildEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.buildEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillHitTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHomeBuild.skillHitTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needSmoke(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.needSmoke);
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
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHomeBuild.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsCustomPosModel(IntPtr L)
	{
		try
		{
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseHomeBuild.IsCustomPosModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CanShowOutline(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanShowOutline = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isEditing(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isEditing = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HomeBuildGroupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeBuildGroupType v);
			baseHomeBuild.HomeBuildGroupType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_worldMapBuildType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapBuildType v);
			baseHomeBuild.worldMapBuildType = v;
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
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).buildId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ObjectId(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ObjectId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CellPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2Int v);
			baseHomeBuild.CellPosition = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsInAOIRange(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInAOIRange = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LastUpdateFrame(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LastUpdateFrame = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).AOIHandler = (IAOIHandler)objectTranslator.GetObject(L, 2, typeof(IAOIHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DistanceToPlayer(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DistanceToPlayer = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MaxDistanceAOI(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaxDistanceAOI = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LodLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAOILodLevel v);
			baseHomeBuild.LodLevel = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_parent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).parent = (HomeBuildBlock)objectTranslator.GetObject(L, 2, typeof(HomeBuildBlock));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_TdObjConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDHomeObject v);
			baseHomeBuild.TdObjConfig = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gridPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild baseHomeBuild = (BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			baseHomeBuild.gridPos = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotId(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rotId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lightGrid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).lightGrid = (HomeBuildLightGrid)objectTranslator.GetObject(L, 2, typeof(HomeBuildLightGrid));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).root = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_offsetNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).offsetNode = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_buildNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).buildNode = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followUpgradeNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).followUpgradeNode = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followCenterNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).followCenterNode = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followMainUINode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).followMainUINode = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_buildEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).buildEffect = (HomeBuildingEffect)objectTranslator.GetObject(L, 2, typeof(HomeBuildingEffect));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillHitTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHomeBuild)objectTranslator.FastGetCSObj(L, 1)).skillHitTarget = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_needSmoke(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).needSmoke = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsCustomPosModel(IntPtr L)
	{
		try
		{
			((BaseHomeBuild)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsCustomPosModel = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
