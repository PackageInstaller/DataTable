using System;
using UnityEngine;

namespace Lens.RenderPipeline;

[Serializable]
public struct RunningSaveUnit
{
	public int hashCode;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 scale;

	public Color lightColor;

	public float lightIntensity;

	public float lightIndirect;

	public float lightShadowStr;
}
