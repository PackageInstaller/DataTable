using UnityEngine;

public class SmoothTransform : MonoBehaviour
{
	public static bool fixedUpdate;

	private Transform _cached;

	private bool _dirtyPosition;

	private float _smoothTimeForPosition;

	private Vector3 _speedForPosition;

	private Vector3 _position;

	private bool _dirtyScale;

	private float _smoothTimeForScale;

	private Vector3 _speedForScale;

	private Vector3 _scale;

	private bool _dirtyRotation;

	private Quaternion _startRotation;

	private Quaternion _rotation;

	private float _smoothTimeForRotation;

	private float _rotationLerp;

	private float _speedForRotationLerp;

	public static void Enable(Transform self, bool value)
	{
		Find(self).enabled = value;
	}

	public static void Translate(Transform self, Vector3 position, float smoothTime)
	{
		Find(self).Translate(position, smoothTime);
	}

	public static void Scale(Transform self, Vector3 scale, float smoothTime)
	{
		Find(self).Scale(scale, smoothTime);
	}

	public static void Rotate(Transform self, Quaternion rot, float smoothTime)
	{
		Find(self).Rotate(rot, smoothTime);
	}

	public static void Tick(Transform self, float deltaTime)
	{
		Find(self).Tick(deltaTime);
	}

	private void Awake()
	{
		_cached = transform;
		_position = _cached.position;
		_scale = _cached.localScale;
		_rotation = _cached.rotation;
	}

	private void LateUpdate()
	{
		if (!fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	private void FixedUpdate()
	{
		if (fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	public void Translate(Vector3 position, float smoothTime)
	{
		_smoothTimeForPosition = smoothTime;
		_position = position;
		if (smoothTime == 0f)
		{
			_dirtyPosition = false;
			_speedForPosition = Vector3.zero;
			_cached.position = _position;
		}
		else
		{
			_dirtyPosition = true;
		}
	}

	public void Scale(Vector3 scale, float smoothTime)
	{
		_smoothTimeForScale = smoothTime;
		_scale = scale;
		if (smoothTime == 0f)
		{
			_dirtyScale = false;
			_speedForScale = Vector3.zero;
			_cached.localScale = _scale;
		}
		else
		{
			_dirtyScale = true;
		}
	}

	public void Rotate(Quaternion rot, float smoothTime)
	{
		_startRotation = _cached.rotation;
		_rotation = rot;
		_rotationLerp = 0f;
		_smoothTimeForRotation = smoothTime;
		if (smoothTime == 0f)
		{
			_dirtyRotation = false;
			_speedForRotationLerp = 0f;
			_cached.rotation = _rotation;
		}
		else
		{
			_dirtyRotation = true;
		}
	}

	private static SmoothTransform Find(Transform target)
	{
		SmoothTransform smoothTransform = target.GetComponent<SmoothTransform>();
		if (smoothTransform == null)
		{
			smoothTransform = target.gameObject.AddComponent<SmoothTransform>();
		}
		return smoothTransform;
	}

	private void Tick(float deltaTime)
	{
		if (_dirtyPosition || _dirtyScale || _dirtyRotation)
		{
			UpdatePosition();
			UpdateScale();
			UpdateRotation();
		}
	}

	private void UpdatePosition()
	{
		if (_dirtyPosition)
		{
			Vector3 position = Vector3.SmoothDamp(_cached.position, _position, ref _speedForPosition, _smoothTimeForPosition);
			_cached.position = position;
			if (Vector3.Distance(_cached.position, _position) < 1E-05f)
			{
				_dirtyPosition = false;
			}
		}
	}

	private void UpdateScale()
	{
		if (_dirtyScale)
		{
			_cached.localScale = Vector3.SmoothDamp(_cached.localScale, _scale, ref _speedForScale, _smoothTimeForScale);
			if (Vector3.Distance(_cached.localScale, _scale) < 1E-05f)
			{
				_dirtyScale = false;
			}
		}
	}

	private void UpdateRotation()
	{
		if (_dirtyRotation)
		{
			_rotationLerp = Mathf.SmoothDamp(_rotationLerp, 1.1f, ref _speedForRotationLerp, _smoothTimeForRotation);
			if (_rotationLerp >= 1f)
			{
				_dirtyRotation = false;
				_cached.rotation = _rotation;
			}
			else
			{
				_cached.rotation = Quaternion.Slerp(_startRotation, _rotation, _rotationLerp);
			}
		}
	}
}
