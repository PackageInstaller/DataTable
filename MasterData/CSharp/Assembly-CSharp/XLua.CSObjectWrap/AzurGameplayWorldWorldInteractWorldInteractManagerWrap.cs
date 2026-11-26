using System;
using System.Collections.Generic;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldWorldInteractWorldInteractManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldInteractManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 30, 1, 0);
		Utils.RegisterFunc(L, -3, "OnEnterScene", _m_OnEnterScene);
		Utils.RegisterFunc(L, -3, "SetWorldInteractUI", _m_SetWorldInteractUI);
		Utils.RegisterFunc(L, -3, "OnLeaveScene", _m_OnLeaveScene);
		Utils.RegisterFunc(L, -3, "RemoveInteractBySId", _m_RemoveInteractBySId);
		Utils.RegisterFunc(L, -3, "RemoveMonoInteractBySId", _m_RemoveMonoInteractBySId);
		Utils.RegisterFunc(L, -3, "RemoveInteractByConfigId", _m_RemoveInteractByConfigId);
		Utils.RegisterFunc(L, -3, "RemoveMonoInteractByConfigId", _m_RemoveMonoInteractByConfigId);
		Utils.RegisterFunc(L, -3, "RemoveMonoInteractComponent", _m_RemoveMonoInteractComponent);
		Utils.RegisterFunc(L, -3, "GetInteractSidWithConfigId", _m_GetInteractSidWithConfigId);
		Utils.RegisterFunc(L, -3, "TryRemoveWorldInteractComponent", _m_TryRemoveWorldInteractComponent);
		Utils.RegisterFunc(L, -3, "GetAllActiveWorldInteracts", _m_GetAllActiveWorldInteracts);
		Utils.RegisterFunc(L, -3, "GetAllWorldInteracts", _m_GetAllWorldInteracts);
		Utils.RegisterFunc(L, -3, "GetWorldInteract", _m_GetWorldInteract);
		Utils.RegisterFunc(L, -3, "IsInteractActive", _m_IsInteractActive);
		Utils.RegisterFunc(L, -3, "GetShownInteractiveCount", _m_GetShownInteractiveCount);
		Utils.RegisterFunc(L, -3, "AddWorldInteract", _m_AddWorldInteract);
		Utils.RegisterFunc(L, -3, "RemoveWorldInteract", _m_RemoveWorldInteract);
		Utils.RegisterFunc(L, -3, "SetWorldInteractActive", _m_SetWorldInteractActive);
		Utils.RegisterFunc(L, -3, "SetWorldInteractVisible", _m_SetWorldInteractVisible);
		Utils.RegisterFunc(L, -3, "SetAllWorldInteractUIVisible", _m_SetAllWorldInteractUIVisible);
		Utils.RegisterFunc(L, -3, "AddWhiteListConfigId", _m_AddWhiteListConfigId);
		Utils.RegisterFunc(L, -3, "RemoveWhiteListConfigId", _m_RemoveWhiteListConfigId);
		Utils.RegisterFunc(L, -3, "AddInteractByConfigId", _m_AddInteractByConfigId);
		Utils.RegisterFunc(L, -3, "TryAddWorldInteractComponent", _m_TryAddWorldInteractComponent);
		Utils.RegisterFunc(L, -3, "TryAddModelTipsAction", _m_TryAddModelTipsAction);
		Utils.RegisterFunc(L, -3, "TrySetWorldInteractComponentActive", _m_TrySetWorldInteractComponentActive);
		Utils.RegisterFunc(L, -3, "TrySetWorldInteractComponentVisible", _m_TrySetWorldInteractComponentVisible);
		Utils.RegisterFunc(L, -3, "AddVirtualPointWorldInteract", _m_AddVirtualPointWorldInteract);
		Utils.RegisterFunc(L, -3, "RemoveVirtualPointWorldInteract", _m_RemoveVirtualPointWorldInteract);
		Utils.RegisterFunc(L, -3, "ModifyVirtualPointPosition", _m_ModifyVirtualPointPosition);
		Utils.RegisterFunc(L, -2, "ForceWhiteList", _g_get_ForceWhiteList);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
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
				WorldInteractManager o = new WorldInteractManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterScene(IntPtr L)
	{
		try
		{
			((WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnterScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInteractUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			WorldInteractData data = (WorldInteractData)objectTranslator.GetObject(L, 2, typeof(WorldInteractData));
			bool bForceRefreshUI = LuaRef.lua_toboolean(L, 3);
			worldInteractManager.SetWorldInteractUI(data, bForceRefreshUI);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLeaveScene(IntPtr L)
	{
		try
		{
			((WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLeaveScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveInteractBySId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IClass>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				IClass host = (IClass)objectTranslator.GetObject(L, 2, typeof(IClass));
				int sId = LuaRef.xlua_tointeger(L, 3);
				worldInteractManager.RemoveInteractBySId(host, sId);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int sId2 = LuaRef.xlua_tointeger(L, 3);
				worldInteractManager.RemoveInteractBySId(handle, sId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.RemoveInteractBySId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMonoInteractBySId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			int sId = LuaRef.xlua_tointeger(L, 3);
			worldInteractManager.RemoveMonoInteractBySId(go, sId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveInteractByConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IClass>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				IClass host = (IClass)objectTranslator.GetObject(L, 2, typeof(IClass));
				int configId = LuaRef.xlua_tointeger(L, 3);
				worldInteractManager.RemoveInteractByConfigId(host, configId);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int configId2 = LuaRef.xlua_tointeger(L, 3);
				worldInteractManager.RemoveInteractByConfigId(handle, configId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.RemoveInteractByConfigId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMonoInteractByConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			int configId = LuaRef.xlua_tointeger(L, 3);
			worldInteractManager.RemoveMonoInteractByConfigId(go, configId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMonoInteractComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			worldInteractManager.RemoveMonoInteractComponent(go);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInteractSidWithConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IClass>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				IClass host = (IClass)objectTranslator.GetObject(L, 2, typeof(IClass));
				int configId = LuaRef.xlua_tointeger(L, 3);
				int interactSidWithConfigId = worldInteractManager.GetInteractSidWithConfigId(host, configId);
				LuaRef.xlua_pushinteger(L, interactSidWithConfigId);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int configId2 = LuaRef.xlua_tointeger(L, 3);
				int interactSidWithConfigId2 = worldInteractManager.GetInteractSidWithConfigId(handle, configId2);
				LuaRef.xlua_pushinteger(L, interactSidWithConfigId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.GetInteractSidWithConfigId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRemoveWorldInteractComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<IClass>(L, 2))
			{
				IClass host = (IClass)objectTranslator.GetObject(L, 2, typeof(IClass));
				worldInteractManager.TryRemoveWorldInteractComponent(host);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				worldInteractManager.TryRemoveWorldInteractComponent(handle);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.TryRemoveWorldInteractComponent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllActiveWorldInteracts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			List<WorldInteractObject> ret = (List<WorldInteractObject>)objectTranslator.GetObject(L, 2, typeof(List<WorldInteractObject>));
			worldInteractManager.GetAllActiveWorldInteracts(ref ret);
			objectTranslator.Push(L, ret);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllWorldInteracts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			List<WorldInteractObject> ret = (List<WorldInteractObject>)objectTranslator.GetObject(L, 2, typeof(List<WorldInteractObject>));
			worldInteractManager.GetAllWorldInteracts(ref ret);
			objectTranslator.Push(L, ret);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldInteract(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			WorldInteractObject worldInteract = worldInteractManager.GetWorldInteract(sId);
			objectTranslator.PushAny(L, worldInteract);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInteractActive(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			bool value = worldInteractManager.IsInteractActive(sId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShownInteractiveCount(IntPtr L)
	{
		try
		{
			int shownInteractiveCount = ((WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetShownInteractiveCount();
			LuaRef.xlua_pushinteger(L, shownInteractiveCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWorldInteract(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			WorldInteractObject interact = (WorldInteractObject)objectTranslator.GetObject(L, 2, typeof(WorldInteractObject));
			worldInteractManager.AddWorldInteract(interact);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWorldInteract(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sid = LuaRef.xlua_tointeger(L, 2);
			worldInteractManager.RemoveWorldInteract(sid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInteractActive(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sid = LuaRef.xlua_tointeger(L, 2);
			bool active = LuaRef.lua_toboolean(L, 3);
			worldInteractManager.SetWorldInteractActive(sid, active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldInteractVisible(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sid = LuaRef.xlua_tointeger(L, 2);
			bool visible = LuaRef.lua_toboolean(L, 3);
			worldInteractManager.SetWorldInteractVisible(sid, visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllWorldInteractUIVisible(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			string sourceKey = Lua.lua_tostring(L, 3);
			worldInteractManager.SetAllWorldInteractUIVisible(visible, sourceKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWhiteListConfigId(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			worldInteractManager.AddWhiteListConfigId(configId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWhiteListConfigId(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			worldInteractManager.RemoveWhiteListConfigId(configId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddInteractByConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int configId = LuaRef.xlua_tointeger(L, 3);
				string param = Lua.lua_tostring(L, 4);
				bool checkConflict = LuaRef.lua_toboolean(L, 5);
				WorldInteractObject o = worldInteractManager.AddInteractByConfigId(handle, configId, param, checkConflict);
				objectTranslator.PushAny(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				EntityHandle handle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int configId2 = LuaRef.xlua_tointeger(L, 3);
				string param2 = Lua.lua_tostring(L, 4);
				WorldInteractObject o2 = worldInteractManager.AddInteractByConfigId(handle2, configId2, param2);
				objectTranslator.PushAny(L, o2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				EntityHandle handle3 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int configId3 = LuaRef.xlua_tointeger(L, 3);
				WorldInteractObject o3 = worldInteractManager.AddInteractByConfigId(handle3, configId3);
				objectTranslator.PushAny(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.AddInteractByConfigId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryAddWorldInteractComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			worldInteractManager.TryAddWorldInteractComponent(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryAddModelTipsAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			worldInteractManager.TryAddModelTipsAction(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetWorldInteractComponentActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool active = LuaRef.lua_toboolean(L, 3);
			worldInteractManager.TrySetWorldInteractComponentActive(handle, active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetWorldInteractComponentVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool visible = LuaRef.lua_toboolean(L, 3);
			worldInteractManager.TrySetWorldInteractComponentVisible(handle, visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVirtualPointWorldInteract(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<WorldInteractVirtualPoint>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				WorldInteractVirtualPoint vp = (WorldInteractVirtualPoint)objectTranslator.GetObject(L, 2, typeof(WorldInteractVirtualPoint));
				int configId = LuaRef.xlua_tointeger(L, 3);
				string param = Lua.lua_tostring(L, 4);
				bool checkConflict = LuaRef.lua_toboolean(L, 5);
				WorldInteractObject o = worldInteractManager.AddVirtualPointWorldInteract(vp, configId, param, checkConflict);
				objectTranslator.PushAny(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<WorldInteractVirtualPoint>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				WorldInteractVirtualPoint vp2 = (WorldInteractVirtualPoint)objectTranslator.GetObject(L, 2, typeof(WorldInteractVirtualPoint));
				int configId2 = LuaRef.xlua_tointeger(L, 3);
				string param2 = Lua.lua_tostring(L, 4);
				WorldInteractObject o2 = worldInteractManager.AddVirtualPointWorldInteract(vp2, configId2, param2);
				objectTranslator.PushAny(L, o2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<WorldInteractVirtualPoint>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				WorldInteractVirtualPoint vp3 = (WorldInteractVirtualPoint)objectTranslator.GetObject(L, 2, typeof(WorldInteractVirtualPoint));
				int configId3 = LuaRef.xlua_tointeger(L, 3);
				WorldInteractObject o3 = worldInteractManager.AddVirtualPointWorldInteract(vp3, configId3);
				objectTranslator.PushAny(L, o3);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CommonArgs>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				int configId4 = LuaRef.xlua_tointeger(L, 3);
				string param3 = Lua.lua_tostring(L, 4);
				CommonArgs customData = (CommonArgs)objectTranslator.GetObject(L, 5, typeof(CommonArgs));
				WorldInteractObject o4 = worldInteractManager.AddVirtualPointWorldInteract(val, configId4, param3, customData);
				objectTranslator.PushAny(L, o4);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				int configId5 = LuaRef.xlua_tointeger(L, 3);
				string param4 = Lua.lua_tostring(L, 4);
				WorldInteractObject o5 = worldInteractManager.AddVirtualPointWorldInteract(val2, configId5, param4);
				objectTranslator.PushAny(L, o5);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				int configId6 = LuaRef.xlua_tointeger(L, 3);
				WorldInteractObject o6 = worldInteractManager.AddVirtualPointWorldInteract(val3, configId6);
				objectTranslator.PushAny(L, o6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.WorldInteract.WorldInteractManager.AddVirtualPointWorldInteract!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveVirtualPointWorldInteract(IntPtr L)
	{
		try
		{
			WorldInteractManager worldInteractManager = (WorldInteractManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			worldInteractManager.RemoveVirtualPointWorldInteract(sId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ModifyVirtualPointPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			worldInteractManager.ModifyVirtualPointPosition(sId, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ForceWhiteList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldInteractManager worldInteractManager = (WorldInteractManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldInteractManager.ForceWhiteList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
