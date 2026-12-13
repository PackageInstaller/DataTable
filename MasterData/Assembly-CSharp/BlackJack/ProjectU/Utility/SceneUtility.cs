using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class SceneUtility
{
	public static Vector3 GetPhysicsPosition(Vector3 _1)
	{
		Vector3 origin = _1 + new Vector3(0f, 20f, 0f);
		Ray ray = new Ray(origin, Vector3.down);
		LayerMask layerMask = 1 << LayerMask.NameToLayer("Terrain");
		if (!Physics.Raycast(ray, out var hitInfo, 100f, layerMask))
		{
			return _1;
		}
		return hitInfo.point;
	}

	public static Vector3 GetPhysicsPosition(Vector3 _1, LayerMask _1)
	{
		Vector3 origin = _1 + new Vector3(0f, 20f, 0f);
		if (!Physics.Raycast(new Ray(origin, Vector3.down), out var hitInfo, 100f, _1))
		{
			return _1;
		}
		return hitInfo.point;
	}

	public static Vector3 GetPhysicsGroundPosition(Vector3 _1)
	{
		return GetPhysicsPosition(_1, (1 << LayerMask.NameToLayer("MoveTerrain")) | (1 << LayerMask.NameToLayer("Terrain")));
	}

	public static void IgnoreCameraCullMask(Camera _1)
	{
		if (_1 != null)
		{
			_1.cullingMask &= ~(1 << LayerMask.NameToLayer("TouchEffect"));
			_1.cullingMask &= ~(1 << LayerMask.NameToLayer("UI"));
			_1.cullingMask &= ~(1 << LayerMask.NameToLayer("3DUI"));
			_1.cullingMask &= ~(1 << LayerMask.NameToLayer("Hidden"));
		}
	}
}
