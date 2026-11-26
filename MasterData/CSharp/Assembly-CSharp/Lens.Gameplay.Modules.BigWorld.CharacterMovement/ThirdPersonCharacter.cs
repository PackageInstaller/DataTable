using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class ThirdPersonCharacter : Character
{
	private ThirdPersonCameraController _cameraController;

	protected ThirdPersonCameraController cameraController
	{
		get
		{
			if (_cameraController == null)
			{
				camera.TryGetComponent<ThirdPersonCameraController>(out _cameraController);
			}
			return _cameraController;
		}
	}

	protected InputAction mouseLookInputAction { get; set; }

	protected InputAction mouseScrollInputAction { get; set; }

	protected InputAction controllerLookInputAction { get; set; }

	protected InputAction cursorLockInputAction { get; set; }

	protected InputAction cursorUnlockInputAction { get; set; }

	protected virtual Vector2 GetMouseLookInput()
	{
		if (mouseLookInputAction != null)
		{
			return mouseLookInputAction.ReadValue<Vector2>();
		}
		return Vector2.zero;
	}

	protected virtual Vector2 GetMouseScrollInput()
	{
		if (mouseScrollInputAction != null)
		{
			return mouseScrollInputAction.ReadValue<Vector2>();
		}
		return Vector2.zero;
	}

	protected virtual Vector2 GetControllerLookInput()
	{
		if (controllerLookInputAction != null)
		{
			return controllerLookInputAction.ReadValue<Vector2>();
		}
		return Vector2.zero;
	}

	protected virtual void OnCursorLock(InputAction.CallbackContext context)
	{
		if ((!EventSystem.current || !EventSystem.current.IsPointerOverGameObject()) && context.started)
		{
			cameraController.LockCursor();
		}
	}

	protected virtual void OnCursorUnlock(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			cameraController.UnlockCursor();
		}
	}

	protected virtual void HandleCameraInput()
	{
		if (!cameraController.IsCursorLocked())
		{
			return;
		}
		Vector2 mouseLookInput = GetMouseLookInput();
		if (mouseLookInput.sqrMagnitude > 0f)
		{
			if (mouseLookInput.x != 0f)
			{
				cameraController.Turn(mouseLookInput.x);
			}
			if (mouseLookInput.y != 0f)
			{
				cameraController.LookUp(mouseLookInput.y);
			}
		}
		else
		{
			Vector2 controllerLookInput = GetControllerLookInput();
			if (controllerLookInput.x != 0f)
			{
				cameraController.TurnAtRate(controllerLookInput.x);
			}
			if (controllerLookInput.y != 0f)
			{
				cameraController.LookUpAtRate(controllerLookInput.y);
			}
		}
		Vector2 mouseScrollInput = GetMouseScrollInput();
		if (mouseScrollInput.y != 0f)
		{
			cameraController.ZoomAtRate(mouseScrollInput.y);
		}
	}

	protected override void HandleInput()
	{
		base.HandleInput();
		HandleCameraInput();
	}

	protected override void InitPlayerInput()
	{
		base.InitPlayerInput();
		if (!(inputActions == null))
		{
			mouseLookInputAction = inputActions.FindAction("Mouse Look");
			mouseLookInputAction?.Enable();
			mouseScrollInputAction = inputActions.FindAction("Mouse Scroll");
			mouseScrollInputAction?.Enable();
			controllerLookInputAction = inputActions.FindAction("Controller Look");
			controllerLookInputAction?.Enable();
			cursorLockInputAction = inputActions.FindAction("Cursor Lock");
			if (cursorLockInputAction != null)
			{
				cursorLockInputAction.started += OnCursorLock;
				cursorLockInputAction.Enable();
			}
			cursorUnlockInputAction = inputActions.FindAction("Cursor Unlock");
			if (cursorUnlockInputAction != null)
			{
				cursorUnlockInputAction.started += OnCursorUnlock;
				cursorUnlockInputAction.Enable();
			}
		}
	}

	protected override void DeinitPlayerInput()
	{
		base.DeinitPlayerInput();
		if (mouseLookInputAction != null)
		{
			mouseLookInputAction.Disable();
			mouseLookInputAction = null;
		}
		if (mouseScrollInputAction != null)
		{
			mouseScrollInputAction.Disable();
			mouseScrollInputAction = null;
		}
		if (controllerLookInputAction != null)
		{
			controllerLookInputAction.Disable();
			controllerLookInputAction = null;
		}
		if (cursorLockInputAction != null)
		{
			cursorLockInputAction.started -= OnCursorLock;
			cursorLockInputAction.Disable();
			cursorLockInputAction = null;
		}
		if (cursorUnlockInputAction != null)
		{
			cursorUnlockInputAction.started -= OnCursorUnlock;
			cursorUnlockInputAction.Disable();
			cursorUnlockInputAction = null;
		}
	}
}
