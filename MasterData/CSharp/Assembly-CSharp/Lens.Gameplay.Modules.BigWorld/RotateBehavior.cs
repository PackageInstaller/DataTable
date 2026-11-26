using Azur.Core.MMap;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class RotateBehavior : SkillBehaviorBase
{
	public enum FindTargetType
	{
		None,
		Entity,
		Location
	}

	public class FindTargetResult : IClass
	{
		public FindTargetType findTargetType;

		public AliveEntity targetEntity;

		public bool hasSkillTargetPosition;

		public Vector3 skillTargetPosition;

		public AliveEntity selfEntity;

		public bool ignoreLookAt;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			targetEntity = null;
			skillTargetPosition = Vector3.zero;
			findTargetType = FindTargetType.None;
			selfEntity = null;
			ignoreLookAt = false;
		}

		public bool IsValid()
		{
			if (findTargetType == FindTargetType.Entity)
			{
				if (targetEntity != null)
				{
					return !targetEntity.IsDataNull();
				}
				return false;
			}
			if (findTargetType == FindTargetType.Location)
			{
				return hasSkillTargetPosition;
			}
			return false;
		}

		public Vector3 GetTargetPosition()
		{
			if (findTargetType == FindTargetType.Entity)
			{
				if (!ignoreLookAt && EntityManager.GetPlayer(selfEntity.data.playerId)?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
				{
					if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager && !(CameraManager.GetTactics(ECameraType.Common) is LookAtCameraTacticsManager))
					{
						Vector3 lockTargetNodePosition = lookAtCameraTacticsManager.GetLockTargetNodePosition();
						if (lockTargetNodePosition != Vector3.zero)
						{
							return lockTargetNodePosition;
						}
					}
					return CameraManager.GetLookAtNode().transform.position;
				}
				return targetEntity.LogicPosition;
			}
			if (findTargetType == FindTargetType.Location)
			{
				return skillTargetPosition;
			}
			return Vector3.zero;
		}
	}

	private int m_entityId;

	private RotateBehaviorData.RotateType m_rotateType;

	private RotateBehaviorData.TargetType m_targetType;

	private EntityHandle m_entity;

	private ConfigRotateBehaviorData m_data;

	private Quaternion m_targetRotation = Quaternion.identity;

	private Vector3 m_targetEuler = Vector3.zero;

	private Quaternion m_startRotation = Quaternion.identity;

	private float m_maxRotateAngle;

	private float m_maxRotateSpeed;

	private float m_offsetAngle;

	private ConfigMyCurve m_curve;

	private int m_curFrame;

	private ISkillBehavior _skillBehaviorImplementation;

	private bool m_checkOnce;

	private bool m_recordFacing;

	private Vector3 m_targetPosition;

	private Quaternion m_cachedFacing = Quaternion.identity;

	private bool m_hasCachedFacing;

	private bool m_checkMinDisThreshold;

	private bool m_ignoreLookAt;

	private int m_acceleratorFrameCount;

	public override string behaviorName { get; set; } = "RotateBehavior";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PreFrameUpdate;

	public void Stop()
	{
	}

	public override void End()
	{
		base.End();
		if (m_targetType == RotateBehaviorData.TargetType.AimTargetPosition)
		{
			using (EnableAimIKTransmitArgs enableAimIKTransmitArgs = ClassManager.Get<EnableAimIKTransmitArgs>())
			{
				enableAimIKTransmitArgs.enable = false;
				m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.EnableAimIK, enableAimIKTransmitArgs);
				enableAimIKTransmitArgs.Free();
			}
		}
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entityId = entity.entity.data.entityId;
		m_entity = entity;
		m_data = data.ReadAs<ConfigRotateBehaviorData>();
		m_rotateType = m_data.rotateType;
		m_targetType = m_data.targetType;
		m_maxRotateAngle = 360f;
		m_maxRotateAngle = m_data.maxRotateAngle;
		m_maxRotateSpeed = m_data.maxRotateSpeed;
		m_curve = m_data.curve;
		m_offsetAngle = m_data.offsetAngle;
		m_checkOnce = m_data.checkOnce;
		m_recordFacing = m_data.recordFacing;
		m_checkMinDisThreshold = false;
		m_ignoreLookAt = m_data.ignoreLookAt;
		m_acceleratorFrameCount = m_data.acceleratorFrameCount;
	}

	public override void Start()
	{
		base.Start();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_startRotation = entity?.LogicRotation ?? m_entity.entity.transform.rotation;
		m_curFrame = m_data.startFrame;
		if (m_rotateType == RotateBehaviorData.RotateType.FixedAngle)
		{
			m_targetEuler = entity?.LogicRotation.eulerAngles ?? m_entity.entity.data.transform.eulerAngles;
			m_targetEuler.y += m_maxRotateAngle;
			m_targetRotation = MyQuaternion.Euler(m_targetEuler);
		}
		else if (m_targetType == RotateBehaviorData.TargetType.AimTargetPosition && m_data.enableIK)
		{
			using EnableAimIKTransmitArgs enableAimIKTransmitArgs = ClassManager.Get<EnableAimIKTransmitArgs>();
			enableAimIKTransmitArgs.enable = true;
			enableAimIKTransmitArgs.leftHandAim = m_data.leftAim;
			enableAimIKTransmitArgs.rightHandAim = m_data.rightAim;
			enableAimIKTransmitArgs.systemUpdateAimPosition = true;
			enableAimIKTransmitArgs.aimTransform = m_data.aimTransform;
			m_entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.EnableAimIK, enableAimIKTransmitArgs);
			enableAimIKTransmitArgs.Free();
		}
		m_checkMinDisThreshold = false;
		m_hasCachedFacing = false;
		Rotate();
	}

	private void RefreshLoopData()
	{
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		m_curFrame = frame;
		Rotate(m_checkOnce);
	}

	private void Rotate(bool checkOnce = false)
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero && !BattleManager.IsInBattle(m_entity) && m_targetType != RotateBehaviorData.TargetType.AimTargetPosition)
		{
			return;
		}
		Quaternion quaternion = Quaternion.identity;
		if (m_rotateType != RotateBehaviorData.RotateType.FixedAngle)
		{
			if (checkOnce && m_recordFacing && m_hasCachedFacing)
			{
				if (CheckMinMinDisThreshold(m_targetPosition))
				{
					return;
				}
				quaternion = m_cachedFacing;
			}
			else
			{
				if (!checkOnce)
				{
					FindTargetResult findTargetResult = FindTarget(m_ignoreLookAt);
					if (!findTargetResult.IsValid())
					{
						return;
					}
					m_targetPosition = findTargetResult.GetTargetPosition();
					ClassManager.Free(findTargetResult);
				}
				if (CheckMinMinDisThreshold(m_targetPosition))
				{
					return;
				}
				Vector3 normalized = (m_targetPosition - m_entity.GetEntity<AliveEntity>().LogicPosition).normalized;
				normalized = normalized.toXZ();
				if (normalized == Vector3.zero)
				{
					return;
				}
				quaternion = Quaternion.LookRotation(normalized);
				if (m_checkOnce && m_recordFacing)
				{
					m_cachedFacing = quaternion;
					m_hasCachedFacing = true;
				}
			}
		}
		switch (m_rotateType)
		{
		case RotateBehaviorData.RotateType.FixedSpeed:
		{
			Quaternion quaternion3 = Quaternion.Euler(0f, m_offsetAngle, 0f);
			Quaternion b2 = quaternion * quaternion3;
			float num3 = Quaternion.Angle(m_entity.GetEntity<AliveEntity>().LogicRotation, b2);
			float value2 = m_maxRotateSpeed / num3;
			value2 = Mathf.Clamp01(value2);
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LerpUnclamped(m_entity.GetEntity<AliveEntity>().LogicRotation, b2, value2));
			break;
		}
		case RotateBehaviorData.RotateType.FixedTime:
		{
			MyFloat time2 = (m_curFrame - m_data.startFrame) / m_data.frameCount.ToFloat();
			time2 = m_curve.Evaluate(time2);
			time2 = Mathf.Clamp01(time2);
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LerpUnclamped(m_startRotation, quaternion, time2));
			break;
		}
		case RotateBehaviorData.RotateType.FixedAngle:
		{
			MyFloat time = (m_curFrame - m_data.startFrame) / m_data.frameCount.ToFloat();
			time = m_curve.Evaluate(time);
			time = Mathf.Clamp01(time);
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.Lerp(m_startRotation, m_targetRotation, time));
			break;
		}
		case RotateBehaviorData.RotateType.AcceleratorSpeed:
		{
			MyFloat myFloat = (m_curFrame - startFrame) / m_acceleratorFrameCount.ToFloat();
			if (myFloat <= 0)
			{
				return;
			}
			float num = Mathf.Clamp01(m_curve.Evaluate((myFloat > 1) ? ((MyFloat)1) : myFloat)) * m_maxRotateSpeed;
			Quaternion quaternion2 = Quaternion.Euler(0f, m_offsetAngle, 0f);
			Quaternion b = quaternion * quaternion2;
			float num2 = Quaternion.Angle(m_entity.GetEntity<AliveEntity>().LogicRotation, b);
			float value = num / num2;
			value = Mathf.Clamp01(value);
			m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LerpUnclamped(m_entity.GetEntity<AliveEntity>().LogicRotation, b, value));
			break;
		}
		}
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(m_entity.GetEntity<AliveEntity>().LogicForward.toXZ());
	}

	private bool CheckMinMinDisThreshold(Vector3 targetPos)
	{
		if (m_checkMinDisThreshold)
		{
			return true;
		}
		if (m_data.checkMinDisThreshold)
		{
			float num = Vector3.Distance(m_entity.GetEntity<AliveEntity>()?.LogicPosition ?? m_entity.entity.data.transform.position, targetPos);
			m_checkMinDisThreshold = num <= m_data.minDisThreshold;
		}
		return m_checkMinDisThreshold;
	}

	private FindTargetResult FindTarget(bool ignoreLookAt)
	{
		FindTargetResult findTargetResult = ClassManager.Get<FindTargetResult>();
		findTargetResult.selfEntity = m_entity.GetEntity<AliveEntity>();
		findTargetResult.ignoreLookAt = ignoreLookAt;
		if (m_targetType == RotateBehaviorData.TargetType.LockTarget)
		{
			findTargetResult.findTargetType = FindTargetType.Entity;
			if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
			{
				findTargetResult.targetEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>();
			}
			else
			{
				findTargetResult.findTargetType = FindTargetType.Location;
				findTargetResult.hasSkillTargetPosition = true;
				findTargetResult.skillTargetPosition = findTargetResult.selfEntity.LogicPosition + findTargetResult.selfEntity.LogicForward * 50f;
			}
		}
		else if (m_targetType == RotateBehaviorData.TargetType.MainHero)
		{
			findTargetResult.findTargetType = FindTargetType.Entity;
			findTargetResult.targetEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		}
		else if (m_targetType == RotateBehaviorData.TargetType.SkillTargetPosition)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
			findTargetResult.hasSkillTargetPosition = true;
			if (skill.hasLockTarget)
			{
				findTargetResult.skillTargetPosition = skill.lockTargetPosition;
			}
			else
			{
				findTargetResult.skillTargetPosition = m_entity.GetEntity<AliveEntity>().data.lockPosition;
			}
		}
		else if (m_targetType == RotateBehaviorData.TargetType.MonsterGroupConfigPos)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			findTargetResult.hasSkillTargetPosition = true;
			findTargetResult.skillTargetPosition = (m_entity.GetEntity<AliveEntity>() as MonsterEntity)?.data.BelongGroup?.GroupCenter ?? Vector3.zero;
		}
		else if (m_targetType == RotateBehaviorData.TargetType.SpawnLocation)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			findTargetResult.hasSkillTargetPosition = true;
			findTargetResult.skillTargetPosition = m_entity.GetEntity<AliveEntity>().data.bornPos;
		}
		else if (m_targetType == RotateBehaviorData.TargetType.BattleFieldBornLocation)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			findTargetResult.hasSkillTargetPosition = true;
			findTargetResult.skillTargetPosition = m_entity.GetEntity<AliveEntity>().data.battlefieldBornPosition;
		}
		else if (m_targetType == RotateBehaviorData.TargetType.AimTargetPosition)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			findTargetResult.hasSkillTargetPosition = true;
			findTargetResult.skillTargetPosition = m_entity.GetEntity<AliveEntity>().data.aimPosition;
		}
		else if (m_targetType == RotateBehaviorData.TargetType.RecordPosition)
		{
			findTargetResult.findTargetType = FindTargetType.Location;
			findTargetResult.hasSkillTargetPosition = true;
			if (m_entity.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(m_data.recordPositionIndex, out var value))
			{
				findTargetResult.skillTargetPosition = value.localPosition;
			}
		}
		return findTargetResult;
	}
}
