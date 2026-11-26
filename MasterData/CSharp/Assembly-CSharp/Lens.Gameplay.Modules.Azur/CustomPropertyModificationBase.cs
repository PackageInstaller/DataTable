using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public abstract class CustomPropertyModificationBase
{
	public string path;

	public abstract void Apply(GameObject goRoot);

	protected virtual Transform FindTargetTransform(GameObject goRoot)
	{
		if (string.IsNullOrEmpty(path))
		{
			return goRoot.transform;
		}
		return goRoot.transform.Find(path);
	}
}
