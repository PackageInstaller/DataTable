using System;
using UnityEngine;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneCameraPosePoint
{
	[Range(0f, 1f)]
	public float t;

	public Vector3 position;

	public Vector3 euler;

	public string anchorName = string.Empty;

	public float fov;
}
