using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class CustomKeyWord : CustomBase
{
	public bool value;

	public override void UpdateValue(Material mat)
	{
		if (value)
		{
			mat.EnableKeyword(key);
		}
		else
		{
			mat.DisableKeyword(key);
		}
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetFloat(key, value ? 1 : 0);
	}
}
