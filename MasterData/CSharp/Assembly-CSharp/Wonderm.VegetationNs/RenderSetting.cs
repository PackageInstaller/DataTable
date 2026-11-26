using System;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class RenderSetting
{
	public bool useInstance = true;

	public bool usePreCall;

	[Header("Performance")]
	[Range(0f, 1f)]
	public float densityMul = 1f;

	[Header("Debug")]
	public bool drawGizmos;

	public bool debugHide;

	public Vector3 shift;

	public bool useCulling { get; } = true;
}
