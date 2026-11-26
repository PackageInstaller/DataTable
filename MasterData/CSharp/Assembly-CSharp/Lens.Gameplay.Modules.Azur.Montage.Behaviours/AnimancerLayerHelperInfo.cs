using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Animancer;

namespace Lens.Gameplay.Modules.Azur.Montage.Behaviours;

[Serializable]
public class AnimancerLayerHelperInfo : IClass
{
	public int layerIndex = -1;

	public bool isAdditive;

	public List<AnimancerStateHelperInfo> states = new List<AnimancerStateHelperInfo>();

	public AnimancerLayer layer;

	public float stateSumWeight;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetAdditive(bool additive)
	{
		if (additive != isAdditive)
		{
			layer.IsAdditive = additive;
			isAdditive = additive;
		}
	}

	public void OnReset()
	{
		states.Clear();
		layerIndex = -1;
		isAdditive = false;
		layer = null;
		stateSumWeight = 0f;
	}
}
