using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class ThirdPersonController : MonoBehaviour
{
	[SerializeField]
	private ThirdPersonCameraController _cameraController;

	[SerializeField]
	private Character _character;

	protected Vector2 _movementInput;

	protected bool _isMouseInput;

	protected Vector2 _lookInput;

	protected Vector2 _zoomInput;

	public virtual void OnMovement(InputAction.CallbackContext context)
	{
		_movementInput = context.ReadValue<Vector2>();
	}

	public virtual void OnJump(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			_character.Jump();
		}
		else if (context.canceled)
		{
			_character.StopJumping();
		}
	}

	public virtual void OnCrouch(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			_character.Crouch();
		}
		else if (context.canceled)
		{
			_character.StopCrouching();
		}
	}

	public virtual void OnSprint(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			_character.Sprint();
		}
		else if (context.canceled)
		{
			_character.StopSprinting();
		}
	}

	public virtual void OnMouseLook(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			_isMouseInput = true;
			_lookInput = context.ReadValue<Vector2>();
		}
		else if (context.canceled)
		{
			_lookInput = Vector2.zero;
		}
	}

	public virtual void OnMouseScroll(InputAction.CallbackContext context)
	{
		_zoomInput = context.ReadValue<Vector2>();
	}

	public virtual void OnControllerLook(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			_isMouseInput = false;
			_lookInput = context.ReadValue<Vector2>();
		}
		else if (context.canceled)
		{
			_lookInput = Vector2.zero;
		}
	}

	public virtual void OnCursorLock(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			_cameraController.LockCursor();
		}
	}

	public virtual void OnCursorUnlock(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			_cameraController.UnlockCursor();
		}
	}

	protected virtual void HandleCameraInput()
	{
		if (!_cameraController.IsCursorLocked())
		{
			return;
		}
		if (_isMouseInput)
		{
			if (_lookInput.y != 0f)
			{
				_cameraController.LookUp(_lookInput.y);
			}
			if (_lookInput.x != 0f)
			{
				_cameraController.Turn(_lookInput.x);
			}
		}
		else
		{
			if (_lookInput.y != 0f)
			{
				_cameraController.LookUpAtRate(_lookInput.y);
			}
			if (_lookInput.x != 0f)
			{
				_cameraController.TurnAtRate(_lookInput.x);
			}
		}
		if (_zoomInput.y != 0f)
		{
			_cameraController.ZoomAtRate(_zoomInput.y);
		}
	}

	protected virtual void HandleCharacterInput()
	{
		Vector3 zero = Vector3.zero;
		zero += Vector3.right * _movementInput.x;
		zero += Vector3.forward * _movementInput.y;
		_character.SetMovementDirection(zero);
	}

	private void HandlePlayerInput()
	{
		HandleCameraInput();
		HandleCharacterInput();
	}

	private void Update()
	{
		HandlePlayerInput();
	}
}
