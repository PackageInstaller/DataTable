using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct ComicRadialLineSetting
{
	public BoolParam isActive;

	[Range(0f, 1f)]
	public float centerU;

	[Range(0f, 1f)]
	public float centerV;

	[Range(0f, 5f)]
	public float lineTilingU;

	[Range(0f, 20f)]
	public float lineTilingV;

	[Range(0f, 10f)]
	public float lineUVScale;

	[Range(-4f, 4f)]
	public float lineColorScale;

	[Range(0f, 1f)]
	public float lineFalloff;

	[Range(0f, 1f)]
	public float LineIntensity;

	[Space(20f)]
	[Range(0f, 1f)]
	public float DesaturateMin;

	[Range(0f, 1f)]
	public float DesaturateMax;

	public ColorParam color1;

	public ColorParam color2;

	[Range(0f, 1f)]
	public float DesaturateIntensity;
}
