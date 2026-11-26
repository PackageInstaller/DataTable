using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class ItemRenderLODData
{
	[SerializeField]
	private List<ItemLODMeshIndexerBase> m_TargetMeshes = new List<ItemLODMeshIndexerBase>();

	[SerializeField]
	private float m_Threshold;

	public IReadOnlyList<ItemLODMeshIndexerBase> TargetMeshes => m_TargetMeshes;

	public float ThresholdFactor => m_Threshold;
}
