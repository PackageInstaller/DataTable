using BoBo.CharacterControllerFramework;
using UnityEngine;

public class Pawn : MonoBehaviour
{
	protected Vector3 m_ControlInputVector = Vector3.zero;

	protected Vector3 m_LastControlInputVector = Vector3.zero;

	public Controller m_Controller;

	public virtual void AddMovementInput(Vector3 worldDirection, float scaleValue = 1f, bool bForce = false)
	{
		PawnMovementComponent component = GetComponent<PawnMovementComponent>();
		if ((bool)component)
		{
			component.AddInputVector(worldDirection * scaleValue, bForce);
		}
		else
		{
			Internal_AddMovementInput(worldDirection * scaleValue, bForce);
		}
	}

	public void Internal_AddMovementInput(Vector3 worldAccel, bool bForce = false)
	{
		if (bForce || !IsMoveInputIgnored())
		{
			m_ControlInputVector += worldAccel;
		}
	}

	public virtual bool IsMoveInputIgnored()
	{
		if (m_Controller != null)
		{
			return m_Controller.IsMoveInputIgnored();
		}
		return false;
	}

	public Vector3 Internal_ConsumeMovementInputVector()
	{
		m_LastControlInputVector = m_ControlInputVector;
		m_ControlInputVector = Vector3.zero;
		return m_LastControlInputVector;
	}

	public Vector3 GetLastMovementInputVector()
	{
		return m_LastControlInputVector;
	}

	public virtual void AddControllerPitchInput(float val)
	{
		if (val != 0f && (bool)m_Controller)
		{
			PlayerController playerController = m_Controller as PlayerController;
			if ((bool)playerController)
			{
				playerController.AddPitchInput(val);
			}
		}
	}

	public virtual void AddControllerYawInput(float val)
	{
		if (val != 0f && (bool)m_Controller)
		{
			PlayerController playerController = m_Controller as PlayerController;
			if ((bool)playerController)
			{
				playerController.AddYawInput(val);
			}
		}
	}

	public virtual void AddControllerRollInput(float val)
	{
		if (val != 0f && (bool)m_Controller)
		{
			PlayerController playerController = m_Controller as PlayerController;
			if ((bool)playerController)
			{
				playerController.AddRollInput(val);
			}
		}
	}

	public virtual void PossessedBy(Controller newController)
	{
		m_Controller = newController;
	}

	public virtual void UnPossessed()
	{
		_ = m_Controller;
		m_Controller = null;
		DestroyPlayerInputComponent();
		ConsumeMovementInputVector();
	}

	public virtual Vector3 ConsumeMovementInputVector()
	{
		PawnMovementComponent movementComponent = GetMovementComponent();
		if ((bool)movementComponent)
		{
			return movementComponent.ConsumeInputVector();
		}
		return Internal_ConsumeMovementInputVector();
	}

	public virtual PawnMovementComponent GetMovementComponent()
	{
		return GetComponent<PawnMovementComponent>();
	}

	protected virtual void DestroyPlayerInputComponent()
	{
	}

	public Quaternion GetControlRotation()
	{
		if (!m_Controller)
		{
			return Quaternion.identity;
		}
		return m_Controller.GetControlRotation();
	}

	public Quaternion GetControlRotation_Planar()
	{
		float y = GetControlRotation().eulerAngles.y;
		return Quaternion.Euler(0f, y, 0f);
	}

	public virtual void GetSimpleCollisionCylinder(ref float CollisionRadius, ref float CollisionHalfHeight)
	{
	}
}
