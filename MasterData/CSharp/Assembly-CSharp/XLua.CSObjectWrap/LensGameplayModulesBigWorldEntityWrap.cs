using System;
using System.Collections;
using System.Threading;
using Azur.Gameplay.Core.Play;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Entity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 64, 34, 22);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetVisible", _m_SetVisible);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "WaitDelete", _m_WaitDelete);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnUpdateFrame", _m_OnUpdateFrame);
		Utils.RegisterFunc(L, -3, "BeforeUpdate", _m_BeforeUpdate);
		Utils.RegisterFunc(L, -3, "OnUpdateStateConditionsParallel", _m_OnUpdateStateConditionsParallel);
		Utils.RegisterFunc(L, -3, "ForceChangeStateParallelWithCanTransition", _m_ForceChangeStateParallelWithCanTransition);
		Utils.RegisterFunc(L, -3, "OnLateUpdate", _m_OnLateUpdate);
		Utils.RegisterFunc(L, -3, "LateUpdate_TransformLerp", _m_LateUpdate_TransformLerp);
		Utils.RegisterFunc(L, -3, "OnFixedUpdate", _m_OnFixedUpdate);
		Utils.RegisterFunc(L, -3, "OnLateFixedUpdate", _m_OnLateFixedUpdate);
		Utils.RegisterFunc(L, -3, "OnDying", _m_OnDying);
		Utils.RegisterFunc(L, -3, "ResetAttr", _m_ResetAttr);
		Utils.RegisterFunc(L, -3, "CreateFailRelease", _m_CreateFailRelease);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnDead", _m_OnDead);
		Utils.RegisterFunc(L, -3, "OnEvent", _m_OnEvent);
		Utils.RegisterFunc(L, -3, "Transmit", _m_Transmit);
		Utils.RegisterFunc(L, -3, "DispatchUIEvent", _m_DispatchUIEvent);
		Utils.RegisterFunc(L, -3, "DispatchEventL2C", _m_DispatchEventL2C);
		Utils.RegisterFunc(L, -3, "AddSystem", _m_AddSystem);
		Utils.RegisterFunc(L, -3, "MarkAllManualUpdateSystemsDirty", _m_MarkAllManualUpdateSystemsDirty);
		Utils.RegisterFunc(L, -3, "RemoveSystem", _m_RemoveSystem);
		Utils.RegisterFunc(L, -3, "ChangeToForceUpdateFrames", _m_ChangeToForceUpdateFrames);
		Utils.RegisterFunc(L, -3, "ChangeToNormalUpdateFrames", _m_ChangeToNormalUpdateFrames);
		Utils.RegisterFunc(L, -3, "SetFrameUpdatePriorityDistance", _m_SetFrameUpdatePriorityDistance);
		Utils.RegisterFunc(L, -3, "ResetFrameUpdatePriorityDistance", _m_ResetFrameUpdatePriorityDistance);
		Utils.RegisterFunc(L, -3, "Pause", _m_Pause);
		Utils.RegisterFunc(L, -3, "Resume", _m_Resume);
		Utils.RegisterFunc(L, -3, "Inject", _m_Inject);
		Utils.RegisterFunc(L, -3, "InjectClear", _m_InjectClear);
		Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "CoroutineStart", _m_CoroutineStart);
		Utils.RegisterFunc(L, -3, "StopCoroutine", _m_StopCoroutine);
		Utils.RegisterFunc(L, -3, "StopAllCoroutine", _m_StopAllCoroutine);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
		Utils.RegisterFunc(L, -3, "InvokeCancel", _m_InvokeCancel);
		Utils.RegisterFunc(L, -3, "InvokeCancelAll", _m_InvokeCancelAll);
		Utils.RegisterFunc(L, -3, "IsValid", _m_IsValid);
		Utils.RegisterFunc(L, -3, "IsWaitDelete", _m_IsWaitDelete);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "IsDataNull", _m_IsDataNull);
		Utils.RegisterFunc(L, -3, "StateNotifyCallBack", _m_StateNotifyCallBack);
		Utils.RegisterFunc(L, -3, "UpdateCameraFrustum", _m_UpdateCameraFrustum);
		Utils.RegisterFunc(L, -3, "Snapshot", _m_Snapshot);
		Utils.RegisterFunc(L, -3, "RollBack", _m_RollBack);
		Utils.RegisterFunc(L, -3, "SnapshotAnimatorData", _m_SnapshotAnimatorData);
		Utils.RegisterFunc(L, -3, "RollBackAnimatorData", _m_RollBackAnimatorData);
		Utils.RegisterFunc(L, -3, "BeginUpdateSample", _m_BeginUpdateSample);
		Utils.RegisterFunc(L, -3, "EndUpdateSample", _m_EndUpdateSample);
		Utils.RegisterFunc(L, -3, "BeginAnimatorUpdateSample", _m_BeginAnimatorUpdateSample);
		Utils.RegisterFunc(L, -3, "EndAnimatorUpdateSample", _m_EndAnimatorUpdateSample);
		Utils.RegisterFunc(L, -3, "BeginStateUpdateSample", _m_BeginStateUpdateSample);
		Utils.RegisterFunc(L, -3, "EndStateUpdateSample", _m_EndStateUpdateSample);
		Utils.RegisterFunc(L, -3, "BeginSystemUpdateSample", _m_BeginSystemUpdateSample);
		Utils.RegisterFunc(L, -3, "EndSystemUpdateSample", _m_EndSystemUpdateSample);
		Utils.RegisterFunc(L, -3, "BeginSystemLateUpdateSample", _m_BeginSystemLateUpdateSample);
		Utils.RegisterFunc(L, -3, "EndSystemLateUpdateSample", _m_EndSystemLateUpdateSample);
		Utils.RegisterFunc(L, -3, "BeginSystemUniTaskUpdateSample", _m_BeginSystemUniTaskUpdateSample);
		Utils.RegisterFunc(L, -3, "EndSystemUniTaskUpdateSample", _m_EndSystemUniTaskUpdateSample);
		Utils.RegisterFunc(L, -2, "frameUpdatePriorityDistance", _g_get_frameUpdatePriorityDistance);
		Utils.RegisterFunc(L, -2, "defaultUpdatePriorityDistance", _g_get_defaultUpdatePriorityDistance);
		Utils.RegisterFunc(L, -2, "transform", _g_get_transform);
		Utils.RegisterFunc(L, -2, "BindHandle", _g_get_BindHandle);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "AOIDist3D", _g_get_AOIDist3D);
		Utils.RegisterFunc(L, -2, "AOIDist2D", _g_get_AOIDist2D);
		Utils.RegisterFunc(L, -2, "AOICamDist3D", _g_get_AOICamDist3D);
		Utils.RegisterFunc(L, -2, "AOICamDist2D", _g_get_AOICamDist2D);
		Utils.RegisterFunc(L, -2, "AOIEffectDist2D", _g_get_AOIEffectDist2D);
		Utils.RegisterFunc(L, -2, "FrameUpdatePriority", _g_get_FrameUpdatePriority);
		Utils.RegisterFunc(L, -2, "forceFrameUpdatePriority", _g_get_forceFrameUpdatePriority);
		Utils.RegisterFunc(L, -2, "frameUpdatePriorityModifyMode", _g_get_frameUpdatePriorityModifyMode);
		Utils.RegisterFunc(L, -2, "forceModUpdatePriority", _g_get_forceModUpdatePriority);
		Utils.RegisterFunc(L, -2, "modUpdatePriority", _g_get_modUpdatePriority);
		Utils.RegisterFunc(L, -2, "state", _g_get_state);
		Utils.RegisterFunc(L, -2, "timeScale", _g_get_timeScale);
		Utils.RegisterFunc(L, -2, "deltaTime", _g_get_deltaTime);
		Utils.RegisterFunc(L, -2, "deltaTimeFrame", _g_get_deltaTimeFrame);
		Utils.RegisterFunc(L, -2, "flashTimeFrame", _g_get_flashTimeFrame);
		Utils.RegisterFunc(L, -2, "hasBeforeUpdates", _g_get_hasBeforeUpdates);
		Utils.RegisterFunc(L, -2, "ManualUpdateHost", _g_get_ManualUpdateHost);
		Utils.RegisterFunc(L, -2, "enable", _g_get_enable);
		Utils.RegisterFunc(L, -2, "isEnableUpdateFrame", _g_get_isEnableUpdateFrame);
		Utils.RegisterFunc(L, -2, "isEnableUpdate", _g_get_isEnableUpdate);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "DebugName", _g_get_DebugName);
		Utils.RegisterFunc(L, -2, "StartRollBack", _g_get_StartRollBack);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -2, "originForceFrameUpdatePriority", _g_get_originForceFrameUpdatePriority);
		Utils.RegisterFunc(L, -2, "onFrameUpdatePriorityChange", _g_get_onFrameUpdatePriorityChange);
		Utils.RegisterFunc(L, -2, "onModUpdatePriorityChange", _g_get_onModUpdatePriorityChange);
		Utils.RegisterFunc(L, -1, "AOIDist3D", _s_set_AOIDist3D);
		Utils.RegisterFunc(L, -1, "AOIDist2D", _s_set_AOIDist2D);
		Utils.RegisterFunc(L, -1, "AOICamDist3D", _s_set_AOICamDist3D);
		Utils.RegisterFunc(L, -1, "AOICamDist2D", _s_set_AOICamDist2D);
		Utils.RegisterFunc(L, -1, "AOIEffectDist2D", _s_set_AOIEffectDist2D);
		Utils.RegisterFunc(L, -1, "FrameUpdatePriority", _s_set_FrameUpdatePriority);
		Utils.RegisterFunc(L, -1, "forceFrameUpdatePriority", _s_set_forceFrameUpdatePriority);
		Utils.RegisterFunc(L, -1, "frameUpdatePriorityModifyMode", _s_set_frameUpdatePriorityModifyMode);
		Utils.RegisterFunc(L, -1, "forceModUpdatePriority", _s_set_forceModUpdatePriority);
		Utils.RegisterFunc(L, -1, "modUpdatePriority", _s_set_modUpdatePriority);
		Utils.RegisterFunc(L, -1, "state", _s_set_state);
		Utils.RegisterFunc(L, -1, "enable", _s_set_enable);
		Utils.RegisterFunc(L, -1, "isEnableUpdateFrame", _s_set_isEnableUpdateFrame);
		Utils.RegisterFunc(L, -1, "isEnableUpdate", _s_set_isEnableUpdate);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "StartRollBack", _s_set_StartRollBack);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.RegisterFunc(L, -1, "originForceFrameUpdatePriority", _s_set_originForceFrameUpdatePriority);
		Utils.RegisterFunc(L, -1, "onFrameUpdatePriorityChange", _s_set_onFrameUpdatePriorityChange);
		Utils.RegisterFunc(L, -1, "onModUpdatePriorityChange", _s_set_onModUpdatePriorityChange);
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
				Entity o = new Entity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Entity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				entity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				entity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Entity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = entity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = entity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Entity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVisible(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool visible = LuaRef.lua_toboolean(L, 2);
			entity.SetVisible(visible);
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WaitDelete(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WaitDelete();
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdateFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			EntityManager.FrameUpdateData frameUpdateData = (EntityManager.FrameUpdateData)objectTranslator.GetObject(L, 2, typeof(EntityManager.FrameUpdateData));
			entity.OnUpdateFrame(frameUpdateData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeforeUpdate(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BeforeUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdateStateConditionsParallel(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdateStateConditionsParallel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceChangeStateParallelWithCanTransition(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceChangeStateParallelWithCanTransition();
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate_TransformLerp(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate_TransformLerp();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnFixedUpdate(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnFixedUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateFixedUpdate(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateFixedUpdate();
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDying();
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
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool refreshSkillData = LuaRef.lua_toboolean(L, 2);
			entity.ResetAttr(refreshSkillData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateFailRelease(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateFailRelease();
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDead();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEventType v);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			entity.OnEvent(v, args);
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
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 3, typeof(ITransmitArgs));
			entity.Transmit(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchUIEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIEventType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			entity.DispatchUIEvent(val, args);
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
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EL2CType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			entity.DispatchEventL2C(val, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSystem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<ISystem>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				ISystem system = (ISystem)objectTranslator.GetObject(L, 2, typeof(ISystem));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				bool execute = LuaRef.lua_toboolean(L, 4);
				UniTask uniTask = entity.AddSystem(system, v, execute);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<ISystem>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				ISystem system2 = (ISystem)objectTranslator.GetObject(L, 2, typeof(ISystem));
				objectTranslator.Get(L, 3, out CancellationToken? v2);
				UniTask uniTask2 = entity.AddSystem(system2, v2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<ISystem>(L, 2))
			{
				ISystem system3 = (ISystem)objectTranslator.GetObject(L, 2, typeof(ISystem));
				UniTask uniTask3 = entity.AddSystem(system3);
				objectTranslator.Push(L, uniTask3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Entity.AddSystem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkAllManualUpdateSystemsDirty(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarkAllManualUpdateSystemsDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSystem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			ISystem system = (ISystem)objectTranslator.GetObject(L, 2, typeof(ISystem));
			entity.RemoveSystem(system);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeToForceUpdateFrames(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeToForceUpdateFrames();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeToNormalUpdateFrames(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeToNormalUpdateFrames();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFrameUpdatePriorityDistance(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float frameUpdatePriorityDistance = (float)LuaRef.lua_tonumber(L, 2);
			entity.SetFrameUpdatePriorityDistance(frameUpdatePriorityDistance);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetFrameUpdatePriorityDistance(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetFrameUpdatePriorityDistance();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Pause(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Pause();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Resume(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Resume();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Inject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			entity.Inject(element);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InjectClear(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InjectClear();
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			entity.Execute(element);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int hash = LuaRef.xlua_tointeger(L, 2);
				int layer = LuaRef.xlua_tointeger(L, 3);
				entity.PlayAnimation(hash, layer);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int hash2 = LuaRef.xlua_tointeger(L, 2);
				entity.PlayAnimation(hash2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				int layer2 = LuaRef.xlua_tointeger(L, 3);
				entity.PlayAnimation(name, layer2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				entity.PlayAnimation(name2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Entity.PlayAnimation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CoroutineStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			IEnumerator enumer = (IEnumerator)objectTranslator.GetObject(L, 2, typeof(IEnumerator));
			entity.CoroutineStart(enumer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopCoroutine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			IEnumerator enumer = (IEnumerator)objectTranslator.GetObject(L, 2, typeof(IEnumerator));
			entity.StopCoroutine(enumer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAllCoroutine(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAllCoroutine();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			OnTimer callback = objectTranslator.GetDelegate<OnTimer>(L, 2);
			float delay = (float)LuaRef.lua_tonumber(L, 3);
			int value = entity.Invoke(callback, delay);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeCancel(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			entity.InvokeCancel(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeCancelAll(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InvokeCancelAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsValid(IntPtr L)
	{
		try
		{
			bool value = ((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsValid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWaitDelete(IntPtr L)
	{
		try
		{
			bool value = ((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWaitDelete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsDataNull(IntPtr L)
	{
		try
		{
			bool value = ((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsDataNull();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StateNotifyCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			int layer = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out StateNotifyType val);
			string name = Lua.lua_tostring(L, 4);
			entity.StateNotifyCallBack(layer, val, name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCameraFrustum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			Camera camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			entity.UpdateCameraFrustum(camera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Snapshot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleDebugEntityData o = ((Entity)objectTranslator.FastGetCSObj(L, 1)).Snapshot();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RollBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			BattleDebugEntityData battleDebugEntityData = (BattleDebugEntityData)objectTranslator.GetObject(L, 2, typeof(BattleDebugEntityData));
			entity.RollBack(battleDebugEntityData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SnapshotAnimatorData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			BattleDebugEntityData battleDebugEntityData = (BattleDebugEntityData)objectTranslator.GetObject(L, 2, typeof(BattleDebugEntityData));
			Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			entity.SnapshotAnimatorData(battleDebugEntityData, transform);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RollBackAnimatorData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			BattleDebugEntityData rollbackEntityData = (BattleDebugEntityData)objectTranslator.GetObject(L, 2, typeof(BattleDebugEntityData));
			Transform transform = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			entity.RollBackAnimatorData(rollbackEntityData, transform);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginAnimatorUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndAnimatorUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginStateUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndStateUpdateSample(IntPtr L)
	{
		try
		{
			_ = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginSystemUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndSystemUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginSystemLateUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndSystemLateUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginSystemUniTaskUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndSystemUniTaskUpdateSample(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (Entity)objectTranslator.FastGetCSObj(L, 1);
			_ = (IUpdate)objectTranslator.GetObject(L, 2, typeof(IUpdate));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameUpdatePriorityDistance(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.frameUpdatePriorityDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultUpdatePriorityDistance(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.defaultUpdatePriorityDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.transform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BindHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.BindHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_className(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, entity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIDist3D(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.AOIDist3D);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIDist2D(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.AOIDist2D);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOICamDist3D(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.AOICamDist3D);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOICamDist2D(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.AOICamDist2D);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AOIEffectDist2D(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.AOIEffectDist2D);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.FrameUpdatePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceFrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.forceFrameUpdatePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameUpdatePriorityModifyMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.frameUpdatePriorityModifyMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceModUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.forceModUpdatePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_modUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.modUpdatePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.state);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeScale(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.timeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaTime(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.deltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaTimeFrame(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.deltaTimeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flashTimeFrame(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, entity.flashTimeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasBeforeUpdates(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, entity.hasBeforeUpdates);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ManualUpdateHost(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.ManualUpdateHost);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enable(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, entity.enable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isEnableUpdateFrame(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, entity.isEnableUpdateFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isEnableUpdate(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, entity.isEnableUpdate);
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
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, entity.objIndex);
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
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, entity.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DebugName(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, entity.DebugName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StartRollBack(IntPtr L)
	{
		try
		{
			Entity entity = (Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, entity.StartRollBack);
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
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.data);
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
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_originForceFrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.originForceFrameUpdatePriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onFrameUpdatePriorityChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.onFrameUpdatePriorityChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onModUpdatePriorityChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entity.onModUpdatePriorityChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIDist3D(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOIDist3D = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIDist2D(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOIDist2D = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOICamDist3D(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOICamDist3D = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOICamDist2D(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOICamDist2D = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AOIEffectDist2D(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AOIEffectDist2D = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriority v);
			entity.FrameUpdatePriority = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forceFrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriority v);
			entity.forceFrameUpdatePriority = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_frameUpdatePriorityModifyMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriorityModifyMode v);
			entity.frameUpdatePriorityModifyMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forceModUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EModUpdatePriority v);
			entity.forceModUpdatePriority = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_modUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EModUpdatePriority v);
			entity.modUpdatePriority = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Entity)objectTranslator.FastGetCSObj(L, 1)).state = (Fsm)objectTranslator.GetObject(L, 2, typeof(Fsm));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enable(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enable = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isEnableUpdateFrame(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isEnableUpdateFrame = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isEnableUpdate(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isEnableUpdate = LuaRef.lua_toboolean(L, 2);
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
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
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_StartRollBack(IntPtr L)
	{
		try
		{
			((Entity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartRollBack = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Entity)objectTranslator.FastGetCSObj(L, 1)).data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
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
			((Entity)objectTranslator.FastGetCSObj(L, 1)).handler = (BaseHandler)objectTranslator.GetObject(L, 2, typeof(BaseHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_originForceFrameUpdatePriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Entity entity = (Entity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriority v);
			entity.originForceFrameUpdatePriority = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onFrameUpdatePriorityChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Entity)objectTranslator.FastGetCSObj(L, 1)).onFrameUpdatePriorityChange = objectTranslator.GetDelegate<Entity.DGEntityPriority>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onModUpdatePriorityChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Entity)objectTranslator.FastGetCSObj(L, 1)).onModUpdatePriorityChange = objectTranslator.GetDelegate<Entity.DGModUpdatePriority>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
