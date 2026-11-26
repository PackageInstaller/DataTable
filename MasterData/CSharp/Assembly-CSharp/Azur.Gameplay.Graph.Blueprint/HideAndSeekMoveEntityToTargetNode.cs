using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫移动实体到目标点", 0)]
[Category("世界/玩法")]
[Description("移动实体到目标点，播放移动动作，等待移动完成")]
public class HideAndSeekMoveEntityToTargetNode : WorldUpdatableFlowNode
{
	private ValueInput<int> m_EntityPlayableId;

	private ValueInput<int> m_TargetPlayableId;

	private ValueInput<Vector3> m_TargetPosition;

	private ValueInput<bool> m_UseTargetPlayableId;

	private ValueInput<float> m_MoveSpeed;

	private ValueInput<float> m_Timeout;

	private FlowOutput m_MoveEndOutput;

	private FlowOutput m_FailOutput;

	private Flow m_flow;

	private DoMoveHandler m_MoveHandle;

	private PlayableObject m_EntityObj;

	private float m_ElapsedMovePointTime;

	private float m_TimeoutTime;

	private Vector3 m_Pos1;

	private Vector3 m_Pos2;

	private bool m_IsMoving;

	protected override void RegisterPorts()
	{
		m_MoveEndOutput = AddFlowOutput("移动完成");
		m_FailOutput = AddFlowOutput("失败");
		m_EntityPlayableId = AddValueInput<int>("实体PlayableID");
		m_UseTargetPlayableId = AddValueInput<bool>("使用目标PlayableID");
		m_TargetPlayableId = AddValueInput<int>("目标PlayableID");
		m_TargetPosition = AddValueInput<Vector3>("目标位置");
		m_MoveSpeed = AddValueInput<float>("移动速度");
		m_Timeout = AddValueInput<float>("超时时间(秒，0表示不限制)");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_flow = flow;
		m_IsMoving = false;
		m_ElapsedMovePointTime = 0f;
		m_TimeoutTime = ((m_Timeout.value > 0f) ? m_Timeout.value : float.MaxValue);
		m_EntityObj = GetPlayableById(m_EntityPlayableId.value);
		if (m_EntityObj == null)
		{
			m_FailOutput.Call(flow);
			return;
		}
		Vector3 targetPos;
		if (m_UseTargetPlayableId.value)
		{
			PlayableObject playableById = GetPlayableById(m_TargetPlayableId.value);
			if (playableById == null)
			{
				m_FailOutput.Call(flow);
				return;
			}
			targetPos = playableById.GetWorldPosition();
		}
		else
		{
			targetPos = m_TargetPosition.value;
		}
		StopAI(m_EntityObj.entity);
		MovePoint(m_EntityObj.entityHandle, targetPos);
		StartUpdateRunning();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsMoving)
		{
			m_ElapsedMovePointTime += deltaTime;
			if (m_ElapsedMovePointTime >= m_TimeoutTime)
			{
				MovePointEnd(isSuccess: false);
				return;
			}
			UpdatePointMove();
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

	private void MovePoint(EntityHandle aliveEntity, Vector3 targetPos)
	{
		m_Pos1 = aliveEntity.entity.data.GetPosition();
		m_Pos2 = targetPos;
		_ = m_Pos2 - m_Pos1;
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
		m_MoveHandle = m_EntityObj.entity.DoMoveToWorldPoint(pos);
		if (m_MoveHandle.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Walk, m_MoveSpeed.value);
		}
		m_MoveHandle.WithAutoFinish(autoFinish: true);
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

	private void MovePointEnd(bool isSuccess)
	{
		if (m_MoveHandle != null)
		{
			m_MoveHandle.Kill();
			m_MoveHandle = null;
		}
		m_IsMoving = false;
		m_ElapsedMovePointTime = 0f;
		StopUpdateRunning();
		if (isSuccess)
		{
			m_MoveEndOutput.Call(m_flow);
		}
		else
		{
			m_FailOutput.Call(m_flow);
		}
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}

	private void StopAI(Entity entity)
	{
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
	}
}
