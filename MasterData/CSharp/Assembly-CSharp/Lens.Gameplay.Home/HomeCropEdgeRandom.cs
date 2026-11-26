using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeCropEdgeRandom : MonoBehaviour
{
	public List<GameObject> edgeGoList = new List<GameObject>();

	public List<HomeCropEdge> edgeList = new List<HomeCropEdge>();

	private void CollectEdges()
	{
		edgeList.Clear();
		HomeCropEdge[] componentsInChildren = transform.GetComponentsInChildren<HomeCropEdge>();
		foreach (HomeCropEdge item in componentsInChildren)
		{
			edgeList.Add(item);
		}
	}

	private void RandomEdge()
	{
		foreach (HomeCropEdge edge in edgeList)
		{
			edge.SetEdge(edgeGoList.get_Item(Random.Range(0, edgeGoList.Count)));
		}
	}

	private void OnEnable()
	{
		RandomEdge();
	}
}
