using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldModelControlWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ModelControl);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 13, 12);
		Utils.RegisterFunc(L, -3, "GetTransByName", _m_GetTransByName);
		Utils.RegisterFunc(L, -3, "GetComponentByType", _m_GetComponentByType);
		Utils.RegisterFunc(L, -3, "RemoveCollider", _m_RemoveCollider);
		Utils.RegisterFunc(L, -3, "ActiveCollider", _m_ActiveCollider);
		Utils.RegisterFunc(L, -3, "ActiveAllCollider", _m_ActiveAllCollider);
		Utils.RegisterFunc(L, -3, "GetCollider", _m_GetCollider);
		Utils.RegisterFunc(L, -3, "GetContainsPointCollider", _m_GetContainsPointCollider);
		Utils.RegisterFunc(L, -3, "HasCollier", _m_HasCollier);
		Utils.RegisterFunc(L, -3, "GetAllCollider", _m_GetAllCollider);
		Utils.RegisterFunc(L, -3, "GetAllColliders", _m_GetAllColliders);
		Utils.RegisterFunc(L, -3, "AddTriggerEnterHandler", _m_AddTriggerEnterHandler);
		Utils.RegisterFunc(L, -3, "RemoveTriggerEnterHandler", _m_RemoveTriggerEnterHandler);
		Utils.RegisterFunc(L, -3, "AddTriggerExitHandler", _m_AddTriggerExitHandler);
		Utils.RegisterFunc(L, -3, "RemoveTriggerExitHandler", _m_RemoveTriggerExitHandler);
		Utils.RegisterFunc(L, -3, "AddTriggerStayHandler", _m_AddTriggerStayHandler);
		Utils.RegisterFunc(L, -3, "RemoveTriggerStayHandler", _m_RemoveTriggerStayHandler);
		Utils.RegisterFunc(L, -3, "AddCollisionEnterHandler", _m_AddCollisionEnterHandler);
		Utils.RegisterFunc(L, -3, "RemoveCollisionEnterHandler", _m_RemoveCollisionEnterHandler);
		Utils.RegisterFunc(L, -3, "AddCollisionExitHandler", _m_AddCollisionExitHandler);
		Utils.RegisterFunc(L, -3, "RemoveCollisionExitHandler", _m_RemoveCollisionExitHandler);
		Utils.RegisterFunc(L, -3, "AddCollisionStayHandler", _m_AddCollisionStayHandler);
		Utils.RegisterFunc(L, -3, "RemoveCollisionStayHandler", _m_RemoveCollisionStayHandler);
		Utils.RegisterFunc(L, -3, "AddModelCallBack", _m_AddModelCallBack);
		Utils.RegisterFunc(L, -2, "useCustomRootMotion", _g_get_useCustomRootMotion);
		Utils.RegisterFunc(L, -2, "EntityId", _g_get_EntityId);
		Utils.RegisterFunc(L, -2, "destroyTime", _g_get_destroyTime);
		Utils.RegisterFunc(L, -2, "NeedUpdate", _g_get_NeedUpdate);
		Utils.RegisterFunc(L, -2, "effectAgent", _g_get_effectAgent);
		Utils.RegisterFunc(L, -2, "collisionSeparation", _g_get_collisionSeparation);
		Utils.RegisterFunc(L, -2, "triggerCallbacks", _g_get_triggerCallbacks);
		Utils.RegisterFunc(L, -2, "triggerNames", _g_get_triggerNames);
		Utils.RegisterFunc(L, -2, "defaultTrans", _g_get_defaultTrans);
		Utils.RegisterFunc(L, -2, "trams", _g_get_trams);
		Utils.RegisterFunc(L, -2, "tramsPath", _g_get_tramsPath);
		Utils.RegisterFunc(L, -2, "ikTargets", _g_get_ikTargets);
		Utils.RegisterFunc(L, -2, "components", _g_get_components);
		Utils.RegisterFunc(L, -1, "useCustomRootMotion", _s_set_useCustomRootMotion);
		Utils.RegisterFunc(L, -1, "EntityId", _s_set_EntityId);
		Utils.RegisterFunc(L, -1, "destroyTime", _s_set_destroyTime);
		Utils.RegisterFunc(L, -1, "NeedUpdate", _s_set_NeedUpdate);
		Utils.RegisterFunc(L, -1, "collisionSeparation", _s_set_collisionSeparation);
		Utils.RegisterFunc(L, -1, "triggerCallbacks", _s_set_triggerCallbacks);
		Utils.RegisterFunc(L, -1, "triggerNames", _s_set_triggerNames);
		Utils.RegisterFunc(L, -1, "defaultTrans", _s_set_defaultTrans);
		Utils.RegisterFunc(L, -1, "trams", _s_set_trams);
		Utils.RegisterFunc(L, -1, "tramsPath", _s_set_tramsPath);
		Utils.RegisterFunc(L, -1, "ikTargets", _s_set_ikTargets);
		Utils.RegisterFunc(L, -1, "components", _s_set_components);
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
				ModelControl o = new ModelControl();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ModelControl constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTransByName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Transform transByName = modelControl.GetTransByName(name);
			objectTranslator.Push(L, transByName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetComponentByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
			Component componentByType = modelControl.GetComponentByType(type);
			objectTranslator.Push(L, componentByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCollider(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			modelControl.RemoveCollider(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveCollider(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			bool isActive = LuaRef.lua_toboolean(L, 3);
			modelControl.ActiveCollider(name, isActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveAllCollider(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isActive = LuaRef.lua_toboolean(L, 2);
			modelControl.ActiveAllCollider(isActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCollider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int colliderIndex = LuaRef.xlua_tointeger(L, 2);
				Collider collider = modelControl.GetCollider(colliderIndex);
				objectTranslator.Push(L, collider);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				Collider collider2 = modelControl.GetCollider(name);
				objectTranslator.Push(L, collider2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ModelControl.GetCollider!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetContainsPointCollider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			Collider containsPointCollider = modelControl.GetContainsPointCollider(val);
			objectTranslator.Push(L, containsPointCollider);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasCollier(IntPtr L)
	{
		try
		{
			bool value = ((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasCollier();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCollider(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<Collider, int>>(L, 2))
			{
				Action<Collider, int> callback = objectTranslator.GetDelegate<Action<Collider, int>>(L, 2);
				modelControl.GetAllCollider(callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action<Collider>>(L, 2))
			{
				Action<Collider> callback2 = objectTranslator.GetDelegate<Action<Collider>>(L, 2);
				modelControl.GetAllCollider(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ModelControl.GetAllCollider!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllColliders(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			List<Collider> colliders = (List<Collider>)objectTranslator.GetObject(L, 2, typeof(List<Collider>));
			modelControl.GetAllColliders(colliders);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTriggerEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.AddTriggerEnterHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTriggerEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.RemoveTriggerEnterHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTriggerExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.AddTriggerExitHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTriggerExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.RemoveTriggerExitHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTriggerStayHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.AddTriggerStayHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTriggerStayHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collider> callback = objectTranslator.GetDelegate<Action<Collider>>(L, 3);
			modelControl.RemoveTriggerStayHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCollisionEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.AddCollisionEnterHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCollisionEnterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.RemoveCollisionEnterHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCollisionExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.AddCollisionExitHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCollisionExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.RemoveCollisionExitHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCollisionStayHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.AddCollisionStayHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCollisionStayHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			Action<Collision> callback = objectTranslator.GetDelegate<Action<Collision>>(L, 3);
			modelControl.RemoveCollisionStayHandler(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddModelCallBack(IntPtr L)
	{
		try
		{
			bool value = ((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddModelCallBack();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useCustomRootMotion(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, modelControl.useCustomRootMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntityId(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, modelControl.entityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_destroyTime(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, modelControl.destroyTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NeedUpdate(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, modelControl.NeedUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectAgent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.effectAgent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionSeparation(IntPtr L)
	{
		try
		{
			ModelControl modelControl = (ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, modelControl.collisionSeparation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerCallbacks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.triggerCallbacks);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerNames(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.triggerNames);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultTrans(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.defaultTrans);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_trams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.trams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tramsPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.tramsPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ikTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.ikTargets);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_components(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModelControl modelControl = (ModelControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modelControl.components);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useCustomRootMotion(IntPtr L)
	{
		try
		{
			((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useCustomRootMotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EntityId(IntPtr L)
	{
		try
		{
			((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).entityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_destroyTime(IntPtr L)
	{
		try
		{
			((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).destroyTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_NeedUpdate(IntPtr L)
	{
		try
		{
			((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NeedUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collisionSeparation(IntPtr L)
	{
		try
		{
			((ModelControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).collisionSeparation = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerCallbacks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).triggerCallbacks = (List<TriggerCallback>)objectTranslator.GetObject(L, 2, typeof(List<TriggerCallback>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerNames(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).triggerNames = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultTrans(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).defaultTrans = (List<ModelControl.DefaultBoneData>)objectTranslator.GetObject(L, 2, typeof(List<ModelControl.DefaultBoneData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_trams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).trams = (Transform[])objectTranslator.GetObject(L, 2, typeof(Transform[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tramsPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).tramsPath = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ikTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).ikTargets = (Transform[])objectTranslator.GetObject(L, 2, typeof(Transform[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_components(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModelControl)objectTranslator.FastGetCSObj(L, 1)).components = (List<Component>)objectTranslator.GetObject(L, 2, typeof(List<Component>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
