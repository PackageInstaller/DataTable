using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseGlideState : MountState
{
	private float m_angleOffset = 30f;

	private float m_ParagliderMaxStamina = 100f;

	private float m_paragliderStaminaCost = 100f;

	private float m_paragliderStaminaRecover = 10f;

	private float m_paragliderStaminaGiveOut = 20f;

	private bool m_haveParagliderStamina = true;

	private float glidePseudoGravity = 10f;

	private float glideUpAcceleration = 10f;

	private float glidePseudoMaxVelocity = 2f;

	private float glideUpMaxVelocity = 3f;

	private Vector3 currentGlideUp;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		glidePseudoGravity = entity2.data.mountControlConfig.glidePseudoGravity;
		glideUpAcceleration = entity2.data.mountControlConfig.glideUpAcceleration;
		glidePseudoMaxVelocity = entity2.data.mountControlConfig.glidePseudoMaxVelocity;
		glideUpMaxVelocity = entity2.data.mountControlConfig.glideUpMaxVelocity;
		BaseMountProperty mountProperty = entity2.data.mountProperty;
		m_ParagliderMaxStamina = mountProperty.paragliderMaxStamina;
		m_paragliderStaminaCost = mountProperty.paragliderStaminaCost;
		m_paragliderStaminaRecover = mountProperty.paragliderStaminaRecover;
		m_paragliderStaminaGiveOut = mountProperty.paragliderStaminaGiveOut;
		entity2.data.SetParagliderStamina(m_ParagliderMaxStamina);
		m_haveParagliderStamina = true;
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstGlide);
		RiderCameraTacticsManager.SetFixFollowCameraOffset(p_MountEntity);
	}

	protected override float GetMaxBrakingDeceleration()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return 0f;
		}
		return entity.data.characterControlProperty.brakingDecelerationFlying;
	}

	protected override void HandlePlayerInput_localControlled()
	{
		base.HandlePlayerInput_localControlled();
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		int num = blackBoard.flyVerticalDir;
		float paragliderStamina = entity.data.paragliderStamina;
		if (num == 1 && m_haveParagliderStamina)
		{
			paragliderStamina -= m_paragliderStaminaCost * entity.data.deltaTime;
			m_haveParagliderStamina = paragliderStamina > 0f;
			paragliderStamina = Mathf.Max(paragliderStamina, 0f);
		}
		else
		{
			paragliderStamina += m_paragliderStaminaRecover * entity.data.deltaTime;
			paragliderStamina = Mathf.Min(paragliderStamina, m_ParagliderMaxStamina);
			if (paragliderStamina >= m_paragliderStaminaGiveOut)
			{
				m_haveParagliderStamina = true;
			}
		}
		entity.data.SetParagliderStamina(paragliderStamina);
		if (!m_haveParagliderStamina)
		{
			num = 0;
		}
		entity.characterMovement.constrainToGround = num != 1;
		currentGlideUp = num * entity.transform.up;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		float num2 = Vector3.Angle(blackBoard.movementDirection, vector);
		if (num2 > 0f && num2 < m_angleOffset && num == 0)
		{
			blackBoard.movementDirection = vector;
		}
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		base.HandlePlayerInput_RemoteControlled();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected Vector3 PseudoGravity(Vector3 velocity)
	{
		Vector3 result = velocity + Vector3.down * glidePseudoGravity + glideUpAcceleration * currentGlideUp;
		result.y = Mathf.Clamp(result.y, 0f - glidePseudoMaxVelocity, glideUpMaxVelocity);
		return result;
	}
}
