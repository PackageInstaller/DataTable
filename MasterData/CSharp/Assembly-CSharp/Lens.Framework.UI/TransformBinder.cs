using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(Transform))]
public class TransformBinder : BinderBase
{
	public enum AttributeType
	{
		position = 10001,
		localPosition = 20001,
		eulerAngles = 30001,
		localEulerAngles = 40001,
		rotation = 50002,
		localRotation = 60002,
		localScale = 70001,
		right = 80001,
		up = 90001,
		forward = 100001
	}

	public override void SetVector3(Object mono, int linkerType, Vector3 value)
	{
		base.SetVector3(mono, linkerType, value);
		if (!(mono == null))
		{
			Transform transform = mono as Transform;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.position:
				transform.position = value;
				break;
			case AttributeType.localPosition:
				transform.localPosition = value;
				break;
			case AttributeType.eulerAngles:
				transform.eulerAngles = value;
				break;
			case AttributeType.localEulerAngles:
				transform.localEulerAngles = value;
				break;
			case AttributeType.right:
				transform.right = value;
				break;
			case AttributeType.up:
				transform.up = value;
				break;
			case AttributeType.forward:
				transform.forward = value;
				break;
			case AttributeType.localScale:
				transform.localScale = value;
				break;
			}
		}
	}

	public override void SetQuaternion(Object mono, int linkerType, Quaternion value)
	{
		base.SetQuaternion(mono, linkerType, value);
		if (!(mono == null))
		{
			Transform transform = mono as Transform;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.rotation:
				transform.rotation = value;
				break;
			case AttributeType.localRotation:
				transform.localRotation = value;
				break;
			}
		}
	}
}
