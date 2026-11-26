using System;
using System.Collections.Generic;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurWorldHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 38, 0, 0);
		Utils.RegisterFunc(L, -4, "GetEntityTypeByWorldType", _m_GetEntityTypeByWorldType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRewardData", _m_GetRewardData_xlua_st_);
		Utils.RegisterFunc(L, -4, "EntityIsWorldItem", _m_EntityIsWorldItem_xlua_st_);
		Utils.RegisterFunc(L, -4, "BindPlayableWorldAI", _m_BindPlayableWorldAI_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSubTreeId", _m_GetSubTreeId_xlua_st_);
		Utils.RegisterFunc(L, -4, "HideBubbleMsg", _m_HideBubbleMsg_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowExpHud", _m_ShowExpHud_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowFavorHud", _m_ShowFavorHud_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowEntityTips", _m_ShowEntityTips_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowShieldBar", _m_ShowShieldBar_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldNpcBornPos", _m_GetWorldNpcBornPos_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldObjectType", _m_GetWorldObjectType_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsMainHero", _m_IsMainHero_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInRange", _m_IsInRange_xlua_st_);
		Utils.RegisterFunc(L, -4, "SingleEquals", _m_SingleEquals_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInAngle", _m_IsInAngle_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsFloatEqual", _m_IsFloatEqual_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNaNVector3", _m_GetNaNVector3_xlua_st_);
		Utils.RegisterFunc(L, -4, "DissolveEntityNew", _m_DissolveEntityNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRewradHeight", _m_GetRewradHeight_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUnitId", _m_GetUnitId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertWorldType2DefaultOnlineMode", _m_ConvertWorldType2DefaultOnlineMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddForbidBattleSourceType", _m_AddForbidBattleSourceType_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveForbidBattleSourceType", _m_RemoveForbidBattleSourceType_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearForbidBattleSourceType", _m_ClearForbidBattleSourceType_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanElementEffect", _m_CanElementEffect_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEnemyGroup", _m_GetEnemyGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "RequestEnterBattle", _m_RequestEnterBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "RequestExitBattle", _m_RequestExitBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "RequestExitBattleWithAll", _m_RequestExitBattleWithAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanEnterBattleGlobal", _m_CheckCanEnterBattleGlobal_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanEnterBattleWith", _m_CheckCanEnterBattleWith_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanEnterBattle", _m_CheckCanEnterBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "WorldEnemyReset", _m_WorldEnemyReset_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowElementWorlds", _m_ShowElementWorlds_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInFlyForbidArea", _m_IsInFlyForbidArea_xlua_st_);
		Utils.RegisterFunc(L, -4, "DissolveWorldNpcNew", _m_DissolveWorldNpcNew_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.Azur.WorldHelper does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntityTypeByWorldType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EWorldObjectType v);
			EEntityType entityTypeByWorldType = WorldHelper.GetEntityTypeByWorldType(v);
			objectTranslator.Push(L, entityTypeByWorldType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewardData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Rewards rewards = (Rewards)objectTranslator.GetObject(L, 1, typeof(Rewards));
			List<WorldRewardData> rewardList = (List<WorldRewardData>)objectTranslator.GetObject(L, 2, typeof(List<WorldRewardData>));
			WorldHelper.GetRewardData(rewards, rewardList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EntityIsWorldItem_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EEntityType v);
			bool value = WorldHelper.EntityIsWorldItem(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindPlayableWorldAI_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<BehaviourTreeOwner>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PlayableConfig>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<IGraphTarget>(L, 5) && objectTranslator.Assignable<Graph.UpdateMode>(L, 6))
			{
				BehaviourTreeOwner owner = (BehaviourTreeOwner)objectTranslator.GetObject(L, 1, typeof(BehaviourTreeOwner));
				int aiId = LuaRef.xlua_tointeger(L, 2);
				PlayableConfig config = (PlayableConfig)objectTranslator.GetObject(L, 3, typeof(PlayableConfig));
				EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				IGraphTarget target = (IGraphTarget)objectTranslator.GetObject(L, 5, typeof(IGraphTarget));
				objectTranslator.Get(L, 6, out Graph.UpdateMode v);
				bool value = WorldHelper.BindPlayableWorldAI(owner, aiId, config, entityHandle, target, v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<BehaviourTreeOwner>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PlayableConfig>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4) && objectTranslator.Assignable<IGraphTarget>(L, 5))
			{
				BehaviourTreeOwner owner2 = (BehaviourTreeOwner)objectTranslator.GetObject(L, 1, typeof(BehaviourTreeOwner));
				int aiId2 = LuaRef.xlua_tointeger(L, 2);
				PlayableConfig config2 = (PlayableConfig)objectTranslator.GetObject(L, 3, typeof(PlayableConfig));
				EntityHandle entityHandle2 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				IGraphTarget target2 = (IGraphTarget)objectTranslator.GetObject(L, 5, typeof(IGraphTarget));
				bool value2 = WorldHelper.BindPlayableWorldAI(owner2, aiId2, config2, entityHandle2, target2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<BehaviourTreeOwner>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PlayableConfig>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				BehaviourTreeOwner owner3 = (BehaviourTreeOwner)objectTranslator.GetObject(L, 1, typeof(BehaviourTreeOwner));
				int aiId3 = LuaRef.xlua_tointeger(L, 2);
				PlayableConfig config3 = (PlayableConfig)objectTranslator.GetObject(L, 3, typeof(PlayableConfig));
				EntityHandle entityHandle3 = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				bool value3 = WorldHelper.BindPlayableWorldAI(owner3, aiId3, config3, entityHandle3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<BehaviourTreeOwner>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<PlayableConfig>(L, 3))
			{
				BehaviourTreeOwner owner4 = (BehaviourTreeOwner)objectTranslator.GetObject(L, 1, typeof(BehaviourTreeOwner));
				int aiId4 = LuaRef.xlua_tointeger(L, 2);
				PlayableConfig config4 = (PlayableConfig)objectTranslator.GetObject(L, 3, typeof(PlayableConfig));
				bool value4 = WorldHelper.BindPlayableWorldAI(owner4, aiId4, config4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.BindPlayableWorldAI!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSubTreeId_xlua_st_(IntPtr L)
	{
		try
		{
			int aiId = LuaRef.xlua_tointeger(L, 1);
			int nodeId = LuaRef.xlua_tointeger(L, 2);
			int subTreeId = WorldHelper.GetSubTreeId(aiId, nodeId);
			LuaRef.xlua_pushinteger(L, subTreeId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideBubbleMsg_xlua_st_(IntPtr L)
	{
		try
		{
			WorldHelper.HideBubbleMsg((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowExpHud_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entityHandler = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int lastLevel = LuaRef.xlua_tointeger(L, 2);
			int lastExp = LuaRef.xlua_tointeger(L, 3);
			int curLevel = LuaRef.xlua_tointeger(L, 4);
			int curExp = LuaRef.xlua_tointeger(L, 5);
			WorldHelper.ShowExpHud(entityHandler, lastLevel, lastExp, curLevel, curExp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFavorHud_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entityHandler = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int lastLevel = LuaRef.xlua_tointeger(L, 2);
			int lastExp = LuaRef.xlua_tointeger(L, 3);
			int curLevel = LuaRef.xlua_tointeger(L, 4);
			int curExp = LuaRef.xlua_tointeger(L, 5);
			WorldHelper.ShowFavorHud(entityHandler, lastLevel, lastExp, curLevel, curExp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowEntityTips_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityTipConst.EShowSource>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool show = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityTipConst.EShowSource v);
				WorldHelper.ShowEntityTips(duration: (float)LuaRef.lua_tonumber(L, 4), overrideId: LuaRef.xlua_tointeger(L, 5), entity: entity, show: show, source: v);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityTipConst.EShowSource>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool show2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityTipConst.EShowSource v2);
				WorldHelper.ShowEntityTips(duration: (float)LuaRef.lua_tonumber(L, 4), entity: entity2, show: show2, source: v2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityTipConst.EShowSource>(L, 3))
			{
				EntityHandle entity3 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool show3 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityTipConst.EShowSource v3);
				WorldHelper.ShowEntityTips(entity3, show3, v3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.ShowEntityTips!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowShieldBar_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			bool show = LuaRef.lua_toboolean(L, 2);
			int elementId = LuaRef.xlua_tointeger(L, 3);
			WorldHelper.ShowShieldBar(entity, show, elementId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldNpcBornPos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int worldMapId = LuaRef.xlua_tointeger(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			Vector3 worldNpcBornPos = WorldHelper.GetWorldNpcBornPos(worldMapId, sceneId);
			objectTranslator.PushUnityEngineVector3(L, worldNpcBornPos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldObjectType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int worldMapId = LuaRef.xlua_tointeger(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			EWorldObjectType worldObjectType = WorldHelper.GetWorldObjectType(worldMapId, sceneId);
			objectTranslator.Push(L, worldObjectType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMainHero_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldHelper.IsMainHero(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInRange_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				float dist = (float)LuaRef.lua_tonumber(L, 3);
				bool value = WorldHelper.IsInRange(val, val2, dist);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				Transform src = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
				Transform tar = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				float dist2 = (float)LuaRef.lua_tonumber(L, 3);
				float angle = (float)LuaRef.lua_tonumber(L, 4);
				bool value2 = WorldHelper.IsInRange(src, tar, dist2, angle);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Transform src2 = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
				Transform tar2 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				float dist3 = (float)LuaRef.lua_tonumber(L, 3);
				bool value3 = WorldHelper.IsInRange(src2, tar2, dist3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				objectTranslator.Get(L, 3, out Vector3 val5);
				float dist4 = (float)LuaRef.lua_tonumber(L, 4);
				float angle2 = (float)LuaRef.lua_tonumber(L, 5);
				bool value4 = WorldHelper.IsInRange(val3, val4, val5, dist4, angle2);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val6);
				objectTranslator.Get(L, 2, out Vector3 val7);
				objectTranslator.Get(L, 3, out Vector3 val8);
				float dist5 = (float)LuaRef.lua_tonumber(L, 4);
				bool value5 = WorldHelper.IsInRange(val6, val7, val8, dist5);
				LuaRef.lua_pushboolean(L, value5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.IsInRange!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SingleEquals_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float ori = (float)LuaRef.lua_tonumber(L, 1);
				float comp = (float)LuaRef.lua_tonumber(L, 2);
				float diff = (float)LuaRef.lua_tonumber(L, 3);
				bool value = WorldHelper.SingleEquals(ori, comp, diff);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float ori2 = (float)LuaRef.lua_tonumber(L, 1);
				float comp2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = WorldHelper.SingleEquals(ori2, comp2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.SingleEquals!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInAngle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				float startAngle = (float)LuaRef.lua_tonumber(L, 4);
				float angle = (float)LuaRef.lua_tonumber(L, 5);
				bool value = WorldHelper.IsInAngle(val, val2, val3, startAngle, angle);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Vector3 val4);
				objectTranslator.Get(L, 2, out Vector3 val5);
				objectTranslator.Get(L, 3, out Vector3 val6);
				float startAngle2 = (float)LuaRef.lua_tonumber(L, 4);
				bool value2 = WorldHelper.IsInAngle(val4, val5, val6, startAngle2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.IsInAngle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFloatEqual_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float src = (float)LuaRef.lua_tonumber(L, 1);
				float tar = (float)LuaRef.lua_tonumber(L, 2);
				float threshold = (float)LuaRef.lua_tonumber(L, 3);
				bool value = WorldHelper.IsFloatEqual(src, tar, threshold);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float src2 = (float)LuaRef.lua_tonumber(L, 1);
				float tar2 = (float)LuaRef.lua_tonumber(L, 2);
				bool value2 = WorldHelper.IsFloatEqual(src2, tar2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.IsFloatEqual!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNaNVector3_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 naNVector = WorldHelper.GetNaNVector3();
			objectTranslator.PushUnityEngineVector3(L, naNVector);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DissolveEntityNew_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool destroy = LuaRef.lua_toboolean(L, 2);
				float dissolveTime = (float)LuaRef.lua_tonumber(L, 3);
				bool isShow = LuaRef.lua_toboolean(L, 4);
				WorldHelper.DissolveEntityNew(entity, destroy, dissolveTime, isShow);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool destroy2 = LuaRef.lua_toboolean(L, 2);
				float dissolveTime2 = (float)LuaRef.lua_tonumber(L, 3);
				WorldHelper.DissolveEntityNew(entity2, destroy2, dissolveTime2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				EntityHandle entity3 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool destroy3 = LuaRef.lua_toboolean(L, 2);
				WorldHelper.DissolveEntityNew(entity3, destroy3);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				WorldHelper.DissolveEntityNew((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.DissolveEntityNew!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewradHeight_xlua_st_(IntPtr L)
	{
		try
		{
			float rewradHeight = WorldHelper.GetRewradHeight(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushnumber(L, rewradHeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUnitId_xlua_st_(IntPtr L)
	{
		try
		{
			int unitId = WorldHelper.GetUnitId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, unitId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertWorldType2DefaultOnlineMode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EWorldType val);
			SceneMode sceneMode = WorldHelper.ConvertWorldType2DefaultOnlineMode(val);
			objectTranslator.Push(L, sceneMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddForbidBattleSourceType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EForbidBattleSourceType v);
			WorldHelper.AddForbidBattleSourceType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveForbidBattleSourceType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EForbidBattleSourceType v);
			WorldHelper.RemoveForbidBattleSourceType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearForbidBattleSourceType_xlua_st_(IntPtr L)
	{
		try
		{
			WorldHelper.ClearForbidBattleSourceType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanElementEffect_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EnemyGroupUnit enemyGroup = (EnemyGroupUnit)objectTranslator.GetObject(L, 1, typeof(EnemyGroupUnit));
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			bool value = WorldHelper.CanElementEffect(enemyGroup, element);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnemyGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out FightObjType v);
			EnemyGroupUnit o = WorldHelper.GetEnemyGroup(objId: LuaRef.xlua_tointeger(L, 2), monsterObjType: v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestEnterBattle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out FightSetInfo v);
			objectTranslator.Get(L, 2, out FightSetInfo v2);
			bool value = WorldHelper.RequestEnterBattle(v, v2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestExitBattle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out FightSetInfo v);
			objectTranslator.Get(L, 2, out FightSetInfo v2);
			WorldHelper.RequestExitBattle(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestExitBattleWithAll_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out FightSetInfo v);
			WorldHelper.RequestExitBattleWithAll(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanEnterBattleGlobal_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldHelper.CheckCanEnterBattleGlobal();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanEnterBattleWith_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out FightSetInfo v);
			objectTranslator.Get(L, 2, out FightSetInfo v2);
			bool value = WorldHelper.CheckCanEnterBattleWith(v, v2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanEnterBattle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out FightSetInfo v);
			bool isSrc = LuaRef.lua_toboolean(L, 2);
			bool value = WorldHelper.CheckCanEnterBattle(v, isSrc);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WorldEnemyReset_xlua_st_(IntPtr L)
	{
		try
		{
			WorldHelper.WorldEnemyReset((EnemyGroupUnit)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EnemyGroupUnit)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowElementWorlds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EElementTag v);
			string str = WorldHelper.ShowElementWorlds(v);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInFlyForbidArea_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldHelper.IsInFlyForbidArea();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DissolveWorldNpcNew_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int mapId = LuaRef.xlua_tointeger(L, 1);
				int worldMapId = LuaRef.xlua_tointeger(L, 2);
				float dissolveTime = (float)LuaRef.lua_tonumber(L, 3);
				bool isShow = LuaRef.lua_toboolean(L, 4);
				WorldHelper.DissolveWorldNpcNew(mapId, worldMapId, dissolveTime, isShow);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int mapId2 = LuaRef.xlua_tointeger(L, 1);
				int worldMapId2 = LuaRef.xlua_tointeger(L, 2);
				float dissolveTime2 = (float)LuaRef.lua_tonumber(L, 3);
				WorldHelper.DissolveWorldNpcNew(mapId2, worldMapId2, dissolveTime2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int mapId3 = LuaRef.xlua_tointeger(L, 1);
				int worldMapId3 = LuaRef.xlua_tointeger(L, 2);
				WorldHelper.DissolveWorldNpcNew(mapId3, worldMapId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHelper.DissolveWorldNpcNew!");
	}
}
