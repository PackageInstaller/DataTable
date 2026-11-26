using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("9400D3")]
[Name("【日渡塔】转盘控制器", 0)]
[Category("世界/解谜")]
[Description("【日渡塔】转盘控制器，通过事件组 ModifyVirtualStateEvent 驱动物件B的虚拟状态切换")]
public class PuzzleTurntableControllerDevice : WorldFlowNode
{
	private struct TurntableCompleteCondition
	{
		public int taskId;

		public int nodeId;

		public float angle;
	}

	private struct TurntableInteractCondition
	{
		public int taskId;

		public int nodeId;
	}

	private FlowInput m_TriggerSteering;

	private FlowInput m_ExitOperation;

	private FlowInput m_InitTaskListen;

	private FlowInput m_ConfirmComplete;

	private FlowInput m_CancelEndFallback;

	private FlowOutput m_TriggerNextInteraction;

	private FlowOutput m_CompleteConditionMatched;

	private FlowOutput m_ForcedTriggerExit;

	private FlowOutput m_TurntableInteractionStateChange;

	private FlowOutput m_EndFallback;

	private Flow m_CurFlow;

	[Name("当前控制对象Transform", 0)]
	public BBParameter<Transform> m_CurTurntableTrans;

	[Name("当前控制器Transform", 0)]
	public BBParameter<Transform> m_CurTurntableControllerTrans;

	[Name("当前转向方向(True右 False左)", 0)]
	public BBParameter<bool> m_CurDirection;

	[Name("左转状态名", 0)]
	[Description("物件B的 WorldItemVirtualStatesController 中配置的左转虚拟状态名")]
	public BBParameter<string> m_LeftStateName;

	[Name("右转状态名", 0)]
	[Description("物件B的 WorldItemVirtualStatesController 中配置的右转虚拟状态名")]
	public BBParameter<string> m_RightStateName;

	[Name("停止状态名", 0)]
	[Description("物件B的 WorldItemVirtualStatesController 中配置的停止虚拟状态名，为空则不发送")]
	public BBParameter<string> m_StopStateName;

	[Name("是否开启交互", 0)]
	[Description("任务节点匹配时是否开启交互，true=开启，false=关闭")]
	public BBParameter<bool> m_EnableInteract;

	[Name("是否包含玩法条件", 0)]
	[Description("任务节点匹配时是否包含玩法条件")]
	public BBParameter<bool> m_HasPlayable;

	[Name("旋转超时时间(秒)", 0)]
	[Description("触发转向后超过该时间未收到旋转结束事件则强制退出转盘，<=0 不启用超时兜底")]
	public BBParameter<float> m_RotateTimeout = 10f;

	[Name("结束兜底超时(秒)", 0)]
	[Description("完成条件满足或强制触发退出后开始计时，超时仍未收到'取消结束兜底'则触发'转盘结束兜底'输出，<=0 不启用")]
	public BBParameter<float> m_EndFallbackTimeout = 10f;

	private readonly List<TurntableCompleteCondition> m_CompleteConditions = new List<TurntableCompleteCondition>();

	private readonly List<TurntableInteractCondition> m_InteractConditions = new List<TurntableInteractCondition>();

	private ulong m_SelfWorldUnitId;

	private int m_ResolveTargetTimerId;

	private int m_RotateTimeoutTimerId;

	private int m_EndFallbackTimerId;

	private int m_ResolveTargetCheckCount;

	private bool m_IsTriggerListen;

	private bool m_IsTaskListening;

	private bool m_PendingComplete;

	private bool m_IsTargetResolved;

	private const int C_MaxResolveTargetCheckCount = 40;

	private const float C_ResolveTargetCheckInterval = 0.5f;

	private int m_CurTurntableWorldMapId;

	protected override void RegisterPorts()
	{
		m_TriggerSteering = AddFlowInput("触发转向", OnTriggerSteering);
		m_ExitOperation = AddFlowInput("退出操作", OnExitOperation);
		m_InitTaskListen = AddFlowInput("初始化任务监听", OnInitTaskListen);
		m_ConfirmComplete = AddFlowInput("确认完成", OnConfirmComplete);
		m_CancelEndFallback = AddFlowInput("取消结束兜底", OnCancelEndFallback);
		m_TriggerNextInteraction = AddFlowOutput("当前旋转结束");
		m_TurntableInteractionStateChange = AddFlowOutput("转盘交互状态变更");
		m_CompleteConditionMatched = AddFlowOutput("完成条件满足");
		m_ForcedTriggerExit = AddFlowOutput("强制触发退出");
		m_EndFallback = AddFlowOutput("转盘结束兜底");
	}

	protected override void OnStart()
	{
		if (entity == null)
		{
			return;
		}
		m_SelfWorldUnitId = ResolveSelfWorldUnitId();
		WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null && worldItemEntity.IsValid())
		{
			string expandParam = TDWorldmapTable.GetData(worldItemEntity.data.worldMapId, AzurWorld.Instance.CurWorldId).GetExpandParam("controlledObjWorldMapId");
			if (!expandParam.IsNullOrEmpty())
			{
				m_CurTurntableWorldMapId = int.Parse(expandParam);
				ResolveControllerTransform();
				m_ResolveTargetCheckCount = 0;
				m_ResolveTargetTimerId = AzurWorld.Instance.worldTimer.Repeat(OnResolveTargetTransformTick, 0.5f);
			}
		}
	}

	protected override void OnStop()
	{
		StopResolveTargetTimer();
		StopRotateTimeoutTimer();
		StopEndFallbackTimer();
		StopTaskListen();
		m_SelfWorldUnitId = 0uL;
		m_IsTargetResolved = false;
		CancelTickStopListen();
	}

	private void OnTriggerSteering(Flow flow)
	{
		if (!CheckInteractCondition(out var _))
		{
			return;
		}
		string text = (m_CurDirection.GetValue() ? m_RightStateName.GetValue() : m_LeftStateName.GetValue());
		if (!string.IsNullOrEmpty(text))
		{
			StopEndFallbackTimer();
			AzurWorld.WorldUnitGroupManager.TriggerEvent(m_SelfWorldUnitId, EWorldUnitGroupEventType.ModifyVirtualStateEvent, text);
			if (!m_IsTriggerListen)
			{
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EWorldItemTurntableTickStop, OnWorldItemTurntableTickStop);
				m_IsTriggerListen = true;
			}
			m_CurFlow = flow;
			StartRotateTimeoutTimer();
		}
	}

	private void OnWorldItemTurntableTickStop(EWorldEvent id, VarList args)
	{
		StopRotateTimeoutTimer();
		CheckTriggerCondition(isForcedExit: false);
	}

	private void CheckTriggerCondition(bool isForcedExit)
	{
		Transform value = m_CurTurntableTrans.value;
		if (value == null)
		{
			return;
		}
		float y = value.eulerAngles.y;
		if (!TryFireCompleteIfMatched(y))
		{
			if (isForcedExit)
			{
				CallOutput(m_ForcedTriggerExit);
				StartEndFallbackTimer();
			}
			else
			{
				CallOutput(m_TriggerNextInteraction);
				StartEndFallbackTimer();
			}
		}
	}

	private void StartEndFallbackTimer()
	{
		StopEndFallbackTimer();
		float value = m_EndFallbackTimeout.GetValue();
		if (!(value <= 0f))
		{
			m_EndFallbackTimerId = AzurWorld.Instance.worldTimer.Once(OnEndFallbackTimeoutTick, value);
		}
	}

	private void StopEndFallbackTimer()
	{
		if (m_EndFallbackTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_EndFallbackTimerId);
			m_EndFallbackTimerId = 0;
		}
	}

	private void OnCancelEndFallback(Flow flow)
	{
		m_CurFlow = flow;
		StopEndFallbackTimer();
	}

	private void OnEndFallbackTimeoutTick(float dt)
	{
		m_EndFallbackTimerId = 0;
		CancelTickStopListen();
		m_EndFallback.Call(m_CurFlow);
	}

	private void CallOutput(FlowOutput output)
	{
		output?.Call(m_CurFlow);
	}

	private bool TryFireCompleteIfMatched(float curAngle)
	{
		if (!TryGetMatchedCompleteCondition(curAngle, out var _, out var _))
		{
			return false;
		}
		CheckInteractCondition(out var isHasPlayable);
		m_HasPlayable.value = isHasPlayable;
		m_PendingComplete = true;
		CallOutput(m_CompleteConditionMatched);
		StartEndFallbackTimer();
		return true;
	}

	private void OnExitOperation(Flow flow)
	{
		StopRotateTimeoutTimer();
		CancelTickStopListen();
		m_CurFlow = flow;
	}

	private void StartRotateTimeoutTimer()
	{
		StopRotateTimeoutTimer();
		float value = m_RotateTimeout.GetValue();
		if (!(value <= 0f))
		{
			m_RotateTimeoutTimerId = AzurWorld.Instance.worldTimer.Once(OnRotateTimeoutTick, value);
		}
	}

	private void StopRotateTimeoutTimer()
	{
		if (m_RotateTimeoutTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_RotateTimeoutTimerId);
			m_RotateTimeoutTimerId = 0;
		}
	}

	private void OnRotateTimeoutTick(float dt)
	{
		m_RotateTimeoutTimerId = 0;
		CancelTickStopListen();
		Transform value = m_CurTurntableTrans.value;
		if (value != null)
		{
			TryFireCompleteIfMatched(value.eulerAngles.y);
		}
		CheckTriggerCondition(isForcedExit: true);
	}

	private void CancelTickStopListen()
	{
		if (m_IsTriggerListen)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EWorldItemTurntableTickStop, OnWorldItemTurntableTickStop);
			m_IsTriggerListen = false;
		}
	}

	private void OnConfirmComplete(Flow flow)
	{
		if (m_PendingComplete)
		{
			m_CurFlow = flow;
			m_PendingComplete = false;
			AzurWorld.service.map.TryInteractObject(InteractType.BlueprintStep, 100, m_CurTurntableWorldMapId);
		}
	}

	private ulong ResolveSelfWorldUnitId()
	{
		if (entity == null || !entity.IsValid())
		{
			return 0uL;
		}
		return entity.GetEntity<WorldItemEntity>()?.data.worldUnitId ?? 0;
	}

	private void ResolveControllerTransform()
	{
		if (entity != null && entity.IsValid())
		{
			WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
			if (worldItemEntity != null && worldItemEntity.model != null)
			{
				m_CurTurntableControllerTrans.SetValue(worldItemEntity.model.transform);
			}
		}
	}

	private void OnResolveTargetTransformTick(float dt)
	{
		m_ResolveTargetCheckCount++;
		if (TryResolveTargetTransform())
		{
			StopResolveTargetTimer();
		}
		else if (m_ResolveTargetCheckCount >= 40)
		{
			MJLog.LogError("[【日渡塔】转盘控制器] 转盘物件Transform解析超时，已检查{0}次", 40, ELogModule.WorldUnitGroup);
			StopResolveTargetTimer();
		}
	}

	private void StopResolveTargetTimer()
	{
		if (m_ResolveTargetTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_ResolveTargetTimerId);
			m_ResolveTargetTimerId = 0;
		}
	}

	private bool CheckInteractCondition(out bool isHasPlayable)
	{
		int num = Mathf.Min(m_InteractConditions.Count, m_CompleteConditions.Count);
		for (int i = 0; i < num; i++)
		{
			TurntableInteractCondition turntableInteractCondition = m_InteractConditions.get_Item(i);
			TurntableCompleteCondition turntableCompleteCondition = m_CompleteConditions.get_Item(i);
			bool flag = AzurWorld.TaskMgr.CheckTaskNodeIsFinished(turntableInteractCondition.taskId, turntableInteractCondition.nodeId);
			bool flag2 = AzurWorld.TaskMgr.CheckTaskNodeIsFinished(turntableCompleteCondition.taskId, turntableCompleteCondition.nodeId);
			if (flag && !flag2)
			{
				isHasPlayable = i == num - 1;
				return true;
			}
		}
		isHasPlayable = false;
		return m_InteractConditions.Count == 0;
	}

	private bool TryGetMatchedCompleteCondition(float curAngle, out TurntableCompleteCondition matchedCondition, out float matchedDeltaAngle)
	{
		foreach (TurntableCompleteCondition completeCondition in m_CompleteConditions)
		{
			if (IsTaskNodeMatched(completeCondition.taskId, completeCondition.nodeId))
			{
				float num = Mathf.Abs(Mathf.DeltaAngle(curAngle, completeCondition.angle));
				if (num <= 5f)
				{
					matchedCondition = completeCondition;
					matchedDeltaAngle = num;
					return true;
				}
				break;
			}
		}
		matchedCondition = default;
		matchedDeltaAngle = 0f;
		return false;
	}

	private bool IsTaskNodeMatched(int taskId, int nodeId)
	{
		if (taskId <= 0 && nodeId <= 0)
		{
			return true;
		}
		if (taskId <= 0 || nodeId <= 0)
		{
			return false;
		}
		return !AzurWorld.TaskMgr.CheckTaskNodeIsFinished(taskId, nodeId);
	}

	private void ParseConditionConfig(TDWorldmap worldMapConfig)
	{
		m_CompleteConditions.Clear();
		m_InteractConditions.Clear();
		ParseCompleteConditions(worldMapConfig.GetExpandParam("completeCondition"));
		ParseInteractConditions(worldMapConfig.GetExpandParam("interactCondition"));
	}

	private void ParseCompleteConditions(string conditionConfig)
	{
		if (!string.IsNullOrEmpty(conditionConfig))
		{
			string[] array = conditionConfig.Split(';');
			foreach (string condition in array)
			{
				TryAddCompleteCondition(condition);
			}
		}
	}

	private void ParseInteractConditions(string conditionConfig)
	{
		if (!string.IsNullOrEmpty(conditionConfig))
		{
			string[] array = conditionConfig.Split(';');
			foreach (string condition in array)
			{
				TryAddInteractCondition(condition);
			}
		}
	}

	private void TryAddCompleteCondition(string condition)
	{
		string[] array = condition.Split(',');
		if (array.Length == 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			m_CompleteConditions.Add(new TurntableCompleteCondition
			{
				taskId = result,
				nodeId = result2,
				angle = result3
			});
		}
	}

	private void TryAddInteractCondition(string condition)
	{
		string[] array = condition.Split(',');
		if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
		{
			m_InteractConditions.Add(new TurntableInteractCondition
			{
				taskId = result,
				nodeId = result2
			});
		}
	}

	private void OnInitTaskListen(Flow flow)
	{
		m_CurFlow = flow;
		StartTaskListen();
	}

	private void StartTaskListen()
	{
		if (!m_IsTaskListening && AzurWorld.TaskMgr != null)
		{
			m_IsTaskListening = true;
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
	}

	private void StopTaskListen()
	{
		if (m_IsTaskListening && AzurWorld.TaskMgr != null)
		{
			m_IsTaskListening = false;
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
	}

	private void OnTaskDataChanged(ETaskEvent evt, VarList args)
	{
		if (m_IsTaskListening && m_IsTargetResolved)
		{
			RefreshInteractState();
		}
	}

	private void RefreshInteractState()
	{
		bool flag = CheckInteractCondition(out var _);
		bool value = m_EnableInteract.GetValue();
		if (flag != value)
		{
			m_EnableInteract.SetValue(flag);
			m_TurntableInteractionStateChange.Call(m_CurFlow);
		}
	}

	private bool TryResolveTargetTransform()
	{
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(m_CurTurntableWorldMapId);
		if (worldMapUnit == null)
		{
			return false;
		}
		WorldItemEntity instance = worldMapUnit.GetInstance<WorldItemEntity>();
		if (instance == null || instance.transform == null)
		{
			return false;
		}
		m_IsTargetResolved = true;
		Transform rawTransform = instance.data.transform.GetRawTransform();
		m_CurTurntableTrans.SetValue(rawTransform.GetComponentInChildren<WorldItemTurntableBehaviour>().transform);
		TDWorldmap data = TDWorldmapTable.GetData(m_CurTurntableWorldMapId, AzurWorld.Instance.CurWorldId);
		ParseConditionConfig(data);
		TryRestoreFinishedConditionAngle(rawTransform);
		RefreshInteractState();
		return true;
	}

	private void TryRestoreFinishedConditionAngle(Transform turntableRoot)
	{
		TurntableCompleteCondition? turntableCompleteCondition = null;
		foreach (TurntableCompleteCondition completeCondition in m_CompleteConditions)
		{
			if (completeCondition.taskId > 0 && completeCondition.nodeId > 0 && AzurWorld.TaskMgr.CheckTaskNodeIsFinished(completeCondition.taskId, completeCondition.nodeId))
			{
				turntableCompleteCondition = completeCondition;
			}
		}
		if (turntableCompleteCondition.HasValue)
		{
			TurntableCompleteCondition value = turntableCompleteCondition.Value;
			Vector3 eulerAngles = turntableRoot.eulerAngles;
			turntableRoot.eulerAngles = new Vector3(eulerAngles.x, value.angle, eulerAngles.z);
		}
	}
}
