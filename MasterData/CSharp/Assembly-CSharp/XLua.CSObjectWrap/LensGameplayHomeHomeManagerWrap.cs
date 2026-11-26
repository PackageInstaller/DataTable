using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 53, 29, 2);
		Utils.RegisterFunc(L, -3, "SetFocusBlock", _m_SetFocusBlock);
		Utils.RegisterFunc(L, -3, "EnterHome", _m_EnterHome);
		Utils.RegisterFunc(L, -3, "InitHome", _m_InitHome);
		Utils.RegisterFunc(L, -3, "GetLoadCount", _m_GetLoadCount);
		Utils.RegisterFunc(L, -3, "ExitHome", _m_ExitHome);
		Utils.RegisterFunc(L, -3, "DisposeAllData", _m_DisposeAllData);
		Utils.RegisterFunc(L, -3, "RegisterEvents", _m_RegisterEvents);
		Utils.RegisterFunc(L, -3, "UnregisterEvents", _m_UnregisterEvents);
		Utils.RegisterFunc(L, -3, "LockAllEffect", _m_LockAllEffect);
		Utils.RegisterFunc(L, -3, "SetAllPetHide", _m_SetAllPetHide);
		Utils.RegisterFunc(L, -3, "CheckHeroIsStrollingInHome", _m_CheckHeroIsStrollingInHome);
		Utils.RegisterFunc(L, -3, "OnGetMaxNumFieldNum", _m_OnGetMaxNumFieldNum);
		Utils.RegisterFunc(L, -3, "GetMaxBuildNumById", _m_GetMaxBuildNumById);
		Utils.RegisterFunc(L, -3, "LookAtBuild", _m_LookAtBuild);
		Utils.RegisterFunc(L, -3, "LookAtBuilding", _m_LookAtBuilding);
		Utils.RegisterFunc(L, -3, "ExitLookAtBuilding", _m_ExitLookAtBuilding);
		Utils.RegisterFunc(L, -3, "LookAtBlock", _m_LookAtBlock);
		Utils.RegisterFunc(L, -3, "ReqLocateBuilding", _m_ReqLocateBuilding);
		Utils.RegisterFunc(L, -3, "DoHomeWorkEvent", _m_DoHomeWorkEvent);
		Utils.RegisterFunc(L, -3, "TryInvokePlow", _m_TryInvokePlow);
		Utils.RegisterFunc(L, -3, "InvokePlow", _m_InvokePlow);
		Utils.RegisterFunc(L, -3, "TryInvokeRetireFarmland", _m_TryInvokeRetireFarmland);
		Utils.RegisterFunc(L, -3, "InvokeRetireFarmland", _m_InvokeRetireFarmland);
		Utils.RegisterFunc(L, -3, "FastPlowForGm", _m_FastPlowForGm);
		Utils.RegisterFunc(L, -3, "FastPlantForGm", _m_FastPlantForGm);
		Utils.RegisterFunc(L, -3, "SetRootActive", _m_SetRootActive);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractBlockId", _m_GetCurrentInteractBlockId);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractGridId", _m_GetCurrentInteractGridId);
		Utils.RegisterFunc(L, -3, "GetCurrentInteractBuildGuid", _m_GetCurrentInteractBuildGuid);
		Utils.RegisterFunc(L, -3, "IsCurrentInteractPet", _m_IsCurrentInteractPet);
		Utils.RegisterFunc(L, -3, "OnHomeBuildsCheck", _m_OnHomeBuildsCheck);
		Utils.RegisterFunc(L, -3, "GetInteractBlockIdAndGridIdWithPlayerByOffset", _m_GetInteractBlockIdAndGridIdWithPlayerByOffset);
		Utils.RegisterFunc(L, -3, "GetHomeBlock", _m_GetHomeBlock);
		Utils.RegisterFunc(L, -3, "GetHomeBuild", _m_GetHomeBuild);
		Utils.RegisterFunc(L, -3, "GetHomeBuildsByType", _m_GetHomeBuildsByType);
		Utils.RegisterFunc(L, -3, "GetMaxLevelHomeBuildByGroup", _m_GetMaxLevelHomeBuildByGroup);
		Utils.RegisterFunc(L, -3, "GetRestBlock", _m_GetRestBlock);
		Utils.RegisterFunc(L, -3, "GetHomeStore", _m_GetHomeStore);
		Utils.RegisterFunc(L, -3, "GetPetStore", _m_GetPetStore);
		Utils.RegisterFunc(L, -3, "GetWildBuffBuildStore", _m_GetWildBuffBuildStore);
		Utils.RegisterFunc(L, -3, "GetCurWorkingNumOfCollectionBuilding", _m_GetCurWorkingNumOfCollectionBuilding);
		Utils.RegisterFunc(L, -3, "SetHomeNpcAndKiboVisiable", _m_SetHomeNpcAndKiboVisiable);
		Utils.RegisterFunc(L, -3, "OnGetHomeLevel", _m_OnGetHomeLevel);
		Utils.RegisterFunc(L, -3, "OnSetHomeLevel", _m_OnSetHomeLevel);
		Utils.RegisterFunc(L, -3, "CheckBuildingUnlock", _m_CheckBuildingUnlock);
		Utils.RegisterFunc(L, -3, "OnCheckCanOpenBuildView", _m_OnCheckCanOpenBuildView);
		Utils.RegisterFunc(L, -3, "IsHomeLevelChanged", _m_IsHomeLevelChanged);
		Utils.RegisterFunc(L, -3, "OnSetPlayerIgnoreMoveSlide", _m_OnSetPlayerIgnoreMoveSlide);
		Utils.RegisterFunc(L, -3, "OnEnterBuildEditorModel", _m_OnEnterBuildEditorModel);
		Utils.RegisterFunc(L, -3, "OnExitBuildEditorModel", _m_OnExitBuildEditorModel);
		Utils.RegisterFunc(L, -3, "OnIsDecorateBuildType", _m_OnIsDecorateBuildType);
		Utils.RegisterFunc(L, -3, "OnIsNeedHudSystemWithBuild", _m_OnIsNeedHudSystemWithBuild);
		Utils.RegisterFunc(L, -3, "OnRefreshHomeEffect", _m_OnRefreshHomeEffect);
		Utils.RegisterFunc(L, -2, "isInHome", _g_get_isInHome);
		Utils.RegisterFunc(L, -2, "focusBlock", _g_get_focusBlock);
		Utils.RegisterFunc(L, -2, "isLockEffect", _g_get_isLockEffect);
		Utils.RegisterFunc(L, -2, "IsOpenFieldAdsorb", _g_get_IsOpenFieldAdsorb);
		Utils.RegisterFunc(L, -2, "IsShowEffect", _g_get_IsShowEffect);
		Utils.RegisterFunc(L, -2, "ConfigModule", _g_get_ConfigModule);
		Utils.RegisterFunc(L, -2, "BRGModule", _g_get_BRGModule);
		Utils.RegisterFunc(L, -2, "BlockModule", _g_get_BlockModule);
		Utils.RegisterFunc(L, -2, "RestBlockModule", _g_get_RestBlockModule);
		Utils.RegisterFunc(L, -2, "PetModule", _g_get_PetModule);
		Utils.RegisterFunc(L, -2, "SceneModule", _g_get_SceneModule);
		Utils.RegisterFunc(L, -2, "DormModule", _g_get_DormModule);
		Utils.RegisterFunc(L, -2, "InteractModule", _g_get_InteractModule);
		Utils.RegisterFunc(L, -2, "CaressModule", _g_get_CaressModule);
		Utils.RegisterFunc(L, -2, "HudModule", _g_get_HudModule);
		Utils.RegisterFunc(L, -2, "GroupAOIModule", _g_get_GroupAOIModule);
		Utils.RegisterFunc(L, -2, "HiZModule", _g_get_HiZModule);
		Utils.RegisterFunc(L, -2, "WishModule", _g_get_WishModule);
		Utils.RegisterFunc(L, -2, "BuildingNPCModule", _g_get_BuildingNPCModule);
		Utils.RegisterFunc(L, -2, "BuildModule", _g_get_BuildModule);
		Utils.RegisterFunc(L, -2, "RanchDropModule", _g_get_RanchDropModule);
		Utils.RegisterFunc(L, -2, "PoolModule", _g_get_PoolModule);
		Utils.RegisterFunc(L, -2, "PerformanceModule", _g_get_PerformanceModule);
		Utils.RegisterFunc(L, -2, "CropModule", _g_get_CropModule);
		Utils.RegisterFunc(L, -2, "curHomeMainMode", _g_get_curHomeMainMode);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "BuildNode", _g_get_BuildNode);
		Utils.RegisterFunc(L, -2, "PoolNode", _g_get_PoolNode);
		Utils.RegisterFunc(L, -2, "DynaNode", _g_get_DynaNode);
		Utils.RegisterFunc(L, -1, "focusBlock", _s_set_focusBlock);
		Utils.RegisterFunc(L, -1, "IsOpenFieldAdsorb", _s_set_IsOpenFieldAdsorb);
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
				HomeManager o = new HomeManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFocusBlock(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint focusBlock = LuaRef.xlua_touint(L, 2);
			homeManager.SetFocusBlock(focusBlock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterHome(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterHome();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitHome(IntPtr L)
	{
		try
		{
			int value = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitHome();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLoadCount(IntPtr L)
	{
		try
		{
			int loadCount = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLoadCount();
			LuaRef.xlua_pushinteger(L, loadCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitHome(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitHome();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAllData(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeAllData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvents(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterEvents();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEvents(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterEvents();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LockAllEffect(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isLock = LuaRef.lua_toboolean(L, 2);
			homeManager.LockAllEffect(isLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllPetHide(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isHide = LuaRef.lua_toboolean(L, 2);
			string key = Lua.lua_tostring(L, 3);
			homeManager.SetAllPetHide(isHide, key);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHeroIsStrollingInHome(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			bool value = homeManager.CheckHeroIsStrollingInHome(heroGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetMaxNumFieldNum(IntPtr L)
	{
		try
		{
			int value = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetMaxNumFieldNum();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxBuildNumById(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildId = LuaRef.xlua_tointeger(L, 2);
			int maxBuildNumById = homeManager.GetMaxBuildNumById(buildId);
			LuaRef.xlua_pushinteger(L, maxBuildNumById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			homeManager.LookAtBuild(guid, out var dis, out var focusTrans, out var centerTrans, out var mainUIFocusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			objectTranslator.Push(L, centerTrans);
			objectTranslator.Push(L, mainUIFocusTrans);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBuilding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			homeManager.LookAtBuilding(guid, out var dis, out var focusTrans, out var centerTrans, out var mainUIFocusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			objectTranslator.Push(L, centerTrans);
			objectTranslator.Push(L, mainUIFocusTrans);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitLookAtBuilding(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitLookAtBuilding();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			homeManager.LookAtBlock(blockId, out var dis, out var focusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			return 2;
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
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			uint buildId = LuaRef.xlua_touint(L, 3);
			uint blockId = LuaRef.xlua_touint(L, 4);
			uint anchor = LuaRef.xlua_touint(L, 5);
			uint direction = LuaRef.xlua_touint(L, 6);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 7);
			homeManager.ReqLocateBuilding(guid, buildId, blockId, anchor, direction, callback);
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
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerHomeSkillEffectKeyFrameValue = LuaRef.xlua_tointeger(L, 2);
			homeManager.DoHomeWorkEvent(playerHomeSkillEffectKeyFrameValue);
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
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryInvokePlow();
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
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvokePlow();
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
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryInvokeRetireFarmland();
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
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvokeRetireFarmland();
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
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FastPlowForGm();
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
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint seedId = LuaRef.xlua_touint(L, 2);
				homeManager.FastPlantForGm(seedId);
				return 0;
			}
			if (num == 1)
			{
				homeManager.FastPlantForGm();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeManager.FastPlantForGm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRootActive(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool rootActive = LuaRef.lua_toboolean(L, 2);
			homeManager.SetRootActive(rootActive);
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
			uint currentInteractBlockId = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractBlockId();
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
			uint currentInteractGridId = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractGridId();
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
			uint currentInteractBuildGuid = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentInteractBuildGuid();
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
			bool value = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsCurrentInteractPet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHomeBuildsCheck(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			object rspObject = objectTranslator.GetObject(L, 3, typeof(object));
			homeManager.OnHomeBuildsCheck(errorCode, rspObject);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInteractBlockIdAndGridIdWithPlayerByOffset(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float offset = (float)LuaRef.lua_tonumber(L, 2);
				bool needUnLock = LuaRef.lua_toboolean(L, 3);
				homeManager.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var gridId, offset, needUnLock);
				LuaRef.xlua_pushuint(L, blockId);
				LuaRef.xlua_pushuint(L, gridId);
				return 2;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float offset2 = (float)LuaRef.lua_tonumber(L, 2);
				homeManager.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId2, out var gridId2, offset2);
				LuaRef.xlua_pushuint(L, blockId2);
				LuaRef.xlua_pushuint(L, gridId2);
				return 2;
			}
			if (num == 1)
			{
				homeManager.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId3, out var gridId3);
				LuaRef.xlua_pushuint(L, blockId3);
				LuaRef.xlua_pushuint(L, gridId3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeManager.GetInteractBlockIdAndGridIdWithPlayerByOffset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			BaseHomeBlock homeBlock = homeManager.GetHomeBlock(id);
			objectTranslator.Push(L, homeBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			BaseHomeBuild homeBuild = homeManager.GetHomeBuild(guid);
			objectTranslator.Push(L, homeBuild);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuildsByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapBuildType v);
			List<BaseHomeBuild> homeBuildsByType = homeManager.GetHomeBuildsByType(v);
			objectTranslator.Push(L, homeBuildsByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxLevelHomeBuildByGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.xlua_tointeger(L, 2);
			BaseHomeBuild maxLevelHomeBuildByGroup = homeManager.GetMaxLevelHomeBuildByGroup(num);
			objectTranslator.Push(L, maxLevelHomeBuildByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRestBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeRestBlock restBlock = ((HomeManager)objectTranslator.FastGetCSObj(L, 1)).GetRestBlock();
			objectTranslator.Push(L, restBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStore homeStore = ((HomeManager)objectTranslator.FastGetCSObj(L, 1)).GetHomeStore();
			objectTranslator.Push(L, homeStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = ((HomeManager)objectTranslator.FastGetCSObj(L, 1)).GetPetStore();
			objectTranslator.Push(L, petStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildBuffBuildStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WildBuffBuildStore wildBuffBuildStore = ((HomeManager)objectTranslator.FastGetCSObj(L, 1)).GetWildBuffBuildStore();
			objectTranslator.Push(L, wildBuffBuildStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurWorkingNumOfCollectionBuilding(IntPtr L)
	{
		try
		{
			int curWorkingNumOfCollectionBuilding = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurWorkingNumOfCollectionBuilding();
			LuaRef.xlua_pushinteger(L, curWorkingNumOfCollectionBuilding);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomeNpcAndKiboVisiable(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool homeNpcAndKiboVisiable = LuaRef.lua_toboolean(L, 2);
			homeManager.SetHomeNpcAndKiboVisiable(homeNpcAndKiboVisiable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHomeLevel(IntPtr L)
	{
		try
		{
			int value = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetHomeLevel();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetHomeLevel(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int homeLv = LuaRef.xlua_tointeger(L, 2);
			homeManager.OnSetHomeLevel(homeLv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckBuildingUnlock(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildingType = LuaRef.xlua_tointeger(L, 2);
			bool value = homeManager.CheckBuildingUnlock(buildingType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckCanOpenBuildView(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int buildType = LuaRef.xlua_tointeger(L, 2);
				bool showTips = LuaRef.lua_toboolean(L, 3);
				bool value = homeManager.OnCheckCanOpenBuildView(buildType, showTips);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int buildType2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = homeManager.OnCheckCanOpenBuildView(buildType2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeManager.OnCheckCanOpenBuildView!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHomeLevelChanged(IntPtr L)
	{
		try
		{
			bool value = ((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsHomeLevelChanged();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetPlayerIgnoreMoveSlide(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ignoreMoveSlide = LuaRef.lua_toboolean(L, 2);
			homeManager.OnSetPlayerIgnoreMoveSlide(ignoreMoveSlide);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterBuildEditorModel(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterBuildEditorModel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitBuildEditorModel(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitBuildEditorModel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsDecorateBuildType(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint buildGuid = LuaRef.xlua_touint(L, 2);
			bool value = homeManager.OnIsDecorateBuildType(buildGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsNeedHudSystemWithBuild(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeManager.OnIsNeedHudSystemWithBuild(entityId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshHomeEffect(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshHomeEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInHome(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeManager.isInHome);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_focusBlock(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeManager.focusBlock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLockEffect(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeManager.isLockEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsOpenFieldAdsorb(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeManager.IsOpenFieldAdsorb);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsShowEffect(IntPtr L)
	{
		try
		{
			HomeManager homeManager = (HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeManager.IsShowEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ConfigModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.ConfigModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BRGModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.BRGModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlockModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.BlockModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RestBlockModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.RestBlockModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.PetModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SceneModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.SceneModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DormModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.DormModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InteractModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.InteractModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CaressModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.CaressModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HudModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.HudModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GroupAOIModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.GroupAOIModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HiZModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.HiZModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WishModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.WishModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildingNPCModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.BuildingNPCModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.BuildModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RanchDropModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.RanchDropModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PoolModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.PoolModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PerformanceModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.PerformanceModule);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CropModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.CropModule);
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
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.curHomeMainMode);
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
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.BuildNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PoolNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.PoolNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DynaNode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeManager homeManager = (HomeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeManager.DynaNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_focusBlock(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).focusBlock = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsOpenFieldAdsorb(IntPtr L)
	{
		try
		{
			((HomeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOpenFieldAdsorb = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
