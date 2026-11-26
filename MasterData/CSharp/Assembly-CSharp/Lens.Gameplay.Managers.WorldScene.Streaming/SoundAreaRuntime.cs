using System;
using Lens.Gameplay.RefLibs.Criware;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public struct SoundAreaRuntime
{
	public int hashId;

	public byte areaType;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 p1;

	public Vector3 p2;

	public Vector3 size;

	public float height;

	public int pointStart;

	public int pointCount;

	public int soundStart;

	public int soundCount;

	public Vector3 GetAreaClosestPoint(Vector3 listenerPos, ReadOnlySpan<Vector3> points)
	{
		if (areaType == 0)
		{
			return position;
		}
		Vector3 vector = Vector3.zero;
		Vector3 pointTarget = Quaternion.Inverse(rotation) * (listenerPos - position);
		switch ((SoundArea.AreaType)areaType)
		{
		case SoundArea.AreaType.Line:
			vector = SoundAreaUtility.GetClosestPointOfLine(p1, p2, pointTarget);
			break;
		case SoundArea.AreaType.Box:
			vector = SoundAreaUtility.GetClosestPointOfBox(size, pointTarget);
			break;
		case SoundArea.AreaType.Plane:
			vector = SoundAreaUtility.GetClosestPointOfPlane(size, pointTarget);
			break;
		case SoundArea.AreaType.PolyShape:
			vector = SoundAreaUtility.GetClosestPointOfPolygon(points, height, pointTarget);
			break;
		}
		return position + rotation * vector;
	}
}
