using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[RequireComponent(typeof(CharacterLook))]
public class FirstPersonCharacter : Character
{
	[Space(15f)]
	[Tooltip("The first person rig root pivot. This handles the Yaw rotation.")]
	public Transform rootPivot;

	[Tooltip("The first person rig eye pivot. This handles the Pitch rotation.")]
	public Transform eyePivot;

	[Space(15f)]
	[Tooltip("The default eye height (eg: walking).")]
	[SerializeField]
	private float _eyeHeight;

	[Tooltip("The eye height while Character is crouched.")]
	[SerializeField]
	private float _eyeHeightCrouched;

	[Space(15f)]
	[Tooltip("The speed multiplier while Character is walking forward.")]
	[SerializeField]
	private float _forwardSpeedMultiplier;

	[Tooltip("The speed multiplier while Character is walking backward.")]
	[SerializeField]
	private float _backwardSpeedMultiplier;

	[Tooltip("The speed multiplier while Character is walking sideways.")]
	[SerializeField]
	private float _strafeSpeedMultiplier;

	private CharacterLook _characterLook;

	protected CharacterLook characterLook
	{
		get
		{
			if (_characterLook == null)
			{
				TryGetComponent<CharacterLook>(out _characterLook);
			}
			return _characterLook;
		}
	}

	public float eyeHeight
	{
		get
		{
			return _eyeHeight;
		}
		set
		{
			_eyeHeight = Mathf.Max(0f, value);
		}
	}

	public float eyeHeightCrouched
	{
		get
		{
			return _eyeHeightCrouched;
		}
		set
		{
			_eyeHeightCrouched = Mathf.Max(0f, value);
		}
	}

	public float forwardSpeedMultiplier
	{
		get
		{
			return _forwardSpeedMultiplier;
		}
		set
		{
			_forwardSpeedMultiplier = Mathf.Max(0f, value);
		}
	}

	public float backwardSpeedMultiplier
	{
		get
		{
			return _backwardSpeedMultiplier;
		}
		set
		{
			_backwardSpeedMultiplier = Mathf.Max(0f, value);
		}
	}

	public float strafeSpeedMultiplier
	{
		get
		{
			return _strafeSpeedMultiplier;
		}
		set
		{
			_strafeSpeedMultiplier = Mathf.Max(0f, value);
		}
	}

	protected InputAction mouseLookInputAction { get; set; }

	protected InputAction controllerLookInputAction { get; set; }

	protected InputAction cursorLockInputAction { get; set; }

	protected InputAction cursorUnlockInputAction { get; set; }

	protected virtual Vector2 GetMouseLookInput()
	{
		return mouseLookInputAction?.ReadValue<Vector2>() ?? Vector2.zero;
	}

	protected virtual Vector2 GetControllerLookInput()
	{
		return controllerLookInputAction?.ReadValue<Vector2>() ?? Vector2.zero;
	}

	protected virtual void OnCursorLock(InputAction.CallbackContext context)
	{
		if ((!EventSystem.current || !EventSystem.current.IsPointerOverGameObject()) && context.started)
		{
			characterLook.LockCursor();
		}
	}

	protected virtual void OnCursorUnlock(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			characterLook.UnlockCursor();
		}
	}

	public virtual CharacterLook GetCharacterLook()
	{
		return characterLook;
	}

	public virtual Vector3 GetEyeRightVector()
	{
		return eyePivot.right;
	}

	public virtual Vector3 GetEyeUpVector()
	{
		return eyePivot.up;
	}

	public virtual Vector3 GetEyeForwardVector()
	{
		return eyePivot.forward;
	}

	public void AddEyePitchInput(float value)
	{
		if (value != 0f)
		{
			eyePivot.localRotation *= Quaternion.Euler(characterLook.invertLook ? (0f - value) : value, 0f, 0f);
			if (characterLook.clampPitchRotation)
			{
				eyePivot.localRotation = eyePivot.localRotation.clampPitch(characterLook.minPitchAngle, characterLook.maxPitchAngle);
			}
		}
	}

	protected virtual float GetSpeedModifier()
	{
		Vector3 upVector = GetUpVector();
		Vector3 lhs = Vector3.ProjectOnPlane(GetMovementDirection(), upVector);
		Vector3 normalized = Vector3.ProjectOnPlane(GetForwardVector(), upVector).normalized;
		float num = Vector3.Dot(lhs, normalized);
		if (!(num >= 0f))
		{
			return Mathf.Lerp(strafeSpeedMultiplier, backwardSpeedMultiplier, 0f - num);
		}
		return Mathf.Lerp(strafeSpeedMultiplier, forwardSpeedMultiplier, num);
	}

	public override float GetMaxSpeed()
	{
		return base.GetMaxSpeed() * GetSpeedModifier();
	}

	protected override void InitPlayerInput()
	{
		base.InitPlayerInput();
		if (!(inputActions == null))
		{
			mouseLookInputAction = inputActions.FindAction("Mouse Look");
			mouseLookInputAction?.Enable();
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

	protected override void HandleInput()
	{
		base.HandleInput();
		if (inputActions == null || IsDisabled() || !characterLook.IsCursorLocked())
		{
			return;
		}
		Vector2 mouseLookInput = GetMouseLookInput();
		if (mouseLookInput.sqrMagnitude > 0f)
		{
			if (mouseLookInput.x != 0f)
			{
				AddYawInput(mouseLookInput.x * characterLook.mouseHorizontalSensitivity);
			}
			if (mouseLookInput.y != 0f)
			{
				AddEyePitchInput(mouseLookInput.y * characterLook.mouseVerticalSensitivity);
			}
			return;
		}
		Vector2 controllerLookInput = GetControllerLookInput();
		if (controllerLookInput.x != 0f)
		{
			AddYawInput(controllerLookInput.x * characterLook.controllerHorizontalSensitivity * rotationRate * Time.deltaTime);
		}
		if (controllerLookInput.y != 0f)
		{
			AddEyePitchInput(controllerLookInput.y * characterLook.controllerVerticalSensitivity * rotationRate * Time.deltaTime);
		}
	}

	protected virtual void AnimateEye()
	{
		float y = (IsCrouching() ? eyeHeightCrouched : eyeHeight);
		eyePivot.localPosition = Vector3.MoveTowards(eyePivot.localPosition, new Vector3(0f, y, 0f), 6f * Time.deltaTime);
	}

	protected override void OnReset()
	{
		base.OnReset();
		eyeHeight = 1.6f;
		eyeHeightCrouched = 1f;
		forwardSpeedMultiplier = 1f;
		backwardSpeedMultiplier = 0.5f;
		strafeSpeedMultiplier = 0.75f;
		SetRotationMode(RotationMode.None);
	}

	protected override void OnOnValidate()
	{
		base.OnOnValidate();
		eyeHeight = _eyeHeight;
		eyeHeightCrouched = _eyeHeightCrouched;
		forwardSpeedMultiplier = _forwardSpeedMultiplier;
		backwardSpeedMultiplier = _backwardSpeedMultiplier;
		strafeSpeedMultiplier = _strafeSpeedMultiplier;
	}

	protected override void OnAwake()
	{
		base.OnAwake();
		SetRotationMode(RotationMode.None);
	}

	protected override void OnLateUpdate()
	{
		if (!IsDisabled())
		{
			AnimateEye();
		}
	}
}
