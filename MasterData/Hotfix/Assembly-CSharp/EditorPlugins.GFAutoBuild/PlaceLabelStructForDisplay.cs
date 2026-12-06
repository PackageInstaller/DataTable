using System;
using UnityEngine;

namespace EditorPlugins.GFAutoBuild;

[Serializable]
public class PlaceLabelStructForDisplay
{
	public Vector3 pos;

	public int matId;

	public string name;

	public Color color = Color.black;

	public PlaceLabelStruct IBAKFAMKJMD()
	{
		return new PlaceLabelStruct(matId);
	}
}
