using UnityEngine;
using UnityEngine.AI;

public static class LKDNGLIEFPB
{
	private static readonly Vector3 CPOKCEBFPMJ = Vector3.up * 5000f;

	private static bool BNNBJFIPIJF(NavMeshData DMLAAAJAFLL, int KCLDINHJKDC, ADKKBAEMDBP BLPFCCCIHMH)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		NavMeshDataInstance navMeshDataInstance = NavMesh.AddNavMeshData(DMLAAAJAFLL, CPOKCEBFPMJ, Quaternion.identity);
		if (!navMeshDataInstance.valid)
		{
			return false;
		}
		try
		{
			Bounds sourceBounds = DMLAAAJAFLL.sourceBounds;
			NavMeshQueryFilter navMeshQueryFilter = new NavMeshQueryFilter
			{
				agentTypeID = KCLDINHJKDC,
				areaMask = -1
			};
			float maxDistance = Mathf.Max(0.1f, sourceBounds.extents.magnitude);
			if (!NavMesh.SamplePosition(sourceBounds.center + CPOKCEBFPMJ, out var _, maxDistance, navMeshQueryFilter))
			{
				return false;
			}
			return BLPFCCCIHMH?.DIIELFEDCEA(CPOKCEBFPMJ, sourceBounds, navMeshQueryFilter) ?? true;
		}
		finally
		{
			navMeshDataInstance.Remove();
		}
	}

	public static bool CGIKAJKOHFJ(NavMeshData DMLAAAJAFLL, int KCLDINHJKDC)
	{
		return BNNBJFIPIJF(DMLAAAJAFLL, KCLDINHJKDC, null);
	}

	internal static ADKKBAEMDBP FMGMCEJGNEJ(NavMeshData DMLAAAJAFLL, int KCLDINHJKDC)
	{
		ADKKBAEMDBP aDKKBAEMDBP = new ADKKBAEMDBP(DMLAAAJAFLL, KCLDINHJKDC);
		if (!BNNBJFIPIJF(DMLAAAJAFLL, KCLDINHJKDC, aDKKBAEMDBP))
		{
			return null;
		}
		return aDKKBAEMDBP;
	}
}
