using System;
using UnityEngine;

namespace GF.DarKov.FogOfWar;

[Serializable]
public struct VisionConfig
{
	[Header("Update policy")]
	public float UpdateInterval;

	public float MoveThreshold;

	public float YawThresholdDeg;

	[Header("Limits")]
	public int MaxAngleSegments;

	public float BvhQueryPadding;

	public int MaxCandidateSegments;

	[Header("Occluder")]
	public float Expand;

	[Header("Fog")]
	public Color FogColor;

	public Texture2D FOWNoiseTexture;

	public Vector2 WorldSize;

	public float NoiseStrength;

	public float HeightCutoff;

	public float HeightSmoothness;

	public float HistoryFadeTime;

	[Range(0f, 1f)]
	public float VisibilityThreshold;

	public static VisionConfig Default => new VisionConfig
	{
		UpdateInterval = 0.05f,
		MoveThreshold = 0.15f,
		YawThresholdDeg = 1.5f,
		MaxAngleSegments = 256,
		BvhQueryPadding = 0.25f,
		MaxCandidateSegments = 4096,
		FogColor = new Color(0.2f, 0.2f, 0.2f),
		NoiseStrength = 0.02f,
		HeightCutoff = 1.5f,
		HeightSmoothness = 0.7f,
		Expand = 0f,
		WorldSize = new Vector2(50f, 50f),
		HistoryFadeTime = 0.02f,
		VisibilityThreshold = 0.002f
	};
}
