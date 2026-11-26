using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTaskManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TaskManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 106, 2, 2);
		Utils.RegisterFunc(L, -3, "SetTaskSpecialId", _m_SetTaskSpecialId);
		Utils.RegisterFunc(L, -3, "RemoveTaskSpecialId", _m_RemoveTaskSpecialId);
		Utils.RegisterFunc(L, -3, "SetTaskCancelled", _m_SetTaskCancelled);
		Utils.RegisterFunc(L, -3, "GetTaskUIModule", _m_GetTaskUIModule);
		Utils.RegisterFunc(L, -3, "OnCutWorldComplete", _m_OnCutWorldComplete);
		Utils.RegisterFunc(L, -3, "ForceReconnectTaskCheck", _m_ForceReconnectTaskCheck);
		Utils.RegisterFunc(L, -3, "PlayStoryToStack", _m_PlayStoryToStack);
		Utils.RegisterFunc(L, -3, "IsWaitPlayStory", _m_IsWaitPlayStory);
		Utils.RegisterFunc(L, -3, "GetCurTaskIdsByType", _m_GetCurTaskIdsByType);
		Utils.RegisterFunc(L, -3, "GetShowTraceTaskList", _m_GetShowTraceTaskList);
		Utils.RegisterFunc(L, -3, "GetTraceTaskList", _m_GetTraceTaskList);
		Utils.RegisterFunc(L, -3, "HasAnyEntrustTrainRedPoint", _m_HasAnyEntrustTrainRedPoint);
		Utils.RegisterFunc(L, -3, "StohasticTaskInit", _m_StohasticTaskInit);
		Utils.RegisterFunc(L, -3, "StohasticTaskDispose", _m_StohasticTaskDispose);
		Utils.RegisterFunc(L, -3, "GMRefreshRandomTask", _m_GMRefreshRandomTask);
		Utils.RegisterFunc(L, -3, "TriggerGuide", _m_TriggerGuide);
		Utils.RegisterFunc(L, -3, "GetNowTransTaskId", _m_GetNowTransTaskId);
		Utils.RegisterFunc(L, -3, "GetNowTransTaskIdList", _m_GetNowTransTaskIdList);
		Utils.RegisterFunc(L, -3, "GetIsTraceTask", _m_GetIsTraceTask);
		Utils.RegisterFunc(L, -3, "GetTaskExecuteNodeIdList", _m_GetTaskExecuteNodeIdList);
		Utils.RegisterFunc(L, -3, "GetTaskFinishNodeIdList", _m_GetTaskFinishNodeIdList);
		Utils.RegisterFunc(L, -3, "GetTaskAllShowNodeIdList", _m_GetTaskAllShowNodeIdList);
		Utils.RegisterFunc(L, -3, "GetTaskExecuteTaskId", _m_GetTaskExecuteTaskId);
		Utils.RegisterFunc(L, -3, "GetFinishTask", _m_GetFinishTask);
		Utils.RegisterFunc(L, -3, "GetNodeParamId", _m_GetNodeParamId);
		Utils.RegisterFunc(L, -3, "GetNodeInfoParam", _m_GetNodeInfoParam);
		Utils.RegisterFunc(L, -3, "TryGetNodeInfoParam", _m_TryGetNodeInfoParam);
		Utils.RegisterFunc(L, -3, "GetTaskTextId", _m_GetTaskTextId);
		Utils.RegisterFunc(L, -3, "CheckNodeIsShow", _m_CheckNodeIsShow);
		Utils.RegisterFunc(L, -3, "CheckTaskNodeIsExecuting", _m_CheckTaskNodeIsExecuting);
		Utils.RegisterFunc(L, -3, "CheckTaskNodeIsFinished", _m_CheckTaskNodeIsFinished);
		Utils.RegisterFunc(L, -3, "CheckTaskIsNew", _m_CheckTaskIsNew);
		Utils.RegisterFunc(L, -3, "SetTaskIsNew", _m_SetTaskIsNew);
		Utils.RegisterFunc(L, -3, "GetNodeType", _m_GetNodeType);
		Utils.RegisterFunc(L, -3, "GetTaskNodeCommonData", _m_GetTaskNodeCommonData);
		Utils.RegisterFunc(L, -3, "GetTaskNodeCommonDatas", _m_GetTaskNodeCommonDatas);
		Utils.RegisterFunc(L, -3, "GetSpecialIdList", _m_GetSpecialIdList);
		Utils.RegisterFunc(L, -3, "GetStartNpcIdList", _m_GetStartNpcIdList);
		Utils.RegisterFunc(L, -3, "GetTaskItems", _m_GetTaskItems);
		Utils.RegisterFunc(L, -3, "GetTraceTaskId", _m_GetTraceTaskId);
		Utils.RegisterFunc(L, -3, "IsFinishTask", _m_IsFinishTask);
		Utils.RegisterFunc(L, -3, "HasExecuteTaskById", _m_HasExecuteTaskById);
		Utils.RegisterFunc(L, -3, "CheckTaskKiboTransfer", _m_CheckTaskKiboTransfer);
		Utils.RegisterFunc(L, -3, "HandleHasSpecialNpc", _m_HandleHasSpecialNpc);
		Utils.RegisterFunc(L, -3, "ReqTaskClientTrace", _m_ReqTaskClientTrace);
		Utils.RegisterFunc(L, -3, "GetTaskStepId", _m_GetTaskStepId);
		Utils.RegisterFunc(L, -3, "GetTaskEnemyGroup", _m_GetTaskEnemyGroup);
		Utils.RegisterFunc(L, -3, "GetTaskEnemyGroupId", _m_GetTaskEnemyGroupId);
		Utils.RegisterFunc(L, -3, "GetTaskCreateNpc", _m_GetTaskCreateNpc);
		Utils.RegisterFunc(L, -3, "GetTaskObjects", _m_GetTaskObjects);
		Utils.RegisterFunc(L, -3, "GetAllTracingTasksDynamicObjects", _m_GetAllTracingTasksDynamicObjects);
		Utils.RegisterFunc(L, -3, "SetVisableTaskObject", _m_SetVisableTaskObject);
		Utils.RegisterFunc(L, -3, "SetVisibleAllTaskObjects", _m_SetVisibleAllTaskObjects);
		Utils.RegisterFunc(L, -3, "TryGetTaskRemainTime", _m_TryGetTaskRemainTime);
		Utils.RegisterFunc(L, -3, "TryGetTaskEndTime", _m_TryGetTaskEndTime);
		Utils.RegisterFunc(L, -3, "IsStochasticTaskAreaTrigged", _m_IsStochasticTaskAreaTrigged);
		Utils.RegisterFunc(L, -3, "CheckTaskDisableInteractTransfer", _m_CheckTaskDisableInteractTransfer);
		Utils.RegisterFunc(L, -3, "CheckTaskDisableMapTransfer", _m_CheckTaskDisableMapTransfer);
		Utils.RegisterFunc(L, -3, "GetTaskTransPoint", _m_GetTaskTransPoint);
		Utils.RegisterFunc(L, -3, "GetStaticCoverStoryId", _m_GetStaticCoverStoryId);
		Utils.RegisterFunc(L, -3, "GetCityBorthData", _m_GetCityBorthData);
		Utils.RegisterFunc(L, -3, "OpenMapByTaskId", _m_OpenMapByTaskId);
		Utils.RegisterFunc(L, -3, "GetExecuteNodeInfoParam", _m_GetExecuteNodeInfoParam);
		Utils.RegisterFunc(L, -3, "ForceGetExecuteNodeInfoParam", _m_ForceGetExecuteNodeInfoParam);
		Utils.RegisterFunc(L, -3, "GetExcuteNode", _m_GetExcuteNode);
		Utils.RegisterFunc(L, -3, "TryGetLoadedTaskMetadata", _m_TryGetLoadedTaskMetadata);
		Utils.RegisterFunc(L, -3, "GetExternParams", _m_GetExternParams);
		Utils.RegisterFunc(L, -3, "GetTaskSubmitEventData", _m_GetTaskSubmitEventData);
		Utils.RegisterFunc(L, -3, "GetNeedTickOverTask", _m_GetNeedTickOverTask);
		Utils.RegisterFunc(L, -3, "GetTaskIsOpenCondition", _m_GetTaskIsOpenCondition);
		Utils.RegisterFunc(L, -3, "IsTaskFinish", _m_IsTaskFinish);
		Utils.RegisterFunc(L, -3, "PrintNowTaskToExecute", _m_PrintNowTaskToExecute);
		Utils.RegisterFunc(L, -3, "CheckTaskIsRunning", _m_CheckTaskIsRunning);
		Utils.RegisterFunc(L, -3, "ForceStopTaskPlay", _m_ForceStopTaskPlay);
		Utils.RegisterFunc(L, -3, "ForceStopTaskNPC", _m_ForceStopTaskNPC);
		Utils.RegisterFunc(L, -3, "ShowWorldNpcHasExist", _m_ShowWorldNpcHasExist);
		Utils.RegisterFunc(L, -3, "OnEventTaskToOperationReadiness", _m_OnEventTaskToOperationReadiness);
		Utils.RegisterFunc(L, -3, "OnEventStochasticTaskRefresh", _m_OnEventStochasticTaskRefresh);
		Utils.RegisterFunc(L, -3, "OnEventEntityCreated", _m_OnEventEntityCreated);
		Utils.RegisterFunc(L, -3, "SetTaskToRefresh", _m_SetTaskToRefresh);
		Utils.RegisterFunc(L, -3, "TaskNpcDelete", _m_TaskNpcDelete);
		Utils.RegisterFunc(L, -3, "SetStartNpcIdList", _m_SetStartNpcIdList);
		Utils.RegisterFunc(L, -3, "RemoveStartNpcIdList", _m_RemoveStartNpcIdList);
		Utils.RegisterFunc(L, -3, "RebuildStartNpcIdList", _m_RebuildStartNpcIdList);
		Utils.RegisterFunc(L, -3, "GetTaskObjectByTaskNpcCreateId", _m_GetTaskObjectByTaskNpcCreateId);
		Utils.RegisterFunc(L, -3, "GetTaskObjectByEntityId", _m_GetTaskObjectByEntityId);
		Utils.RegisterFunc(L, -3, "IsTaskObjectValid", _m_IsTaskObjectValid);
		Utils.RegisterFunc(L, -3, "CheckIsTaskSpecialNpc", _m_CheckIsTaskSpecialNpc);
		Utils.RegisterFunc(L, -3, "GetTraceInfo", _m_GetTraceInfo);
		Utils.RegisterFunc(L, -3, "GetPlayableIdFromTrace", _m_GetPlayableIdFromTrace);
		Utils.RegisterFunc(L, -3, "GetTraceInfos", _m_GetTraceInfos);
		Utils.RegisterFunc(L, -3, "ReleaseTraceInfo", _m_ReleaseTraceInfo);
		Utils.RegisterFunc(L, -3, "RefreshTaskTraceInfo", _m_RefreshTaskTraceInfo);
		Utils.RegisterFunc(L, -3, "ClearAllTaskTraceInfos", _m_ClearAllTaskTraceInfos);
		Utils.RegisterFunc(L, -3, "GetTaskTraceInfo", _m_GetTaskTraceInfo);
		Utils.RegisterFunc(L, -3, "GetAllTaskTraceInfos", _m_GetAllTaskTraceInfos);
		Utils.RegisterFunc(L, -3, "GetTaskSpecifiedTraceInfo", _m_GetTaskSpecifiedTraceInfo);
		Utils.RegisterFunc(L, -3, "GetTaskTraceInfos", _m_GetTaskTraceInfos);
		Utils.RegisterFunc(L, -3, "GetTaskTraceInfosBySceneId", _m_GetTaskTraceInfosBySceneId);
		Utils.RegisterFunc(L, -3, "SetForceShowTaskId", _m_SetForceShowTaskId);
		Utils.RegisterFunc(L, -3, "IsTaskShouldShowOnBigMap", _m_IsTaskShouldShowOnBigMap);
		Utils.RegisterFunc(L, -3, "IsTaskShouldShow", _m_IsTaskShouldShow);
		Utils.RegisterFunc(L, -3, "IsTaskInScene", _m_IsTaskInScene);
		Utils.RegisterFunc(L, -3, "GetTaskEntityMutex", _m_GetTaskEntityMutex);
		Utils.RegisterFunc(L, -3, "CheckObjectIsOccupied", _m_CheckObjectIsOccupied);
		Utils.RegisterFunc(L, -3, "CheckTaskNodeMutexOccupiedByOther", _m_CheckTaskNodeMutexOccupiedByOther);
		Utils.RegisterFunc(L, -2, "m_Module", _g_get_m_Module);
		Utils.RegisterFunc(L, -2, "tempJourneyTaskInfo", _g_get_tempJourneyTaskInfo);
		Utils.RegisterFunc(L, -1, "m_Module", _s_set_m_Module);
		Utils.RegisterFunc(L, -1, "tempJourneyTaskInfo", _s_set_tempJourneyTaskInfo);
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
				TaskManager o = new TaskManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTaskSpecialId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			int acGuidId = LuaRef.xlua_tointeger(L, 5);
			taskManager.SetTaskSpecialId(taskId, nodeId, index, acGuidId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTaskSpecialId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			int acGuidId = LuaRef.xlua_tointeger(L, 5);
			taskManager.RemoveTaskSpecialId(taskId, nodeId, index, acGuidId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTaskCancelled(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool taskCancelled = LuaRef.lua_toboolean(L, 2);
			taskManager.SetTaskCancelled(taskCancelled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskUIModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskUILogicModule taskUIModule = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetTaskUIModule();
			objectTranslator.Push(L, taskUIModule);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCutWorldComplete(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EGameFlowEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			taskManager.OnCutWorldComplete(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceReconnectTaskCheck(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceReconnectTaskCheck();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayStoryToStack(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayStoryToStack();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWaitPlayStory(IntPtr L)
	{
		try
		{
			bool value = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWaitPlayStory();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurTaskIdsByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			List<int> curTaskIdsByType = taskManager.GetCurTaskIdsByType(type);
			objectTranslator.Push(L, curTaskIdsByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowTraceTaskList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> showTraceTaskList = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetShowTraceTaskList();
			objectTranslator.Push(L, showTraceTaskList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTraceTaskList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> traceTaskList = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetTraceTaskList();
			objectTranslator.Push(L, traceTaskList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasAnyEntrustTrainRedPoint(IntPtr L)
	{
		try
		{
			bool value = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasAnyEntrustTrainRedPoint();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StohasticTaskInit(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool notFirst = LuaRef.lua_toboolean(L, 2);
				taskManager.StohasticTaskInit(notFirst);
				return 0;
			}
			if (num == 1)
			{
				taskManager.StohasticTaskInit();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.StohasticTaskInit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StohasticTaskDispose(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StohasticTaskDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GMRefreshRandomTask(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string input = Lua.lua_tostring(L, 2);
			bool btn = LuaRef.lua_toboolean(L, 3);
			taskManager.GMRefreshRandomTask(input, btn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerGuide(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			taskManager.TriggerGuide(taskId, nodeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowTransTaskId(IntPtr L)
	{
		try
		{
			int nowTransTaskId = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNowTransTaskId();
			LuaRef.xlua_pushinteger(L, nowTransTaskId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowTransTaskIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> nowTransTaskIdList = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetNowTransTaskIdList();
			objectTranslator.Push(L, nowTransTaskIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsTraceTask(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool isTraceTask = taskManager.GetIsTraceTask(taskId);
			LuaRef.lua_pushboolean(L, isTraceTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskExecuteNodeIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<int> taskExecuteNodeIdList = taskManager.GetTaskExecuteNodeIdList(taskId);
			objectTranslator.Push(L, taskExecuteNodeIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskFinishNodeIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<int> taskFinishNodeIdList = taskManager.GetTaskFinishNodeIdList(taskId);
			objectTranslator.Push(L, taskFinishNodeIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskAllShowNodeIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<int> taskAllShowNodeIdList = taskManager.GetTaskAllShowNodeIdList(taskId);
			objectTranslator.Push(L, taskAllShowNodeIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskExecuteTaskId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool filter = LuaRef.lua_toboolean(L, 2);
				List<int> taskExecuteTaskId = taskManager.GetTaskExecuteTaskId(filter);
				objectTranslator.Push(L, taskExecuteTaskId);
				return 1;
			}
			if (num == 1)
			{
				List<int> taskExecuteTaskId2 = taskManager.GetTaskExecuteTaskId();
				objectTranslator.Push(L, taskExecuteTaskId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.GetTaskExecuteTaskId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFinishTask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> finishTask = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetFinishTask();
			objectTranslator.Push(L, finishTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNodeParamId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			TaskParamData nodeParamId = taskManager.GetNodeParamId(taskId, nodeId);
			objectTranslator.Push(L, nodeParamId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNodeInfoParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			List<TaskInfoData> nodeInfoParam = taskManager.GetNodeInfoParam(taskId, nodeId);
			objectTranslator.Push(L, nodeInfoParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetNodeInfoParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			bool value = taskManager.TryGetNodeInfoParam(taskId, nodeId, index, out var data);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, data);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskTextId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			long taskTextId = taskManager.GetTaskTextId(taskId, nodeId);
			LuaRef.lua_pushint64(L, taskTextId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckNodeIsShow(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			bool value = taskManager.CheckNodeIsShow(taskId, nodeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskNodeIsExecuting(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			bool value = taskManager.CheckTaskNodeIsExecuting(taskId, nodeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskNodeIsFinished(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			bool value = taskManager.CheckTaskNodeIsFinished(taskId, nodeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskIsNew(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.CheckTaskIsNew(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTaskIsNew(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool isNew = LuaRef.lua_toboolean(L, 3);
			taskManager.SetTaskIsNew(taskId, isNew);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNodeType(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int nodeType = taskManager.GetNodeType(taskId, nodeId);
			LuaRef.xlua_pushinteger(L, nodeType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskNodeCommonData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int taskId = LuaRef.xlua_tointeger(L, 2);
				List<TaskMapTriggerData> taskNodeCommonData = taskManager.GetTaskNodeCommonData(taskId);
				objectTranslator.Push(L, taskNodeCommonData);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int taskId2 = LuaRef.xlua_tointeger(L, 2);
				int nodeId = LuaRef.xlua_tointeger(L, 3);
				int index = LuaRef.xlua_tointeger(L, 4);
				TaskMapTriggerData taskNodeCommonData2 = taskManager.GetTaskNodeCommonData(taskId2, nodeId, index);
				objectTranslator.Push(L, taskNodeCommonData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.GetTaskNodeCommonData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskNodeCommonDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			List<TaskMapTriggerData> taskNodeCommonDatas = taskManager.GetTaskNodeCommonDatas(taskId, nodeId, index);
			objectTranslator.Push(L, taskNodeCommonDatas);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSpecialIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> specialIdList = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetSpecialIdList();
			objectTranslator.Push(L, specialIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStartNpcIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TaskGetNpc> startNpcIdList = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetStartNpcIdList();
			objectTranslator.Push(L, startNpcIdList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TaskItem> taskItems = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetTaskItems();
			objectTranslator.Push(L, taskItems);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTraceTaskId(IntPtr L)
	{
		try
		{
			int traceTaskId = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTraceTaskId();
			LuaRef.xlua_pushinteger(L, traceTaskId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFinishTask(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.IsFinishTask(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasExecuteTaskById(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.HasExecuteTaskById(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskKiboTransfer(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.CheckTaskKiboTransfer(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleHasSpecialNpc(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			taskManager.HandleHasSpecialNpc(taskId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTaskClientTrace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				int taskId = LuaRef.xlua_tointeger(L, 2);
				bool isTrace = LuaRef.lua_toboolean(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				taskManager.ReqTaskClientTrace(taskId, isTrace, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int taskId2 = LuaRef.xlua_tointeger(L, 2);
				bool isTrace2 = LuaRef.lua_toboolean(L, 3);
				taskManager.ReqTaskClientTrace(taskId2, isTrace2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.ReqTaskClientTrace!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskStepId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			long taskStepId = taskManager.GetTaskStepId(taskId, nodeId);
			LuaRef.lua_pushint64(L, taskStepId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskEnemyGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long createNpcId = LuaRef.lua_toint64(L, 3);
			EnemyGroupUnit taskEnemyGroup = taskManager.GetTaskEnemyGroup(taskId, createNpcId);
			objectTranslator.Push(L, taskEnemyGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskEnemyGroupId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long createNpcId = LuaRef.lua_toint64(L, 3);
			int taskEnemyGroupId = taskManager.GetTaskEnemyGroupId(taskId, createNpcId);
			LuaRef.xlua_pushinteger(L, taskEnemyGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskCreateNpc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long createNpcId = LuaRef.lua_toint64(L, 3);
			TaskBaseObject taskCreateNpc = taskManager.GetTaskCreateNpc(taskId, createNpcId);
			objectTranslator.Push(L, taskCreateNpc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TaskBaseObject> taskObjects = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetTaskObjects();
			objectTranslator.Push(L, taskObjects);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTracingTasksDynamicObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TaskBaseObject> allTracingTasksDynamicObjects = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetAllTracingTasksDynamicObjects();
			objectTranslator.Push(L, allTracingTasksDynamicObjects);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVisableTaskObject(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long createNpcId = LuaRef.lua_toint64(L, 3);
			bool isShow = LuaRef.lua_toboolean(L, 4);
			bool value = taskManager.SetVisableTaskObject(taskId, createNpcId, isShow);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVisibleAllTaskObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EEntityHideSource>(L, 3))
			{
				bool isShow = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EEntityHideSource v);
				taskManager.SetVisibleAllTaskObjects(isShow, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isShow2 = LuaRef.lua_toboolean(L, 2);
				taskManager.SetVisibleAllTaskObjects(isShow2);
				return 0;
			}
			if (num == 1)
			{
				taskManager.SetVisibleAllTaskObjects();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.SetVisibleAllTaskObjects!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetTaskRemainTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.TryGetTaskRemainTime(taskId, out var deltTime);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, deltTime);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetTaskEndTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.TryGetTaskEndTime(taskId, out var endTime);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, endTime);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsStochasticTaskAreaTrigged(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int areaId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.IsStochasticTaskAreaTrigged(areaId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskDisableInteractTransfer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int worldGuid = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out EWorldObjectType v);
			int value = taskManager.CheckTaskDisableInteractTransfer(worldGuid, v);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskDisableMapTransfer(IntPtr L)
	{
		try
		{
			int value = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckTaskDisableMapTransfer();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskTransPoint(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int pointId = LuaRef.xlua_tointeger(L, 2);
			bool taskTransPoint = taskManager.GetTaskTransPoint(ref pointId);
			LuaRef.lua_pushboolean(L, taskTransPoint);
			LuaRef.xlua_pushinteger(L, pointId);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStaticCoverStoryId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			int staticCoverStoryId = taskManager.GetStaticCoverStoryId(worldMapId);
			LuaRef.xlua_pushinteger(L, staticCoverStoryId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCityBorthData(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sceneId = LuaRef.xlua_tointeger(L, 2);
			int birthId = LuaRef.xlua_tointeger(L, 3);
			bool cancat = LuaRef.lua_toboolean(L, 4);
			string cityBorthData = taskManager.GetCityBorthData(sceneId, birthId, cancat, out var areaName);
			Lua.lua_pushstring(L, cityBorthData);
			Lua.lua_pushstring(L, areaName);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMapByTaskId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<bool>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int taskId = LuaRef.xlua_tointeger(L, 2);
				int nodeId = LuaRef.xlua_tointeger(L, 3);
				int index = LuaRef.xlua_tointeger(L, 4);
				Action<bool> cb = objectTranslator.GetDelegate<Action<bool>>(L, 5);
				bool forceShowTask = LuaRef.lua_toboolean(L, 6);
				taskManager.OpenMapByTaskId(taskId, nodeId, index, cb, forceShowTask);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<bool>>(L, 5))
			{
				int taskId2 = LuaRef.xlua_tointeger(L, 2);
				int nodeId2 = LuaRef.xlua_tointeger(L, 3);
				int index2 = LuaRef.xlua_tointeger(L, 4);
				Action<bool> cb2 = objectTranslator.GetDelegate<Action<bool>>(L, 5);
				taskManager.OpenMapByTaskId(taskId2, nodeId2, index2, cb2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int taskId3 = LuaRef.xlua_tointeger(L, 2);
				int nodeId3 = LuaRef.xlua_tointeger(L, 3);
				int index3 = LuaRef.xlua_tointeger(L, 4);
				taskManager.OpenMapByTaskId(taskId3, nodeId3, index3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int taskId4 = LuaRef.xlua_tointeger(L, 2);
				int nodeId4 = LuaRef.xlua_tointeger(L, 3);
				taskManager.OpenMapByTaskId(taskId4, nodeId4);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int taskId5 = LuaRef.xlua_tointeger(L, 2);
				taskManager.OpenMapByTaskId(taskId5);
				return 0;
			}
			if (num == 1)
			{
				taskManager.OpenMapByTaskId();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.OpenMapByTaskId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExecuteNodeInfoParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<TaskInfoData> executeNodeInfoParam = taskManager.GetExecuteNodeInfoParam(taskId);
			objectTranslator.Push(L, executeNodeInfoParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceGetExecuteNodeInfoParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<TaskInfoData> o = taskManager.ForceGetExecuteNodeInfoParam(taskId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExcuteNode(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int excuteNode = taskManager.GetExcuteNode(taskId);
			LuaRef.xlua_pushinteger(L, excuteNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetLoadedTaskMetadata(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			TaskActiveMetadata o = taskManager.TryGetLoadedTaskMetadata(taskId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExternParams(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			int externParams = taskManager.GetExternParams(taskId, index);
			LuaRef.xlua_pushinteger(L, externParams);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskSubmitEventData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int num = LuaRef.xlua_tointeger(L, 4);
			TaskSubmitEventData taskSubmitEventData = taskManager.GetTaskSubmitEventData(taskId, nodeId, num);
			objectTranslator.Push(L, taskSubmitEventData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNeedTickOverTask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> needTickOverTask = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetNeedTickOverTask();
			objectTranslator.Push(L, needTickOverTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskIsOpenCondition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			TaskLockInfo taskIsOpenCondition = taskManager.GetTaskIsOpenCondition(taskId);
			objectTranslator.Push(L, taskIsOpenCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskFinish(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.IsTaskFinish(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PrintNowTaskToExecute(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			taskManager.PrintNowTaskToExecute(taskId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskIsRunning(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.CheckTaskIsRunning(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceStopTaskPlay(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			taskManager.ForceStopTaskPlay(taskId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceStopTaskNPC(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
				taskManager.ForceStopTaskNPC();
				return 0;
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int taskId = LuaRef.xlua_tointeger(L, 2);
					taskManager.ForceStopTaskNPC(taskId);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.ForceStopTaskNPC!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowWorldNpcHasExist(IntPtr L)
	{
		try
		{
			string str = ((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowWorldNpcHasExist();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventTaskToOperationReadiness(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETaskEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			taskManager.OnEventTaskToOperationReadiness(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventStochasticTaskRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETaskEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			taskManager.OnEventStochasticTaskRefresh(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventEntityCreated(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EWorldObjectEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			taskManager.OnEventEntityCreated(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTaskToRefresh(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetTaskToRefresh();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TaskNpcDelete(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TaskNpcDelete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStartNpcIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long npcId = LuaRef.lua_toint64(L, 3);
			bool isCreate = LuaRef.lua_toboolean(L, 4);
			int sceneId = LuaRef.xlua_tointeger(L, 5);
			objectTranslator.Get(L, 6, out Vector3 val);
			taskManager.SetStartNpcIdList(taskId, npcId, isCreate, sceneId, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveStartNpcIdList(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			long npcId = LuaRef.lua_toint64(L, 3);
			bool isCreate = LuaRef.lua_toboolean(L, 4);
			taskManager.RemoveStartNpcIdList(taskId, npcId, isCreate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RebuildStartNpcIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<List<int>>(L, 2))
			{
				List<int> removedTaskIds = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
				taskManager.RebuildStartNpcIdList(removedTaskIds);
				return 0;
			}
			if (num == 1)
			{
				taskManager.RebuildStartNpcIdList();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.RebuildStartNpcIdList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskObjectByTaskNpcCreateId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.xlua_tointeger(L, 2);
			TaskBaseObject taskObjectByTaskNpcCreateId = taskManager.GetTaskObjectByTaskNpcCreateId(num);
			objectTranslator.Push(L, taskObjectByTaskNpcCreateId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskObjectByEntityId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			TaskNpcObject taskObjectByEntityId = taskManager.GetTaskObjectByEntityId(entityId);
			objectTranslator.Push(L, taskObjectByEntityId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskObjectValid(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.IsTaskObjectValid(entityId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsTaskSpecialNpc(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int targetEntityId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.CheckIsTaskSpecialNpc(targetEntityId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			TraceInfoBase traceInfo = taskManager.GetTraceInfo(taskId, nodeId, index);
			objectTranslator.Push(L, traceInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayableIdFromTrace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			TraceInfoBase trace = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
			int playableIdFromTrace = taskManager.GetPlayableIdFromTrace(trace, out var isHideTrace);
			LuaRef.xlua_pushinteger(L, playableIdFromTrace);
			LuaRef.lua_pushboolean(L, isHideTrace);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTraceInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			List<TraceInfoBase> traceInfos = taskManager.GetTraceInfos(taskId, nodeId, index);
			objectTranslator.Push(L, traceInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			TraceInfoBase info = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
			taskManager.ReleaseTraceInfo(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTaskTraceInfo(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshTaskTraceInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllTaskTraceInfos(IntPtr L)
	{
		try
		{
			((TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllTaskTraceInfos();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			TraceInfoBase taskTraceInfo = taskManager.GetTaskTraceInfo(taskId, nodeId, index);
			objectTranslator.Push(L, taskTraceInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTaskTraceInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> allTaskTraceInfos = ((TaskManager)objectTranslator.FastGetCSObj(L, 1)).GetAllTaskTraceInfos();
			objectTranslator.Push(L, allTaskTraceInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskSpecifiedTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int taskId = LuaRef.xlua_tointeger(L, 2);
				int nodeId = LuaRef.xlua_tointeger(L, 3);
				int index = LuaRef.xlua_tointeger(L, 4);
				int sceneId = LuaRef.xlua_tointeger(L, 5);
				TraceInfoBase taskSpecifiedTraceInfo = taskManager.GetTaskSpecifiedTraceInfo(taskId, nodeId, index, sceneId);
				objectTranslator.Push(L, taskSpecifiedTraceInfo);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int taskId2 = LuaRef.xlua_tointeger(L, 2);
				int nodeId2 = LuaRef.xlua_tointeger(L, 3);
				int index2 = LuaRef.xlua_tointeger(L, 4);
				TraceInfoBase taskSpecifiedTraceInfo2 = taskManager.GetTaskSpecifiedTraceInfo(taskId2, nodeId2, index2);
				objectTranslator.Push(L, taskSpecifiedTraceInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.GetTaskSpecifiedTraceInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskTraceInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			List<TraceInfoBase> taskTraceInfos = taskManager.GetTaskTraceInfos(taskId);
			objectTranslator.Push(L, taskTraceInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskTraceInfosBySceneId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int sceneId = LuaRef.xlua_tointeger(L, 2);
				bool ingoreCanTrace = LuaRef.lua_toboolean(L, 3);
				List<TraceInfoBase> taskTraceInfosBySceneId = taskManager.GetTaskTraceInfosBySceneId(sceneId, ingoreCanTrace);
				objectTranslator.Push(L, taskTraceInfosBySceneId);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int sceneId2 = LuaRef.xlua_tointeger(L, 2);
				List<TraceInfoBase> taskTraceInfosBySceneId2 = taskManager.GetTaskTraceInfosBySceneId(sceneId2);
				objectTranslator.Push(L, taskTraceInfosBySceneId2);
				return 1;
			}
			if (num == 1)
			{
				List<TraceInfoBase> taskTraceInfosBySceneId3 = taskManager.GetTaskTraceInfosBySceneId();
				objectTranslator.Push(L, taskTraceInfosBySceneId3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.GetTaskTraceInfosBySceneId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceShowTaskId(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int forceShowTaskId = LuaRef.xlua_tointeger(L, 2);
			taskManager.SetForceShowTaskId(forceShowTaskId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskShouldShowOnBigMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<TraceInfoBase>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				TraceInfoBase trace = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool addHeight = LuaRef.lua_toboolean(L, 3);
				int targetSceneId = LuaRef.xlua_tointeger(L, 4);
				bool value = taskManager.IsTaskShouldShowOnBigMap(trace, addHeight, targetSceneId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<TraceInfoBase>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				TraceInfoBase trace2 = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool addHeight2 = LuaRef.lua_toboolean(L, 3);
				bool value2 = taskManager.IsTaskShouldShowOnBigMap(trace2, addHeight2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TraceInfoBase>(L, 2))
			{
				TraceInfoBase trace3 = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool value3 = taskManager.IsTaskShouldShowOnBigMap(trace3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.IsTaskShouldShowOnBigMap!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskShouldShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<TraceInfoBase>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				TraceInfoBase trace = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool addHeight = LuaRef.lua_toboolean(L, 3);
				int targetSceneId = LuaRef.xlua_tointeger(L, 4);
				bool value = taskManager.IsTaskShouldShow(trace, addHeight, targetSceneId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<TraceInfoBase>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				TraceInfoBase trace2 = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool addHeight2 = LuaRef.lua_toboolean(L, 3);
				bool value2 = taskManager.IsTaskShouldShow(trace2, addHeight2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TraceInfoBase>(L, 2))
			{
				TraceInfoBase trace3 = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool value3 = taskManager.IsTaskShouldShow(trace3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.IsTaskShouldShow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTaskInScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<TraceInfoBase>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				TraceInfoBase info = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				int sceneId = LuaRef.xlua_tointeger(L, 3);
				bool value = taskManager.IsTaskInScene(info, sceneId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TraceInfoBase>(L, 2))
			{
				TraceInfoBase info2 = (TraceInfoBase)objectTranslator.GetObject(L, 2, typeof(TraceInfoBase));
				bool value2 = taskManager.IsTaskInScene(info2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TaskManager.IsTaskInScene!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskEntityMutex(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int spawnerId = LuaRef.xlua_tointeger(L, 2);
			int taskEntityMutex = taskManager.GetTaskEntityMutex(spawnerId);
			LuaRef.xlua_pushinteger(L, taskEntityMutex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckObjectIsOccupied(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int spawnerId = LuaRef.xlua_tointeger(L, 2);
			int taskId = LuaRef.xlua_tointeger(L, 3);
			bool value = taskManager.CheckObjectIsOccupied(spawnerId, taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTaskNodeMutexOccupiedByOther(IntPtr L)
	{
		try
		{
			TaskManager taskManager = (TaskManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			bool value = taskManager.CheckTaskNodeMutexOccupiedByOther(taskId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Module(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, taskManager.m_Module);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tempJourneyTaskInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskManager taskManager = (TaskManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, taskManager.tempJourneyTaskInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Module(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TaskManager)objectTranslator.FastGetCSObj(L, 1)).m_Module = (TaskUILogicModule)objectTranslator.GetObject(L, 2, typeof(TaskUILogicModule));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tempJourneyTaskInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TaskManager)objectTranslator.FastGetCSObj(L, 1)).tempJourneyTaskInfo = (List<TaskInfoData>)objectTranslator.GetObject(L, 2, typeof(List<TaskInfoData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
