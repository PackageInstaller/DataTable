using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫乌咪进箱子", 0)]
[Category("世界/玩法")]
[Description("初始化躲猫猫玩法，让乌咪移动到目标箱子位置")]
public class HideAndSeekEnterBoxNode : WorldUpdatableFlowNode
{
	private ValueInput<string> m_SeekTargetTags;

	private ValueInput<int> m_HidBoxId;

	private ValueInput<float> m_TargetMoveSpeed;

	private ValueInput<float> m_MoveEndTime;

	private FlowOutput m_EnterEndOutput;

	private FlowOutput m_FailOutput;

	private Flow m_flow;

	private int m_HidePlayableId;

	private DoMoveHandler m_MoveHandle;

	private float m_ElapsedMovePointTime;

	private float m_MovePointLimitTime = 10f;

	private float m_MoveEndRunningTime;

	private Vector3 m_Pos1;

	private Vector3 m_Pos2;

	private bool m_IsMoving;

	private bool m_IsWaiting;

	protected override void RegisterPorts()
	{
		m_EnterEndOutput = AddFlowOutput("进入完成");
		m_FailOutput = AddFlowOutput("失败");
		m_SeekTargetTags = AddValueInput<string>("躲藏对象Tag");
		m_HidBoxId = AddValueInput<int>("隐藏的箱子ID");
		m_TargetMoveSpeed = AddValueInput<float>("移动到目标箱子速度");
		m_MoveEndTime = AddValueInput<float>("移动结束停顿时间");
		AddValueOutput("躲藏对象ID", () => m_HidePlayableId);
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_flow = flow;
		m_IsMoving = false;
		m_IsWaiting = false;
		m_ElapsedMovePointTime = 0f;
		m_MoveEndRunningTime = 0f;
		m_MovePointLimitTime = 10f;
		List<PlayableObject> playable = GetPlayable(m_SeekTargetTags.value);
		if (playable == null || playable.Count == 0)
		{
			m_FailOutput.Call(flow);
			return;
		}
		m_HidePlayableId = playable.get_Item(0).id;
		PlayableObject playableById = GetPlayableById(m_HidePlayableId);
		PlayableObject playableById2 = GetPlayableById(m_HidBoxId.value);
		if (playableById == null || playableById2 == null)
		{
			m_FailOutput.Call(flow);
			return;
		}
		StopAI(playableById.entity);
		MovePoint(playableById.entityHandle, playableById2.GetWorldPosition());
		StartUpdateRunning();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsWaiting)
		{
			m_MoveEndRunningTime += deltaTime;
			if (m_MoveEndRunningTime >= m_MoveEndTime.value)
			{
				m_IsWaiting = false;
				m_MoveEndRunningTime = 0f;
				StopUpdateRunning();
				m_EnterEndOutput.Call(m_flow);
			}
		}
		else if (m_IsMoving)
		{
			if (m_ElapsedMovePointTime >= m_MovePointLimitTime)
			{
				MovePointEnd(isSuccess: false);
			}
			else
			{
				m_ElapsedMovePointTime += deltaTime;
				UpdatePointMove();
			}
			UpdateMovePos();
		}
	}

	protected override void OnStop()
	{
		if (m_MoveHandle != null)
		{
			m_MoveHandle.Kill();
			m_MoveHandle = null;
		}
		StopUpdateRunning();
	}

	private void StopAI(Entity entity)
	{
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
	}

	private List<PlayableObject> GetPlayable(string tag)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObjects(tag);
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}

	private void MovePoint(EntityHandle aliveEntity, Vector3 targetPos)
	{
		m_Pos1 = aliveEntity.entity.data.GetPosition();
		m_Pos2 = targetPos;
		m_MovePointLimitTime = (m_Pos2 - m_Pos1).magnitude / m_TargetMoveSpeed.value;
		m_IsMoving = true;
	}

	private void UpdatePointMove()
	{
		MovePos(m_Pos2);
	}

	private void MovePos(Vector3 pos)
	{
		if (m_MoveHandle != null)
		{
			m_MoveHandle.Kill();
		}
		PlayableObject playableById = GetPlayableById(m_HidePlayableId);
		if (playableById != null)
		{
			m_MoveHandle = playableById.entity.DoMoveToWorldPoint(pos);
			if (m_MoveHandle.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Walk, m_TargetMoveSpeed.value);
			}
			m_MoveHandle.WithAutoFinish(autoFinish: true);
		}
	}

	private void MovePointEnd(bool isSuccess)
	{
		SetGameObjectAction(m_SeekTargetTags.value, isAction: false);
		if (m_MoveHandle != null)
		{
			m_MoveHandle.Kill();
			m_MoveHandle = null;
		}
		m_IsMoving = false;
		m_ElapsedMovePointTime = 0f;
		m_MoveEndRunningTime = 0f;
		m_IsWaiting = true;
	}

	private void UpdateMovePos()
	{
		if (m_MoveHandle != null)
		{
			if (!m_MoveHandle.IsValid)
			{
				MovePointEnd(isSuccess: false);
			}
			else if (m_MoveHandle.IsFinish())
			{
				MovePointEnd(isSuccess: true);
			}
		}
	}

	private void SetGameObjectAction(string tag, bool isAction)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		List<PlayableObject> list = playableUnit.FindPlayableObjects(tag);
		if (list != null && list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				AzurWorld.visbleMgr.SetEntityVisible(isAction, list.get_Item(i).entityId, EEntityHideSource.PlayablePreloadHide);
			}
		}
	}
}
