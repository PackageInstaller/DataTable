using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("浮游炮移动")]
[Name("浮游炮移动", 0)]
[Icon("WheelchairMove", false, "")]
public class FloatGunMove : ActionTask
{
	public enum FollowPosType
	{
		[InspectorName("相对屏幕")]
		Camera,
		[InspectorName("相对主人")]
		Owner
	}

	[Name("跟随Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("技能目标", 0)]
	public BBParameter<EntityWrap> skillTargetEntity;

	[Name("相对模式", 0)]
	public FollowPosType followPosType = FollowPosType.Owner;

	[Name("追赶时间", 0)]
	public BBParameter<float> catchUpTime = 0.1f;

	[Name("瞬闪距离(米)", 0)]
	public BBParameter<float> flashDistance = 10f;

	[Name("瞬闪至身后距离", 0)]
	public BBParameter<float> backDistance = 5f;

	[Name("屏幕相对位置", 0)]
	[ShowIf("followPosType", 0, false)]
	public BBParameter<Vector3> relativeScreenPos = new Vector3(0.33f, 0.45f, 5f);

	[Name("跟随高度(米)", 0)]
	public BBParameter<float> followHeight = 1f;

	[Name("跟随角度", 0)]
	public BBParameter<float> offsetAngle = 20f;

	[Name("跟随半径(米)", 0)]
	public BBParameter<float> followRadius = 1.2f;

	[Name("加速度因子", 0)]
	public BBParameter<float> speedAcceleration = 10f;

	[Name("阻尼因子", 0)]
	public BBParameter<float> damper = 1f;

	[Name("朝向转向变化因子", 0)]
	public BBParameter<float> angularVelocity = 10f;

	private DoMoveHandler m_moveHandler;

	private readonly Action onKillMoveHandler;

	private FloatGunBehavior m_floatGunBehavior;

	public FloatGunMove()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_floatGunBehavior = null;
	}

	private void InitBehaviorData()
	{
		if (m_moveHandler != null)
		{
			m_moveHandler.WithAngularVelocity(angularVelocity.value);
			m_moveHandler.WithSpeedAcceleration(speedAcceleration.value);
			m_moveHandler.onKillCB.Add(onKillMoveHandler);
			if (m_floatGunBehavior != null)
			{
				m_floatGunBehavior.CatchUpTime = catchUpTime.value;
				m_floatGunBehavior.FlashDistance = flashDistance.value;
				m_floatGunBehavior.BackDistance = backDistance.value;
				m_floatGunBehavior.OffsetAngle = offsetAngle.value;
				m_floatGunBehavior.FollowHeight = followHeight.value;
				m_floatGunBehavior.FollowRadius = followRadius.value;
				m_floatGunBehavior.Damper = damper.value;
				m_floatGunBehavior.FollowPosType = followPosType;
			}
		}
	}

	protected override void OnExecute()
	{
		Entity entity = targetEntity.value.entity?.GetEntity<AliveEntity>();
		if (entity != null)
		{
			m_moveHandler = base.entity.GetEntity<AliveEntity>().DoMoveFloatGun(entity);
			m_floatGunBehavior = m_moveHandler.GetSteeringBehavior<FloatGunBehavior>() as FloatGunBehavior;
			InitBehaviorData();
		}
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
			return;
		}
		if (m_floatGunBehavior != null)
		{
			int skillTargetEntityId = ((skillTargetEntity.value.entity?.GetEntity<AliveEntity>() == null) ? (-1) : skillTargetEntity.value.entity.GetEntity<AliveEntity>().data.entityId);
			m_floatGunBehavior.skillTargetEntityId = skillTargetEntityId;
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			if (tactics != null && tactics.CanFlotGunFollow())
			{
				m_floatGunBehavior.RelativeScreenPos = PetEntity.CalculateFloatGunReScPos(relativeScreenPos.value);
			}
		}
		if (targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
