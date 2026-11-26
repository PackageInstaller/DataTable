using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTaskUILogicModuleWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TaskUILogicModule);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 33, 0, 0);
		Utils.RegisterFunc(L, -3, "OnCreate", _m_OnCreate);
		Utils.RegisterFunc(L, -3, "OnInit", _m_OnInit);
		Utils.RegisterFunc(L, -3, "OnDispose", _m_OnDispose);
		Utils.RegisterFunc(L, -3, "IsTaskInLimitStep", _m_IsTaskInLimitStep);
		Utils.RegisterFunc(L, -3, "GetCurTaskIdsByTabType", _m_GetCurTaskIdsByTabType);
		Utils.RegisterFunc(L, -3, "GetTaskNodeTargetText", _m_GetTaskNodeTargetText);
		Utils.RegisterFunc(L, -3, "CheckIsDisableInteractTransfer", _m_CheckIsDisableInteractTransfer);
		Utils.RegisterFunc(L, -3, "CheckIsDisableMapTransfer", _m_CheckIsDisableMapTransfer);
		Utils.RegisterFunc(L, -3, "CheckIsDisableSystem", _m_CheckIsDisableSystem);
		Utils.RegisterFunc(L, -3, "UnregisterCallBack", _m_UnregisterCallBack);
		Utils.RegisterFunc(L, -3, "RegisterParamCallBack", _m_RegisterParamCallBack);
		Utils.RegisterFunc(L, -3, "UnregisterParamCallBack", _m_UnregisterParamCallBack);
		Utils.RegisterFunc(L, -3, "OpenTaskPhotoPage", _m_OpenTaskPhotoPage);
		Utils.RegisterFunc(L, -3, "RemovePhotographFinish", _m_RemovePhotographFinish);
		Utils.RegisterFunc(L, -3, "TransmitSceneEnd", _m_TransmitSceneEnd);
		Utils.RegisterFunc(L, -3, "SetIsNewTaskRunnning", _m_SetIsNewTaskRunnning);
		Utils.RegisterFunc(L, -3, "GetIsNewTaskRunnning", _m_GetIsNewTaskRunnning);
		Utils.RegisterFunc(L, -3, "SetModuleAnimBlock", _m_SetModuleAnimBlock);
		Utils.RegisterFunc(L, -3, "GetModuleAnimBlock", _m_GetModuleAnimBlock);
		Utils.RegisterFunc(L, -3, "GetTaskPropDic", _m_GetTaskPropDic);
		Utils.RegisterFunc(L, -3, "GetTaskPropNum", _m_GetTaskPropNum);
		Utils.RegisterFunc(L, -3, "OnEventTaskAllExecuteOver", _m_OnEventTaskAllExecuteOver);
		Utils.RegisterFunc(L, -3, "SetCurrentSelectedTaskId", _m_SetCurrentSelectedTaskId);
		Utils.RegisterFunc(L, -3, "GetCurrentSelectedTraceTaskId", _m_GetCurrentSelectedTraceTaskId);
		Utils.RegisterFunc(L, -3, "StopAllAnimationProcess", _m_StopAllAnimationProcess);
		Utils.RegisterFunc(L, -3, "RequestPlayMainTraceTaskAnim", _m_RequestPlayMainTraceTaskAnim);
		Utils.RegisterFunc(L, -3, "RequestPlayNonMainTraceTaskAnim", _m_RequestPlayNonMainTraceTaskAnim);
		Utils.RegisterFunc(L, -3, "IsMainTraceTaskIsRunningEnd", _m_IsMainTraceTaskIsRunningEnd);
		Utils.RegisterFunc(L, -3, "IsNonMainTraceTaskIsRunningEnd", _m_IsNonMainTraceTaskIsRunningEnd);
		Utils.RegisterFunc(L, -3, "RefreshModuleTask", _m_RefreshModuleTask);
		Utils.RegisterFunc(L, -3, "GetNextTaskId", _m_GetNextTaskId);
		Utils.RegisterFunc(L, -3, "RefreshModuleTaskState", _m_RefreshModuleTaskState);
		Utils.RegisterFunc(L, -3, "TaskShowChangeResult", _m_TaskShowChangeResult);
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
				TaskUILogicModule o = new TaskUILogicModule();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskUILogicModule constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCreate(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCreate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInit(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDispose(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskInLimitStep(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskUILogicModule.IsTaskInLimitStep(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurTaskIdsByTabType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			int tabType = LuaRef.xlua_tointeger(L, 2);
			List<int> curTaskIdsByTabType = taskUILogicModule.GetCurTaskIdsByTabType(tabType);
			objectTranslator.Push(L, curTaskIdsByTabType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskNodeTargetText(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TaskInfoData v);
			bool showProgress = LuaRef.lua_toboolean(L, 3);
			string taskNodeTargetText = taskUILogicModule.GetTaskNodeTargetText(v, showProgress);
			Lua.lua_pushstring(L, taskNodeTargetText);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsDisableInteractTransfer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			WorldEntity csEntity = (WorldEntity)objectTranslator.GetObject(L, 2, typeof(WorldEntity));
			bool value = taskUILogicModule.CheckIsDisableInteractTransfer(csEntity);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsDisableMapTransfer(IntPtr L)
	{
		try
		{
			bool value = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsDisableMapTransfer();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsDisableSystem(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int systemId = LuaRef.xlua_tointeger(L, 2);
				bool noTip = LuaRef.lua_toboolean(L, 3);
				bool value = taskUILogicModule.CheckIsDisableSystem(systemId, noTip);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int systemId2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = taskUILogicModule.CheckIsDisableSystem(systemId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskUILogicModule.CheckIsDisableSystem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterCallBack(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long registerId = LuaRef.lua_toint64(L, 2);
			taskUILogicModule.UnregisterCallBack(registerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterParamCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			long registerId = LuaRef.lua_toint64(L, 2);
			Action<string> callBack = objectTranslator.GetDelegate<Action<string>>(L, 3);
			taskUILogicModule.RegisterParamCallBack(registerId, callBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterParamCallBack(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long registerId = LuaRef.lua_toint64(L, 2);
			taskUILogicModule.UnregisterParamCallBack(registerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenTaskPhotoPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			TaskCondPhotoSceneData insetData = (TaskCondPhotoSceneData)objectTranslator.GetObject(L, 2, typeof(TaskCondPhotoSceneData));
			objectTranslator.Get(L, 3, out Vector3 val);
			objectTranslator.Get(L, 4, out Vector3 val2);
			int targetEntity = LuaRef.xlua_tointeger(L, 5);
			Action<bool> callBack = objectTranslator.GetDelegate<Action<bool>>(L, 6);
			taskUILogicModule.OpenTaskPhotoPage(insetData, val, val2, targetEntity, callBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePhotographFinish(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemovePhotographFinish();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TransmitSceneEnd(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			taskUILogicModule.TransmitSceneEnd(sceneId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsNewTaskRunnning(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isNewTaskRunnning = LuaRef.lua_toboolean(L, 2);
			taskUILogicModule.SetIsNewTaskRunnning(isNewTaskRunnning);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsNewTaskRunnning(IntPtr L)
	{
		try
		{
			bool isNewTaskRunnning = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsNewTaskRunnning();
			LuaRef.lua_pushboolean(L, isNewTaskRunnning);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetModuleAnimBlock(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool moduleAnimBlock = LuaRef.lua_toboolean(L, 2);
			taskUILogicModule.SetModuleAnimBlock(moduleAnimBlock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModuleAnimBlock(IntPtr L)
	{
		try
		{
			bool moduleAnimBlock = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetModuleAnimBlock();
			LuaRef.lua_pushboolean(L, moduleAnimBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskPropDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, TaskItem> taskPropDic = ((TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1)).GetTaskPropDic();
			objectTranslator.Push(L, taskPropDic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskPropNum(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int propId = LuaRef.xlua_tointeger(L, 2);
			int taskPropNum = taskUILogicModule.GetTaskPropNum(propId);
			LuaRef.xlua_pushinteger(L, taskPropNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventTaskAllExecuteOver(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETaskEvent v);
			VarList deleteList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			taskUILogicModule.OnEventTaskAllExecuteOver(v, deleteList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentSelectedTaskId(IntPtr L)
	{
		try
		{
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int currentSelectedTaskId = LuaRef.xlua_tointeger(L, 2);
			taskUILogicModule.SetCurrentSelectedTaskId(currentSelectedTaskId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentSelectedTraceTaskId(IntPtr L)
	{
		try
		{
			int currentSelectedTraceTaskId = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentSelectedTraceTaskId();
			LuaRef.xlua_pushinteger(L, currentSelectedTraceTaskId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAllAnimationProcess(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopAllAnimationProcess();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestPlayMainTraceTaskAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			int taskAnimType = LuaRef.xlua_tointeger(L, 2);
			int taskAnimState = LuaRef.xlua_tointeger(L, 3);
			int taskId = LuaRef.xlua_tointeger(L, 4);
			int nodeIds = LuaRef.xlua_tointeger(L, 5);
			Dictionary<int, TaskTargetChangeType> index2TaskDetailState = (Dictionary<int, TaskTargetChangeType>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, TaskTargetChangeType>));
			ITaskAnimationHandler cellTask = (ITaskAnimationHandler)objectTranslator.GetObject(L, 7, typeof(ITaskAnimationHandler));
			taskUILogicModule.RequestPlayMainTraceTaskAnim(taskAnimType, taskAnimState, 1, taskId, nodeIds, index2TaskDetailState, cellTask);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestPlayNonMainTraceTaskAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUILogicModule = (TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1);
			int taskAnimType = LuaRef.xlua_tointeger(L, 2);
			int taskAnimState = LuaRef.xlua_tointeger(L, 3);
			int taskId = LuaRef.xlua_tointeger(L, 4);
			int nodeIds = LuaRef.xlua_tointeger(L, 5);
			Dictionary<int, TaskTargetChangeType> index2TaskDetailState = (Dictionary<int, TaskTargetChangeType>)objectTranslator.GetObject(L, 6, typeof(Dictionary<int, TaskTargetChangeType>));
			ITaskAnimationHandler cellTask = (ITaskAnimationHandler)objectTranslator.GetObject(L, 7, typeof(ITaskAnimationHandler));
			taskUILogicModule.RequestPlayNonMainTraceTaskAnim(taskAnimType, taskAnimState, 1, taskId, nodeIds, index2TaskDetailState, cellTask);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMainTraceTaskIsRunningEnd(IntPtr L)
	{
		try
		{
			bool value = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMainTraceTaskIsRunningEnd();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMainTraceTaskIsRunningEnd(IntPtr L)
	{
		try
		{
			bool value = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNonMainTraceTaskIsRunningEnd();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshModuleTask(IntPtr L)
	{
		try
		{
			bool value = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshModuleTask();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextTaskId(IntPtr L)
	{
		try
		{
			int nextTaskId = ((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNextTaskId();
			LuaRef.xlua_pushinteger(L, nextTaskId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshModuleTaskState(IntPtr L)
	{
		try
		{
			((TaskUILogicModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshModuleTaskState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TaskShowChangeResult(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TraceTaskModuleChangeData> o = ((TaskUILogicModule)objectTranslator.FastGetCSObj(L, 1)).TaskShowChangeResult();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
