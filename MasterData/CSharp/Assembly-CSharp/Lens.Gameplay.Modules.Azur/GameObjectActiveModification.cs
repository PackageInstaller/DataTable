using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class GameObjectActiveModification : CustomPropertyModificationBase
{
	public bool active;

	public override void Apply(GameObject goRoot)
	{
		if ((bool)goRoot)
		{
			Transform transform = FindTargetTransform(goRoot);
			if ((bool)transform)
			{
				transform.gameObject.SetActive(active);
			}
		}
	}
}
