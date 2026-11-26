using System;
using System.Collections.Generic;
using Azur.Gameplay.Units;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurPlayableUnitWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayableUnit);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 22, 20, 1);
		Utils.RegisterFunc(L, -3, "RemoveComponent", _m_RemoveComponent);
		Utils.RegisterFunc(L, -3, "FindPlayableObject", _m_FindPlayableObject);
		Utils.RegisterFunc(L, -3, "FindPlayableObjects", _m_FindPlayableObjects);
		Utils.RegisterFunc(L, -3, "FindFirstPlayableObjectWithTag", _m_FindFirstPlayableObjectWithTag);
		Utils.RegisterFunc(L, -3, "FindPlayableObjectByEntity", _m_FindPlayableObjectByEntity);
		Utils.RegisterFunc(L, -3, "FindAllPlayableObject", _m_FindAllPlayableObject);
		Utils.RegisterFunc(L, -3, "SetFinishExtraContext", _m_SetFinishExtraContext);
		Utils.RegisterFunc(L, -3, "CheckCanStart", _m_CheckCanStart);
		Utils.RegisterFunc(L, -3, "SetRewardPosition", _m_SetRewardPosition);
		Utils.RegisterFunc(L, -3, "SetFinishResultData", _m_SetFinishResultData);
		Utils.RegisterFunc(L, -3, "SetVisible", _m_SetVisible);
		Utils.RegisterFunc(L, -3, "ForceHideScreenUI", _m_ForceHideScreenUI);
		Utils.RegisterFunc(L, -3, "SetIgnoreAoi", _m_SetIgnoreAoi);
		Utils.RegisterFunc(L, -3, "IsAoiItemInRange", _m_IsAoiItemInRange);
		Utils.RegisterFunc(L, -3, "AddDistributedAoiItem", _m_AddDistributedAoiItem);
		Utils.RegisterFunc(L, -3, "CreatePlayableNode", _m_CreatePlayableNode);
		Utils.RegisterFunc(L, -3, "DestroyPlayableNode", _m_DestroyPlayableNode);
		Utils.RegisterFunc(L, -3, "TryGetPlayableObject", _m_TryGetPlayableObject);
		Utils.RegisterFunc(L, -3, "TryGetFirstPlayableObject", _m_TryGetFirstPlayableObject);
		Utils.RegisterFunc(L, -3, "TryGetPlayableObjects", _m_TryGetPlayableObjects);
		Utils.RegisterFunc(L, -3, "GetFirstPlayableObjectBaseIdx_ByTag", _m_GetFirstPlayableObjectBaseIdx_ByTag);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "worldmapId", _g_get_worldmapId);
		Utils.RegisterFunc(L, -2, "Pos", _g_get_Pos);
		Utils.RegisterFunc(L, -2, "Config", _g_get_Config);
		Utils.RegisterFunc(L, -2, "playableTypeConfig", _g_get_playableTypeConfig);
		Utils.RegisterFunc(L, -2, "node", _g_get_node);
		Utils.RegisterFunc(L, -2, "initialized", _g_get_initialized);
		Utils.RegisterFunc(L, -2, "isRunning", _g_get_isRunning);
		Utils.RegisterFunc(L, -2, "stateStep", _g_get_stateStep);
		Utils.RegisterFunc(L, -2, "stateComplete", _g_get_stateComplete);
		Utils.RegisterFunc(L, -2, "CustomDataInt", _g_get_CustomDataInt);
		Utils.RegisterFunc(L, -2, "FinishRewardPosition", _g_get_FinishRewardPosition);
		Utils.RegisterFunc(L, -2, "FinishResultData", _g_get_FinishResultData);
		Utils.RegisterFunc(L, -2, "finishExtraContext", _g_get_finishExtraContext);
		Utils.RegisterFunc(L, -2, "Visible", _g_get_Visible);
		Utils.RegisterFunc(L, -2, "createReason", _g_get_createReason);
		Utils.RegisterFunc(L, -2, "isDisableNodeAoiMode", _g_get_isDisableNodeAoiMode);
		Utils.RegisterFunc(L, -2, "aoiIsAlways", _g_get_aoiIsAlways);
		Utils.RegisterFunc(L, -2, "useNewPlayableFramework", _g_get_useNewPlayableFramework);
		Utils.RegisterFunc(L, -2, "playableObjectDic", _g_get_playableObjectDic);
		Utils.RegisterFunc(L, -1, "CustomDataInt", _s_set_CustomDataInt);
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
				PlayableUnit o = new PlayableUnit();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnit constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			AzurUnitComponent component = (AzurUnitComponent)objectTranslator.GetObject(L, 2, typeof(AzurUnitComponent));
			bool value = playableUnit.RemoveComponent(component);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindPlayableObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			PlayableObject o = playableUnit.FindPlayableObject(index);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindPlayableObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			string tag = Lua.lua_tostring(L, 2);
			List<PlayableObject> o = playableUnit.FindPlayableObjects(tag);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindFirstPlayableObjectWithTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			string tag = Lua.lua_tostring(L, 2);
			PlayableObject o = playableUnit.FindFirstPlayableObjectWithTag(tag);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindPlayableObjectByEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			Entity entity = (Entity)objectTranslator.GetObject(L, 2, typeof(Entity));
			int value = playableUnit.FindPlayableObjectByEntity(entity);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindAllPlayableObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<PlayableObject> o = ((PlayableUnit)objectTranslator.FastGetCSObj(L, 1)).FindAllPlayableObject();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFinishExtraContext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			ExtraSyncContext finishExtraContext = (ExtraSyncContext)objectTranslator.GetObject(L, 2, typeof(ExtraSyncContext));
			playableUnit.SetFinishExtraContext(finishExtraContext);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanStart(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool showFlyMsg = LuaRef.lua_toboolean(L, 2);
				bool value = playableUnit.CheckCanStart(showFlyMsg);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = playableUnit.CheckCanStart();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnit.CheckCanStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRewardPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			playableUnit.SetRewardPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFinishResultData(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint finishResultData = LuaRef.xlua_touint(L, 2);
			playableUnit.SetFinishResultData(finishResultData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EEntityHideSource v);
			playableUnit.SetVisible(show, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceHideScreenUI(IntPtr L)
	{
		try
		{
			((PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceHideScreenUI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIgnoreAoi(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ignoreAoi = LuaRef.lua_toboolean(L, 2);
			playableUnit.SetIgnoreAoi(ignoreAoi);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAoiItemInRange(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int itemSid = LuaRef.xlua_tointeger(L, 2);
			bool value = playableUnit.IsAoiItemInRange(itemSid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDistributedAoiItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<PlayableObject>(L, 2))
			{
				PlayableObject playableObject = (PlayableObject)objectTranslator.GetObject(L, 2, typeof(PlayableObject));
				playableUnit.AddDistributedAoiItem(playableObject);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PlayableObjectBase>(L, 2))
			{
				PlayableObjectBase playableObjectBase = (PlayableObjectBase)objectTranslator.GetObject(L, 2, typeof(PlayableObjectBase));
				playableUnit.AddDistributedAoiItem(playableObjectBase);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnit.AddDistributedAoiItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayableNode(IntPtr L)
	{
		try
		{
			((PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreatePlayableNode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyPlayableNode(IntPtr L)
	{
		try
		{
			((PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DestroyPlayableNode();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPlayableObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = playableUnit.TryGetPlayableObject(id, out var target);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, target);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetFirstPlayableObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			string tag = Lua.lua_tostring(L, 2);
			bool value = playableUnit.TryGetFirstPlayableObject(tag, out var target);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, target);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPlayableObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string tag = Lua.lua_tostring(L, 2);
				List<PlayableObjectBase> o = playableUnit.TryGetPlayableObjects(tag);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<PlayableObjectBase>>(L, 3))
			{
				string tag2 = Lua.lua_tostring(L, 2);
				List<PlayableObjectBase> resultList = (List<PlayableObjectBase>)objectTranslator.GetObject(L, 3, typeof(List<PlayableObjectBase>));
				bool value = playableUnit.TryGetPlayableObjects(tag2, ref resultList);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.Push(L, resultList);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PlayableUnit.TryGetPlayableObjects!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstPlayableObjectBaseIdx_ByTag(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string tag = Lua.lua_tostring(L, 2);
			int firstPlayableObjectBaseIdx_ByTag = playableUnit.GetFirstPlayableObjectBaseIdx_ByTag(tag);
			LuaRef.xlua_pushinteger(L, firstPlayableObjectBaseIdx_ByTag);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playableUnit.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldmapId(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playableUnit.worldmapId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Pos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, playableUnit.Pos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.Config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableTypeConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.playableTypeConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_node(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.node);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_initialized(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.initialized);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRunning(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.isRunning);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateStep(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playableUnit.stateStep);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateComplete(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.stateComplete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CustomDataInt(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playableUnit.CustomDataInt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FinishRewardPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, playableUnit.FinishRewardPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FinishResultData(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, playableUnit.FinishResultData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_finishExtraContext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.finishExtraContext);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Visible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.Visible);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_createReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playableUnit.createReason);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isDisableNodeAoiMode(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.isDisableNodeAoiMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aoiIsAlways(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.alwaysShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useNewPlayableFramework(IntPtr L)
	{
		try
		{
			PlayableUnit playableUnit = (PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playableUnit.useNewPlayableFramework);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playableObjectDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableUnit playableUnit = (PlayableUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, playableUnit.playableObjectDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CustomDataInt(IntPtr L)
	{
		try
		{
			((PlayableUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomDataInt = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
