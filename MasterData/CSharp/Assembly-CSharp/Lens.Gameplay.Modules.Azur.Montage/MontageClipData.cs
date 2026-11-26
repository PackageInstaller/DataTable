using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class MontageClipData
{
	public double start;

	public double duration;

	public bool isInfinite;

	public PropertyName exposedName;

	public double end => start + duration;

	public virtual void LoadAssets(Dictionary<string, UnityEngine.Object> assetDict)
	{
	}

	public virtual bool CheckAllAssetsLoaded()
	{
		return true;
	}
}
