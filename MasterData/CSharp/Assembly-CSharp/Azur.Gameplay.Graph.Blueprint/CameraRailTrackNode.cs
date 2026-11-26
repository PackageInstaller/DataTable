using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("相机轨道操作", 0)]
[Category("世界/通用/相机")]
[Description("控制玩法相机的 RailTrack 轨道启停与速度设置，自动处理轨道绑定")]
public class CameraRailTrackNode : WorldFlowNode
{
	public enum EMoveMode
	{
		[Name("单个", 0)]
		Single,
		[Name("连续", 0)]
		Sequential,
		[Name("步进-自动index++", 0)]
		Manual
	}

	[Name("移动模式", 0)]
	[Description("Single=单条轨道; Sequential=到达后自动切下一条; Manual=到达后等待下次Start再切下一条")]
	public BBParameter<EMoveMode> moveMode = new BBParameter<EMoveMode>(EMoveMode.Single);

	[Name("轨道组配置ID", 0)]
	public BBParameter<int> groupId;

	[Name("轨道索引", 0)]
	public BBParameter<int> railIndex = new BBParameter<int>(0);

	[Name("起始进度", 0)]
	public BBParameter<float> startProgress = new BBParameter<float>(0f);

	[Name("速度倍率", 0)]
	public BBParameter<float> speedRatio = new BBParameter<float>(1f);

	[Name("旋转偏转", 0)]
	public BBParameter<ERailViewDirection> viewDirection = new BBParameter<ERailViewDirection>(ERailViewDirection.None);

	[Name("挂接目标Transform", 0)]
	public BBParameter<Transform> targetTransform;

	[Name("挂接目标", 0)]
	private ValueInput<EntityHandle> m_Target;

	private FlowOutput m_Out;

	private FlowOutput m_OnArrived;

	private FlowOutput m_OnAllCompleted;

	private FlowOutput m_OnControlPointArrived;

	private Flow m_CachedFlow;

	private bool m_WaitingArrival;

	private bool m_HasRun;

	private int m_CurrentSeqIndex;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_OnControlPointArrived = AddFlowOutput("控制点到达");
		m_OnArrived = AddFlowOutput("轨道到达");
		m_OnAllCompleted = AddFlowOutput("全部轨道完成");
		AddFlowInput("切镜准备", OnPrepareCameraInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("停止", OnStopInput);
		AddFlowInput("暂停", OnPauseInput);
		AddFlowInput("恢复", OnResumeInput);
		AddFlowInput("刷新速度倍率", OnRefreshSpeedRatioInput);
		m_Target = AddValueInput<EntityHandle>("挂接目标");
	}

	private RailTrackComponent GetRail()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.WorldCommon);
		if (tactics == null)
		{
			MJLog.LogError("CameraRailTrackNode tactics is null", ELogModule.CameraPlay);
			return null;
		}
		return tactics.AddOrGetCameraComponent<RailTrackComponent>(null);
	}

	private Transform ResolveTargetTransform()
	{
		if (targetTransform != null)
		{
			Transform value = targetTransform.GetValue();
			if (value != null)
			{
				return value;
			}
		}
		return m_Target.value?.entity?.transform.GetRawTransform();
	}

	private void OnStartInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		CleanupCallbacks(rail);
		int num = ((moveMode.value != EMoveMode.Sequential) ? ((moveMode.value != EMoveMode.Manual) ? railIndex.value : m_CurrentSeqIndex) : 0);
		if (!rail.BindByGroupId(groupId.value, num))
		{
			MJLog.LogError("CameraRailTrackNode bind failed, groupId={0} railIndex={1}", groupId.value, num, ELogModule.CameraPlay);
			m_Out.Call(f);
			return;
		}
		if (moveMode.value == EMoveMode.Manual && num >= rail.GetRailCount())
		{
			m_OnAllCompleted.Call(f);
			m_Out.Call(f);
			return;
		}
		rail.SetEnable(isEnable: true);
		rail.SetSpeedRatio(speedRatio.value);
		rail.SetViewDirection(viewDirection.value);
		m_CachedFlow = f;
		m_WaitingArrival = true;
		m_HasRun = true;
		m_CurrentSeqIndex = num;
		rail.runtimeRail?.onCompleted.Add(OnRailCompleted);
		rail.runtimeRail?.onChangeControl.Add(OnControlPointArrived);
		float progress = ((moveMode.value == EMoveMode.Manual && m_CurrentSeqIndex > 0) ? 0f : startProgress.value);
		rail.Start(progress);
		m_Out.Call(f);
	}

	private void OnStopInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		CleanupCallbacks(rail);
		rail.Stop();
		rail.SetEnable(isEnable: false);
		m_HasRun = false;
		m_CurrentSeqIndex = 0;
		m_Out.Call(f);
	}

	private void OnPauseInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		rail.Pause();
		m_Out.Call(f);
	}

	private void OnResumeInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		rail.Resume();
		m_Out.Call(f);
	}

	private void OnRefreshSpeedRatioInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		rail.SetSpeedRatio(speedRatio.value);
		m_Out.Call(f);
	}

	private void OnPrepareCameraInput(Flow f)
	{
		RailTrackComponent rail = GetRail();
		if (rail == null)
		{
			m_Out.Call(f);
			return;
		}
		if (!rail.BindByGroupId(groupId.value, railIndex.value))
		{
			MJLog.LogError("CameraRailTrackNode prepare failed, groupId={0} railIndex={1}", groupId.value, railIndex.value, ELogModule.CameraPlay);
			m_Out.Call(f);
			return;
		}
		rail.SetViewDirection(viewDirection.value);
		Transform transform = ResolveTargetTransform();
		if (transform != null)
		{
			float value = startProgress.value;
			transform.SetPositionAndRotation(rail.GetPositionAtProgress(value), rail.GetRotationAtProgress(value));
		}
		rail.SetEnable(isEnable: true);
		rail.Start(startProgress.value);
		rail.Stop();
		rail.WorldUpdate(0f);
		m_HasRun = true;
		m_Out.Call(f);
	}

	private void OnRailCompleted(int railId)
	{
		RailTrackComponent railTrackComponent = CameraManager.GetTactics()?.GetCameraComponent<RailTrackComponent>();
		if (railTrackComponent == null || !m_WaitingArrival)
		{
			return;
		}
		railTrackComponent.runtimeRail?.onCompleted.Remove(OnRailCompleted);
		m_OnArrived.Call(m_CachedFlow);
		if (moveMode.value == EMoveMode.Manual)
		{
			m_CurrentSeqIndex++;
			m_WaitingArrival = false;
		}
		else if (moveMode.value == EMoveMode.Sequential)
		{
			m_CurrentSeqIndex++;
			if (m_CurrentSeqIndex >= railTrackComponent.GetRailCount())
			{
				m_WaitingArrival = false;
				m_OnAllCompleted.Call(m_CachedFlow);
			}
			else if (!railTrackComponent.BindByGroupId(groupId.value, m_CurrentSeqIndex))
			{
				m_WaitingArrival = false;
				m_OnAllCompleted.Call(m_CachedFlow);
			}
			else
			{
				railTrackComponent.runtimeRail?.onCompleted.Add(OnRailCompleted);
				railTrackComponent.runtimeRail?.onChangeControl.Add(OnControlPointArrived);
				railTrackComponent.Start();
			}
		}
		else
		{
			m_WaitingArrival = false;
		}
	}

	private void CleanupCallbacks(RailTrackComponent rail)
	{
		m_WaitingArrival = false;
		rail.runtimeRail?.onCompleted.Remove(OnRailCompleted);
		rail.runtimeRail?.onChangeControl.Remove(OnControlPointArrived);
	}

	private void OnControlPointArrived(int railId, int controlPointId)
	{
		if (m_WaitingArrival)
		{
			m_OnControlPointArrived.Call(m_CachedFlow);
		}
	}

	protected override void OnStop()
	{
		if (m_HasRun)
		{
			RailTrackComponent railTrackComponent = CameraManager.GetTactics()?.GetCameraComponent<RailTrackComponent>();
			if (railTrackComponent != null)
			{
				CleanupCallbacks(railTrackComponent);
				railTrackComponent.Stop();
				railTrackComponent.SetEnable(isEnable: false);
			}
			m_WaitingArrival = false;
			m_HasRun = false;
			m_CurrentSeqIndex = 0;
		}
	}
}
