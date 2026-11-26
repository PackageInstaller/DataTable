using System;
using System.Collections.Generic;

namespace Lens.Gameplay.EditorTools;

[Serializable]
public class ProgramAssetIssue
{
	public int worldItemId;

	public string prefabName;

	public List<string> lodGroupNodeName = new List<string>();

	public List<string> lodGroup = new List<string>();

	public List<string> effectControlNoResources = new List<string>();

	public List<string> effectControlNotPrefab = new List<string>();

	public List<string> effectOthers = new List<string>();

	public List<string> meshColliders = new List<string>();

	public List<string> timelines = new List<string>();

	public bool hasSMRorMultiSubMeshes;

	public bool HasIssue()
	{
		if (lodGroupNodeName.Count <= 0 && lodGroup.Count <= 0 && effectControlNoResources.Count <= 0 && effectControlNotPrefab.Count <= 0 && effectOthers.Count <= 0 && meshColliders.Count <= 0)
		{
			return timelines.Count > 0;
		}
		return true;
	}

	public override string ToString()
	{
		if (worldItemId == 0)
		{
			return string.Empty;
		}
		string text = $"{worldItemId} | {prefabName}\n";
		for (int i = 0; i < lodGroupNodeName.Count; i++)
		{
			text = text + lodGroupNodeName.get_Item(i) + "\n";
		}
		for (int j = 0; j < lodGroup.Count; j++)
		{
			text = text + lodGroup.get_Item(j) + "\n";
		}
		for (int k = 0; k < effectControlNoResources.Count; k++)
		{
			text = text + effectControlNoResources.get_Item(k) + "\n";
		}
		for (int l = 0; l < effectControlNotPrefab.Count; l++)
		{
			text = text + effectControlNotPrefab.get_Item(l) + "\n";
		}
		for (int m = 0; m < effectOthers.Count; m++)
		{
			text = text + effectOthers.get_Item(m) + "\n";
		}
		for (int n = 0; n < meshColliders.Count; n++)
		{
			text = text + meshColliders.get_Item(n) + "\n";
		}
		for (int num = 0; num < timelines.Count; num++)
		{
			text = text + timelines.get_Item(num) + "\n";
		}
		return text;
	}
}
