using UnityEngine;

public static class APJGHEIMNPO
{
	public static bool KFLOAHKOAAD(this Transform PPJGFEAOAKE, Camera NBKOHMKKJII)
	{
		return GeometryUtility.TestPlanesAABB(bounds: new Bounds(PPJGFEAOAKE.position, PPJGFEAOAKE.localScale), planes: GeometryUtility.CalculateFrustumPlanes(NBKOHMKKJII));
	}
}
