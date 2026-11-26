using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldWorldEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 14, 3, 1);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "GetWorldGuid", _m_GetWorldGuid);
		Utils.RegisterFunc(L, -3, "GetTransform", _m_GetTransform);
		Utils.RegisterFunc(L, -3, "GetUnitId", _m_GetUnitId);
		Utils.RegisterFunc(L, -3, "Prepare2World", _m_Prepare2World);
		Utils.RegisterFunc(L, -3, "SetMovementHighLevel", _m_SetMovementHighLevel);
		Utils.RegisterFunc(L, -3, "RefreshMovementLOD", _m_RefreshMovementLOD);
		Utils.RegisterFunc(L, -3, "MoveToDestination", _m_MoveToDestination);
		Utils.RegisterFunc(L, -3, "StopMove", _m_StopMove);
		Utils.RegisterFunc(L, -3, "PlayWorldAnimation", _m_PlayWorldAnimation);
		Utils.RegisterFunc(L, -3, "StopWorldAnimation", _m_StopWorldAnimation);
		Utils.RegisterFunc(L, -3, "PlayPerformAnim", _m_PlayPerformAnim);
		Utils.RegisterFunc(L, -3, "DispatchEventL2C", _m_DispatchEventL2C);
		Utils.RegisterFunc(L, -3, "RefreshAOILevel", _m_RefreshAOILevel);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "BasicType", _g_get_BasicType);
		Utils.RegisterFunc(L, -2, "worldData", _g_get_worldData);
		Utils.RegisterFunc(L, -1, "worldData", _s_set_worldData);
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
				WorldEntity o = new WorldEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				worldEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				worldEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldGuid(IntPtr L)
	{
		try
		{
			int worldGuid = ((WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWorldGuid();
			LuaRef.xlua_pushinteger(L, worldGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform transform = ((WorldEntity)objectTranslator.FastGetCSObj(L, 1)).GetTransform();
			objectTranslator.Push(L, transform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUnitId(IntPtr L)
	{
		try
		{
			int unitId = ((WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetUnitId();
			LuaRef.xlua_pushinteger(L, unitId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Prepare2World(IntPtr L)
	{
		try
		{
			WorldEntity worldEntity = (WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool onceObject = LuaRef.lua_toboolean(L, 2);
				int aoiId = LuaRef.xlua_tointeger(L, 3);
				worldEntity.Prepare2World(onceObject, aoiId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool onceObject2 = LuaRef.lua_toboolean(L, 2);
				worldEntity.Prepare2World(onceObject2);
				return 0;
			}
			if (num == 1)
			{
				worldEntity.Prepare2World();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity.Prepare2World!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementHighLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			bool isHighLevel = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out WorldConst.EWorldEntityMovementHighLODSourceType v);
			worldEntity.SetMovementHighLevel(isHighLevel, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshMovementLOD(IntPtr L)
	{
		try
		{
			((WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshMovementLOD();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveToDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				string animState = Lua.lua_tostring(L, 3);
				Action onArrive = objectTranslator.GetDelegate<Action>(L, 4);
				float speedRatio = (float)LuaRef.lua_tonumber(L, 5);
				float defaultSpeed = (float)LuaRef.lua_tonumber(L, 6);
				worldEntity.MoveToDestination(val, animState, onArrive, speedRatio, defaultSpeed);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<Vector3>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Action>(L, 6) && objectTranslator.Assignable<Action>(L, 7))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				string animState2 = Lua.lua_tostring(L, 3);
				float defaultSpeed2 = (float)LuaRef.lua_tonumber(L, 4);
				Action onStart = objectTranslator.GetDelegate<Action>(L, 5);
				Action onArrive2 = objectTranslator.GetDelegate<Action>(L, 6);
				Action onStop = objectTranslator.GetDelegate<Action>(L, 7);
				worldEntity.MoveToDestination(val2, animState2, defaultSpeed2, onStart, onArrive2, onStop);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				string animState3 = Lua.lua_tostring(L, 3);
				float defaultSpeed3 = (float)LuaRef.lua_tonumber(L, 4);
				Action onStart2 = objectTranslator.GetDelegate<Action>(L, 5);
				Action onArrive3 = objectTranslator.GetDelegate<Action>(L, 6);
				worldEntity.MoveToDestination(val3, animState3, defaultSpeed3, onStart2, onArrive3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity.MoveToDestination!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopMove(IntPtr L)
	{
		try
		{
			((WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopMove();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayWorldAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<Action<bool>>(L, 7))
			{
				string animName = Lua.lua_tostring(L, 2);
				float maxTime = (float)LuaRef.lua_tonumber(L, 3);
				Action<bool> endCall = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				Action<int> createCall = objectTranslator.GetDelegate<Action<int>>(L, 5);
				int weaponID = LuaRef.xlua_tointeger(L, 6);
				Action<bool> preloadFinishCall = objectTranslator.GetDelegate<Action<bool>>(L, 7);
				worldEntity.PlayWorldAnimation(animName, maxTime, endCall, createCall, weaponID, preloadFinishCall);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string animName2 = Lua.lua_tostring(L, 2);
				float maxTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Action<bool> endCall2 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				Action<int> createCall2 = objectTranslator.GetDelegate<Action<int>>(L, 5);
				int weaponID2 = LuaRef.xlua_tointeger(L, 6);
				worldEntity.PlayWorldAnimation(animName2, maxTime2, endCall2, createCall2, weaponID2);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5))
			{
				string animName3 = Lua.lua_tostring(L, 2);
				float maxTime3 = (float)LuaRef.lua_tonumber(L, 3);
				Action<bool> endCall3 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				Action<int> createCall3 = objectTranslator.GetDelegate<Action<int>>(L, 5);
				worldEntity.PlayWorldAnimation(animName3, maxTime3, endCall3, createCall3);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4))
			{
				string animName4 = Lua.lua_tostring(L, 2);
				float maxTime4 = (float)LuaRef.lua_tonumber(L, 3);
				Action<bool> endCall4 = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				worldEntity.PlayWorldAnimation(animName4, maxTime4, endCall4);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string animName5 = Lua.lua_tostring(L, 2);
				float maxTime5 = (float)LuaRef.lua_tonumber(L, 3);
				worldEntity.PlayWorldAnimation(animName5, maxTime5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity.PlayWorldAnimation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopWorldAnimation(IntPtr L)
	{
		try
		{
			WorldEntity worldEntity = (WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int rid = LuaRef.xlua_tointeger(L, 2);
			worldEntity.StopWorldAnimation(rid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayPerformAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Action<int, bool>>(L, 6))
			{
				string animName = Lua.lua_tostring(L, 2);
				float waitTime = (float)LuaRef.lua_tonumber(L, 3);
				bool hideHud = LuaRef.lua_toboolean(L, 4);
				bool needAutoStop = LuaRef.lua_toboolean(L, 5);
				Action<int, bool> endCb = objectTranslator.GetDelegate<Action<int, bool>>(L, 6);
				int value = worldEntity.PlayPerformAnim(animName, waitTime, hideHud, needAutoStop, endCb);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string animName2 = Lua.lua_tostring(L, 2);
				float waitTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool hideHud2 = LuaRef.lua_toboolean(L, 4);
				bool needAutoStop2 = LuaRef.lua_toboolean(L, 5);
				int value2 = worldEntity.PlayPerformAnim(animName2, waitTime2, hideHud2, needAutoStop2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string animName3 = Lua.lua_tostring(L, 2);
				float waitTime3 = (float)LuaRef.lua_tonumber(L, 3);
				bool hideHud3 = LuaRef.lua_toboolean(L, 4);
				int value3 = worldEntity.PlayPerformAnim(animName3, waitTime3, hideHud3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string animName4 = Lua.lua_tostring(L, 2);
				float waitTime4 = (float)LuaRef.lua_tonumber(L, 3);
				int value4 = worldEntity.PlayPerformAnim(animName4, waitTime4);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string animName5 = Lua.lua_tostring(L, 2);
				int value5 = worldEntity.PlayPerformAnim(animName5);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldEntity.PlayPerformAnim!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventL2C(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EL2CType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			worldEntity.DispatchEventL2C(val, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshAOILevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAOILevel v);
			worldEntity.RefreshAOILevel(v);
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
			WorldEntity worldEntity = (WorldEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, worldEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BasicType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldEntity.BasicType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldEntity worldEntity = (WorldEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldEntity.worldData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_worldData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldEntity)objectTranslator.FastGetCSObj(L, 1)).worldData = (WorldEntityData)objectTranslator.GetObject(L, 2, typeof(WorldEntityData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
