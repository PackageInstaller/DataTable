using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class ThirdPersonCameraController : MonoBehaviour, IColliderFilter
{
	[Tooltip("The object that the camera wants to move with (e.g. Its target")]
	[SerializeField]
	private Transform _follow;

	[Tooltip("The default distance behind the Follow target.")]
	[SerializeField]
	private float _followDistance;

	[Tooltip("The minimum distance to Follow target.")]
	[SerializeField]
	private float _followMinDistance;

	[Tooltip("The maximum distance to Follow target.")]
	[SerializeField]
	private float _followMaxDistance;

	[Tooltip("The change in rotation per second (Deg / Sec) when looking around.")]
	[SerializeField]
	private float _lookRate;

	[Tooltip("The change in follow distance per second.")]
	[SerializeField]
	private float _zoomRate;

	[Space(15f)]
	[Tooltip("Should the cursor be locked?")]
	[SerializeField]
	private bool _lockCursor;

	[Tooltip("Determines if the vertical axis should be inverted.")]
	[SerializeField]
	private bool _invertLook;

	[Tooltip("The horizontal sensitivity while using Mouse input, higher values cause faster movement.")]
	[SerializeField]
	private float _mouseHorizontalSensitivity;

	[Tooltip("The vertical sensitivity while using Mouse input, higher values cause faster movement.")]
	[SerializeField]
	private float _mouseVerticalSensitivity;

	[Tooltip("The horizontal sensitivity while using a Controller, higher values cause faster movement.")]
	[SerializeField]
	private float _controllerHorizontalSensitivity;

	[Tooltip("The vertical sensitivity while using a Controller, higher values cause faster movement.")]
	[SerializeField]
	private float _controllerVerticalSensitivity;

	[Space(15f)]
	[Tooltip("Should clamp pitch rotation?")]
	[SerializeField]
	private bool _clampPitchRotation;

	[Tooltip("If clamp pitch rotation is enabled, determines the minimum pitch angle (in degrees).")]
	[SerializeField]
	private float _minPitchAngle;

	[Tooltip("If clamp pitch rotation is enabled, determines the maximum pitch angle (in degrees).")]
	[SerializeField]
	private float _maxPitchAngle;

	[Header("Obstacles")]
	[Tooltip("Camera will avoid obstacles on these layers.")]
	[SerializeField]
	private LayerMask cameraCollisionFilter = 1;

	[Tooltip("Specifies how close the camera can get to obstacles.")]
	[SerializeField]
	private float _cameraRadius;

	[Tooltip("Colliders to be ignored as obstacles.")]
	[SerializeField]
	private List<Collider> _ignoredColliders = new List<Collider>();

	protected static readonly RaycastHit[] Hits = new RaycastHit[8];

	protected float _yaw;

	protected float _pitch;

	protected Vector3 _prevFollowPosition;

	protected float _currentFollowDistance;

	protected float _followDistanceSmoothVelocity;

	protected bool _isCursorLocked;

	public Transform follow
	{
		get
		{
			return _follow;
		}
		set
		{
			_follow = value;
		}
	}

	public float followDistance
	{
		get
		{
			return _followDistance;
		}
		set
		{
			_followDistance = Mathf.Clamp(value, followMinDistance, followMaxDistance);
		}
	}

	public float followMinDistance
	{
		get
		{
			return _followMinDistance;
		}
		set
		{
			_followMinDistance = Mathf.Max(0f, value);
		}
	}

	public float followMaxDistance
	{
		get
		{
			return _followMaxDistance;
		}
		set
		{
			_followMaxDistance = Mathf.Max(0f, value);
		}
	}

	public float lookRate
	{
		get
		{
			return _lookRate;
		}
		set
		{
			_lookRate = Mathf.Max(0f, value);
		}
	}

	public float zoomRate
	{
		get
		{
			return _zoomRate;
		}
		set
		{
			_zoomRate = Mathf.Max(0f, value);
		}
	}

	public bool lockCursor
	{
		get
		{
			return _lockCursor;
		}
		set
		{
			_lockCursor = value;
			if (!_lockCursor)
			{
				CameraManager.SetCursor(isShow: true);
			}
		}
	}

	public float mouseHorizontalSensitivity
	{
		get
		{
			return _mouseHorizontalSensitivity;
		}
		set
		{
			_mouseHorizontalSensitivity = Mathf.Max(0f, value);
		}
	}

	public float mouseVerticalSensitivity
	{
		get
		{
			return _mouseVerticalSensitivity;
		}
		set
		{
			_mouseVerticalSensitivity = Mathf.Max(0f, value);
		}
	}

	public float controllerHorizontalSensitivity
	{
		get
		{
			return _controllerHorizontalSensitivity;
		}
		set
		{
			_controllerHorizontalSensitivity = Mathf.Max(0f, value);
		}
	}

	public float controllerVerticalSensitivity
	{
		get
		{
			return _controllerVerticalSensitivity;
		}
		set
		{
			_controllerVerticalSensitivity = Mathf.Max(0f, value);
		}
	}

	public bool invertLook
	{
		get
		{
			return _invertLook;
		}
		set
		{
			_invertLook = value;
		}
	}

	public bool clampPitchRotation
	{
		get
		{
			return _clampPitchRotation;
		}
		set
		{
			_clampPitchRotation = value;
		}
	}

	public float minPitchAngle
	{
		get
		{
			return _minPitchAngle;
		}
		set
		{
			_minPitchAngle = value;
		}
	}

	public float maxPitchAngle
	{
		get
		{
			return _maxPitchAngle;
		}
		set
		{
			_maxPitchAngle = value;
		}
	}

	public float cameraRadius
	{
		get
		{
			return _cameraRadius;
		}
		set
		{
			_cameraRadius = Mathf.Max(0f, value);
		}
	}

	public bool Filter(Collider otherCollider)
	{
		for (int num = _ignoredColliders.Count - 1; num >= 0; num--)
		{
			if (_ignoredColliders.get_Item(num) == otherCollider)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool IsCursorLocked()
	{
		return _isCursorLocked;
	}

	public virtual void LockCursor()
	{
		if (lockCursor)
		{
			_isCursorLocked = true;
		}
		UpdateCursorLockState();
	}

	public virtual void UnlockCursor()
	{
		_isCursorLocked = false;
		UpdateCursorLockState();
	}

	protected virtual void UpdateCursorLockState()
	{
		if (lockCursor)
		{
			if (_isCursorLocked)
			{
				CameraManager.SetCursor(isShow: false);
			}
			else
			{
				CameraManager.SetCursor(isShow: true);
			}
		}
	}

	protected virtual void AddYawInput(float value)
	{
		_yaw = MathLib.Clamp0360(_yaw + value);
	}

	protected virtual void AddPitchInput(float value)
	{
		_pitch = (invertLook ? (_pitch - value) : (_pitch + value));
		if (clampPitchRotation)
		{
			_pitch = Mathf.Clamp(_pitch, minPitchAngle, maxPitchAngle);
		}
	}

	public virtual void Turn(float value)
	{
		float value2 = value * mouseHorizontalSensitivity;
		AddYawInput(value2);
	}

	public virtual void TurnAtRate(float value)
	{
		float value2 = value * controllerHorizontalSensitivity * lookRate * Time.deltaTime;
		AddYawInput(value2);
	}

	public virtual void LookUp(float value)
	{
		float value2 = value * mouseVerticalSensitivity;
		AddPitchInput(value2);
	}

	public virtual void LookUpAtRate(float value)
	{
		float value2 = value * controllerVerticalSensitivity * lookRate * Time.deltaTime;
		AddPitchInput(value2);
	}

	public virtual void ZoomAtRate(float value)
	{
		followDistance -= value * zoomRate * Time.deltaTime;
	}

	protected virtual void UpdateCameraRotation()
	{
		transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
	}

	protected virtual void UpdateCameraPosition()
	{
		Vector3 position = follow.position;
		Vector3 vector = ((Time.deltaTime >= 0f) ? _prevFollowPosition : position);
		Vector3 vector2 = Quaternion.Inverse(transform.rotation) * (position - vector);
		vector2 = vector + transform.rotation * vector2;
		Vector3 forward = transform.forward;
		int num = CollisionDetection.SphereCast(vector2, cameraRadius, -forward, followDistance, cameraCollisionFilter, QueryTriggerInteraction.Ignore, out var closestHit, Hits, this, 0.002f);
		_currentFollowDistance = ((num > 0) ? closestHit.distance : Mathf.SmoothDamp(_currentFollowDistance, followDistance, ref _followDistanceSmoothVelocity, 0.3f));
		_currentFollowDistance = Mathf.Clamp(_currentFollowDistance, 0f, followMaxDistance);
		transform.position = vector2 - forward * _currentFollowDistance;
		_prevFollowPosition = vector2;
	}

	protected virtual void OnReset()
	{
		_followDistance = 5f;
		_followMinDistance = 0f;
		_followMaxDistance = 10f;
		_lookRate = 45f;
		_zoomRate = 1f;
		_lockCursor = true;
		_invertLook = true;
		_mouseHorizontalSensitivity = 0.1f;
		_mouseVerticalSensitivity = 0.1f;
		_controllerHorizontalSensitivity = 0.5f;
		_controllerVerticalSensitivity = 0.5f;
		_clampPitchRotation = true;
		_minPitchAngle = -80f;
		_maxPitchAngle = 80f;
		_cameraRadius = 0.2f;
	}

	protected virtual void OnOnValidate()
	{
		followDistance = _followDistance;
		followMinDistance = _followMinDistance;
		followMaxDistance = _followMaxDistance;
		lookRate = _lookRate;
		zoomRate = _zoomRate;
		mouseHorizontalSensitivity = _mouseHorizontalSensitivity;
		mouseVerticalSensitivity = _mouseVerticalSensitivity;
		controllerHorizontalSensitivity = _controllerHorizontalSensitivity;
		controllerVerticalSensitivity = _controllerVerticalSensitivity;
		minPitchAngle = _minPitchAngle;
		maxPitchAngle = _maxPitchAngle;
	}

	protected virtual void OnAwake()
	{
		Vector3 eulerAngles = transform.eulerAngles;
		_yaw = MathLib.Clamp0360(eulerAngles.y);
		_pitch = (clampPitchRotation ? Mathf.Clamp(eulerAngles.x, minPitchAngle, maxPitchAngle) : eulerAngles.x);
		_currentFollowDistance = followDistance;
	}

	protected virtual void OnStart()
	{
		if (lockCursor)
		{
			LockCursor();
		}
	}

	protected virtual void OnLateUpdate()
	{
		UpdateCameraRotation();
		UpdateCameraPosition();
	}

	private void Reset()
	{
		OnReset();
	}

	private void OnValidate()
	{
		OnOnValidate();
	}

	private void Awake()
	{
		OnAwake();
	}

	private void Start()
	{
		OnStart();
	}

	private void LateUpdate()
	{
		OnLateUpdate();
	}
}
