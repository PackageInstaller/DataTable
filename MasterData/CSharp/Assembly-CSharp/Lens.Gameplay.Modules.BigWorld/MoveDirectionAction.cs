using System;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveDirectionAction : EntityAction
{
	public enum FinishCondition
	{
		Time,
		DistanceWithTarget
	}

	public FinishCondition finishCondition;

	public bool isGrounded;

	private bool fadeTriggered;

	private ClassHandler<DoMoveHandler> m_handler;

	private Vector2 curDir;

	public bool isSvrSync;

	public bool isUseBlackBoardValue { get; set; }

	public Vector2 direction { get; set; }

	public float duration { get; set; }

	private float m_time { get; set; }

	public EntityHandle target { get; set; }

	public float distance { get; set; }

	public bool isExiting { get; set; }

	public float startFadeTime { get; set; } = -100f;

	public bool isFadeIn { get; set; }

	public float fadeTime { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		if (p_blackBoard.GetBoolParameter("IgnoreMoveDirection"))
		{
			return;
		}
		m_time = TimeManager.globalTime;
		if (isExiting && m_entity.entity is HeroEntity heroEntity)
		{
			heroEntity.handler.onHeroSwitchHandler?.Invoke(value: true, parameter: false);
		}
		if (m_entity.entity is HeroEntity)
		{
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity.data.playerMoveAxis == MyVector2.zero && !isSvrSync)
			{
				Vector2 playerOriginMoveAxis = entity.data.playerOriginMoveAxis;
				if (playerOriginMoveAxis == Vector2.zero)
				{
					float num = Vector3.SignedAngle(m_entity.entity.transform.forward, CameraManager.mainCamera.transform.forward, Vector3.up);
					Vector3 vector = new Vector3(0f, 0f, 1f);
					vector = Quaternion.AngleAxis(0f - num, Vector3.up) * vector;
					entity.data.SetPlayerMoveAxis(new Vector2(vector.x, vector.z));
				}
				else
				{
					entity.data.SetPlayerMoveAxis(playerOriginMoveAxis);
				}
			}
			if (!isGrounded)
			{
				m_entity.entity.data.animator.SetBool(AnimParamHash.OnGround, value: true);
				m_entity.entity.data.animator.Play("Idle");
				m_entity.entity.data.animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
			else
			{
				m_entity.entity.data.animator.SetBool(AnimParamHash.FastRunning, value: true);
				m_entity.entity.data.animator.Play("FastRun");
				m_entity.entity.state.ChangeState(EFsmStateType.FastRun);
			}
		}
		else if (m_entity.entity is PetEntity)
		{
			PetData petData = m_entity.entity.data as PetData;
			if (petData.config.behaviorType == 2)
			{
				return;
			}
			if (isUseBlackBoardValue)
			{
				Vector3 position = m_entity.entity.data.transform.position;
				if (petData.heroEntity != null)
				{
					position = petData.heroEntity.entity.data.transform.position;
				}
				direction = (position - p_blackBoard.GetVector3Parameter("targetPos")).ToVector2XZ();
			}
			DoMoveHandler doMoveHandler = m_entity.GetEntity<AliveEntity>().DoMoveDirection(direction.ToVector3XZ());
			m_handler = new ClassHandler<DoMoveHandler>(doMoveHandler);
			if (duration >= 0f)
			{
				doMoveHandler?.WithTimer(duration);
			}
		}
		else if (m_entity.entity is KiBoEntity)
		{
			DoMoveHandler doMoveHandler2 = m_entity.GetEntity<AliveEntity>().DoMoveDirection(direction.ToVector3XZ());
			m_handler = new ClassHandler<DoMoveHandler>(doMoveHandler2);
			if (duration >= 0f)
			{
				doMoveHandler2?.WithTimer(duration);
			}
		}
		else
		{
			curDir = direction;
			fadeTriggered = false;
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (startFadeTime > 0f && TimeManager.globalTime >= startFadeTime && m_entity.entity is PetEntity petEntity && !fadeTriggered)
		{
			petEntity.GraduallyFade(isFadeIn, fadeTime);
			fadeTriggered = true;
		}
		if (m_entity.entity.data is PetData petData && petData.IsFloatGun())
		{
			Quaternion b = Quaternion.LookRotation(direction.ToVector3XZ());
			Quaternion rotation = Quaternion.Slerp(m_entity.entity.transform.rotation, b, m_entity.entity.deltaTimeFrame * 5f);
			m_entity.entity.transform.rotation = rotation;
			m_entity.entity.transform.Translate(m_entity.entity.transform.forward * 4f * m_entity.entity.deltaTimeFrame, Space.World);
		}
	}

	public override bool IsFinished()
	{
		if (p_blackBoard.GetBoolParameter("IgnoreMoveDirection"))
		{
			return true;
		}
		if (finishCondition == FinishCondition.Time)
		{
			bool flag = TimeManager.globalTime - m_time >= duration;
			if (flag && m_entity.entity.data.entityType == EEntityType.Hero)
			{
				PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
				if (entity.data.playerOriginMoveAxis == Vector2.zero)
				{
					entity.data.SetPlayerMoveAxis(MyVector2.zero);
				}
			}
			return flag;
		}
		if (finishCondition == FinishCondition.DistanceWithTarget)
		{
			return m_entity.HitDistanceWith(target) <= distance;
		}
		return false;
	}

	public override void OnReset()
	{
		try
		{
			startFadeTime = -100f;
			if (p_blackBoard != null && !p_blackBoard.GetBoolParameter("IgnoreMoveDirection") && m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Run)
			{
				m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Idle);
			}
		}
		catch (Exception)
		{
		}
		base.OnReset();
		target = null;
		isExiting = false;
		isUseBlackBoardValue = false;
		fadeTriggered = false;
		if (m_handler.IsValid())
		{
			m_handler.classObj.Kill();
		}
		isSvrSync = false;
	}
}
