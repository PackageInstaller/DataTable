using System;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

[Serializable]
public struct GeometricPathPointSetting
{
	public PathSegmentType IncomingSegmentType;

	public Vector3 Forward;
}
