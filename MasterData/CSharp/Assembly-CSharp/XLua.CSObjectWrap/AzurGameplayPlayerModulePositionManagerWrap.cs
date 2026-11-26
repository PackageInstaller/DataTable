using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePositionManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PositionManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 18, 0, 0);
		Utils.RegisterFunc(L, -3, "OnEntityCreateSeed", _m_OnEntityCreateSeed);
		Utils.RegisterFunc(L, -3, "OnEntityReady", _m_OnEntityReady);
		Utils.RegisterFunc(L, -3, "RemoveEntitySeed", _m_RemoveEntitySeed);
		Utils.RegisterFunc(L, -3, "CleanupTrackedEntity", _m_CleanupTrackedEntity);
		Utils.RegisterFunc(L, -3, "Set", _m_Set);
		Utils.RegisterFunc(L, -3, "Invalidate", _m_Invalidate);
		Utils.RegisterFunc(L, -3, "TryGet", _m_TryGet);
		Utils.RegisterFunc(L, -3, "TryGetLiveControlling", _m_TryGetLiveControlling);
		Utils.RegisterFunc(L, -3, "TryGetBirthPosition", _m_TryGetBirthPosition);
		Utils.RegisterFunc(L, -3, "ClearLedger", _m_ClearLedger);
		Utils.RegisterFunc(L, -3, "BindMyPlayerUnit", _m_BindMyPlayerUnit);
		Utils.RegisterFunc(L, -3, "UnbindMyPlayerUnit", _m_UnbindMyPlayerUnit);
		Utils.RegisterFunc(L, -3, "GetTransferBindPoint", _m_GetTransferBindPoint);
		Utils.RegisterFunc(L, -3, "SetTransferPoint", _m_SetTransferPoint);
		Utils.RegisterFunc(L, -3, "ClearTransferPoint", _m_ClearTransferPoint);
		Utils.RegisterFunc(L, -3, "ClientTransferStartFlow", _m_ClientTransferStartFlow);
		Utils.RegisterFunc(L, -3, "SyncPlayerState", _m_SyncPlayerState);
		Utils.RegisterFunc(L, -3, "SyncMyPlayerMoveOnEnterScene", _m_SyncMyPlayerMoveOnEnterScene);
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
				PositionManager o = new PositionManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PositionManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEntityCreateSeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			objectTranslator.Get(L, 4, out Quaternion val2);
			positionManager.OnEntityCreateSeed(entityId, val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEntityReady(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EPosLedgerSource>(L, 3))
			{
				int entityId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EPosLedgerSource v);
				positionManager.OnEntityReady(entityId, v, null);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PositionManager.OnEntityReady!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEntitySeed(IntPtr L)
	{
		try
		{
			PositionManager positionManager = (PositionManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			positionManager.RemoveEntitySeed(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CleanupTrackedEntity(IntPtr L)
	{
		try
		{
			PositionManager positionManager = (PositionManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			positionManager.CleanupTrackedEntity(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Set(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EPosLedgerSource>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				objectTranslator.Get(L, 2, out EPosLedgerSource v);
				objectTranslator.Get(L, 3, out Vector3 val);
				positionManager.Set(v, val);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EPosLedgerSource>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4))
			{
				objectTranslator.Get(L, 2, out EPosLedgerSource v2);
				objectTranslator.Get(L, 3, out Vector3 val2);
				objectTranslator.Get(L, 4, out Quaternion val3);
				positionManager.Set(v2, val2, val3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PositionManager.Set!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invalidate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPosLedgerSource v);
			positionManager.Invalidate(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPosLedgerSource v);
			bool value = positionManager.TryGet(v, out var snapshot);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, snapshot);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetLiveControlling(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 1)
			{
				bool value = positionManager.TryGetLiveControlling(out var position);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushUnityEngineVector3(L, position);
				return 2;
			}
			if (num == 1)
			{
				bool value2 = positionManager.TryGetLiveControlling(out var position2, out var rotation);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushUnityEngineVector3(L, position2);
				objectTranslator.PushUnityEngineQuaternion(L, rotation);
				return 3;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PositionManager.TryGetLiveControlling!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetBirthPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((PositionManager)objectTranslator.FastGetCSObj(L, 1)).TryGetBirthPosition(out var position, out var rotation);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, position);
			objectTranslator.PushUnityEngineQuaternion(L, rotation);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearLedger(IntPtr L)
	{
		try
		{
			((PositionManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearLedger();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindMyPlayerUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			MyPlayerUnit unit = (MyPlayerUnit)objectTranslator.GetObject(L, 2, typeof(MyPlayerUnit));
			positionManager.BindMyPlayerUnit(unit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnbindMyPlayerUnit(IntPtr L)
	{
		try
		{
			((PositionManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnbindMyPlayerUnit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTransferBindPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform transferBindPoint = ((PositionManager)objectTranslator.FastGetCSObj(L, 1)).GetTransferBindPoint();
			objectTranslator.Push(L, transferBindPoint);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTransferPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			positionManager.SetTransferPoint(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearTransferPoint(IntPtr L)
	{
		try
		{
			((PositionManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearTransferPoint();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClientTransferStartFlow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Vector3 val2);
				Action callBack = objectTranslator.GetDelegate<Action>(L, 4);
				positionManager.ClientTransferStartFlow(val, val2, callBack);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				objectTranslator.Get(L, 3, out Vector3 val4);
				positionManager.ClientTransferStartFlow(val3, val4);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<ETranslateLoadingType>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val5);
				objectTranslator.Get(L, 3, out Vector3 val6);
				objectTranslator.Get(L, 4, out ETranslateLoadingType val7);
				Action callBack2 = objectTranslator.GetDelegate<Action>(L, 5);
				positionManager.ClientTransferStartFlow(val5, val6, val7, callBack2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<ETranslateLoadingType>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val8);
				objectTranslator.Get(L, 3, out Vector3 val9);
				objectTranslator.Get(L, 4, out ETranslateLoadingType val10);
				positionManager.ClientTransferStartFlow(val8, val9, val10);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PositionManager.ClientTransferStartFlow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			WorldMapNotify notifydata = (WorldMapNotify)objectTranslator.GetObject(L, 2, typeof(WorldMapNotify));
			positionManager.SyncPlayerState(notifydata);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMyPlayerMoveOnEnterScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PositionManager positionManager = (PositionManager)objectTranslator.FastGetCSObj(L, 1);
			WorldMapNotify notifyData = (WorldMapNotify)objectTranslator.GetObject(L, 2, typeof(WorldMapNotify));
			positionManager.SyncMyPlayerMoveOnEnterScene(notifyData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
