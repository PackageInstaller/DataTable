using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayerEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 4, 3);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "AddChild", _m_AddChild);
		Utils.RegisterFunc(L, -3, "RemoveChild", _m_RemoveChild);
		Utils.RegisterFunc(L, -3, "AddControllable", _m_AddControllable);
		Utils.RegisterFunc(L, -3, "RemoveControllable", _m_RemoveControllable);
		Utils.RegisterFunc(L, -3, "AddMount", _m_AddMount);
		Utils.RegisterFunc(L, -3, "SetControllingEntity", _m_SetControllingEntity);
		Utils.RegisterFunc(L, -3, "CanSwitchHero", _m_CanSwitchHero);
		Utils.RegisterFunc(L, -3, "CheckIsInSwitchHero", _m_CheckIsInSwitchHero);
		Utils.RegisterFunc(L, -3, "GetAliveEntityByID", _m_GetAliveEntityByID);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "Transmit", _m_Transmit);
		Utils.RegisterFunc(L, -3, "DispatchEventL2C", _m_DispatchEventL2C);
		Utils.RegisterFunc(L, -3, "IsInBattleSwitchState", _m_IsInBattleSwitchState);
		Utils.RegisterFunc(L, -3, "RefreshShellNameWithCampType", _m_RefreshShellNameWithCampType);
		Utils.RegisterFunc(L, -3, "RefreshSkillCoolDown", _m_RefreshSkillCoolDown);
		Utils.RegisterFunc(L, -3, "RefreshTransformParent", _m_RefreshTransformParent);
		Utils.RegisterFunc(L, -3, "StopIdleBehavior", _m_StopIdleBehavior);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -2, "subObjects", _g_get_subObjects);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.RegisterFunc(L, -1, "subObjects", _s_set_subObjects);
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
				PlayerEntity o = new PlayerEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayerEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				playerEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				playerEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayerEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = playerEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = playerEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayerEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBorn(IntPtr L)
	{
		try
		{
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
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
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddChild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.AddChild(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveChild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.RemoveChild(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddControllable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.AddControllable(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveControllable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.RemoveControllable(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle petEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.AddMount(petEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			playerEntity.SetControllingEntity(controllingEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSwitchHero(IntPtr L)
	{
		try
		{
			PlayerEntity playerEntity = (PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int lastID = LuaRef.xlua_tointeger(L, 2);
				int nextID = LuaRef.xlua_tointeger(L, 3);
				bool isTip = LuaRef.lua_toboolean(L, 4);
				bool value = playerEntity.CanSwitchHero(lastID, nextID, isTip);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int lastID2 = LuaRef.xlua_tointeger(L, 2);
				int nextID2 = LuaRef.xlua_tointeger(L, 3);
				bool value2 = playerEntity.CanSwitchHero(lastID2, nextID2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayerEntity.CanSwitchHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsInSwitchHero(IntPtr L)
	{
		try
		{
			bool value = ((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsInSwitchHero();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveEntityByID(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			int entityID = LuaRef.xlua_tointeger(L, 2);
			EntityHandle aliveEntityByID = playerEntity.GetAliveEntityByID(entityID);
			objectTranslator.Push(L, aliveEntityByID);
			return 1;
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
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Transmit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 3, typeof(ITransmitArgs));
			playerEntity.Transmit(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventL2C(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EL2CType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			playerEntity.DispatchEventL2C(val, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInBattleSwitchState(IntPtr L)
	{
		try
		{
			bool value = ((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInBattleSwitchState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshShellNameWithCampType(IntPtr L)
	{
		try
		{
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshShellNameWithCampType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSkillCoolDown(IntPtr L)
	{
		try
		{
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshSkillCoolDown();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTransformParent(IntPtr L)
	{
		try
		{
			((PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshTransformParent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopIdleBehavior(IntPtr L)
	{
		try
		{
			PlayerEntity playerEntity = (PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isOn = LuaRef.lua_toboolean(L, 2);
			playerEntity.StopIdleBehavior(isOn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_className(IntPtr L)
	{
		try
		{
			PlayerEntity playerEntity = (PlayerEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, playerEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerEntity.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerEntity playerEntity = (PlayerEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerEntity.subObjects);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayerEntity)objectTranslator.FastGetCSObj(L, 1)).data = (PlayerData)objectTranslator.GetObject(L, 2, typeof(PlayerData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayerEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (PlayerHandler)objectTranslator.GetObject(L, 2, typeof(PlayerHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PlayerEntity)objectTranslator.FastGetCSObj(L, 1)).subObjects = (List<Transform>)objectTranslator.GetObject(L, 2, typeof(List<Transform>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
