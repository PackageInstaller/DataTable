using System;
using Azur.Core.Collection;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class RendererSerializeData
{
	public RendererHashList rendererMap = new RendererHashList();

	public ReadOnlyList0GC<SkinnedMeshRenderer> avatarRenderers => rendererMap.Values;

	public int renderCount => rendererMap.Count;

	public bool UseHighQuality { get; set; }

	public int GetRendererIndex(SkinnedMeshRenderer renderer)
	{
		if (!renderer)
		{
			return rendererMap.FindIndexByKey(renderer.name);
		}
		return -1;
	}

	public void Reset()
	{
	}
}
