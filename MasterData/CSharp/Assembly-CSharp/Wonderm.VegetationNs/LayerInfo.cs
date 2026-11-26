using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class LayerInfo
{
	public string name;

	public int layerHash;

	public bool draw;

	[Range(0f, 1f)]
	public float intensity = 1f;

	public List<int> patchHashes;

	public List<PatchData> patchDatas;

	[NonSerialized]
	private List<PatchData> tempList;

	public void Init()
	{
		layerHash = name.GetHashCode();
		patchHashes?.Clear();
		patchDatas?.Clear();
		tempList?.Clear();
	}
}
