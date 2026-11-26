using System;
using Lens.Gameplay.RefLibs.Criware;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class SoundAreaData
{
	public Vector3 position;

	public Quaternion rotation;

	public int hashId;

	public SoundArea.AreaType areaType;

	public Vector3 point1V3;

	public Vector3 point2V3;

	public Vector3 sizeV3;

	public Vector3[] pointV3s;

	public float height;

	public int[] soundHashIds;

	public string levelName = "";

	public Vector3 GetAreaClosestPoint(Vector3 listenerPos)
	{
		if (areaType == SoundArea.AreaType.Point)
		{
			return position;
		}
		Vector3 vector = Vector3.zero;
		Vector3 pointTarget = Quaternion.Inverse(rotation) * (listenerPos - position);
		switch (areaType)
		{
		case SoundArea.AreaType.Line:
			vector = SoundAreaUtility.GetClosestPointOfLine(point1V3, point2V3, pointTarget);
			break;
		case SoundArea.AreaType.Box:
			vector = SoundAreaUtility.GetClosestPointOfBox(sizeV3, pointTarget);
			break;
		case SoundArea.AreaType.Plane:
			vector = SoundAreaUtility.GetClosestPointOfPlane(sizeV3, pointTarget);
			break;
		case SoundArea.AreaType.PolyShape:
			vector = SoundAreaUtility.GetClosestPointOfPolygon(pointV3s, height, pointTarget);
			break;
		}
		return position + rotation * vector;
	}
}
