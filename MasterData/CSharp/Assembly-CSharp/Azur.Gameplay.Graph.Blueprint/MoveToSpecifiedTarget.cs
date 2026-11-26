using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("NPC或奇波移动到指定位置(DEMO)", 0)]
public class MoveToSpecifiedTarget : BasePlayableFlowNode
{
	private FlowOutput m_OutPut;

	private FlowOutput m_CompleteOutPut;

	private ValueInput<bool> m_Move;

	private ValueInput<bool> m_Stop;

	private ValueInput<int> m_Speed;

	private ValueInput<int> m_SubObjectIndex;

	private ValueInput<int> m_SubTargetObjectIndex;

	private ValueInput<MoveType> m_MoveType;

	private ValueInput<bool> m_PrecisePosCorrectionEnabled;

	private ValueInput<float> m_PrecisePosCorrectionDistance;

	private ValueInput<float> m_PrecisePosCorrectionDuration;

	private DoMoveHandler m_MoveHandler;

	private MovePostPipeline m_MovePostPipeline;

	private bool m_IsMoving;

	private bool m_LastMoveFlag;

	private bool m_LastStopFlag;

	private int m_LastMoveEntityId;

	private int m_LastTargetEntityId;

	public PlayableObject SubObject => Playable?.FindPlayableObject(m_SubObjectIndex.value);

	public PlayableObject SubTargetObject => Playable?.FindPlayableObject(m_SubTargetObjectIndex.value);

	protected override void RegisterPorts()
	{
		m_OutPut = AddFlowOutput("Out");
		m_CompleteOutPut = AddFlowOutput("Complete");
		AddFlowInput("In", OnFlowInput);
		m_Move = AddValueInput<bool>("移动");
		m_Stop = AddValueInput<bool>("停止");
		m_Speed = AddValueInput<int>("移动速度");
		m_MoveType = AddValueInput<MoveType>("移动类型");
		m_SubObjectIndex = AddValueInput<int>("移动对象");
		m_SubTargetObjectIndex = AddValueInput<int>("目标对象");
		m_PrecisePosCorrectionEnabled = AddValueInput<bool>("开启精确到点");
		m_PrecisePosCorrectionDistance = AddValueInput<float>("精确到点修正距离");
		m_PrecisePosCorrectionDuration = AddValueInput<float>("精确到点修正时长");
	}

	private void OnFlowInput(Flow flow)
	{
		flowGraph.StartRunning(this);
		m_OutPut.Call(flow);
	}

	protected override void OnStop()
	{
		StopMoveInternal(callComplete: false);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_Stop.value)
		{
			flowGraph.StopRunning(this);
			return;
		}
		int num = ((SubObject != null) ? SubObject.entityId : 0);
		int num2 = ((SubTargetObject != null) ? SubTargetObject.entityId : 0);
		if (num == 0)
		{
			return;
		}
		bool flag = m_Move != null && m_Move.value;
		bool flag2 = m_Stop != null && m_Stop.value;
		if (flag2 && !m_LastStopFlag)
		{
			StopMoveInternal(callComplete: true);
		}
		m_LastStopFlag = flag2;
		bool flag3 = m_IsMoving && (num != m_LastMoveEntityId || num2 != m_LastTargetEntityId);
		if ((flag && !m_LastMoveFlag) | flag3)
		{
			TryStartMove(num, num2);
		}
		m_LastMoveFlag = flag;
		if (!m_IsMoving || m_MoveHandler == null)
		{
			flowGraph.StopRunning(this);
			return;
		}
		if (!TryGetAliveEntity(num, out var _) || !TryGetAliveEntity(num2, out var aliveEntity2))
		{
			StopMoveInternal(callComplete: true);
			return;
		}
		Vector3 vector = aliveEntity2.data.GetPosition();
		if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.Destination = vector;
			if (ShouldCheckPreciseCorrection())
			{
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionTarget", vector);
			}
			if (worldPathMoveBehavior.IsInStuck())
			{
				m_MoveHandler.Kill();
				StopMoveInternal(callComplete: true);
				return;
			}
			if (worldPathMoveBehavior.FindPathState == WorldPathMoveBehavior.EFindPathState.Fail)
			{
				m_MoveHandler.Kill();
				StopMoveInternal(callComplete: true);
				return;
			}
		}
		if (ShouldCheckPreciseCorrection())
		{
			if (CheckPreciseCorrection())
			{
				StopMoveInternal(callComplete: true);
			}
		}
		else if (!m_MoveHandler.IsValid || m_MoveHandler.IsFinish())
		{
			StopMoveInternal(callComplete: true);
		}
	}

	private bool TryGetAliveEntity(int entityId, out AliveEntity aliveEntity)
	{
		aliveEntity = null;
		if (entityId <= 0)
		{
			return false;
		}
		EntityHandle entityHandle = EntityManager.GetEntity(entityId);
		if (entityHandle == null || entityHandle.entity == null)
		{
			return false;
		}
		aliveEntity = entityHandle.entity as AliveEntity;
		return aliveEntity != null;
	}

	private void TryStartMove(int moveEntityId, int targetEntityId)
	{
		StopMoveInternal(callComplete: false);
		if (!TryGetAliveEntity(moveEntityId, out var aliveEntity) || !TryGetAliveEntity(targetEntityId, out var aliveEntity2))
		{
			return;
		}
		if (aliveEntity.movementProvider == null)
		{
			MJLog.LogError("[MoveToSpecifiedTarget] movementProvider为null,检查子对象是否不可移动: {0}", moveEntityId, ELogModule.Graph);
		}
		Vector3 vector = aliveEntity2.data.GetPosition();
		DoMoveSystem.PostPipelineType ppType = ((aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) ? DoMoveSystem.PostPipelineType.Air : DoMoveSystem.PostPipelineType.World);
		m_MoveHandler = aliveEntity.DoMoveToWorldPoint(vector, isCloseRVO: false, null, ppType);
		if (m_MoveHandler == null)
		{
			return;
		}
		m_MoveHandler.WithHandlerAutoFinish(autoFinish: false);
		m_MoveHandler.WithAutoFinish(autoFinish: true);
		if (m_PrecisePosCorrectionEnabled != null && m_PrecisePosCorrectionEnabled.value)
		{
			m_MovePostPipeline = m_MoveHandler.GetPostPipeline();
			if (m_MovePostPipeline != null)
			{
				m_MovePostPipeline.requirePreciseDestination = true;
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionTarget", vector);
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionDistance", m_PrecisePosCorrectionDistance?.value ?? 1.4f);
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionDuration", m_PrecisePosCorrectionDuration?.value ?? 1.5f);
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionCurve", AnimationCurve.Linear(0f, 0f, 1f, 1f));
			}
		}
		if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.Destination = vector;
			worldPathMoveBehavior.NearWaypointThresh = 0.1f;
			worldPathMoveBehavior.FindPathInternalTime = 3000f;
			worldPathMoveBehavior.StuckMaxTime = 5f;
			worldPathMoveBehavior.AutoChangeThreshold = false;
			int num = ((m_Speed != null) ? m_Speed.value : 0);
			if (num > 0)
			{
				worldPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Custom, num);
			}
			else
			{
				EWorldMoveSpeedType type = ((m_MoveType != null && m_MoveType.value == MoveType.Run) ? EWorldMoveSpeedType.Run : EWorldMoveSpeedType.Walk);
				worldPathMoveBehavior.SetWorldMoveSpeed(type);
			}
		}
		m_IsMoving = true;
		m_LastMoveEntityId = moveEntityId;
		m_LastTargetEntityId = targetEntityId;
	}

	private void StopMoveInternal(bool callComplete)
	{
		m_MoveHandler?.Kill();
		m_MoveHandler = null;
		m_MovePostPipeline?.ResetPreciseCorrection();
		m_MovePostPipeline = null;
		bool isMoving = m_IsMoving;
		m_IsMoving = false;
		if (callComplete & isMoving)
		{
			flowGraph.StopRunning(this);
			m_CompleteOutPut?.Call(Flow.New);
		}
	}

	private bool ShouldCheckPreciseCorrection()
	{
		if (m_PrecisePosCorrectionEnabled != null && m_PrecisePosCorrectionEnabled.value)
		{
			return m_MovePostPipeline != null;
		}
		return false;
	}

	private bool CheckPreciseCorrection()
	{
		if (m_MovePostPipeline == null)
		{
			return false;
		}
		return m_MovePostPipeline.precisePosCorrectionState == MovePostPipeline.EPrecisePosCorrectionState.Finished;
	}
}
