using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandTransformAgent : TransformAgent
{
	public THomeLandEntity entity { get; internal set; }

	public override bool isValueNull => Value == null;

	public override Vector3 position
	{
		get
		{
			if (!(Value != null))
			{
				return Vector3.zero;
			}
			return Value.position;
		}
		set
		{
			if (!(Value == null))
			{
				Value.position = value;
			}
		}
	}

	public Vector3 localPosition
	{
		get
		{
			if (!(Value != null))
			{
				return Vector3.zero;
			}
			return Value.localPosition;
		}
		set
		{
			if (!(Value == null))
			{
				Value.localPosition = value;
			}
		}
	}

	public override Vector3 dataPos => entity.unityPosOfData;

	public override Quaternion localRotation
	{
		get
		{
			if (!Value)
			{
				return Quaternion.identity;
			}
			return Value.localRotation;
		}
		set
		{
			if (!(Value == null))
			{
				Value.localRotation = value;
			}
		}
	}

	public override Quaternion rotation
	{
		get
		{
			if (!Value)
			{
				return Quaternion.identity;
			}
			return Value.rotation;
		}
		set
		{
			if (!(Value == null))
			{
				Value.rotation = value;
			}
		}
	}

	public override Vector3 forward
	{
		get
		{
			if (!Value)
			{
				return Vector3.forward;
			}
			return Value.forward;
		}
		set
		{
			if (!(Value == null))
			{
				Value.forward = value;
			}
		}
	}

	public override Vector3 eulerAngles
	{
		get
		{
			if (!Value)
			{
				return Vector3.zero;
			}
			return Value.eulerAngles;
		}
		set
		{
			if (!(Value == null))
			{
				Value.eulerAngles = value;
			}
		}
	}

	public override void LookAt(Transform target)
	{
		if (!(Value == null))
		{
			Value.LookAt(target);
		}
	}

	public override void LookAt(Vector3 worldPosition)
	{
		if (!(Value == null))
		{
			Value.LookAt(worldPosition, Vector3.up);
		}
	}

	public override void LookAt(Vector3 worldPosition, Vector3 worldUp)
	{
		if (!(Value == null))
		{
			Value.LookAt(worldPosition, worldUp);
		}
	}

	public override Vector3 TransformDirection(Vector3 direction)
	{
		if (Value == null)
		{
			return default;
		}
		return Value.TransformDirection(direction);
	}

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
	}
}
