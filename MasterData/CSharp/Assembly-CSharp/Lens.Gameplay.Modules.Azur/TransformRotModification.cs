using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class TransformRotModification : CustomPropertyModificationBase
{
	public Quaternion overrideLocalRot = new Quaternion(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

	public override void Apply(GameObject goRoot)
	{
		if (!goRoot)
		{
			return;
		}
		Transform transform = FindTargetTransform(goRoot);
		if ((bool)transform)
		{
			Quaternion localRotation = transform.localRotation;
			if (overrideLocalRot.x != float.NegativeInfinity)
			{
				localRotation.x = overrideLocalRot.x;
			}
			if (overrideLocalRot.y != float.NegativeInfinity)
			{
				localRotation.y = overrideLocalRot.y;
			}
			if (overrideLocalRot.z != float.NegativeInfinity)
			{
				localRotation.z = overrideLocalRot.z;
			}
			if (overrideLocalRot.w != float.NegativeInfinity)
			{
				localRotation.w = overrideLocalRot.w;
			}
			transform.localRotation = localRotation;
		}
	}
}
