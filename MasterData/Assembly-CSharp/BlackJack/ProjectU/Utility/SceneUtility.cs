using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class SceneUtility
{
	public static Vector3 GetPhysicsPosition(Vector3 p1)
	{
		Vector3 origin = p1 + new Vector3(0f, 20f, 0f);
		Ray ray = new Ray(origin, Vector3.down);
		LayerMask layerMask = 1 << LayerMask.NameToLayer("Terrain");
		if (!Physics.Raycast(ray, out var hitInfo, 100f, layerMask))
		{
			return p1;
		}
		return hitInfo.point;
	}

	public static Vector3 GetPhysicsPosition(Vector3 p1, LayerMask p2)
	{
		Vector3 origin = p1 + new Vector3(0f, 20f, 0f);
		if (!Physics.Raycast(new Ray(origin, Vector3.down), out var hitInfo, 100f, p2))
		{
			return p1;
		}
		return hitInfo.point;
	}

	public static Vector3 GetPhysicsGroundPosition(Vector3 p1)
	{
		return GetPhysicsPosition(p1, (1 << LayerMask.NameToLayer("MoveTerrain")) | (1 << LayerMask.NameToLayer("Terrain")));
	}

	public static void IgnoreCameraCullMask(Camera p1)
	{
		if (p1 != null)
		{
			p1.cullingMask &= ~(1 << LayerMask.NameToLayer("TouchEffect"));
			p1.cullingMask &= ~(1 << LayerMask.NameToLayer("UI"));
			p1.cullingMask &= ~(1 << LayerMask.NameToLayer("3DUI"));
			p1.cullingMask &= ~(1 << LayerMask.NameToLayer("Hidden"));
		}
	}
}
