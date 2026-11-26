using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("空气墙遣返，带旋转和设置输入")]
[Name("空气墙遣返", 0)]
public class AirWallRepatriateMoveAction : EntityUpdateBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	public BBParameter<float> distance;

	public BBParameter<float> duration;

	private bool m_IsMove;

	private float m_CurrentTime;

	private Vector3 m_MoveVector;

	protected override EStartStatus OnStart()
	{
		if (triggerEntity == null || triggerEntity.value.entity == null)
		{
			EndAction(success: false);
			return EStartStatus.Failure;
		}
		m_CurrentTime = 0f;
		if (triggerEntity.value.entity.entity is AliveEntity aliveEntity)
		{
			m_IsMove = true;
			SetInput(isActive: false);
			Quaternion rotation = aliveEntity.data.transform.rotation;
			Vector3 velocity = aliveEntity.characterMovement.velocity;
			Quaternion rotation2 = Quaternion.Euler(0f, 180f, 0f) * rotation;
			aliveEntity.SetRotation(rotation2);
			m_MoveVector = -velocity.normalized;
			_ = m_MoveVector * distance.value;
		}
		return EStartStatus.Running;
	}

	private void SetInput(bool isActive)
	{
		if (isActive)
		{
			InputManager.ForceCleanForbidInput(InputManager.EForbidInputReason.AirWall);
			return;
		}
		InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Vector2.zero);
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.IsValid())
		{
			mainPlayer.entity.Transmit(ETransmitType.ResetMountAutoMove, null);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.AirWall);
		}
	}

	protected override bool OnPlay()
	{
		if (duration == null || duration.value <= 0f)
		{
			EndAction();
			return false;
		}
		if (m_CurrentTime >= duration.value)
		{
			EndAction();
			return false;
		}
		_ = triggerEntity.value.entity.entity is AliveEntity;
		m_CurrentTime += entity.GetEntity<AliveEntity>().deltaTime;
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_CurrentTime = 0f;
		if (m_IsMove)
		{
			m_IsMove = false;
			SetInput(isActive: true);
		}
	}
}
