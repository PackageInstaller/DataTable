using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class CustomFloat : CustomBase
{
	public float value;

	public override void UpdateValue(Material mat)
	{
		mat.SetFloat(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetFloat(key, value);
	}
}
