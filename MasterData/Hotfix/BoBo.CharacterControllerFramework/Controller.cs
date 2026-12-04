using System;
using UnityEngine;

public class Controller : MonoBehaviour
{
	[SerializeField]
	protected Quaternion controlRotation = Quaternion.identity;

	protected int ignoreMoveInput;

	protected int ignoreLookInput;

	[SerializeField]
	private Pawn pawn;

	[SerializeField]
	private Character character;

	public Pawn GetPawn()
	{
		return pawn;
	}

	public Pawn GetCharacter()
	{
		return character;
	}

	public virtual void SetPawn(Pawn inPawn)
	{
		pawn = inPawn;
		character = (pawn ? (pawn as Character) : null);
	}

	private void Awake()
	{
		SetControlRotation(transform.rotation);
	}

	public void Possess(Pawn inPawn)
	{
		OnPossess(inPawn);
	}

	public virtual void UnPossess()
	{
		if (!(GetPawn() == null))
		{
			OnUnPossess();
		}
	}

	protected void ReceivePossess(Pawn possessedPawn)
	{
	}

	protected virtual void OnPossess(Pawn inPawn)
	{
		if (GetPawn() != inPawn && GetPawn() != null)
		{
			UnPossess();
		}
		if (!(inPawn == null))
		{
			if (inPawn.m_Controller != null)
			{
				inPawn.m_Controller.UnPossess();
			}
			inPawn.PossessedBy(this);
			SetPawn(inPawn);
			SetControlRotation(pawn.transform.rotation);
		}
	}

	protected void ReceiveUnPossess(Pawn unpossessedPawn)
	{
	}

	protected virtual void OnUnPossess()
	{
		if (pawn != null)
		{
			pawn.UnPossessed();
			SetPawn(null);
		}
	}

	public virtual Quaternion GetControlRotation()
	{
		return controlRotation;
	}

	public virtual void SetControlRotation(Quaternion newRotation)
	{
		controlRotation = newRotation;
		transform.rotation = newRotation;
	}

	public virtual Quaternion GetDesiredRotation()
	{
		return GetControlRotation();
	}

	public virtual bool IsLookInputIgnored()
	{
		return ignoreLookInput > 0;
	}

	public virtual void SetIgnoreLookInput(bool bNewLookInput)
	{
		ignoreLookInput = Math.Max(ignoreLookInput + (bNewLookInput ? 1 : (-1)), 0);
	}

	public virtual void ResetIgnoreLookInput()
	{
		ignoreLookInput = 0;
	}

	public virtual bool IsMoveInputIgnored()
	{
		return ignoreMoveInput > 0;
	}

	public virtual void SetIgnoreMoveInput(bool bNewMoveInput)
	{
		ignoreMoveInput = Math.Max(ignoreMoveInput + (bNewMoveInput ? 1 : (-1)), 0);
	}

	public virtual void ResetIgnoreMoveInput()
	{
		ignoreMoveInput = 0;
	}

	public virtual void ResetIgnoreInputFlags()
	{
		ResetIgnoreMoveInput();
		ResetIgnoreLookInput();
	}
}
