using UnityEngine;

[RequireComponent(typeof(Pawn))]
public class PawnMovementComponent : NavMovementComponent
{
	public Pawn pawnOwner;

	protected void Start()
	{
		pawnOwner = GetComponent<Pawn>();
	}

	public virtual void AddInputVector(Vector3 worldAccel, bool bForce = false)
	{
		if ((bool)pawnOwner)
		{
			pawnOwner.Internal_AddMovementInput(worldAccel, bForce);
		}
	}

	public Vector3 ConsumeInputVector()
	{
		if (!pawnOwner)
		{
			return Vector3.zero;
		}
		return pawnOwner.Internal_ConsumeMovementInputVector();
	}

	public virtual void Update()
	{
	}

	public override void RequestPathMove(Vector3 MoveInput)
	{
		if ((bool)pawnOwner)
		{
			pawnOwner.Internal_AddMovementInput(MoveInput);
		}
	}
}
