using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("相机Dolly轨道操作", 0)]
[Category("世界/通用/相机")]
[Description("驱动 WorldCommonCamera 上的 DollyTrackComponent：启停、速度、路径位置/偏移、过渡，并输出路点经过与过渡完成回调")]
public class CameraDollyTrackNode : WorldFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OnTargetPointPassed;

	private FlowOutput m_OnTransitionCompleted;

	private ValueInput<float> m_Speed;

	private ValueInput<float> m_PathPosition;

	private ValueInput<Vector3> m_PathOffset;

	private ValueInput<float> m_TransitionTime;

	private Flow m_CachedFlow;

	private bool m_HasRun;

	private bool m_CallbackRegistered;

	private DollyTrackComponent m_CallbackDolly;

	private int m_PassedPointIndex;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_OnTargetPointPassed = AddFlowOutput("目标点经过");
		m_OnTransitionCompleted = AddFlowOutput("过渡完成");
		m_Speed = AddValueInput<float>("速度").SetDefaultAndSerializedValue(0f);
		m_PathPosition = AddValueInput<float>("路径位置").SetDefaultAndSerializedValue(0f);
		m_PathOffset = AddValueInput<Vector3>("路径偏移").SetDefaultAndSerializedValue(Vector3.zero);
		m_TransitionTime = AddValueInput<float>("过渡时间").SetDefaultAndSerializedValue(1f);
		AddFlowInput("启用", OnEnableInput);
		AddFlowInput("禁用", OnDisableInput);
		AddFlowInput("设置速度", OnSetSpeedInput);
		AddFlowInput("设置路径位置", OnSetPathPositionInput);
		AddFlowInput("设置路径偏移", OnSetPathOffsetInput);
		AddFlowInput("开始过渡", OnStartTransitionInput);
		AddFlowInput("停止过渡", OnStopTransitionInput);
		AddValueOutput("目标点Index", () => m_PassedPointIndex);
	}

	private DollyTrackComponent GetDolly()
	{
		if (!(CameraManager.GetTactics(ECameraType.WorldCommon) is WorldCommonCameraTacticsManager worldCommonCameraTacticsManager))
		{
			MJLog.LogError("CameraDollyTrackNode world common tactics is null", ELogModule.CameraPlay);
			return null;
		}
		DollyTrackComponent cameraComponent = worldCommonCameraTacticsManager.GetCameraComponent<DollyTrackComponent>();
		if (cameraComponent == null)
		{
			MJLog.LogError("CameraDollyTrackNode DollyTrackComponent is null", ELogModule.CameraPlay);
		}
		return cameraComponent;
	}

	private void PrepareRun(DollyTrackComponent dolly, Flow f)
	{
		m_CachedFlow = f;
		m_HasRun = true;
		RegisterCallbacks(dolly);
	}

	private void OnEnableInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		PrepareRun(dolly, f);
		dolly.SetEnable(isEnable: true);
		m_Out.Call(f);
	}

	private void OnDisableInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		CleanupCallbacks(dolly);
		dolly.SetEnable(isEnable: false);
		m_HasRun = false;
		m_Out.Call(f);
	}

	private void OnSetSpeedInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		dolly.SetSpeed(m_Speed.value);
		m_Out.Call(f);
	}

	private void OnSetPathPositionInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		dolly.SetPathPosition(m_PathPosition.value);
		m_Out.Call(f);
	}

	private void OnSetPathOffsetInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		dolly.SetPathOffset(m_PathOffset.value);
		m_Out.Call(f);
	}

	private void OnStartTransitionInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		PrepareRun(dolly, f);
		dolly.StartTransition(m_PathPosition.value, m_PathOffset.value, m_TransitionTime.value);
		m_Out.Call(f);
	}

	private void OnStopTransitionInput(Flow f)
	{
		DollyTrackComponent dolly = GetDolly();
		if (dolly == null)
		{
			m_Out.Call(f);
			return;
		}
		dolly.StopTransition();
		m_Out.Call(f);
	}

	private void RegisterCallbacks(DollyTrackComponent dolly)
	{
		if (dolly != null && (!m_CallbackRegistered || m_CallbackDolly != dolly))
		{
			if (m_CallbackRegistered)
			{
				CleanupCallbacks(m_CallbackDolly);
			}
			dolly.onTargetPointPassed += OnTargetPointPassed;
			dolly.onTransitionCompleted += OnTransitionCompleted;
			m_CallbackDolly = dolly;
			m_CallbackRegistered = true;
		}
	}

	private void CleanupCallbacks(DollyTrackComponent dolly)
	{
		if (m_CallbackRegistered)
		{
			DollyTrackComponent dollyTrackComponent = m_CallbackDolly ?? dolly;
			if (dollyTrackComponent != null)
			{
				dollyTrackComponent.onTargetPointPassed -= OnTargetPointPassed;
				dollyTrackComponent.onTransitionCompleted -= OnTransitionCompleted;
			}
			m_CallbackDolly = null;
			m_CallbackRegistered = false;
		}
	}

	private void OnTargetPointPassed(int pointIndex)
	{
		m_PassedPointIndex = pointIndex;
		m_OnTargetPointPassed.Call(m_CachedFlow);
	}

	private void OnTransitionCompleted()
	{
		m_OnTransitionCompleted.Call(m_CachedFlow);
	}

	protected override void OnStop()
	{
		if (m_HasRun)
		{
			DollyTrackComponent dollyTrackComponent = (CameraManager.GetTactics(ECameraType.WorldCommon) as WorldCommonCameraTacticsManager)?.GetCameraComponent<DollyTrackComponent>();
			if (dollyTrackComponent != null)
			{
				CleanupCallbacks(dollyTrackComponent);
				dollyTrackComponent.SetEnable(isEnable: false);
			}
			else
			{
				CleanupCallbacks(m_CallbackDolly);
			}
			m_HasRun = false;
		}
	}
}
