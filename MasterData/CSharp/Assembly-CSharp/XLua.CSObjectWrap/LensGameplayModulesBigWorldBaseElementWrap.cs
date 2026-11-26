using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBaseElementWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BaseElement);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 51, 66, 51);
		Utils.RegisterFunc(L, -3, "SetCustomReboundId", _m_SetCustomReboundId);
		Utils.RegisterFunc(L, -3, "SetCustomReboundType", _m_SetCustomReboundType);
		Utils.RegisterFunc(L, -3, "SetCollisionTargets", _m_SetCollisionTargets);
		Utils.RegisterFunc(L, -3, "CreateRelatedVerifyInfo", _m_CreateRelatedVerifyInfo);
		Utils.RegisterFunc(L, -3, "RefreshTotalTime", _m_RefreshTotalTime);
		Utils.RegisterFunc(L, -3, "RefreshDuration", _m_RefreshDuration);
		Utils.RegisterFunc(L, -3, "Register", _m_Register);
		Utils.RegisterFunc(L, -3, "Unregister", _m_Unregister);
		Utils.RegisterFunc(L, -3, "SwitchToLocal", _m_SwitchToLocal);
		Utils.RegisterFunc(L, -3, "SwitchToRemote", _m_SwitchToRemote);
		Utils.RegisterFunc(L, -3, "GetLayerType", _m_GetLayerType);
		Utils.RegisterFunc(L, -3, "SetFunctionParams", _m_SetFunctionParams);
		Utils.RegisterFunc(L, -3, "FunctionParams", _m_FunctionParams);
		Utils.RegisterFunc(L, -3, "BeforeExecute", _m_BeforeExecute);
		Utils.RegisterFunc(L, -3, "CollectExecuteParams", _m_CollectExecuteParams);
		Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
		Utils.RegisterFunc(L, -3, "RemoteExecute", _m_RemoteExecute);
		Utils.RegisterFunc(L, -3, "PreRemoteExecute", _m_PreRemoteExecute);
		Utils.RegisterFunc(L, -3, "OnProcessKiBoCard", _m_OnProcessKiBoCard);
		Utils.RegisterFunc(L, -3, "ExecuteEffect", _m_ExecuteEffect);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "SetExecutor", _m_SetExecutor);
		Utils.RegisterFunc(L, -3, "Combine", _m_Combine);
		Utils.RegisterFunc(L, -3, "CopyTo", _m_CopyTo);
		Utils.RegisterFunc(L, -3, "CopyAllDataTo", _m_CopyAllDataTo);
		Utils.RegisterFunc(L, -3, "CopyRunningDataTo", _m_CopyRunningDataTo);
		Utils.RegisterFunc(L, -3, "DecreaseLayer", _m_DecreaseLayer);
		Utils.RegisterFunc(L, -3, "HandleDecreaseLayer", _m_HandleDecreaseLayer);
		Utils.RegisterFunc(L, -3, "SetLayer", _m_SetLayer);
		Utils.RegisterFunc(L, -3, "HandleSetLayer", _m_HandleSetLayer);
		Utils.RegisterFunc(L, -3, "HandleTeamElementLayer", _m_HandleTeamElementLayer);
		Utils.RegisterFunc(L, -3, "ExecuteElementEvent", _m_ExecuteElementEvent);
		Utils.RegisterFunc(L, -3, "SetCurrentCollisionInfo", _m_SetCurrentCollisionInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentCollisionInfo", _m_GetCurrentCollisionInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentAttackPointInfo", _m_GetCurrentAttackPointInfo);
		Utils.RegisterFunc(L, -3, "SetChildElement", _m_SetChildElement);
		Utils.RegisterFunc(L, -3, "CollectAttributeEntries", _m_CollectAttributeEntries);
		Utils.RegisterFunc(L, -3, "OverrideAttributeEntries", _m_OverrideAttributeEntries);
		Utils.RegisterFunc(L, -3, "OnSycServerElementData", _m_OnSycServerElementData);
		Utils.RegisterFunc(L, -3, "FillFunctionParams", _m_FillFunctionParams);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "Filtered", _m_Filtered);
		Utils.RegisterFunc(L, -3, "GetSource", _m_GetSource);
		Utils.RegisterFunc(L, -3, "GetAttacker", _m_GetAttacker);
		Utils.RegisterFunc(L, -3, "GetExecutor", _m_GetExecutor);
		Utils.RegisterFunc(L, -3, "GetCreator", _m_GetCreator);
		Utils.RegisterFunc(L, -3, "SetPlayerId", _m_SetPlayerId);
		Utils.RegisterFunc(L, -3, "GetSourceEntityID", _m_GetSourceEntityID);
		Utils.RegisterFunc(L, -3, "GetSourcePlayerEntityID", _m_GetSourcePlayerEntityID);
		Utils.RegisterFunc(L, -3, "GetExecutorEntityID", _m_GetExecutorEntityID);
		Utils.RegisterFunc(L, -3, "GetAttackerEntityID", _m_GetAttackerEntityID);
		Utils.RegisterFunc(L, -2, "attacker", _g_get_attacker);
		Utils.RegisterFunc(L, -2, "executor", _g_get_executor);
		Utils.RegisterFunc(L, -2, "source", _g_get_source);
		Utils.RegisterFunc(L, -2, "creator", _g_get_creator);
		Utils.RegisterFunc(L, -2, "executeTargetType", _g_get_executeTargetType);
		Utils.RegisterFunc(L, -2, "inheritType", _g_get_inheritType);
		Utils.RegisterFunc(L, -2, "skillInfo", _g_get_skillInfo);
		Utils.RegisterFunc(L, -2, "customReboundId", _g_get_customReboundId);
		Utils.RegisterFunc(L, -2, "customReboundType", _g_get_customReboundType);
		Utils.RegisterFunc(L, -2, "elementVerifyInfo", _g_get_elementVerifyInfo);
		Utils.RegisterFunc(L, -2, "isPrivate", _g_get_isPrivate);
		Utils.RegisterFunc(L, -2, "numberLayers", _g_get_numberLayers);
		Utils.RegisterFunc(L, -2, "uniqueId", _g_get_uniqueId);
		Utils.RegisterFunc(L, -2, "parentUniqueId", _g_get_parentUniqueId);
		Utils.RegisterFunc(L, -2, "hasEffect", _g_get_hasEffect);
		Utils.RegisterFunc(L, -2, "syncInfo", _g_get_syncInfo);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "elementConfigId", _g_get_elementConfigId);
		Utils.RegisterFunc(L, -2, "baseEffectParams", _g_get_baseEffectParams);
		Utils.RegisterFunc(L, -2, "elementType", _g_get_elementType);
		Utils.RegisterFunc(L, -2, "types", _g_get_types);
		Utils.RegisterFunc(L, -2, "baseIntParams", _g_get_baseIntParams);
		Utils.RegisterFunc(L, -2, "cancelWithTags", _g_get_cancelWithTags);
		Utils.RegisterFunc(L, -2, "elementNameVS", _g_get_elementNameVS);
		Utils.RegisterFunc(L, -2, "elementName", _g_get_elementName);
		Utils.RegisterFunc(L, -2, "mutuallyExclusiveId", _g_get_mutuallyExclusiveId);
		Utils.RegisterFunc(L, -2, "combineType", _g_get_combineType);
		Utils.RegisterFunc(L, -2, "affectedEntityType", _g_get_affectedEntityType);
		Utils.RegisterFunc(L, -2, "combineNumber", _g_get_combineNumber);
		Utils.RegisterFunc(L, -2, "stateType", _g_get_stateType);
		Utils.RegisterFunc(L, -2, "free", _g_get_free);
		Utils.RegisterFunc(L, -2, "exitBattleClear", _g_get_exitBattleClear);
		Utils.RegisterFunc(L, -2, "isRemote", _g_get_isRemote);
		Utils.RegisterFunc(L, -2, "clearType", _g_get_clearType);
		Utils.RegisterFunc(L, -2, "maxCount", _g_get_maxCount);
		Utils.RegisterFunc(L, -2, "totalTime", _g_get_totalTime);
		Utils.RegisterFunc(L, -2, "isLasting", _g_get_isLasting);
		Utils.RegisterFunc(L, -2, "beginLocalTime", _g_get_beginLocalTime);
		Utils.RegisterFunc(L, -2, "fromPlayerUniqueId", _g_get_fromPlayerUniqueId);
		Utils.RegisterFunc(L, -2, "endTime", _g_get_endTime);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "tag", _g_get_tag);
		Utils.RegisterFunc(L, -2, "effectIds", _g_get_effectIds);
		Utils.RegisterFunc(L, -2, "elementId", _g_get_elementId);
		Utils.RegisterFunc(L, -2, "RemoveWhenSwitchClient", _g_get_RemoveWhenSwitchClient);
		Utils.RegisterFunc(L, -2, "categories", _g_get_categories);
		Utils.RegisterFunc(L, -2, "skillId", _g_get_skillId);
		Utils.RegisterFunc(L, -2, "sourceParam", _g_get_sourceParam);
		Utils.RegisterFunc(L, -2, "forever", _g_get_forever);
		Utils.RegisterFunc(L, -2, "isFromStackElement", _g_get_isFromStackElement);
		Utils.RegisterFunc(L, -2, "customFloatParams", _g_get_customFloatParams);
		Utils.RegisterFunc(L, -2, "functionParams", _g_get_functionParams);
		Utils.RegisterFunc(L, -2, "tags", _g_get_tags);
		Utils.RegisterFunc(L, -2, "snapshot", _g_get_snapshot);
		Utils.RegisterFunc(L, -2, "snapshotKey", _g_get_snapshotKey);
		Utils.RegisterFunc(L, -2, "inheritSnapshot", _g_get_inheritSnapshot);
		Utils.RegisterFunc(L, -2, "isOnSkillStopRelease", _g_get_isOnSkillStopRelease);
		Utils.RegisterFunc(L, -2, "OnResetCallback", _g_get_OnResetCallback);
		Utils.RegisterFunc(L, -2, "kiBoApplyType", _g_get_kiBoApplyType);
		Utils.RegisterFunc(L, -2, "isPause", _g_get_isPause);
		Utils.RegisterFunc(L, -2, "isTeamElement", _g_get_isTeamElement);
		Utils.RegisterFunc(L, -2, "IsOwnDeadRemove", _g_get_IsOwnDeadRemove);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "UUID", _g_get_UUID);
		Utils.RegisterFunc(L, -1, "executeTargetType", _s_set_executeTargetType);
		Utils.RegisterFunc(L, -1, "inheritType", _s_set_inheritType);
		Utils.RegisterFunc(L, -1, "skillInfo", _s_set_skillInfo);
		Utils.RegisterFunc(L, -1, "elementVerifyInfo", _s_set_elementVerifyInfo);
		Utils.RegisterFunc(L, -1, "isPrivate", _s_set_isPrivate);
		Utils.RegisterFunc(L, -1, "numberLayers", _s_set_numberLayers);
		Utils.RegisterFunc(L, -1, "uniqueId", _s_set_uniqueId);
		Utils.RegisterFunc(L, -1, "parentUniqueId", _s_set_parentUniqueId);
		Utils.RegisterFunc(L, -1, "hasEffect", _s_set_hasEffect);
		Utils.RegisterFunc(L, -1, "syncInfo", _s_set_syncInfo);
		Utils.RegisterFunc(L, -1, "config", _s_set_config);
		Utils.RegisterFunc(L, -1, "elementConfigId", _s_set_elementConfigId);
		Utils.RegisterFunc(L, -1, "baseEffectParams", _s_set_baseEffectParams);
		Utils.RegisterFunc(L, -1, "elementType", _s_set_elementType);
		Utils.RegisterFunc(L, -1, "types", _s_set_types);
		Utils.RegisterFunc(L, -1, "baseIntParams", _s_set_baseIntParams);
		Utils.RegisterFunc(L, -1, "cancelWithTags", _s_set_cancelWithTags);
		Utils.RegisterFunc(L, -1, "elementNameVS", _s_set_elementNameVS);
		Utils.RegisterFunc(L, -1, "mutuallyExclusiveId", _s_set_mutuallyExclusiveId);
		Utils.RegisterFunc(L, -1, "combineType", _s_set_combineType);
		Utils.RegisterFunc(L, -1, "affectedEntityType", _s_set_affectedEntityType);
		Utils.RegisterFunc(L, -1, "combineNumber", _s_set_combineNumber);
		Utils.RegisterFunc(L, -1, "stateType", _s_set_stateType);
		Utils.RegisterFunc(L, -1, "free", _s_set_free);
		Utils.RegisterFunc(L, -1, "exitBattleClear", _s_set_exitBattleClear);
		Utils.RegisterFunc(L, -1, "isRemote", _s_set_isRemote);
		Utils.RegisterFunc(L, -1, "clearType", _s_set_clearType);
		Utils.RegisterFunc(L, -1, "maxCount", _s_set_maxCount);
		Utils.RegisterFunc(L, -1, "isLasting", _s_set_isLasting);
		Utils.RegisterFunc(L, -1, "fromPlayerUniqueId", _s_set_fromPlayerUniqueId);
		Utils.RegisterFunc(L, -1, "tag", _s_set_tag);
		Utils.RegisterFunc(L, -1, "effectIds", _s_set_effectIds);
		Utils.RegisterFunc(L, -1, "elementId", _s_set_elementId);
		Utils.RegisterFunc(L, -1, "RemoveWhenSwitchClient", _s_set_RemoveWhenSwitchClient);
		Utils.RegisterFunc(L, -1, "categories", _s_set_categories);
		Utils.RegisterFunc(L, -1, "skillId", _s_set_skillId);
		Utils.RegisterFunc(L, -1, "sourceParam", _s_set_sourceParam);
		Utils.RegisterFunc(L, -1, "forever", _s_set_forever);
		Utils.RegisterFunc(L, -1, "isFromStackElement", _s_set_isFromStackElement);
		Utils.RegisterFunc(L, -1, "customFloatParams", _s_set_customFloatParams);
		Utils.RegisterFunc(L, -1, "functionParams", _s_set_functionParams);
		Utils.RegisterFunc(L, -1, "tags", _s_set_tags);
		Utils.RegisterFunc(L, -1, "snapshot", _s_set_snapshot);
		Utils.RegisterFunc(L, -1, "snapshotKey", _s_set_snapshotKey);
		Utils.RegisterFunc(L, -1, "inheritSnapshot", _s_set_inheritSnapshot);
		Utils.RegisterFunc(L, -1, "OnResetCallback", _s_set_OnResetCallback);
		Utils.RegisterFunc(L, -1, "IsOwnDeadRemove", _s_set_IsOwnDeadRemove);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "UUID", _s_set_UUID);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.BigWorld.BaseElement does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCustomReboundId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong customReboundId = LuaRef.lua_touint64(L, 2);
			baseElement.SetCustomReboundId(customReboundId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCustomReboundType(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint customReboundType = LuaRef.xlua_touint(L, 2);
			baseElement.SetCustomReboundType(customReboundType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCollisionTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			List<EntityHandle> collisionTargets = (List<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(List<EntityHandle>));
			baseElement.SetCollisionTargets(collisionTargets);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRelatedVerifyInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool refresh = LuaRef.lua_toboolean(L, 2);
				CustomBattleVerifyInfo customBattleVerifyInfo = baseElement.CreateRelatedVerifyInfo(refresh);
				objectTranslator.Push(L, customBattleVerifyInfo);
				return 1;
			}
			if (num == 1)
			{
				CustomBattleVerifyInfo customBattleVerifyInfo2 = baseElement.CreateRelatedVerifyInfo();
				objectTranslator.Push(L, customBattleVerifyInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseElement.CreateRelatedVerifyInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTotalTime(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float totalTime = (float)LuaRef.lua_tonumber(L, 2);
			baseElement.RefreshTotalTime(totalTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshDuration(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float duration = (float)LuaRef.lua_tonumber(L, 2);
			baseElement.RefreshDuration(duration);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Register(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Register();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Unregister(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Unregister();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToLocal(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SwitchToLocal();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToRemote(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SwitchToRemote();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerType(IntPtr L)
	{
		try
		{
			int layerType = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerType();
			LuaRef.xlua_pushinteger(L, layerType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFunctionParams(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetFunctionParams();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FunctionParams(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int value = baseElement.FunctionParams(index);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeforeExecute(IntPtr L)
	{
		try
		{
			bool value = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BeforeExecute();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectExecuteParams(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CollectExecuteParams();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Execute(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Execute();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoteExecute(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoteExecute();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreRemoteExecute(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PreRemoteExecute();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnProcessKiBoCard(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnProcessKiBoCard();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecuteEffect(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExecuteEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			float timeScale = (float)LuaRef.lua_tonumber(L, 3);
			baseElement.Update(deltaTime, timeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExecutor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseElement>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				BaseElement sourceElement = (BaseElement)objectTranslator.GetObject(L, 2, typeof(BaseElement));
				EntityHandle sourceExecutor = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				baseElement.SetExecutor(sourceElement, sourceExecutor);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<EntityHandle>(L, 5))
			{
				EntityHandle attacker = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle executor = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				EntityHandle source = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				EntityHandle creator = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
				baseElement.SetExecutor(attacker, executor, source, creator);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				EntityHandle attacker2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle executor2 = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				EntityHandle source2 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				baseElement.SetExecutor(attacker2, executor2, source2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle attacker3 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle executor3 = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				baseElement.SetExecutor(attacker3, executor3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseElement.SetExecutor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Combine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			baseElement.Combine(element);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			baseElement.CopyTo(ref element);
			objectTranslator.PushAny(L, element);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyAllDataTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			baseElement.CopyAllDataTo(ref element);
			objectTranslator.PushAny(L, element);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyRunningDataTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			baseElement.CopyRunningDataTo(ref element);
			objectTranslator.PushAny(L, element);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecreaseLayer(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int count = LuaRef.xlua_tointeger(L, 2);
				baseElement.DecreaseLayer(count);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int count2 = LuaRef.xlua_tointeger(L, 2);
				bool checkTeam = LuaRef.lua_toboolean(L, 3);
				baseElement.DecreaseLayer(count2, checkTeam);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseElement.DecreaseLayer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleDecreaseLayer(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int count = LuaRef.xlua_tointeger(L, 2);
			baseElement.HandleDecreaseLayer(count);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayer(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layer = LuaRef.xlua_tointeger(L, 2);
			baseElement.SetLayer(layer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleSetLayer(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int count = LuaRef.xlua_tointeger(L, 2);
			baseElement.HandleSetLayer(count);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleTeamElementLayer(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int operate = LuaRef.xlua_tointeger(L, 2);
			int count = LuaRef.xlua_tointeger(L, 3);
			baseElement.HandleTeamElementLayer(operate, count);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecuteElementEvent(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExecuteElementEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentCollisionInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CollisionInfo v);
			baseElement.SetCurrentCollisionInfo(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentCollisionInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CollisionInfo currentCollisionInfo = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetCurrentCollisionInfo();
			objectTranslator.Push(L, currentCollisionInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAttackPointInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttackPointInfo currentAttackPointInfo = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetCurrentAttackPointInfo();
			objectTranslator.Push(L, currentAttackPointInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChildElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			IElement childElement = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			baseElement.SetChildElement(childElement);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectAttributeEntries(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			List<AttributeEntry> attributeEntries = (List<AttributeEntry>)objectTranslator.GetObject(L, 2, typeof(List<AttributeEntry>));
			baseElement.CollectAttributeEntries(attributeEntries);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OverrideAttributeEntries(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			List<AttributeEntry> attributeEntries = (List<AttributeEntry>)objectTranslator.GetObject(L, 2, typeof(List<AttributeEntry>));
			baseElement.OverrideAttributeEntries(attributeEntries);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSycServerElementData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			SCElementDataSync scElementDataSync = (SCElementDataSync)objectTranslator.GetObject(L, 2, typeof(SCElementDataSync));
			baseElement.OnSycServerElementData(scElementDataSync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillFunctionParams(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FillFunctionParams();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Filtered(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Filtered();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSource(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle source = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetSource();
			objectTranslator.Push(L, source);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttacker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle attacker = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetAttacker();
			objectTranslator.Push(L, attacker);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExecutor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle executor = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetExecutor();
			objectTranslator.Push(L, executor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCreator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle creator = ((BaseElement)objectTranslator.FastGetCSObj(L, 1)).GetCreator();
			objectTranslator.Push(L, creator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetPlayerId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSourceEntityID(IntPtr L)
	{
		try
		{
			int sourceEntityID = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSourceEntityID();
			LuaRef.xlua_pushinteger(L, sourceEntityID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSourcePlayerEntityID(IntPtr L)
	{
		try
		{
			int sourcePlayerEntityID = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSourcePlayerEntityID();
			LuaRef.xlua_pushinteger(L, sourcePlayerEntityID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExecutorEntityID(IntPtr L)
	{
		try
		{
			int executorEntityID = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetExecutorEntityID();
			LuaRef.xlua_pushinteger(L, executorEntityID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttackerEntityID(IntPtr L)
	{
		try
		{
			int attackerEntityID = ((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAttackerEntityID();
			LuaRef.xlua_pushinteger(L, attackerEntityID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attacker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.attacker);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_executor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.executor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_source(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.source);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_creator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.creator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_executeTargetType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.executeTargetType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inheritType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.inheritType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.skillInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customReboundId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.customReboundId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customReboundType(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseElement.customReboundType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementVerifyInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.elementVerifyInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPrivate(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isPrivate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_numberLayers(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.numberLayers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uniqueId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.uniqueId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parentUniqueId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.parentUniqueId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasEffect(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.hasEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_syncInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.syncInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementConfigId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.elementConfigId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseEffectParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.baseEffectParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.elementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_types(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.types);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseIntParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.baseIntParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cancelWithTags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.cancelWithTags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementNameVS(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.elementNameVS);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementName(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseElement.elementName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mutuallyExclusiveId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.mutuallyExclusiveId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combineType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.combineType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_affectedEntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.affectedEntityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combineNumber(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.combineNumber);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateType(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.stateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_free(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.free);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exitBattleClear(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.exitBattleClear);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRemote(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isRemote);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clearType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.clearType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxCount(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.maxCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totalTime(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseElement.totalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLasting(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isLasting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_beginLocalTime(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseElement.beginLocalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fromPlayerUniqueId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.fromPlayerUniqueId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_endTime(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseElement.endTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_duration(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseElement.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tag(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.tag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.effectIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.elementId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RemoveWhenSwitchClient(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.RemoveWhenSwitchClient);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_categories(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.categories);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillId(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.skillId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sourceParam(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.sourceParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forever(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.forever);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFromStackElement(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isFromStackElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customFloatParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.customFloatParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_functionParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.functionParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.tags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapshot(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.snapshot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapshotKey(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, baseElement.snapshotKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inheritSnapshot(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.inheritSnapshot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOnSkillStopRelease(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isOnSkillStopRelease);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnResetCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseElement.OnResetCallback);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoApplyType(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.kiBoApplyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPause(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isPause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isTeamElement(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.isTeamElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsOwnDeadRemove(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseElement.IsOwnDeadRemove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseElement.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseElement.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UUID(IntPtr L)
	{
		try
		{
			BaseElement baseElement = (BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseElement.UUID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_executeTargetType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EExecuteTargetType v);
			baseElement.executeTargetType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inheritType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementInheritType v);
			baseElement.inheritType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out BaseElement.SkillInfo v);
			baseElement.skillInfo = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementVerifyInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CustomBattleVerifyInfo v);
			baseElement.elementVerifyInfo = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPrivate(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPrivate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_numberLayers(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).numberLayers = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uniqueId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).uniqueId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_parentUniqueId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).parentUniqueId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasEffect(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasEffect = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_syncInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).syncInfo = (ElementSyncInfo)objectTranslator.GetObject(L, 2, typeof(ElementSyncInfo));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ConfigObject v);
			baseElement.config = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementConfigId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elementConfigId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseEffectParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ConfigArray<ConfigElementEffect> v);
			baseElement.baseEffectParams = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementType v);
			baseElement.elementType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_types(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ConfigArray<int> v);
			baseElement.types = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseIntParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ConfigArray<int> v);
			baseElement.baseIntParams = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cancelWithTags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ConfigArray<int> v);
			baseElement.cancelWithTags = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementNameVS(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			baseElement.elementNameVS = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mutuallyExclusiveId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mutuallyExclusiveId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_combineType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECombineType v);
			baseElement.combineType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_affectedEntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEntityTypeFilter v);
			baseElement.affectedEntityType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_combineNumber(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).combineNumber = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateType(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stateType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_free(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).free = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exitBattleClear(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).exitBattleClear = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isRemote(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRemote = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clearType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseElement baseElement = (BaseElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementClearType v);
			baseElement.clearType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxCount(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLasting(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLasting = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fromPlayerUniqueId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fromPlayerUniqueId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tag(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tag = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).effectIds = (Dictionary<string, List<BaseElement.EffectInfo>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<string, List<BaseElement.EffectInfo>>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elementId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_RemoveWhenSwitchClient(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveWhenSwitchClient = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_categories(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).categories = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillId(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).skillId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sourceParam(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sourceParam = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forever(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).forever = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFromStackElement(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFromStackElement = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_customFloatParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).customFloatParams = (List<MyFloat>)objectTranslator.GetObject(L, 2, typeof(List<MyFloat>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_functionParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).functionParams = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).tags = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapshot(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snapshot = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapshotKey(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snapshotKey = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inheritSnapshot(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inheritSnapshot = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnResetCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseElement)objectTranslator.FastGetCSObj(L, 1)).OnResetCallback = objectTranslator.GetDelegate<Action<ulong>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsOwnDeadRemove(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOwnDeadRemove = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UUID(IntPtr L)
	{
		try
		{
			((BaseElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UUID = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
