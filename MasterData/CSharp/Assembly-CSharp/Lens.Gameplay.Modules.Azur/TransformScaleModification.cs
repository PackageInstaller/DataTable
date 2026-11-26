using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class TransformScaleModification : CustomPropertyModificationBase
{
	public Vector3 overrideLocalScale = Vector3.negativeInfinity;

	public override void Apply(GameObject goRoot)
	{
		if (!goRoot)
		{
			return;
		}
		Transform transform = FindTargetTransform(goRoot);
		if ((bool)transform)
		{
			Vector3 localScale = transform.localScale;
			if (overrideLocalScale.x != float.NegativeInfinity)
			{
				localScale.x = overrideLocalScale.x;
			}
			if (overrideLocalScale.y != float.NegativeInfinity)
			{
				localScale.y = overrideLocalScale.y;
			}
			if (overrideLocalScale.z != float.NegativeInfinity)
			{
				localScale.z = overrideLocalScale.z;
			}
			transform.localScale = localScale;
		}
	}
}
