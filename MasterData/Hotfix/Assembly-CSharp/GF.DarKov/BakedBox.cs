using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public struct BakedBox
{
	public Vector3 center;

	public Quaternion rotation;

	public Vector3 size;
}
