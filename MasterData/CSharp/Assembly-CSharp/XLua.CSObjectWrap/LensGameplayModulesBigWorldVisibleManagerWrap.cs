using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldVisibleManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(VisibleManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 0, 0);
		Utils.RegisterFunc(L, -3, "SetArtSceneVisible", _m_SetArtSceneVisible);
		Utils.RegisterFunc(L, -3, "UISetArtSceneVisible", _m_UISetArtSceneVisible);
		Utils.RegisterFunc(L, -3, "SetWeatherActive", _m_SetWeatherActive);
		Utils.RegisterFunc(L, -3, "UISetWeatherActive", _m_UISetWeatherActive);
		Utils.RegisterFunc(L, -3, "CreateVisibleHandler", _m_CreateVisibleHandler);
		Utils.RegisterFunc(L, -3, "SetEntityVisible", _m_SetEntityVisible);
		Utils.RegisterFunc(L, -3, "SetWorldObjectVisible", _m_SetWorldObjectVisible);
		Utils.RegisterFunc(L, -3, "SetEnemyGroupVisible", _m_SetEnemyGroupVisible);
		Utils.RegisterFunc(L, -3, "SetWorldTypeVisible", _m_SetWorldTypeVisible);
		Utils.RegisterFunc(L, -3, "SetWorldTypeIgnorePlayableVisible", _m_SetWorldTypeIgnorePlayableVisible);
		Utils.RegisterFunc(L, -3, "SetHomeEntityVisible", _m_SetHomeEntityVisible);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForLuaPhotograph", _m_SetEntityVisibleForLuaPhotograph);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForFormationRender", _m_SetEntityVisibleForFormationRender);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForStoryRender", _m_SetEntityVisibleForStoryRender);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForStoryLogic", _m_SetEntityVisibleForStoryLogic);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForPlayableRender", _m_SetEntityVisibleForPlayableRender);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForPlayableLogic", _m_SetEntityVisibleForPlayableLogic);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForPlayableRuntimeEdit", _m_SetEntityVisibleForPlayableRuntimeEdit);
		Utils.RegisterFunc(L, -3, "SetEnemyGroupVisibleForPlayableRuntimeEdit", _m_SetEnemyGroupVisibleForPlayableRuntimeEdit);
		Utils.RegisterFunc(L, -3, "SetEntityVisibleForPetCatchRender", _m_SetEntityVisibleForPetCatchRender);
		Utils.RegisterFunc(L, -3, "IsEntityVisible", _m_IsEntityVisible);
		Utils.RegisterFunc(L, -3, "IsEMPVisible", _m_IsEMPVisible);
		Utils.RegisterFunc(L, -3, "GetEntitySingleHideReasonForAOI", _m_GetEntitySingleHideReasonForAOI);
		Utils.RegisterFunc(L, -3, "ResumeEntityHideReasonForAOI", _m_ResumeEntityHideReasonForAOI);
		Utils.RegisterFunc(L, -3, "SetMainControlEntityVisible", _m_SetMainControlEntityVisible);
		Utils.RegisterFunc(L, -3, "SetWorldInstanceVisible", _m_SetWorldInstanceVisible);
		Utils.RegisterFunc(L, -3, "SetWorldInstanceViewVisibleForUnit", _m_SetWorldInstanceViewVisibleForUnit);
		Utils.RegisterFunc(L, -3, "SetWorldInstanceLogicActiveForUnit", _m_SetWorldInstanceLogicActiveForUnit);
		Utils.RegisterFunc(L, -3, "ClearMapDisposalData", _m_ClearMapDisposalData);
		Utils.RegisterFunc(L, -3, "SetWorldUnitVisibleByWorldMapId", _m_SetWorldUnitVisibleByWorldMapId);
		Utils.RegisterFunc(L, -3, "SetWorldUnitVisibleByWorldUnitUId", _m_SetWorldUnitVisibleByWorldUnitUId);
		Utils.RegisterFunc(L, -3, "SetWorldUnitVisibleForHomeAoiByWorldUnitUid", _m_SetWorldUnitVisibleForHomeAoiByWorldUnitUid);
		Utils.RegisterFunc(L, -3, "IsWorldUnitVisible", _m_IsWorldUnitVisible);
		Utils.RegisterFunc(L, -3, "GetWorldUnitHideResourcesForDebug", _m_GetWorldUnitHideResourcesForDebug);
		Utils.RegisterFunc(L, -3, "IsWorldUnitHideInScene", _m_IsWorldUnitHideInScene);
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
				VisibleManager o = new VisibleManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.VisibleManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetArtSceneVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out VisibleConst.EArtSceneHideReason v);
			bool value = visibleManager.SetArtSceneVisible(visible, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UISetArtSceneVisible(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			visibleManager.UISetArtSceneVisible(visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeatherActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool active = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out VisibleConst.EWeatherHideReason v);
			bool value = visibleManager.SetWeatherActive(active, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UISetWeatherActive(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool active = LuaRef.lua_toboolean(L, 2);
			visibleManager.UISetWeatherActive(active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateVisibleHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<VisibleConst.EVisibleHandlerType>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out VisibleConst.EVisibleHandlerType v);
				Action<bool> visibleSetter = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				bool flag = LuaRef.lua_toboolean(L, 4);
				VisibleHandler o = visibleManager.CreateVisibleHandler(v, visibleSetter, flag);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<VisibleConst.EVisibleHandlerType>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				objectTranslator.Get(L, 2, out VisibleConst.EVisibleHandlerType v2);
				Action<bool> visibleSetter2 = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				VisibleHandler o2 = visibleManager.CreateVisibleHandler(v2, visibleSetter2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.VisibleManager.CreateVisibleHandler!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetEntityVisible(show, entityId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldObjectVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int worldMapId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetWorldObjectVisible(show, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnemyGroupVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			ulong uuid = LuaRef.lua_touint64(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetEnemyGroupVisible(show, uuid, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldTypeVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EWorldObjectType v);
			objectTranslator.Get(L, 4, out EEntityHideSource v2);
			visibleManager.SetWorldTypeVisible(show, v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldTypeIgnorePlayableVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EWorldObjectType v);
			objectTranslator.Get(L, 4, out EEntityHideSource v2);
			visibleManager.SetWorldTypeIgnorePlayableVisible(show, v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomeEntityVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetHomeEntityVisible(show, entityId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForLuaPhotograph(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForLuaPhotograph(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForFormationRender(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForFormationRender(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForStoryRender(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForStoryRender(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForStoryLogic(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForStoryLogic(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForPlayableRender(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForPlayableRender(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForPlayableLogic(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForPlayableLogic(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForPlayableRuntimeEdit(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForPlayableRuntimeEdit(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnemyGroupVisibleForPlayableRuntimeEdit(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			ulong uuid = LuaRef.lua_touint64(L, 3);
			visibleManager.SetEnemyGroupVisibleForPlayableRuntimeEdit(show, uuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityVisibleForPetCatchRender(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			int entityId = LuaRef.xlua_tointeger(L, 3);
			visibleManager.SetEntityVisibleForPetCatchRender(show, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEntityVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int entityId = LuaRef.xlua_tointeger(L, 2);
				bool value = visibleManager.IsEntityVisible(entityId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value2 = visibleManager.IsEntityVisible(entity);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.VisibleManager.IsEntityVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEMPVisible(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			bool value = visibleManager.IsEMPVisible(worldMapId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntitySingleHideReasonForAOI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			List<EEntityHideSource> activeReasons = (List<EEntityHideSource>)objectTranslator.GetObject(L, 3, typeof(List<EEntityHideSource>));
			List<EEntityHideSource> visibleReasons = (List<EEntityHideSource>)objectTranslator.GetObject(L, 4, typeof(List<EEntityHideSource>));
			visibleManager.GetEntitySingleHideReasonForAOI(entity, ref activeReasons, ref visibleReasons);
			objectTranslator.Push(L, activeReasons);
			objectTranslator.Push(L, visibleReasons);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeEntityHideReasonForAOI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			List<EEntityHideSource> logicReasons = (List<EEntityHideSource>)objectTranslator.GetObject(L, 3, typeof(List<EEntityHideSource>));
			List<EEntityHideSource> visibleReasons = (List<EEntityHideSource>)objectTranslator.GetObject(L, 4, typeof(List<EEntityHideSource>));
			visibleManager.ResumeEntityHideReasonForAOI(entityId, logicReasons, visibleReasons);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainControlEntityVisible(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool mainControlEntityVisible = LuaRef.lua_toboolean(L, 2);
			visibleManager.SetMainControlEntityVisible(mainControlEntityVisible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInstanceVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			int worldInstanceId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetWorldInstanceVisible(isVisible, worldInstanceId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInstanceViewVisibleForUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			int worldInstanceId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetWorldInstanceViewVisibleForUnit(isVisible, worldInstanceId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInstanceLogicActiveForUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			int worldInstanceId = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetWorldInstanceLogicActiveForUnit(isVisible, worldInstanceId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearMapDisposalData(IntPtr L)
	{
		try
		{
			((VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearMapDisposalData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldUnitVisibleByWorldMapId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			int mapId = LuaRef.xlua_tointeger(L, 3);
			int worldMapId = LuaRef.xlua_tointeger(L, 4);
			objectTranslator.Get(L, 5, out EEntityHideSource v);
			visibleManager.SetWorldUnitVisibleByWorldMapId(isVisible, mapId, worldMapId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldUnitVisibleByWorldUnitUId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			ulong worldUnitUId = LuaRef.lua_touint64(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			visibleManager.SetWorldUnitVisibleByWorldUnitUId(isVisible, worldUnitUId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldUnitVisibleForHomeAoiByWorldUnitUid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			bool isVisible = LuaRef.lua_toboolean(L, 2);
			ulong worldUnitUId = LuaRef.lua_touint64(L, 3);
			objectTranslator.Get(L, 4, out EEntityHideSource v);
			objectTranslator.Get(L, 5, out VisibleManager.EVisibleSetterChannel v2);
			visibleManager.SetWorldUnitVisibleForHomeAoiByWorldUnitUid(isVisible, worldUnitUId, v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWorldUnitVisible(IntPtr L)
	{
		try
		{
			VisibleManager visibleManager = (VisibleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong worldUnitUId = LuaRef.lua_touint64(L, 2);
			bool value = visibleManager.IsWorldUnitVisible(worldUnitUId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldUnitHideResourcesForDebug(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			ulong worldUnitId = LuaRef.lua_touint64(L, 2);
			List<EEntityHideSource> uidHideSources = (List<EEntityHideSource>)objectTranslator.GetObject(L, 3, typeof(List<EEntityHideSource>));
			List<EEntityHideSource> worldMapIdHideSources = (List<EEntityHideSource>)objectTranslator.GetObject(L, 4, typeof(List<EEntityHideSource>));
			objectTranslator.Get(L, 5, out VisibleManager.EVisibleSetterChannel v);
			bool worldUnitHideResourcesForDebug = visibleManager.GetWorldUnitHideResourcesForDebug(worldUnitId, ref uidHideSources, ref worldMapIdHideSources, v);
			LuaRef.lua_pushboolean(L, worldUnitHideResourcesForDebug);
			objectTranslator.Push(L, uidHideSources);
			objectTranslator.Push(L, worldMapIdHideSources);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWorldUnitHideInScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VisibleManager visibleManager = (VisibleManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VisibleManager.EVisibleSetterChannel v);
			objectTranslator.Get(L, 3, out EEntityHideSource v2);
			int worldMapId = LuaRef.xlua_tointeger(L, 4);
			int sceneId = LuaRef.xlua_tointeger(L, 5);
			bool value = visibleManager.IsWorldUnitHideInScene(v, v2, worldMapId, sceneId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
