using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct PolyLinePoint
{
	public Transform Target;

	public Vector3 LocalPosition;

	public EPolyLinePoint PointType;

	public Vector3 WorldPosition
	{
		get
		{
			if (!(Target == null))
			{
				return Target.TransformPoint(LocalPosition);
			}
			return LocalPosition;
		}
	}
}
