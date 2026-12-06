using System.Collections.Generic;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class TrackPointBindInfo : MonoBehaviour
{
	public List<Transform> points;

	public Dictionary<uint, Transform> pointDic = new Dictionary<uint, Transform>();

	private void Awake()
	{
		DNGOOEBKGBL();
		gameObject.SetActive(value: true);
		foreach (Transform point in points)
		{
			if (uint.TryParse(point.name, out var result))
			{
				pointDic.set_Item(result, point);
			}
		}
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		Collider[] componentsInChildren2 = GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
	}

	private void DNGOOEBKGBL()
	{
		points = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (uint.TryParse(child.name, out var _))
			{
				points.Add(child);
			}
		}
	}

	public Transform AMPBIDHIFJI(uint MAPBNAFHLBB)
	{
		if (pointDic.TryGetValue(MAPBNAFHLBB, out var value))
		{
			return value;
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		foreach (Transform point in points)
		{
			Gizmos.DrawWireSphere(point.position, 1f);
		}
	}
}
