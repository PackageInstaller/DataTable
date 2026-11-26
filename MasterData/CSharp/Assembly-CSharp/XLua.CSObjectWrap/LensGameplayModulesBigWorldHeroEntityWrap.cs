using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldHeroEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HeroEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 3, 2);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "GetPos", _m_GetPos);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnLateUpdate", _m_OnLateUpdate);
		Utils.RegisterFunc(L, -3, "OnDying", _m_OnDying);
		Utils.RegisterFunc(L, -3, "OnDead", _m_OnDead);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "SafeSetPosition", _m_SafeSetPosition);
		Utils.RegisterFunc(L, -3, "GetRidePos", _m_GetRidePos);
		Utils.RegisterFunc(L, -3, "ClearInheritElement", _m_ClearInheritElement);
		Utils.RegisterFunc(L, -3, "FreshInheritElement", _m_FreshInheritElement);
		Utils.RegisterFunc(L, -3, "AddPet", _m_AddPet);
		Utils.RegisterFunc(L, -3, "RemovePet", _m_RemovePet);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "ResetAttr", _m_ResetAttr);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput_RemoteControlled", _m_HandlePlayerInput_RemoteControlled);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput", _m_HandlePlayerInput);
		Utils.RegisterFunc(L, -3, "OnSyncServerData", _m_OnSyncServerData);
		Utils.RegisterFunc(L, -3, "PlaySolveEffectEx", _m_PlaySolveEffectEx);
		Utils.RegisterFunc(L, -3, "IsStayType", _m_IsStayType);
		Utils.RegisterFunc(L, -3, "MoveToPoint", _m_MoveToPoint);
		Utils.RegisterFunc(L, -3, "RegisterArea", _m_RegisterArea);
		Utils.RegisterFunc(L, -3, "UnRegisterArea", _m_UnRegisterArea);
		Utils.RegisterFunc(L, -3, "CheckPassGamePlayTagCheck", _m_CheckPassGamePlayTagCheck);
		Utils.RegisterFunc(L, -3, "GetPosition", _m_GetPosition);
		Utils.RegisterFunc(L, -3, "GetDebugMonoShowName", _m_GetDebugMonoShowName);
		Utils.RegisterFunc(L, -3, "GetLogShowId", _m_GetLogShowId);
		Utils.RegisterFunc(L, -3, "CanCheckAreaPre", _m_CanCheckAreaPre);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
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
				HeroEntity o = new HeroEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				heroEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				heroEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = heroEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = heroEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 pos = ((HeroEntity)objectTranslator.FastGetCSObj(L, 1)).GetPos();
			objectTranslator.PushUnityEngineVector3(L, pos);
			return 1;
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
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateUpdate(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDying(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDying();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDead(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDead();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBorn(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SafeSetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool forceMovement = LuaRef.lua_toboolean(L, 3);
				bool value = heroEntity.SafeSetPosition(val, forceMovement);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool value2 = heroEntity.SafeSetPosition(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroEntity.SafeSetPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRidePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			bool force = LuaRef.lua_toboolean(L, 2);
			Vector3 ridePos = heroEntity.GetRidePos(force);
			objectTranslator.PushUnityEngineVector3(L, ridePos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearInheritElement(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearInheritElement();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreshInheritElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle last = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroEntity.FreshInheritElement(last);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroEntity.AddPet(entityHandle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroEntity.RemovePet(entityHandle);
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
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAttr(IntPtr L)
	{
		try
		{
			HeroEntity heroEntity = (HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool refreshSkillData = LuaRef.lua_toboolean(L, 2);
			heroEntity.ResetAttr(refreshSkillData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandlePlayerInput_RemoteControlled(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput_RemoteControlled();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandlePlayerInput(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncServerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESyncServerDataType v);
			BaseServerData serverData = (BaseServerData)objectTranslator.GetObject(L, 3, typeof(BaseServerData));
			heroEntity.OnSyncServerData(v, serverData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySolveEffectEx(IntPtr L)
	{
		try
		{
			HeroEntity heroEntity = (HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float solveTime = (float)LuaRef.lua_tonumber(L, 2);
			float delaySolveTime = (float)LuaRef.lua_tonumber(L, 3);
			bool show = LuaRef.lua_toboolean(L, 4);
			heroEntity.PlaySolveEffectEx(solveTime, delaySolveTime, show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsStayType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHeroPetStayType v);
			bool value = heroEntity.IsStayType(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveToPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			List<Vector3> wayPoints = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
			Action arriveCallback = objectTranslator.GetDelegate<Action>(L, 3);
			heroEntity.MoveToPoint(wayPoints, arriveCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterArea(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterArea();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterArea(IntPtr L)
	{
		try
		{
			((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnRegisterArea();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPassGamePlayTagCheck(IntPtr L)
	{
		try
		{
			HeroEntity heroEntity = (HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string tag = Lua.lua_tostring(L, 2);
			bool value = heroEntity.CheckPassGamePlayTagCheck(tag);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 position = ((HeroEntity)objectTranslator.FastGetCSObj(L, 1)).GetPosition();
			objectTranslator.PushUnityEngineVector3(L, position);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDebugMonoShowName(IntPtr L)
	{
		try
		{
			string debugMonoShowName = ((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDebugMonoShowName();
			Lua.lua_pushstring(L, debugMonoShowName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLogShowId(IntPtr L)
	{
		try
		{
			int logShowId = ((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLogShowId();
			LuaRef.xlua_pushinteger(L, logShowId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanCheckAreaPre(IntPtr L)
	{
		try
		{
			bool value = ((HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanCheckAreaPre();
			LuaRef.lua_pushboolean(L, value);
			return 1;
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
			HeroEntity heroEntity = (HeroEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, heroEntity.className);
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
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroEntity.data);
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
			HeroEntity heroEntity = (HeroEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroEntity.handler);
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
			((HeroEntity)objectTranslator.FastGetCSObj(L, 1)).data = (HeroData)objectTranslator.GetObject(L, 2, typeof(HeroData));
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
			((HeroEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (HeroHandler)objectTranslator.GetObject(L, 2, typeof(HeroHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
