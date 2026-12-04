using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Internal;

namespace IQIGame.Onigao.GameAOT;

public static class PhysicsUtility
{
	private static RaycastHit[] raycastHits10 = new RaycastHit[10];

	public static bool RaycastNonAllocList10(Vector3 origin, Vector3 direction, ICollection<RaycastHit> results, [DefaultValue("Mathf.Infinity")] float maxDistance, [DefaultValue("DefaultRaycastLayers")] int layerMask)
	{
		int num = Physics.RaycastNonAlloc(new Ray(origin, direction), raycastHits10, maxDistance, layerMask);
		for (int i = 0; i < num; i++)
		{
			results.Add(raycastHits10[i]);
		}
		return num > 0;
	}

	public static int RaycastNonAlloc10(Vector3 origin, Vector3 direction, out IReadOnlyList<RaycastHit> results, [DefaultValue("Mathf.Infinity")] float maxDistance, [DefaultValue("DefaultRaycastLayers")] int layerMask)
	{
		Ray ray = new Ray(origin, direction);
		results = raycastHits10;
		return Physics.RaycastNonAlloc(ray, raycastHits10, maxDistance, layerMask);
	}
}
