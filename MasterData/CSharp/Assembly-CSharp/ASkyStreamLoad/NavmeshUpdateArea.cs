using System.Collections.Generic;
using UnityEngine;

namespace ASkyStreamLoad;

public class NavmeshUpdateArea : MonoBehaviour
{
	public Bounds bounds;

	public int graphIndex;

	public List<Vector2Int> updateCoords = new List<Vector2Int>();

	public string areaName;

	private void Start()
	{
		int graphCount = PathFinder.Loader.GraphCount;
		if (graphCount > 0 && graphIndex < graphCount)
		{
			AddBoundsToGraph(graphIndex);
		}
	}

	private void AddBoundsToGraph(int index)
	{
		if (string.IsNullOrEmpty(areaName))
		{
			return;
		}
		GraphLoader graphLoader = PathFinder.Loader.GetGraphLoader(index);
		if (graphLoader == null)
		{
			return;
		}
		foreach (Vector2Int updateCoord in updateCoords)
		{
			graphLoader.AddProtectedBlock(updateCoord, areaName);
		}
	}
}
