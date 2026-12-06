using GameLogic.Helper;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(CameraPath))]
public class ObjectMoveController : MonoBehaviour
{
	public static readonly float MIN_CIRCLE_RADIUS = 1f;

	public GameObject ControlObject;

	private CameraPath _path;

	public EnumMoveType MoveType;

	public Vector3 Param_selfRotateAngleSpeed;

	public float ParamCircle_radius = 1f;

	public float ParamCircle_angleSpeed = 1f;

	private float _moveLastTime;

	private float _pathMovePercent;

	private Vector3? _simulateBeginPosition;

	private Quaternion? _simulateBeginRotation;

	public CameraPath Path
	{
		get
		{
			if (_path != null)
			{
				return _path;
			}
			_path = GetComponent<CameraPath>();
			if (_path == null)
			{
				_path = gameObject.AddComponent<CameraPath>();
			}
			return _path;
		}
	}

	public float MoveLastTime => _moveLastTime;

	private void Start()
	{
		moveBegin();
	}

	private void Update()
	{
		if (ControlObject == null || _moveLastTime == 0f)
		{
			return;
		}
		float frameTime = GLMisc.GetFrameTime();
		float num = frameTime - _moveLastTime;
		if (num == 0f)
		{
			return;
		}
		_moveLastTime = frameTime;
		if (Param_selfRotateAngleSpeed != Vector3.zero)
		{
			ControlObject.transform.localEulerAngles += Param_selfRotateAngleSpeed * num;
		}
		if (MoveType == EnumMoveType.Circle)
		{
			if (ParamCircle_radius >= MIN_CIRCLE_RADIUS && ParamCircle_angleSpeed > 0f)
			{
				float angle = ParamCircle_angleSpeed * num;
				Vector3 vector = ControlObject.transform.position - transform.position;
				vector.Normalize();
				Vector3 vector2 = Quaternion.AngleAxis(angle, Vector3.up) * vector;
				ControlObject.transform.position = transform.position + vector2.normalized * ParamCircle_radius;
				ControlObject.transform.LookAt(transform.position);
			}
		}
		else if (MoveType == EnumMoveType.Path)
		{
			float pathSpeed = Path.GetPathSpeed(_pathMovePercent);
			if (pathSpeed > 0f && Path.pathLength > 0f)
			{
				float num2 = pathSpeed * num / Path.pathLength;
				_pathMovePercent += num2;
				_pathMovePercent %= 1f;
				ControlObject.transform.position = Path.GetPathPosition(_pathMovePercent, ignoreNormalisation: false);
			}
		}
	}

	public void UpdateMe()
	{
		Update();
	}

	public void Simulate_begin()
	{
		if (ControlObject != null)
		{
			_simulateBeginPosition = ControlObject.transform.position;
			_simulateBeginRotation = ControlObject.transform.rotation;
		}
		moveBegin();
	}

	public void Simulate_stop()
	{
		if (ControlObject != null && _simulateBeginPosition.HasValue && _simulateBeginRotation.HasValue)
		{
			ControlObject.transform.position = _simulateBeginPosition.Value;
			ControlObject.transform.rotation = _simulateBeginRotation.Value;
		}
		_moveLastTime = 0f;
	}

	private void moveBegin()
	{
		if (MoveType != EnumMoveType.Path || (Path.speedList.realNumberOfPoints != 0 && !Path.GetPathSpeed(0f).AlmostZero()))
		{
			_moveLastTime = GLMisc.GetFrameTime();
			setObjectStartPosition();
		}
	}

	private void setObjectStartPosition()
	{
		if (!(ControlObject == null))
		{
			if (MoveType == EnumMoveType.Circle)
			{
				ControlObject.transform.position = transform.position + (ControlObject.transform.position - transform.position).normalized * ParamCircle_radius;
			}
			else if (MoveType == EnumMoveType.Path)
			{
				_pathMovePercent = Path.GetNearestPoint(ControlObject.transform.position, ignoreNormalisation: false, 3);
				_pathMovePercent = Mathf.Clamp01(_pathMovePercent);
				ControlObject.transform.position = Path.GetPathPosition(_pathMovePercent, ignoreNormalisation: false);
			}
		}
	}
}
