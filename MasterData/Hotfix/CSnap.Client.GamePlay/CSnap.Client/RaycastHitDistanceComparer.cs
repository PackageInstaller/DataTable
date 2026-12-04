using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public sealed class RaycastHitDistanceComparer : IComparer<RaycastHit>
{
	public static readonly RaycastHitDistanceComparer Instance = new RaycastHitDistanceComparer();

	public int Compare(RaycastHit a, RaycastHit b)
	{
		return a.distance.CompareTo(b.distance);
	}
}
