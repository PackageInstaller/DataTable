using UnityEngine;

public class LinearTransform : MonoBehaviour
{
	private Transform _cached;

	private CharacterController _cc;

	private bool _dirtyPosition;

	private bool _dirtyScale;

	private bool _dirtyRotation;

	private float _periodForPosition;

	private float _periodForScale;

	private float _periodForRotation;

	private Vector3 _position;

	private Vector3 _scale;

	private float _rotation;

	private Vector3 _destPosition;

	private Vector3 _destScale;

	private float _destRotation;

	private bool _loopForPosition;

	private bool _loopForScale;

	private bool _loopForRotation;

	private float _startTimeForPosition;

	private float _startTimeForScale;

	private float _startTimeForRotation;

	private Vector3 _axis;

	public static void Translate(Transform self, Vector3 position, Vector3 dest, float period, bool loop = true)
	{
		LinearTransform linearTransform = Find(self);
		if (linearTransform != null)
		{
			linearTransform.enabled = true;
			linearTransform._dirtyPosition = true;
			linearTransform._periodForPosition = period;
			linearTransform._position = position;
			linearTransform._destPosition = dest;
			linearTransform._loopForPosition = loop;
			linearTransform._startTimeForPosition = Time.time;
		}
	}

	public static void Scale(Transform self, Vector3 scale, Vector3 dest, float period, bool loop = true)
	{
		LinearTransform linearTransform = Find(self);
		if (linearTransform != null)
		{
			linearTransform.enabled = true;
			linearTransform._dirtyScale = true;
			linearTransform._periodForScale = period;
			linearTransform._scale = scale;
			linearTransform._destScale = dest;
			linearTransform._loopForScale = loop;
			linearTransform._startTimeForScale = Time.time;
		}
	}

	public static void Rotate(Transform self, Vector3 axis, float angle, float dest, float period, bool loop = true)
	{
		LinearTransform linearTransform = Find(self);
		if (linearTransform != null)
		{
			linearTransform.enabled = true;
			linearTransform._dirtyRotation = true;
			linearTransform._periodForRotation = period;
			linearTransform._rotation = angle;
			linearTransform._destRotation = dest;
			linearTransform._axis = axis;
			linearTransform._loopForRotation = loop;
			linearTransform._startTimeForRotation = Time.time;
		}
	}

	public static bool Active(Transform self)
	{
		LinearTransform linearTransform = Find(self);
		if (linearTransform != null)
		{
			if (!linearTransform._dirtyPosition && !linearTransform._dirtyScale)
			{
				return linearTransform._dirtyRotation;
			}
			return true;
		}
		return false;
	}

	private void Awake()
	{
		_cached = transform;
		_cc = GetComponent<CharacterController>();
	}

	private void LateUpdate()
	{
		UpdatePosition();
		UpdateScale();
		UpdateRotation();
		if (!_dirtyPosition && !_dirtyScale && !_dirtyRotation)
		{
			enabled = false;
		}
	}

	private static LinearTransform Find(Transform target)
	{
		LinearTransform linearTransform = target.GetComponent<LinearTransform>();
		if (linearTransform == null)
		{
			linearTransform = target.gameObject.AddComponent<LinearTransform>();
		}
		return linearTransform;
	}

	private void UpdatePosition()
	{
		if (!_dirtyPosition)
		{
			return;
		}
		float num = Time.time - _startTimeForPosition;
		if (num < _periodForPosition)
		{
			Vector3 vector = Vector3.Lerp(_position, _destPosition, num / _periodForPosition);
			if (_cc != null)
			{
				Vector3 motion = vector - _cached.position;
				_cc.Move(motion);
			}
			else
			{
				_cached.position = vector;
			}
		}
		else if (_loopForPosition)
		{
			_startTimeForPosition = Time.time;
		}
		else
		{
			_dirtyPosition = false;
		}
	}

	private void UpdateScale()
	{
		if (_dirtyScale)
		{
			float num = Time.time - _startTimeForScale;
			if (num < _periodForScale)
			{
				_cached.localScale = Vector3.Lerp(_scale, _destScale, num / _periodForScale);
			}
			else if (_loopForScale)
			{
				_startTimeForScale = Time.time;
			}
			else
			{
				_dirtyScale = false;
			}
		}
	}

	private void UpdateRotation()
	{
		if (_dirtyRotation)
		{
			if (Time.time - _startTimeForRotation < _periodForRotation)
			{
				float angle = Time.deltaTime / _periodForRotation * (_destRotation - _rotation);
				_cached.Rotate(_axis, angle);
			}
			else if (_loopForRotation)
			{
				_startTimeForRotation = Time.time;
			}
			else
			{
				_dirtyRotation = false;
			}
		}
	}
}
