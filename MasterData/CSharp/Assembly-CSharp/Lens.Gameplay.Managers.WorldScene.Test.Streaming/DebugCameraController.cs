using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.Streaming;

public class DebugCameraController : MonoBehaviour
{
	public enum Shape
	{
		Rectangle,
		Circle
	}

	public enum RotationMode
	{
		FaceCenter,
		RandomYaw
	}

	[Header("移动设置")]
	public float moveSpeed = 5f;

	public float fastSpeedMultiplier = 3f;

	[Header("旋转设置")]
	public float orbitSpeed = 100f;

	public float freeLookSpeed = 100f;

	public float panSpeed = 1f;

	[Header("焦点设置")]
	public float focusDistance = 10f;

	public float minFocusDistance = 1f;

	public float maxFocusDistance = 50f;

	[Header("自动漫游")]
	public bool enablePatrol;

	public Shape patrolShape;

	public float patrolSizeX = 20f;

	public float patrolSizeZ = 20f;

	public float patrolRadius = 10f;

	public float patrolMoveSpeed = 5f;

	public RotationMode rotationMode;

	public float rotationSlerpSpeed = 3f;

	public float arrivalThreshold = 0.1f;

	private bool _wasPatrolEnabled;

	private Vector3 _patrolCenter;

	private float _patrolHeight;

	private Vector3 _patrolTarget;

	private float _targetYaw;

	private bool _skipFirstOrbitDelta;

	private bool _skipFreeLook;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			enablePatrol = !enablePatrol;
		}
		if (enablePatrol)
		{
			if (!_wasPatrolEnabled)
			{
				_patrolCenter = transform.position + transform.forward * focusDistance;
				_patrolHeight = transform.position.y;
				PickNextTarget();
			}
			HandlePatrol();
			_wasPatrolEnabled = true;
		}
		else
		{
			_wasPatrolEnabled = false;
			HandleMovement();
			HandleFocusAdjust();
			Vector3 focusPoint = transform.position + transform.forward * focusDistance;
			HandleOrbit(focusPoint);
			HandleFreeLook();
			HandlePan();
		}
	}

	private void HandlePatrol()
	{
		transform.position = Vector3.MoveTowards(transform.position, _patrolTarget, patrolMoveSpeed * Time.deltaTime);
		Quaternion b = ((rotationMode == RotationMode.FaceCenter) ? Quaternion.LookRotation(_patrolCenter - transform.position) : Quaternion.Euler(0f, _targetYaw, 0f));
		transform.rotation = Quaternion.Slerp(transform.rotation, b, rotationSlerpSpeed * Time.deltaTime);
		if (Vector3.Distance(transform.position, _patrolTarget) < arrivalThreshold)
		{
			PickNextTarget();
		}
	}

	private void PickNextTarget()
	{
		Vector3 patrolCenter = _patrolCenter;
		Vector3 patrolTarget = patrolCenter;
		patrolTarget.y = _patrolHeight;
		if (patrolShape == Shape.Rectangle)
		{
			float num = patrolSizeX * 0.5f;
			float num2 = patrolSizeZ * 0.5f;
			int num3 = UnityEngine.Random.Range(0, 4);
			float value = UnityEngine.Random.value;
			switch (num3)
			{
			case 0:
				patrolTarget.x = patrolCenter.x - num + patrolSizeX * value;
				patrolTarget.z = patrolCenter.z - num2;
				break;
			case 1:
				patrolTarget.x = patrolCenter.x + num;
				patrolTarget.z = patrolCenter.z - num2 + patrolSizeZ * value;
				break;
			case 2:
				patrolTarget.x = patrolCenter.x - num + patrolSizeX * value;
				patrolTarget.z = patrolCenter.z + num2;
				break;
			default:
				patrolTarget.x = patrolCenter.x - num;
				patrolTarget.z = patrolCenter.z - num2 + patrolSizeZ * value;
				break;
			}
		}
		else
		{
			float f = UnityEngine.Random.Range(0f, MathF.PI * 2f);
			patrolTarget.x = patrolCenter.x + Mathf.Cos(f) * patrolRadius;
			patrolTarget.z = patrolCenter.z + Mathf.Sin(f) * patrolRadius;
		}
		_patrolTarget = patrolTarget;
		if (rotationMode == RotationMode.RandomYaw)
		{
			_targetYaw = UnityEngine.Random.Range(0f, 360f);
		}
	}

	private void OnDrawGizmos()
	{
		if (!_wasPatrolEnabled)
		{
			return;
		}
		Vector3 patrolCenter = _patrolCenter;
		float patrolHeight = _patrolHeight;
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(patrolCenter, 0.3f);
		Gizmos.color = Color.cyan;
		if (patrolShape == Shape.Rectangle)
		{
			float num = patrolSizeX * 0.5f;
			float num2 = patrolSizeZ * 0.5f;
			Vector3 vector = new Vector3(patrolCenter.x - num, patrolHeight, patrolCenter.z - num2);
			Vector3 vector2 = new Vector3(patrolCenter.x + num, patrolHeight, patrolCenter.z - num2);
			Vector3 vector3 = new Vector3(patrolCenter.x + num, patrolHeight, patrolCenter.z + num2);
			Vector3 vector4 = new Vector3(patrolCenter.x - num, patrolHeight, patrolCenter.z + num2);
			Gizmos.DrawLine(vector, vector2);
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector4);
			Gizmos.DrawLine(vector4, vector);
		}
		else
		{
			Vector3 vector5 = new Vector3(patrolCenter.x + patrolRadius, patrolHeight, patrolCenter.z);
			for (int i = 1; i <= 32; i++)
			{
				float f = MathF.PI * 2f * (float)i / 32f;
				Vector3 vector6 = new Vector3(patrolCenter.x + Mathf.Cos(f) * patrolRadius, patrolHeight, patrolCenter.z + Mathf.Sin(f) * patrolRadius);
				Gizmos.DrawLine(vector5, vector6);
				vector5 = vector6;
			}
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(_patrolTarget, 0.3f);
	}

	private void HandleMovement()
	{
		float num = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? fastSpeedMultiplier : 1f);
		Vector3 zero = Vector3.zero;
		if (Input.GetKey(KeyCode.W))
		{
			zero += Vector3.forward;
		}
		if (Input.GetKey(KeyCode.S))
		{
			zero += Vector3.back;
		}
		if (Input.GetKey(KeyCode.A))
		{
			zero += Vector3.left;
		}
		if (Input.GetKey(KeyCode.D))
		{
			zero += Vector3.right;
		}
		if (Input.GetKey(KeyCode.Q))
		{
			zero += Vector3.up;
		}
		if (Input.GetKey(KeyCode.E))
		{
			zero += Vector3.down;
		}
		if (zero != Vector3.zero)
		{
			transform.Translate(zero.normalized * num * Time.deltaTime, Space.Self);
		}
	}

	private void HandleFocusAdjust()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			focusDistance -= axis * moveSpeed;
			focusDistance = Mathf.Clamp(focusDistance, minFocusDistance, maxFocusDistance);
		}
	}

	private void HandleOrbit(Vector3 focusPoint)
	{
		if (Input.GetMouseButtonDown(1))
		{
			_skipFirstOrbitDelta = true;
		}
		if (Input.GetMouseButton(1))
		{
			if (_skipFirstOrbitDelta)
			{
				_skipFirstOrbitDelta = false;
				return;
			}
			float angle = Input.GetAxisRaw("Mouse X") * orbitSpeed * Time.deltaTime;
			float num = Input.GetAxisRaw("Mouse Y") * orbitSpeed * Time.deltaTime;
			transform.RotateAround(focusPoint, Vector3.up, angle);
			transform.RotateAround(focusPoint, transform.right, 0f - num);
			transform.LookAt(focusPoint);
		}
	}

	private void HandleFreeLook()
	{
		if (Input.GetMouseButtonDown(0))
		{
			_skipFreeLook = true;
		}
		if (Input.GetMouseButton(0))
		{
			if (_skipFreeLook)
			{
				_skipFreeLook = false;
				return;
			}
			float angle = Input.GetAxis("Mouse X") * freeLookSpeed * Time.deltaTime;
			float num = Input.GetAxis("Mouse Y") * freeLookSpeed * Time.deltaTime;
			transform.Rotate(Vector3.up, angle, Space.World);
			transform.Rotate(Vector3.right, 0f - num, Space.Self);
		}
	}

	private void HandlePan()
	{
		if (Input.GetMouseButton(2))
		{
			float num = Input.GetAxis("Mouse X") * panSpeed * Time.deltaTime;
			float num2 = Input.GetAxis("Mouse Y") * panSpeed * Time.deltaTime;
			Vector3 vector = -transform.right * num + -transform.up * num2;
			transform.position += vector;
		}
	}
}
