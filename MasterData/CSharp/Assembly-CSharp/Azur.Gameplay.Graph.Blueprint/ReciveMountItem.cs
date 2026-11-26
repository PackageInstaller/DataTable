using Azur.Gameplay.Dungeon;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldPlayable.CommonMountItem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("接收挂载物体", 0)]
[Category("世界/通用/表现")]
[Description("接收玩家身上对应spawnerId的全部挂载物体，以物件StateStep记录累计提交数量；保存进度默认关闭，开启后同步进度到服务端")]
public class ReciveMountItem : WorldFlowNode
{
	private FlowInput m_SubmitInput;

	private FlowOutput m_Out;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	private FlowOutput m_CompleteOutput;

	private ValueInput<int> m_SpawnerId;

	private ValueInput<float> m_FlyDuration;

	private ValueInput<float> m_Scale;

	private ValueInput<int> m_RequiredCount;

	private ValueInput<Vector3> m_EndPosition;

	private ValueInput<float> m_FadeDuration;

	private ValueInput<bool> m_SaveProgress;

	private ICommonStateBinder m_StateBinder;

	private bool m_LastSuccess;

	private Flow m_PendingFlow;

	private bool m_HasPendingFlow;

	protected override void RegisterPorts()
	{
		m_SubmitInput = AddFlowInput("提交", OnSubmit);
		m_Out = AddFlowOutput("Out");
		m_SuccessOutput = AddFlowOutput("提交成功");
		m_FailOutput = AddFlowOutput("提交失败");
		m_CompleteOutput = AddFlowOutput("全部完成");
		m_SpawnerId = AddValueInput<int>("SpawnerId");
		m_FlyDuration = AddValueInput<float>("飞行时长").SetDefaultAndSerializedValue(0.8f);
		m_FadeDuration = AddValueInput<float>("淡入淡出时长").SetDefaultAndSerializedValue(1f);
		m_Scale = AddValueInput<float>("缩放").SetDefaultAndSerializedValue(1f);
		m_RequiredCount = AddValueInput<int>("需要数量");
		m_EndPosition = AddValueInput<Vector3>("结束位置");
		m_SaveProgress = AddValueInput<bool>("保存进度").SetDefaultAndSerializedValue(v: false);
		AddValueOutput("已提交数量", GetSubmittedCount);
		AddValueOutput("剩余数量", GetRemainingCount);
		AddValueOutput("本次成功", () => m_LastSuccess);
		AddValueOutput("已完成", () => IsComplete());
	}

	protected override void OnStart()
	{
		m_StateBinder = GraphHelper.GetGraphContinerObjectId(entity, graphTarget);
	}

	protected override void OnStop()
	{
		m_StateBinder = null;
		m_LastSuccess = false;
		m_HasPendingFlow = false;
	}

	private void OnSubmit(Flow f)
	{
		int value = m_SpawnerId.value;
		float flyDuration = ((m_FlyDuration.value > 0f) ? m_FlyDuration.value : 0.8f);
		float scale = ((m_Scale.value > 0f) ? m_Scale.value : 1f);
		float fadeDuration = ((m_FadeDuration.value > 0f) ? m_FadeDuration.value : 0f);
		Vector3 value2 = m_EndPosition.value;
		m_PendingFlow = f;
		m_HasPendingFlow = true;
		if (m_StateBinder == null)
		{
			OnUnmountAllResult(success: false, 0);
			return;
		}
		float? targetYaw = (graph?.entity?.entity?.transform)?.eulerAngles.y;
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr?.GetDungeonPlayingManager();
		if (dungeonPlayingManager == null)
		{
			OnUnmountAllResult(success: false, 0);
			return;
		}
		CommonMountItemManager orCreateComponent = dungeonPlayingManager.GetOrCreateComponent<CommonMountItemManager>();
		if (orCreateComponent == null)
		{
			OnUnmountAllResult(success: false, 0);
		}
		else
		{
			orCreateComponent.UnmountAll(value, value2, flyDuration, scale, OnUnmountAllResult, fadeDuration, targetYaw);
		}
	}

	private void OnUnmountAllResult(bool success, int submittedCount)
	{
		if (!m_HasPendingFlow)
		{
			return;
		}
		Flow pendingFlow = m_PendingFlow;
		m_HasPendingFlow = false;
		m_LastSuccess = success;
		if (success && !m_StateBinder.StateComplete)
		{
			m_StateBinder.SetStep(m_StateBinder.StateStep + submittedCount);
			if (m_SaveProgress.value)
			{
				PuzzleHelper.SyncPuzzleState(m_StateBinder, entity.entity.data.entityId);
			}
		}
		m_Out.Call(pendingFlow);
		if (success)
		{
			if (IsComplete())
			{
				m_CompleteOutput.Call(pendingFlow);
			}
			else
			{
				m_SuccessOutput.Call(pendingFlow);
			}
		}
		else
		{
			m_FailOutput.Call(pendingFlow);
		}
	}

	private int GetSubmittedCount()
	{
		if (m_StateBinder == null)
		{
			return 0;
		}
		if (!m_StateBinder.StateComplete)
		{
			return m_StateBinder.StateStep;
		}
		return m_RequiredCount.value;
	}

	private int GetRemainingCount()
	{
		return Mathf.Max(0, m_RequiredCount.value - GetSubmittedCount());
	}

	private bool IsComplete()
	{
		return GetRemainingCount() <= 0;
	}
}
