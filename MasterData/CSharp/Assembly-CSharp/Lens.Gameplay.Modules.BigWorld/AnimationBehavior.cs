using Azur.Core.MMap;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class AnimationBehavior : SkillBehaviorBase
{
	private ConfigAnimationBehaviorData m_data;

	private string m_animationName;

	private MyQuaternion m_startRotation;

	private bool m_useRootMotion = true;

	private bool m_useKiboRootMotion = true;

	private AliveEntity m_entity;

	private int m_startFrame;

	private float m_playSpeed;

	public bool m_canBeBlock;

	private bool m_segmentedAnimation;

	private bool m_moveAttack;

	private int m_modeId = -1;

	private string m_moveDirX = "MoveDirX";

	private string m_moveDirZ = "MoveDirZ";

	private AnimatorCullingMode m_cullingMode;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "AnimationBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigAnimationBehaviorData>();
		m_entity = entity.entity as AliveEntity;
		m_animationName = m_data.selectedStateName;
		m_useRootMotion = m_data.rootmotion;
		m_useKiboRootMotion = m_data.kiboRootmotion;
		m_startFrame = m_data.aniStartFrame;
		m_playSpeed = m_data.aniPlaySpeed;
		m_segmentedAnimation = m_data.segmentedAnimation;
		m_playSpeed = (m_segmentedAnimation ? m_playSpeed : 1f);
		m_moveAttack = m_data.moveAttack;
	}

	public override void Start()
	{
		base.Start();
		m_entity.data.moveProperty.SetIgnoreBarrier(!m_canBeBlock);
		m_entity.data.controlProperty.SetCanMoveInSkilling(m_moveAttack);
		m_entity.data.animator.lockState = false;
		if (m_segmentedAnimation)
		{
			if (m_data.fadeTime == 0)
			{
				m_entity.data.animator.Play(m_animationName, -1, (float)m_startFrame / (float)m_data.defaultAniLength, enablePoseMatching: false);
			}
			else
			{
				m_entity.data.animator.CrossFadeInFixedTime(m_animationName, (float)m_data.fadeTime / 1000f, -1, (float)m_startFrame * TimeManager.fixedDeltaTime, 0f, TransitionInterruptionSource.None, enablePoseMatching: false);
			}
		}
		else
		{
			m_entity.data.animator.CrossFadeInFixedTime(m_animationName, (float)m_data.fadeTime / 1000f, -1, 0f, 0f, TransitionInterruptionSource.None, enablePoseMatching: false);
		}
		m_entity.state.globalData.rootRot = m_entity.GetAccumulatedRootRotation();
		if (m_modeId != -1 && m_entity.state != null)
		{
			m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
			m_modeId = -1;
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			if (!m_useKiboRootMotion)
			{
				if (m_entity.characterMovement != null)
				{
					m_entity.characterMovement.velocity = Vector3.zero;
				}
				if (m_entity.state != null)
				{
					m_modeId = m_entity.state.SetStateMoveRotateMode(ESettingType.Animation, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.Translate, EFsmRotationModeType.OrientToMovement);
				}
			}
		}
		else if (!m_useRootMotion)
		{
			if (m_entity.characterMovement != null)
			{
				m_entity.characterMovement.velocity = Vector3.zero;
			}
			if (m_entity.state != null)
			{
				m_modeId = m_entity.state.SetStateMoveRotateMode(ESettingType.Animation, EFsmStateType.Skill, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.Translate, EFsmRotationModeType.OrientToMovement);
			}
		}
		m_cullingMode = m_entity.data.animator.cullingMode;
		if (m_data.ignoreBlock)
		{
			m_entity.data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: true);
			m_entity.data.moveProperty.SetIgnoreEntityBeBlocker(_ignoreEntityBeBlocker: true);
		}
		m_entity.data.animator.lockState = m_entity.data.entityType == EEntityType.Pet || m_entity.data.entityType == EEntityType.KiBoBoss;
		m_entity.data.animator.speed = m_playSpeed;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (!(m_entity.data.animator != null) || !m_data.useBlendTree)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		EntityHandle player = m_entity.GetPlayer();
		if (player != null)
		{
			if (m_entity.data.entityId == controllingEntity.entity.data.entityId)
			{
				Vector3 zero = Vector3.zero;
				zero = new Vector3(player.GetEntity<PlayerEntity>().data.playerMoveAxis.x, 0f, player.GetEntity<PlayerEntity>().data.playerMoveAxis.y);
				zero = ((m_entity.data.controlProperty.movementDirectionType != EMovementDirectionType.OperaReplay) ? zero.relativeTo(CameraManager.mainCamera.transform) : zero.relativeTo(m_entity.state.globalData.inputRelativeForward));
				Vector3 vector = m_entity.transform.InverseTransformDirection(zero);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirX, vector.normalized.x);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirZ, vector.normalized.z);
			}
			else
			{
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirX, 0f);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirZ, 0f);
			}
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (!(m_entity.data.animator != null) || !m_data.useBlendTree)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		EntityHandle player = m_entity.GetPlayer();
		if (player != null)
		{
			if (m_entity.data.entityId == controllingEntity.entity.data.entityId)
			{
				Vector3 zero = Vector3.zero;
				zero = new Vector3(player.GetEntity<PlayerEntity>().data.playerMoveAxis.x, 0f, player.GetEntity<PlayerEntity>().data.playerMoveAxis.y);
				zero = ((m_entity.data.controlProperty.movementDirectionType != EMovementDirectionType.OperaReplay) ? zero.relativeTo(CameraManager.mainCamera.transform) : zero.relativeTo(m_entity.state.globalData.inputRelativeForward));
				Vector3 vector = m_entity.transform.InverseTransformDirection(zero);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirX, vector.normalized.x);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirZ, vector.normalized.z);
			}
			else
			{
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirX, 0f);
				m_entity.data.animator.SetFloat(AnimParamHash.MoveDirZ, 0f);
			}
		}
	}

	public override void End()
	{
		base.End();
		if (m_modeId != -1 && m_entity.state != null)
		{
			m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
			m_modeId = -1;
		}
		if (m_data.ignoreBlock)
		{
			m_entity.data.moveProperty.SetIgnoreEntityBeBlocker(_ignoreEntityBeBlocker: false);
			m_entity.data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: false);
		}
		m_entity.data.animator.speed = 1f;
		m_entity.data.moveProperty.SetIgnoreBarrier(m_canBeBlock);
		m_entity.data.controlProperty.SetCanMoveInSkilling(!m_moveAttack);
		m_entity.data.animator.lockState = false;
	}

	public string GetAnimationName()
	{
		return m_animationName;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		if (m_modeId != -1 && m_entity.state != null)
		{
			m_entity.state.UnSetStateMoveRotateMode(EFsmStateType.Skill, m_modeId);
			m_modeId = -1;
		}
		m_entity = null;
	}
}
