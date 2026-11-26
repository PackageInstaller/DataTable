using System;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位以rootMotion移动")]
[Name("向指定目标持续以rootMotion移动", 0)]
[Icon("WheelchairMove", false, "")]
public class RMMove : ActionTask
{
	public enum MoveType
	{
		[InspectorName("非原地转,追赶")]
		chase,
		[InspectorName("原地转")]
		turnAround,
		[InspectorName("朝偏移点移动")]
		moveDirection
	}

	[Name("指定目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("移动类型", 0)]
	public MoveType moveType;

	[Name("持续时间", 0)]
	public BBParameter<float> duration;

	[ShowIf("moveType", 0, false)]
	[Name("左移动阈值", 0)]
	public BBParameter<float> leftThreshHold;

	[ShowIf("moveType", 0, false)]
	[Name("右移动阈值", 0)]
	public BBParameter<float> rightThreshHold;

	private bool isTurnAround = true;

	[ShowIf("moveType", 1, false)]
	[Name("旋转进度", 0)]
	public float normalizedTime = 0.9f;

	[Name("是否开启头部注视IK", 0)]
	public bool isLookAtIk;

	[ShowIf("isLookAtIk", 1, false)]
	[Name("lookAt目标", 0)]
	public BBParameter<EntityWrap> lookAtEntity;

	[Name("移动方向", 0)]
	public BBParameter<Vector3> direction;

	[ShowIf("moveType", 2, false)]
	[Name("强制走路", 0)]
	public bool isForceWalk;

	private DoMoveHandler m_moveHandler;

	private float lastPer = -1f;

	private float starPer;

	private float accumulativePer;

	private bool isLocomotionTrans;

	private bool maxFlag;

	private bool minFlag;

	private bool isBack;

	private readonly Action onKillMoveHandler;

	private MoveWithRootMotionBehavior m_moveWithRootMotionBehavior;

	public RMMove()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_moveWithRootMotionBehavior = null;
	}

	protected override void OnExecute()
	{
		Entity entity = targetEntity.value.entity.entity;
		if (entity == null)
		{
			EndAction();
		}
		m_moveHandler = base.entity.GetEntity<AliveEntity>().DoMoveRootMotion(GetPosition(), isHeatMapAvoid: false, entity?.BindHandle);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithAngularVelocity(0f);
		m_moveHandler.WithDirChangeSlerpTime(0f);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		MoveType moveType = this.moveType;
		if (moveType == MoveType.chase || moveType == MoveType.moveDirection)
		{
			m_moveHandler.WithTimer(duration.value);
			isTurnAround = false;
		}
		if (Vector3.Dot(entity.transform.position - base.entity.GetEntity<AliveEntity>().transform.position, base.entity.GetEntity<AliveEntity>().transform.forward) < 0f)
		{
			isBack = true;
		}
		m_moveWithRootMotionBehavior = m_moveHandler.GetSteeringBehavior<MoveWithRootMotionBehavior>() as MoveWithRootMotionBehavior;
		if (m_moveWithRootMotionBehavior != null)
		{
			m_moveWithRootMotionBehavior.RightThreshHold = rightThreshHold.value;
			m_moveWithRootMotionBehavior.LeftThreshHold = leftThreshHold.value;
			m_moveWithRootMotionBehavior.IsTurnAround = isTurnAround;
			m_moveWithRootMotionBehavior.IsForceWalk = isForceWalk;
			m_moveWithRootMotionBehavior.IsBack = isBack;
		}
		if (base.entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Locomotion")
		{
			isLocomotionTrans = true;
			starPer = base.entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.RunTimeProperty);
			maxFlag = false;
			minFlag = false;
		}
		else
		{
			isLocomotionTrans = false;
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
			return;
		}
		if (isLookAtIk && entity.GetEntity<AliveEntity>().data.aiProperty.targetEntity != lookAtEntity.value.entity)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(lookAtEntity.value.entity);
		}
		if (isTurnAround && moveType == MoveType.turnAround)
		{
			float num = entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.RunTimeProperty);
			if (!isLocomotionTrans)
			{
				if (Mathf.Approximately(num, 0f))
				{
					lastPer = num;
				}
				if (lastPer >= 0f)
				{
					float num2 = Mathf.Abs(num - lastPer);
					lastPer = num;
					accumulativePer += num2;
					if (accumulativePer >= normalizedTime)
					{
						EndAction();
					}
				}
			}
			else
			{
				float num3;
				if (num >= starPer)
				{
					num3 = num - starPer;
					if (minFlag)
					{
						maxFlag = true;
					}
				}
				else
				{
					num3 = 1f - starPer + num;
					minFlag = true;
				}
				if ((double)num3 >= 0.95 || (maxFlag && minFlag))
				{
					EndAction();
				}
			}
		}
		if (targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			EndAction();
		}
		else
		{
			Vector3 vector = targetEntity.value.entity.GetEntity<AliveEntity>().transform.position - entity.GetEntity<AliveEntity>().transform.position;
			if (isBack && Vector3.Angle(vector, entity.GetEntity<AliveEntity>().transform.forward) < 30f)
			{
				isBack = false;
			}
			Vector3 position = GetPosition();
			if (m_moveWithRootMotionBehavior != null && (position - m_moveWithRootMotionBehavior.Destination).sqrMagnitude > 0.01f)
			{
				m_moveWithRootMotionBehavior.ChangeDestination(position);
				m_moveWithRootMotionBehavior.IsBack = isBack;
			}
		}
		entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
	}

	protected override void OnStop()
	{
		lastPer = -1f;
		accumulativePer = 0f;
		maxFlag = false;
		minFlag = false;
		m_moveHandler?.Kill();
		entity.GetEntity<AliveEntity>().data.aiProperty.SetTargetEntity(null);
	}

	public override void OnDrawGizmosSelected()
	{
		Gizmos.DrawLine(entity.GetEntity<AliveEntity>().transform.position, GetPosition());
	}

	private Vector3 GetPosition()
	{
		Vector3 vector = Vector3.zero;
		AliveEntity aliveEntity = targetEntity.value.entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return entity.GetEntity<AliveEntity>().transform.position;
		}
		MoveType moveType = this.moveType;
		if (moveType == MoveType.chase || moveType == MoveType.turnAround || isBack)
		{
			vector = aliveEntity.transform.position;
		}
		else if (this.moveType == MoveType.moveDirection)
		{
			Quaternion quaternion = Quaternion.LookRotation(entity.GetEntity<AliveEntity>().transform.position - aliveEntity.transform.position);
			vector = aliveEntity.transform.position + quaternion * direction.value;
		}
		MountEntity mountEntity;
		if (aliveEntity is HeroEntity heroEntity)
		{
			mountEntity = ((heroEntity.data.mountPetEntity == null || !heroEntity.data.mountPetEntity.IsValid()) ? null : heroEntity.data.mountPetEntity.GetEntity<MountEntity>());
		}
		else
		{
			mountEntity = ((!(aliveEntity is MountEntity mountEntity2)) ? null : mountEntity2);
		}
		if (mountEntity != null && mountEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				return vector;
			}
			WorldSceneManager.GetPositionHeight(vector, out var height, out var waterDepth);
			if (height > float.MinValue)
			{
				float num = height;
				if (waterDepth > float.MinValue && waterDepth > 0f)
				{
					num += waterDepth;
				}
				vector.y = num;
			}
		}
		return vector;
	}
}
