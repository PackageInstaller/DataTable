using System;
using UnityEngine;

namespace ShinySSRR;

[Serializable]
public struct SubMeshSettingsData
{
	[Range(0f, 1f)]
	public float metallic;

	[Range(0f, 1f)]
	public float smoothness;
}
