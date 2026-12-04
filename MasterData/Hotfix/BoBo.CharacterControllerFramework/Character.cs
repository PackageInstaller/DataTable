using BoBo.CharacterControllerFramework;
using UnityEngine;

[RequireComponent(typeof(CharacterCapsule))]
public class Character : Pawn
{
	public delegate void CharacterReachedApexSignature();

	public CharacterCapsule m_capsule;

	[SerializeField]
	private CharacterMovementComponent m_characterMovement;

	public bool bPressedJump;

	public bool bWasJumping;

	public bool bIsCrouched;

	[SerializeField]
	protected Vector3 m_baseTranslationOffset;

	public CharacterReachedApexSignature OnReachedJumpApex;

	public CharacterMovementComponent GetCharacterMovement()
	{
		return m_characterMovement;
	}

	public Vector3 GetBaseTranslationOffset()
	{
		return m_baseTranslationOffset;
	}

	public Vector3 GetActorLocation()
	{
		return m_capsule.Center;
	}

	public Quaternion GetActorRotation()
	{
		return m_capsule.Rotation;
	}

	public Vector3 GetActorRightVector()
	{
		return m_capsule.transform.right;
	}

	public Vector3 GetActorUpVector()
	{
		return m_capsule.transform.up;
	}

	public Vector3 GetActorForwardVector()
	{
		return m_capsule.transform.forward;
	}

	public override void GetSimpleCollisionCylinder(ref float CollisionRadius, ref float CollisionHalfHeight)
	{
		CollisionRadius = m_capsule.Radius;
		CollisionHalfHeight = m_capsule.Height * 0.5f;
	}

	private void Awake()
	{
		if (m_characterMovement == null)
		{
			m_characterMovement = GetComponent<CharacterMovementComponent>();
		}
		if (m_characterMovement == null)
		{
			Debug.Log("Awake - CharacterMovementComponent is null");
		}
		m_capsule = GetComponent<CharacterCapsule>();
	}

	private void Start()
	{
		if (m_characterMovement == null)
		{
			m_characterMovement = GetComponent<CharacterMovementComponent>();
		}
		if (m_characterMovement == null)
		{
			Debug.Log("Start - CharacterMovementComponent is null");
		}
		if ((bool)m_characterMovement)
		{
			m_characterMovement.canClimbSteepSlope = true;
		}
	}

	public virtual void Jump()
	{
		bPressedJump = true;
	}

	public virtual void StopJumping()
	{
		bPressedJump = false;
		ResetJumpState();
	}

	public virtual void ResetJumpState()
	{
		bPressedJump = false;
		bWasJumping = false;
	}

	public virtual void CheckJumpInput(float deltaTime)
	{
		if ((bool)m_characterMovement && bPressedJump && m_characterMovement.m_MovementMode == CharacterMovementComponent.EMovementMode.MOVE_Walking)
		{
			bool flag = CanJump() && m_characterMovement.DoJump();
			if (flag && !bWasJumping)
			{
				OnJumped();
			}
			bWasJumping = flag;
		}
	}

	public virtual void OnJumped()
	{
	}

	public virtual void ClearJumpInput(float DeltaTime)
	{
		if (bPressedJump)
		{
			bPressedJump = false;
		}
		else
		{
			bWasJumping = false;
		}
	}

	public virtual bool CanAttemptJump()
	{
		return true;
	}

	public virtual bool CanJump()
	{
		return true;
	}

	public virtual void NotifyJumpApex()
	{
		OnReachedJumpApex?.Invoke();
	}

	public virtual bool ShouldNotifyLanded()
	{
		return true;
	}

	public virtual void Landed()
	{
		OnLanded();
	}

	public virtual void OnLanded()
	{
	}

	public virtual void Crouch()
	{
		if ((bool)m_characterMovement && CanCrouch())
		{
			m_characterMovement.bWantsToCrouch = true;
		}
	}

	public virtual void UnCrouch()
	{
		if ((bool)m_characterMovement)
		{
			m_characterMovement.bWantsToCrouch = false;
		}
	}

	public virtual void OnRep_IsCrouched()
	{
		if ((bool)m_characterMovement)
		{
			if (bIsCrouched)
			{
				m_characterMovement.bWantsToCrouch = true;
				m_characterMovement.Crouch(bClientSimulation: true);
			}
			else
			{
				m_characterMovement.bWantsToCrouch = false;
				m_characterMovement.UnCrouch(bClientSimulation: true);
			}
		}
	}

	public virtual bool CanCrouch()
	{
		if (!bIsCrouched && (bool)m_characterMovement)
		{
			return m_characterMovement.CanEverCrouch();
		}
		return false;
	}

	public virtual void OnStartCrouch(float halfHeightAdjust, float scaledHalfHeightAdjust)
	{
		m_baseTranslationOffset.y = halfHeightAdjust;
	}

	public virtual void OnEndCrouch(float halfHeightAdjust, float scaledHalfHeightAdjust)
	{
		m_baseTranslationOffset.y = 0f;
	}
}
