using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public static class IMBOKDHEPAH
{
	private const float BDOJAKCJJMN = 0.2f;

	public static NavMeshData LCDPGLOIAGK(Vector3 KHILNMLJJBN, Vector2 DKGMOEBPAEL, float KKIJLGMOOJM)
	{
		if (DKGMOEBPAEL.x <= 0f || DKGMOEBPAEL.y <= 0f)
		{
			return null;
		}
		float num = 0.2f;
		Vector3 vector = new Vector3((DKGMOEBPAEL.x + num) * 2f, 0.2f, (DKGMOEBPAEL.y + num) * 2f);
		Vector3 vector2 = new Vector3(KHILNMLJJBN.x, KKIJLGMOOJM - 0.1f, KHILNMLJJBN.z);
		NavMeshBuildSource item = new NavMeshBuildSource
		{
			shape = NavMeshBuildSourceShape.Box,
			size = vector,
			transform = Matrix4x4.Translate(vector2),
			area = 0
		};
		return NavMeshBuilder.BuildNavMeshData(localBounds: new Bounds(vector2, vector + new Vector3(2f, 5.2f, 2f)), buildSettings: NAILHOBIFBE.ABDBGHBNFHP(), sources: new List<NavMeshBuildSource> { item }, position: Vector3.zero, rotation: Quaternion.identity);
	}
}
