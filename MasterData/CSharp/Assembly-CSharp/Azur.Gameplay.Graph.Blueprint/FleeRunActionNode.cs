using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FleeRun;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("逃离玩法 功能节点", 0)]
[Category("世界/玩法/逃离玩法")]
[Description("逃离玩法 执行某些功能逻辑")]
public class FleeRunActionNode : BasePlayableFlowNode
{
	public enum EActionType
	{
		[InspectorName("关闭储能室门")]
		CloseDoor,
		[InspectorName("相机动画")]
		CameraAnimation,
		[InspectorName("镜头震动")]
		CameraShake,
		[InspectorName("显示指示器")]
		ShowIndicator,
		[InspectorName("显示环境物件")]
		ShowEnvironment,
		[InspectorName("开始逃离")]
		StartRun,
		[InspectorName("失败传送")]
		FailTransfer,
		[InspectorName("获取Entity")]
		GetEntity,
		[InspectorName("重置状态判断")]
		IsReset,
		[InspectorName("输入禁用或开启")]
		InputEnableSwitch,
		[InspectorName("设置准备完成")]
		SetReady,
		[InspectorName("重置指示器")]
		RestartIndicator,
		[InspectorName("等待场景Loading结束")]
		WaitCutWorldEnd
	}

	[Name("功能类型", 0)]
	[GatherPortsCallback]
	public EActionType actionType;

	[ShowIf("actionType", 7, false)]
	public BBParameter<string> entityTag;

	[ShowIf("actionType", 9, false)]
	public BBParameter<bool> inputEnable;

	private FlowOutput m_OnFlowRunOut;

	private FlowOutput m_OnFlowEndOut;

	private const float WAIT_CUT_WORLD_END_TIMEOUT = 10f;

	private bool m_WaitingCutWorldEnd;

	private float m_WaitCutWorldEndDeadline;

	public override string name
	{
		get
		{
			if (actionType == EActionType.InputEnableSwitch)
			{
				return "逃离玩法 【" + (inputEnable.value ? "开启" : "禁用") + " 输入】";
			}
			FieldInfo field2 = typeof(EActionType).GetField(actionType.ToString());
			InspectorNameAttribute inspectorNameAttribute = (((object)field2 != null) ? field2.GetCustomAttribute<InspectorNameAttribute>() : null);
			if (inspectorNameAttribute != null)
			{
				return "逃离玩法 【" + inspectorNameAttribute.displayName + "】";
			}
			return $"逃离玩法 【{actionType}】";
		}
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		bool flag = true;
		bool flag2 = true;
		switch (actionType)
		{
		case EActionType.CloseDoor:
			AddFlowInput("关闭储能室门", OnInitInput);
			break;
		case EActionType.SetReady:
			AddFlowInput("设置逃跑准备完成", OnInitInput);
			break;
		case EActionType.CameraAnimation:
			AddFlowInput("相机动画", OnInitInput);
			break;
		case EActionType.CameraShake:
			AddFlowInput("镜头震动", OnInitInput);
			flag2 = false;
			break;
		case EActionType.StartRun:
			AddFlowInput("开始逃离", OnInitInput);
			flag2 = false;
			break;
		case EActionType.ShowIndicator:
			AddFlowInput("显示指示器", OnInitInput);
			flag2 = false;
			break;
		case EActionType.ShowEnvironment:
			AddFlowInput("显示环境物件", OnInitInput);
			flag2 = false;
			break;
		case EActionType.FailTransfer:
			AddFlowInput("失败传送", OnInitInput);
			flag = false;
			flag2 = false;
			break;
		case EActionType.GetEntity:
			AddValueOutput("获取Entity", GetEntityHandle);
			flag = false;
			flag2 = false;
			break;
		case EActionType.IsReset:
			AddValueOutput("重置状态判断", GetIsReset);
			flag = false;
			flag2 = false;
			break;
		case EActionType.InputEnableSwitch:
			AddFlowInput("输入禁用或开启", OnInitInput);
			flag2 = false;
			break;
		case EActionType.RestartIndicator:
			AddFlowInput("重置指示器", OnInitInput);
			flag2 = false;
			break;
		case EActionType.WaitCutWorldEnd:
			AddFlowInput("等待场景Loading结束", OnInitInput);
			flag = false;
			break;
		}
		if (flag)
		{
			m_OnFlowRunOut = AddFlowOutput("执行时");
		}
		if (flag2)
		{
			m_OnFlowEndOut = AddFlowOutput("结束时");
		}
	}

	private FleeRun GetModule()
	{
		if (Playable == null)
		{
			MJLog.LogError("FleeRunNode OnStart Playable is null, graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return null;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("FleeRunNode OnStart PlayableModuleComponent is null, graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return null;
		}
		if (!component.TryGetPlayableModule<FleeRun>(out var module))
		{
			MJLog.LogError("FleeRunNode OnStart FleeRun is null, graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return null;
		}
		return module;
	}

	private void OnInitInput(Flow flow)
	{
		if (actionType == EActionType.WaitCutWorldEnd)
		{
			StartWaitCutWorldEnd();
			return;
		}
		FleeRun module = GetModule();
		if (module != null)
		{
			switch (actionType)
			{
			case EActionType.CloseDoor:
				module.OnCloseDoorEnd -= OnActionEnd;
				module.OnCloseDoorEnd += OnActionEnd;
				module.DoCloseDoor();
				break;
			case EActionType.SetReady:
				module.SetReady();
				OnActionEnd();
				break;
			case EActionType.CameraAnimation:
				module.OnCameraAnimEnd -= OnActionEnd;
				module.OnCameraAnimEnd += OnActionEnd;
				module.DoCameraAnimation();
				break;
			case EActionType.CameraShake:
				module.StartCameraShake();
				break;
			case EActionType.StartRun:
				module.DoStartRun();
				break;
			case EActionType.ShowIndicator:
				module.ShowIndicator();
				break;
			case EActionType.ShowEnvironment:
				module.ShowEnvironment();
				break;
			case EActionType.FailTransfer:
				module.DoFailTransfer();
				break;
			case EActionType.InputEnableSwitch:
				module.InputEnableSwitch(inputEnable.value);
				break;
			case EActionType.RestartIndicator:
				module.RestartIndicator();
				break;
			}
			OnActionRun();
		}
	}

	private void StartWaitCutWorldEnd()
	{
		if (!m_WaitingCutWorldEnd)
		{
			if (UIManager.IsPageHidden("loading"))
			{
				OnActionEnd();
				return;
			}
			m_WaitingCutWorldEnd = true;
			m_WaitCutWorldEndDeadline = Time.unscaledTime + 10f;
			UIManager.RegisterEvent(EUIStatus.Closed, OnLoadingUIClosed);
			StartUpdateRunning();
		}
	}

	private void OnLoadingUIClosed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != "loading"))
		{
			CompleteWaitCutWorldEnd();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_WaitingCutWorldEnd && Time.unscaledTime >= m_WaitCutWorldEndDeadline)
		{
			CompleteWaitCutWorldEnd();
		}
	}

	private void CompleteWaitCutWorldEnd()
	{
		if (m_WaitingCutWorldEnd)
		{
			ClearWaitCutWorldEnd();
			OnActionEnd();
		}
	}

	private void ClearWaitCutWorldEnd()
	{
		if (m_WaitingCutWorldEnd)
		{
			m_WaitingCutWorldEnd = false;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnLoadingUIClosed);
		}
		StopUpdateRunning();
	}

	protected override void OnNodeReset()
	{
		ClearWaitCutWorldEnd();
	}

	protected override void OnStop()
	{
		ClearWaitCutWorldEnd();
		base.OnStop();
	}

	private void OnActionRun()
	{
		m_OnFlowRunOut?.Call(Flow.New);
	}

	private void OnActionEnd()
	{
		m_OnFlowEndOut?.Call(Flow.New);
	}

	private EntityHandle GetEntityHandle()
	{
		if (string.IsNullOrEmpty(entityTag.value))
		{
			return null;
		}
		FleeRun module = GetModule();
		if (module == null)
		{
			return null;
		}
		EntityHandle result = null;
		List<WorldUnitInstanceComponent> list = AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Get();
		list.Clear();
		module.GetValidEntityComps(entityTag.value, list);
		using (List<WorldUnitInstanceComponent>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				result = enumerator.Current.entityHandle;
			}
		}
		AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Release(list);
		return result;
	}

	private bool GetIsReset()
	{
		return GetModule()?.IsReset ?? false;
	}
}
