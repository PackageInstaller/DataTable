using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public class PlayerController : Controller
{
	public CharacterCapsule capsule;

	public CharacterMovementComponent characterMovement;

	public GameObject followTransform;

	public FRotator rotationInput = FRotator.Zero;

	public float inputYawScale = 1f;

	public float inputPitchScale = 1f;

	public float inputRollScale = 1f;

	public float viewPitchMin = -89f;

	public float viewPitchMax = 89f;

	private void Update()
	{
		TickPlayerInput();
		UpdateRotation();
	}

	private void LateUpdate()
	{
		transform.position = followTransform.transform.position;
	}

	protected void TickPlayerInput()
	{
		ProcessPlayerInput();
	}

	protected virtual void ProcessPlayerInput()
	{
	}

	public virtual void AddPitchInput(float val)
	{
		rotationInput.pitch += ((!IsLookInputIgnored()) ? (val * inputPitchScale) : 0f);
	}

	public virtual void AddYawInput(float val)
	{
		rotationInput.yaw += ((!IsLookInputIgnored()) ? (val * inputYawScale) : 0f);
	}

	public virtual void AddRollInput(float val)
	{
		rotationInput.roll += ((!IsLookInputIgnored()) ? (val * inputRollScale) : 0f);
	}

	public virtual void UpdateRotation()
	{
		Quaternion quaternion = GetControlRotation();
		quaternion *= Quaternion.AngleAxis(rotationInput.yaw, Vector3.up);
		quaternion *= Quaternion.AngleAxis(rotationInput.pitch, Vector3.right);
		Vector3 eulerAngles = quaternion.eulerAngles;
		eulerAngles.z = 0f;
		float x = eulerAngles.x;
		if (x > 180f && x < 280f)
		{
			eulerAngles.x = 280f;
		}
		else if (x < 180f && x > 80f)
		{
			eulerAngles.x = 80f;
		}
		quaternion.eulerAngles = eulerAngles;
		SetControlRotation(quaternion);
		rotationInput = FRotator.Zero;
	}

	public new void Possess(Pawn InPawn)
	{
		OnPossess(InPawn);
	}

	protected override void OnPossess(Pawn PawnToPossess)
	{
		if (PawnToPossess != null)
		{
			bool flag = GetPawn() != PawnToPossess;
			if ((bool)GetPawn() & flag)
			{
				UnPossess();
			}
			if (PawnToPossess.m_Controller != null)
			{
				PawnToPossess.m_Controller.UnPossess();
			}
			PawnToPossess.PossessedBy(this);
			SetControlRotation(PawnToPossess.transform.rotation);
			SetPawn(PawnToPossess);
		}
	}

	protected override void OnUnPossess()
	{
		if (GetPawn() != null)
		{
			GetPawn().UnPossessed();
		}
		SetPawn(null);
	}
}
