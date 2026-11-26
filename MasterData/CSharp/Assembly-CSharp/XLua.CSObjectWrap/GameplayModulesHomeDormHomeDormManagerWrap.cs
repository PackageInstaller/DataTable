using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayModulesHomeDormHomeDormManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeDormManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 7, 3);
		Utils.RegisterFunc(L, -3, "SetInteractFurnitureId", _m_SetInteractFurnitureId);
		Utils.RegisterFunc(L, -3, "OnEnterDorm", _m_OnEnterDorm);
		Utils.RegisterFunc(L, -3, "OnInitDorm", _m_OnInitDorm);
		Utils.RegisterFunc(L, -3, "OnGetLoadCount", _m_OnGetLoadCount);
		Utils.RegisterFunc(L, -3, "OnExitDorm", _m_OnExitDorm);
		Utils.RegisterFunc(L, -3, "OnFurnitureRefreshOver", _m_OnFurnitureRefreshOver);
		Utils.RegisterFunc(L, -3, "OnRoleEntityRefreshOver", _m_OnRoleEntityRefreshOver);
		Utils.RegisterFunc(L, -3, "OnGetDormRole", _m_OnGetDormRole);
		Utils.RegisterFunc(L, -3, "GetHomeDormStore", _m_GetHomeDormStore);
		Utils.RegisterFunc(L, -3, "RefreshPreVisitBuildGuid", _m_RefreshPreVisitBuildGuid);
		Utils.RegisterFunc(L, -3, "OnGetFurnitureEntity", _m_OnGetFurnitureEntity);
		Utils.RegisterFunc(L, -3, "OnGetCurInteractionFurniture", _m_OnGetCurInteractionFurniture);
		Utils.RegisterFunc(L, -3, "OnGetFurnitureCount", _m_OnGetFurnitureCount);
		Utils.RegisterFunc(L, -3, "OnGetCurRoleId", _m_OnGetCurRoleId);
		Utils.RegisterFunc(L, -3, "OnDisposeFurniture", _m_OnDisposeFurniture);
		Utils.RegisterFunc(L, -3, "OnGetDefaultFurniture", _m_OnGetDefaultFurniture);
		Utils.RegisterFunc(L, -3, "OnRandomNextInteraction", _m_OnRandomNextInteraction);
		Utils.RegisterFunc(L, -3, "OnOrderedNextInteraction", _m_OnOrderedNextInteraction);
		Utils.RegisterFunc(L, -3, "OnOrderedNextInteractionExceptDoubleInteractFurniture", _m_OnOrderedNextInteractionExceptDoubleInteractFurniture);
		Utils.RegisterFunc(L, -3, "Switch2TargetFurniture", _m_Switch2TargetFurniture);
		Utils.RegisterFunc(L, -3, "IsHasNextInteractionFurnitureExceptDoubleInteractFurniture", _m_IsHasNextInteractionFurnitureExceptDoubleInteractFurniture);
		Utils.RegisterFunc(L, -3, "OnPlayInteractionAnimation", _m_OnPlayInteractionAnimation);
		Utils.RegisterFunc(L, -3, "OnIsShowBranch", _m_OnIsShowBranch);
		Utils.RegisterFunc(L, -3, "OnGetFurnitureConfig", _m_OnGetFurnitureConfig);
		Utils.RegisterFunc(L, -3, "IsHasTargetFurniture", _m_IsHasTargetFurniture);
		Utils.RegisterFunc(L, -3, "RequestChangeHeroDormScene", _m_RequestChangeHeroDormScene);
		Utils.RegisterFunc(L, -3, "OnPlayCurDormProcessFragId", _m_OnPlayCurDormProcessFragId);
		Utils.RegisterFunc(L, -3, "OnPlayCurDormProcessDefaultFrag", _m_OnPlayCurDormProcessDefaultFrag);
		Utils.RegisterFunc(L, -3, "OnPlayCurDormProcessWorldFrag", _m_OnPlayCurDormProcessWorldFrag);
		Utils.RegisterFunc(L, -3, "OnPlayDormProcessFragIndex", _m_OnPlayDormProcessFragIndex);
		Utils.RegisterFunc(L, -3, "OnGetHomeDormFurnitureCfg", _m_OnGetHomeDormFurnitureCfg);
		Utils.RegisterFunc(L, -3, "OnGetDormStoryIdByFurniture", _m_OnGetDormStoryIdByFurniture);
		Utils.RegisterFunc(L, -3, "OnGetCurDormTimelineId", _m_OnGetCurDormTimelineId);
		Utils.RegisterFunc(L, -3, "OnGetCurDormTimelineDefaultFragId", _m_OnGetCurDormTimelineDefaultFragId);
		Utils.RegisterFunc(L, -3, "OnGetCurDormTimelineWorldFragId", _m_OnGetCurDormTimelineWorldFragId);
		Utils.RegisterFunc(L, -2, "IsInDorm", _g_get_IsInDorm);
		Utils.RegisterFunc(L, -2, "LastInteractionFurnitureId", _g_get_LastInteractionFurnitureId);
		Utils.RegisterFunc(L, -2, "CurInteractionFurnitureId", _g_get_CurInteractionFurnitureId);
		Utils.RegisterFunc(L, -2, "recentActivateSceneItemId", _g_get_recentActivateSceneItemId);
		Utils.RegisterFunc(L, -2, "preVisitBuildGuid", _g_get_preVisitBuildGuid);
		Utils.RegisterFunc(L, -2, "changeDormSceneHeroId", _g_get_changeDormSceneHeroId);
		Utils.RegisterFunc(L, -2, "changeDormSceneItemId", _g_get_changeDormSceneItemId);
		Utils.RegisterFunc(L, -1, "preVisitBuildGuid", _s_set_preVisitBuildGuid);
		Utils.RegisterFunc(L, -1, "changeDormSceneHeroId", _s_set_changeDormSceneHeroId);
		Utils.RegisterFunc(L, -1, "changeDormSceneItemId", _s_set_changeDormSceneItemId);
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
				HomeDormManager o = new HomeDormManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInteractFurnitureId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int interactFurnitureId = LuaRef.xlua_tointeger(L, 2);
			homeDormManager.SetInteractFurnitureId(interactFurnitureId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterDorm(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterDorm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInitDorm(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInitDorm();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetLoadCount(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetLoadCount();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitDorm(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitDorm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnFurnitureRefreshOver(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnFurnitureRefreshOver();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRoleEntityRefreshOver(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRoleEntityRefreshOver();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDormRole(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormRole o = ((HomeDormManager)objectTranslator.FastGetCSObj(L, 1)).OnGetDormRole();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeDormStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormStore homeDormStore = ((HomeDormManager)objectTranslator.FastGetCSObj(L, 1)).GetHomeDormStore();
			objectTranslator.Push(L, homeDormStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPreVisitBuildGuid(IntPtr L)
	{
		try
		{
			uint value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshPreVisitBuildGuid();
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetFurnitureEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormManager homeDormManager = (HomeDormManager)objectTranslator.FastGetCSObj(L, 1);
			int furnitureId = LuaRef.xlua_tointeger(L, 2);
			EntityHandle o = homeDormManager.OnGetFurnitureEntity(furnitureId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurInteractionFurniture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle o = ((HomeDormManager)objectTranslator.FastGetCSObj(L, 1)).OnGetCurInteractionFurniture();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetFurnitureCount(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetFurnitureCount();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurRoleId(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetCurRoleId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDisposeFurniture(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDisposeFurniture();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDefaultFurniture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormManager homeDormManager = (HomeDormManager)objectTranslator.FastGetCSObj(L, 1);
			int roleConfigId = LuaRef.xlua_tointeger(L, 2);
			List<int> o = homeDormManager.OnGetDefaultFurniture(roleConfigId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRandomNextInteraction(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needBlack = LuaRef.lua_toboolean(L, 2);
				homeDormManager.OnRandomNextInteraction(needBlack);
				return 0;
			}
			if (num == 1)
			{
				homeDormManager.OnRandomNextInteraction();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.OnRandomNextInteraction!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnOrderedNextInteraction(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needBlack = LuaRef.lua_toboolean(L, 2);
				homeDormManager.OnOrderedNextInteraction(needBlack);
				return 0;
			}
			if (num == 1)
			{
				homeDormManager.OnOrderedNextInteraction();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.OnOrderedNextInteraction!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnOrderedNextInteractionExceptDoubleInteractFurniture(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needBlack = LuaRef.lua_toboolean(L, 2);
				homeDormManager.OnOrderedNextInteractionExceptDoubleInteractFurniture(needBlack);
				return 0;
			}
			if (num == 1)
			{
				homeDormManager.OnOrderedNextInteractionExceptDoubleInteractFurniture();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.OnOrderedNextInteractionExceptDoubleInteractFurniture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Switch2TargetFurniture(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int furnitureId = LuaRef.xlua_tointeger(L, 2);
				bool needBlack = LuaRef.lua_toboolean(L, 3);
				homeDormManager.Switch2TargetFurniture(furnitureId, needBlack);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int furnitureId2 = LuaRef.xlua_tointeger(L, 2);
				homeDormManager.Switch2TargetFurniture(furnitureId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.Switch2TargetFurniture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHasNextInteractionFurnitureExceptDoubleInteractFurniture(IntPtr L)
	{
		try
		{
			bool value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsHasNextInteractionFurnitureExceptDoubleInteractFurniture();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayInteractionAnimation(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animName = Lua.lua_tostring(L, 2);
			homeDormManager.OnPlayInteractionAnimation(animName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsShowBranch(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int branchId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeDormManager.OnIsShowBranch(branchId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetFurnitureConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDHomeDormFurniture tDHomeDormFurniture = ((HomeDormManager)objectTranslator.FastGetCSObj(L, 1)).OnGetFurnitureConfig();
			objectTranslator.Push(L, tDHomeDormFurniture);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHasTargetFurniture(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int furnitureId = LuaRef.xlua_tointeger(L, 2);
			bool value = homeDormManager.IsHasTargetFurniture(furnitureId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestChangeHeroDormScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormManager homeDormManager = (HomeDormManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Action>(L, 6))
			{
				ulong heroGuid = LuaRef.lua_touint64(L, 2);
				uint buildGuid = LuaRef.xlua_touint(L, 3);
				uint itemId = LuaRef.xlua_touint(L, 4);
				bool isChangeInDormScene = LuaRef.lua_toboolean(L, 5);
				Action callback = objectTranslator.GetDelegate<Action>(L, 6);
				homeDormManager.RequestChangeHeroDormScene(heroGuid, buildGuid, itemId, isChangeInDormScene, callback);
				return 0;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				ulong heroGuid2 = LuaRef.lua_touint64(L, 2);
				uint buildGuid2 = LuaRef.xlua_touint(L, 3);
				uint itemId2 = LuaRef.xlua_touint(L, 4);
				bool isChangeInDormScene2 = LuaRef.lua_toboolean(L, 5);
				homeDormManager.RequestChangeHeroDormScene(heroGuid2, buildGuid2, itemId2, isChangeInDormScene2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.RequestChangeHeroDormScene!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayCurDormProcessFragId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int fragId = LuaRef.xlua_tointeger(L, 2);
			homeDormManager.OnPlayCurDormProcessFragId(fragId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayCurDormProcessDefaultFrag(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPlayCurDormProcessDefaultFrag();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayCurDormProcessWorldFrag(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPlayCurDormProcessWorldFrag();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayDormProcessFragIndex(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int dormStoryId = LuaRef.xlua_tointeger(L, 2);
				int fragId = LuaRef.xlua_tointeger(L, 3);
				homeDormManager.OnPlayDormProcessFragIndex(dormStoryId, fragId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int dormStoryId2 = LuaRef.xlua_tointeger(L, 2);
				homeDormManager.OnPlayDormProcessFragIndex(dormStoryId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.HomeDorm.HomeDormManager.OnPlayDormProcessFragIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHomeDormFurnitureCfg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeDormManager homeDormManager = (HomeDormManager)objectTranslator.FastGetCSObj(L, 1);
			int furnitureId = LuaRef.xlua_tointeger(L, 2);
			TDHomeDormFurniture tDHomeDormFurniture = homeDormManager.OnGetHomeDormFurnitureCfg(furnitureId);
			objectTranslator.Push(L, tDHomeDormFurniture);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetDormStoryIdByFurniture(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int furnitureId = LuaRef.xlua_tointeger(L, 2);
			int value = homeDormManager.OnGetDormStoryIdByFurniture(furnitureId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurDormTimelineId(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetCurDormTimelineId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurDormTimelineDefaultFragId(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetCurDormTimelineDefaultFragId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetCurDormTimelineWorldFragId(IntPtr L)
	{
		try
		{
			int value = ((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetCurDormTimelineWorldFragId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInDorm(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeDormManager.IsInDorm);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastInteractionFurnitureId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeDormManager.LastInteractionFurnitureId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurInteractionFurnitureId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeDormManager.CurInteractionFurnitureId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_recentActivateSceneItemId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeDormManager.recentActivateSceneItemId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preVisitBuildGuid(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeDormManager.preVisitBuildGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_changeDormSceneHeroId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeDormManager.changeDormSceneHeroId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_changeDormSceneItemId(IntPtr L)
	{
		try
		{
			HomeDormManager homeDormManager = (HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeDormManager.changeDormSceneItemId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_preVisitBuildGuid(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preVisitBuildGuid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_changeDormSceneHeroId(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).changeDormSceneHeroId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_changeDormSceneItemId(IntPtr L)
	{
		try
		{
			((HomeDormManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).changeDormSceneItemId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
