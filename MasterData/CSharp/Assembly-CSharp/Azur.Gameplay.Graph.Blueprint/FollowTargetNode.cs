using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("NPC或奇波跟随玩家", 0)]
[Category("世界/通用/entity")]
[Description("与行为树的Action【跟随移动目标】功能相同")]
public class FollowTargetNode : BasePlayableObjNode
{
	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 1f;

	[Name("每隔多久重新寻路", 0)]
	public float findPathInterval = 0.5f;

	[RequiredField]
	private ValueInput<EntityHandle> targetEntity;

	private FlowInput m_FlowIn;

	private FlowOutput m_FlowOut;

	private FlowOutput m_FlowComplete;

	private DoMoveHandler m_MoveHandler;

	public override bool autoStartUpdateRunningOnStart => true;

	protected override void RegisterPorts()
	{
		m_FlowIn = AddFlowInput("In", OnFlowInput);
		m_FlowOut = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
		targetEntity = AddValueInput<EntityHandle>("跟随目标Entity");
	}

	private void OnFlowInput(Flow f)
	{
		m_FlowOut.Call(f);
		if (targetEntity.value.entity == null || targetEntity.value.entity.transform == null)
		{
			MJLog.LogError("跟随目标为空！", ELogModule.Playable);
			return;
		}
		Entity entity = GetSubObject()?.entityHandle.entity;
		Vector3 point = targetEntity.value.entity.transform.position;
		if (entity is MonsterEntity || entity is NpcEntity)
		{
			entity.data.animator.CrossFade("Idle");
			m_MoveHandler = this.entity.GetEntity<AliveEntity>().DoMoveToWorldPoint(point);
			m_MoveHandler.WithAutoFinish(autoFinish: false);
			m_MoveHandler.WithAngularVelocity(0f);
			m_MoveHandler.WithDirChangeSlerpTime(0f);
			if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.NearWaypointThresh = precision;
				worldPathMoveBehavior.FindPathInternalTime = findPathInterval * 1000f;
				worldPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.GetValue(), moveSpeed.GetValue());
			}
		}
		else
		{
			MJLog.LogError("当前entity无法跟随！");
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.transform == null || !m_MoveHandler.IsValid)
		{
			OnEndPlay(isFinished: false);
			return;
		}
		Vector3 vector = targetEntity.value.entity.transform.position;
		if (Vector3.Distance(entity.GetEntity<AliveEntity>().transform.position, vector) > precision)
		{
			if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.Destination = vector;
				worldPathMoveBehavior.TriggerFindPath();
			}
		}
		else
		{
			OnEndPlay(isFinished: false);
		}
	}

	protected override void OnStop()
	{
		OnEndPlay(isFinished: false);
		base.OnStop();
	}

	private void OnEndPlay(bool isFinished)
	{
		m_MoveHandler?.Kill();
		m_MoveHandler = null;
		if (isFinished)
		{
			m_FlowComplete.Call(Flow.New);
		}
	}
}
