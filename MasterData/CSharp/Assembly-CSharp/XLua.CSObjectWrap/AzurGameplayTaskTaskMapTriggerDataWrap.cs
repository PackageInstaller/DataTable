using System;
using System.Collections.Generic;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTaskMapTriggerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TaskMapTriggerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 14, 14);
		Utils.RegisterFunc(L, -2, "birthId", _g_get_birthId);
		Utils.RegisterFunc(L, -2, "sceneId", _g_get_sceneId);
		Utils.RegisterFunc(L, -2, "triggerType", _g_get_triggerType);
		Utils.RegisterFunc(L, -2, "isGuide", _g_get_isGuide);
		Utils.RegisterFunc(L, -2, "targetId", _g_get_targetId);
		Utils.RegisterFunc(L, -2, "targetPos", _g_get_targetPos);
		Utils.RegisterFunc(L, -2, "isNeedShowRange", _g_get_isNeedShowRange);
		Utils.RegisterFunc(L, -2, "showRange", _g_get_showRange);
		Utils.RegisterFunc(L, -2, "triggerRange", _g_get_triggerRange);
		Utils.RegisterFunc(L, -2, "inRangeShowGuide", _g_get_inRangeShowGuide);
		Utils.RegisterFunc(L, -2, "isNeedMerge", _g_get_isNeedMerge);
		Utils.RegisterFunc(L, -2, "mergeId", _g_get_mergeId);
		Utils.RegisterFunc(L, -2, "isClientCreate", _g_get_isClientCreate);
		Utils.RegisterFunc(L, -2, "clientTargets", _g_get_clientTargets);
		Utils.RegisterFunc(L, -1, "birthId", _s_set_birthId);
		Utils.RegisterFunc(L, -1, "sceneId", _s_set_sceneId);
		Utils.RegisterFunc(L, -1, "triggerType", _s_set_triggerType);
		Utils.RegisterFunc(L, -1, "isGuide", _s_set_isGuide);
		Utils.RegisterFunc(L, -1, "targetId", _s_set_targetId);
		Utils.RegisterFunc(L, -1, "targetPos", _s_set_targetPos);
		Utils.RegisterFunc(L, -1, "isNeedShowRange", _s_set_isNeedShowRange);
		Utils.RegisterFunc(L, -1, "showRange", _s_set_showRange);
		Utils.RegisterFunc(L, -1, "triggerRange", _s_set_triggerRange);
		Utils.RegisterFunc(L, -1, "inRangeShowGuide", _s_set_inRangeShowGuide);
		Utils.RegisterFunc(L, -1, "isNeedMerge", _s_set_isNeedMerge);
		Utils.RegisterFunc(L, -1, "mergeId", _s_set_mergeId);
		Utils.RegisterFunc(L, -1, "isClientCreate", _s_set_isClientCreate);
		Utils.RegisterFunc(L, -1, "clientTargets", _s_set_clientTargets);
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
				TaskMapTriggerData o = new TaskMapTriggerData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskMapTriggerData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_birthId(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, taskMapTriggerData.birthId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sceneId(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, taskMapTriggerData.sceneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerType(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, taskMapTriggerData.triggerType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isGuide(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, taskMapTriggerData.isGuide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetId(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, taskMapTriggerData.targetId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, taskMapTriggerData.targetPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNeedShowRange(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, taskMapTriggerData.isNeedShowRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showRange(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, taskMapTriggerData.showRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerRange(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, taskMapTriggerData.triggerRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inRangeShowGuide(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, taskMapTriggerData.inRangeShowGuide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNeedMerge(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, taskMapTriggerData.isNeedMerge);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mergeId(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, taskMapTriggerData.mergeId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isClientCreate(IntPtr L)
	{
		try
		{
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, taskMapTriggerData.isClientCreate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clientTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskMapTriggerData taskMapTriggerData = (TaskMapTriggerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, taskMapTriggerData.clientTargets);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_birthId(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).birthId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sceneId(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sceneId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerType(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).triggerType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isGuide(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGuide = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetId(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetId = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TaskMapTriggerData)objectTranslator.FastGetCSObj(L, 1)).targetPos = (Vector3Data)objectTranslator.GetObject(L, 2, typeof(Vector3Data));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNeedShowRange(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNeedShowRange = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_showRange(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).showRange = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerRange(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).triggerRange = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inRangeShowGuide(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inRangeShowGuide = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNeedMerge(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNeedMerge = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mergeId(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mergeId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isClientCreate(IntPtr L)
	{
		try
		{
			((TaskMapTriggerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isClientCreate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clientTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TaskMapTriggerData)objectTranslator.FastGetCSObj(L, 1)).clientTargets = (List<long>)objectTranslator.GetObject(L, 2, typeof(List<long>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
