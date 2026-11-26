using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class MoveControlBehavior : SkillBehaviorBase
{
	public enum TranslationMethod
	{
		[InspectorName("RootMotion(暂无)")]
		RootMotion,
		[InspectorName("逻辑位移")]
		Logic,
		[InspectorName("(暂无)RootMotion+逻辑位移")]
		RootMotionWithBonusLogic
	}

	private EntityHandle m_entity;

	private AliveData m_aliveData;

	private ConfigMoveControlBehaviorData m_behaviorData;

	private CharacterControlProperty m_characterControlProperty;

	private float walkSpeedCache;

	private EFsmCharacterVelocityType m_stateCalculationVelocityType;

	private int m_moveModeId;

	private int m_rotateModeId;

	public override string behaviorName { get; set; } = "MoveControlBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_aliveData = m_entity.GetEntity<AliveEntity>().data;
		m_behaviorData = data.ReadAs<ConfigMoveControlBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		m_characterControlProperty = m_entity.GetEntity<AliveEntity>().data.characterControlProperty;
		if (m_moveModeId != -1 && m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_moveModeId);
			m_moveModeId = -1;
		}
		if (m_rotateModeId != -1 && m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_rotateModeId);
			m_rotateModeId = -1;
		}
		if (m_characterControlProperty == null)
		{
			return;
		}
		if (!m_behaviorData.useNewMoveControl)
		{
			if (m_behaviorData.forwardMove)
			{
				m_moveModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveControl, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.Forward);
			}
			else if (m_behaviorData.muteApplyRootMotion)
			{
				m_moveModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveControl, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.Logic);
			}
			else
			{
				m_moveModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveControl, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.RootMotion | EFsmCharacterVelocityType.Logic);
			}
		}
		if (m_behaviorData.canMove)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: true);
			if (m_behaviorData.moveSpeed.toggled)
			{
				walkSpeedCache = m_characterControlProperty.maxWalkSpeed;
				m_characterControlProperty.maxWalkSpeed = m_behaviorData.moveSpeed.value;
			}
			if (m_behaviorData.translationMethod.toggled && m_behaviorData.translationMethod.value == TranslationMethod.Logic)
			{
				m_characterControlProperty.useRootMotion = false;
			}
		}
		else
		{
			m_characterControlProperty.useRootMotion = false;
			walkSpeedCache = m_characterControlProperty.maxWalkSpeed;
			m_characterControlProperty.maxWalkSpeed = 0f;
		}
		if (m_behaviorData.canRotate)
		{
			m_aliveData.controlProperty.SetCanRotate(canRotate: true);
			if (!m_behaviorData.useNewMoveControl)
			{
				m_rotateModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveControl, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Overlying, EFsmRotationModeType.OrientToMovement);
			}
			if (m_behaviorData.rotationAngleSpeed.toggled)
			{
				m_characterControlProperty.SetRotationRate(enable: true, m_behaviorData.rotationAngleSpeed.value);
				m_characterControlProperty.SetLowSpeedRotationRate(enable: true, m_behaviorData.rotationAngleSpeed.value);
			}
		}
		else
		{
			if (!m_behaviorData.useNewMoveControl)
			{
				m_rotateModeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveControl, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Inverse, EFsmRotationModeType.OrientToMovement);
			}
			m_characterControlProperty.SetRotationRate(enable: true);
			m_characterControlProperty.SetLowSpeedRotationRate(enable: true);
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		if (m_characterControlProperty == null)
		{
			return;
		}
		if (m_moveModeId != -1 && m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_moveModeId);
			m_moveModeId = -1;
		}
		if (m_rotateModeId != -1 && m_entity.GetEntity<AliveEntity>().state != null)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_rotateModeId);
			m_rotateModeId = -1;
		}
		if (m_behaviorData.canMove)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: false);
			if (m_behaviorData.moveSpeed.toggled)
			{
				m_characterControlProperty.maxWalkSpeed = walkSpeedCache;
			}
			if (m_behaviorData.translationMethod.toggled && m_behaviorData.translationMethod.value == TranslationMethod.Logic)
			{
				m_characterControlProperty.useRootMotion = true;
			}
		}
		else
		{
			m_characterControlProperty.useRootMotion = true;
			m_characterControlProperty.maxWalkSpeed = walkSpeedCache;
		}
		if (m_behaviorData.canRotate)
		{
			m_aliveData.controlProperty.SetCanRotate(canRotate: false);
			if (m_behaviorData.rotationAngleSpeed.toggled)
			{
				m_characterControlProperty.SetRotationRate(enable: false);
				m_characterControlProperty.SetLowSpeedRotationRate(enable: false);
			}
		}
		else
		{
			m_characterControlProperty.SetRotationRate(enable: false);
			m_characterControlProperty.SetLowSpeedRotationRate(enable: false);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
