using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class CustomColor : CustomBase
{
	public Color value;

	public override void UpdateValue(Material mat)
	{
		mat.SetColor(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetColor(key, value);
	}
}
