using UnityEngine;

namespace Gameplay.Modules.BigWorld;

public class TransformData
{
	public Vector3 localPosition { get; set; }

	public Quaternion localRotation { get; set; }

	public Vector3 localScale { get; set; }

	public TransformData(Vector3 position, Quaternion rotation, Vector3 scale)
	{
		localPosition = position;
		localRotation = rotation;
		localScale = scale;
	}

	public TransformData DeepCopy()
	{
		return new TransformData(localPosition, localRotation, localScale);
	}
}
