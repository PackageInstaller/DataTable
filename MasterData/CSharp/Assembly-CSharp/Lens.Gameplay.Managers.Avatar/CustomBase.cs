using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public abstract class CustomBase
{
	public string matType;

	public string key;

	public abstract void UpdateValue(Material mat);

	public abstract void UpdateValueBlock(MaterialPropertyBlock block);
}
