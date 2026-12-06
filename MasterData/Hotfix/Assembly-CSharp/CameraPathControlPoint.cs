using UnityEngine;

[ExecuteInEditMode]
public class CameraPathControlPoint : MonoBehaviour
{
	public string givenName = "";

	public string customName = "";

	public string fullName = "";

	[SerializeField]
	private Vector3 _position;

	[SerializeField]
	private bool _splitControlPoints;

	[SerializeField]
	private Vector3 _forwardControlPoint;

	[SerializeField]
	private Vector3 _backwardControlPoint;

	[SerializeField]
	private Vector3 _pathDirection = Vector3.forward;

	public int index;

	public float percentage;

	public float normalisedPercentage;

	public Vector3 localPosition
	{
		get
		{
			return transform.rotation * _position;
		}
		set
		{
			_position = Quaternion.Inverse(transform.rotation) * value;
		}
	}

	public Vector3 worldPosition
	{
		get
		{
			return LocalToWorldPosition(_position);
		}
		set
		{
			_position = WorldToLocalPosition(value);
		}
	}

	public Vector3 forwardControlPointWorld
	{
		get
		{
			return forwardControlPoint + transform.position;
		}
		set
		{
			forwardControlPoint = value - transform.position;
		}
	}

	public Vector3 forwardControlPoint
	{
		get
		{
			return transform.rotation * (_forwardControlPoint + _position);
		}
		set
		{
			Vector3 vector = value;
			vector = Quaternion.Inverse(transform.rotation) * vector;
			vector += -_position;
			_forwardControlPoint = vector;
		}
	}

	public Vector3 forwardControlPointLocal
	{
		get
		{
			return transform.rotation * _forwardControlPoint;
		}
		set
		{
			Vector3 vector = value;
			vector = Quaternion.Inverse(transform.rotation) * vector;
			_forwardControlPoint = vector;
		}
	}

	public Vector3 backwardControlPointWorld
	{
		get
		{
			return backwardControlPoint + transform.position;
		}
		set
		{
			backwardControlPoint = value - transform.position;
		}
	}

	public Vector3 backwardControlPoint
	{
		get
		{
			Vector3 vector = (_splitControlPoints ? _backwardControlPoint : (-_forwardControlPoint));
			return transform.rotation * (vector + _position);
		}
		set
		{
			Vector3 vector = value;
			vector = Quaternion.Inverse(transform.rotation) * vector;
			vector += -_position;
			if (_splitControlPoints)
			{
				_backwardControlPoint = vector;
			}
			else
			{
				_forwardControlPoint = -vector;
			}
		}
	}

	public bool splitControlPoints
	{
		get
		{
			return _splitControlPoints;
		}
		set
		{
			if (value != _splitControlPoints)
			{
				_backwardControlPoint = -_forwardControlPoint;
			}
			_splitControlPoints = value;
		}
	}

	public Vector3 trackDirection
	{
		get
		{
			return _pathDirection;
		}
		set
		{
			if (!(value == Vector3.zero))
			{
				_pathDirection = value.normalized;
			}
		}
	}

	public string displayName
	{
		get
		{
			if (customName != "")
			{
				return customName;
			}
			return givenName;
		}
	}

	private void OnEnable()
	{
		hideFlags = HideFlags.HideInInspector;
	}

	public Vector3 WorldToLocalPosition(Vector3 _worldPosition)
	{
		Vector3 vector = _worldPosition - transform.position;
		return Quaternion.Inverse(transform.rotation) * vector;
	}

	public Vector3 LocalToWorldPosition(Vector3 _localPosition)
	{
		return transform.rotation * _localPosition + transform.position;
	}

	public void CopyData(CameraPathControlPoint to)
	{
		to.customName = customName;
		to.index = index;
		to.percentage = percentage;
		to.normalisedPercentage = normalisedPercentage;
		to.worldPosition = worldPosition;
		to.splitControlPoints = _splitControlPoints;
		to.forwardControlPoint = _forwardControlPoint;
		to.backwardControlPoint = _backwardControlPoint;
	}
}
