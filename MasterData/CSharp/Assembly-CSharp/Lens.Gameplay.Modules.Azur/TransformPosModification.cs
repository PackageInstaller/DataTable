using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class TransformPosModification : CustomPropertyModificationBase
{
	public Vector3 overrideLocalPos = Vector3.negativeInfinity;

	public override void Apply(GameObject goRoot)
	{
		if (!goRoot)
		{
			return;
		}
		Transform transform = FindTargetTransform(goRoot);
		if ((bool)transform)
		{
			Vector3 localPosition = transform.localPosition;
			if (overrideLocalPos.x != float.NegativeInfinity)
			{
				localPosition.x = overrideLocalPos.x;
			}
			if (overrideLocalPos.y != float.NegativeInfinity)
			{
				localPosition.y = overrideLocalPos.y;
			}
			if (overrideLocalPos.z != float.NegativeInfinity)
			{
				localPosition.z = overrideLocalPos.z;
			}
			transform.localPosition = localPosition;
		}
	}
}
