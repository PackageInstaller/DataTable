using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class CustomTex : CustomBase
{
	public Texture value;

	public override void UpdateValue(Material mat)
	{
		mat.SetTexture(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetTexture(key, value);
	}
}
