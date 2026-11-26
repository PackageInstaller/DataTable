using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthOfFieldAsset : PlayableBehaviour
{
	public DepthOfFieldMode mode;

	[Range(10f, 0f)]
	public float gaussianStart = 1f;

	[Range(150f, 0f)]
	public float gaussianEnd = 30f;

	[Range(0.01f, 3f)]
	public float gaussianMaxRadius = 1f;

	public bool highQualitySampling;

	[Range(100f, 0f)]
	public float focusDistance = 10f;

	[Range(1f, 64f)]
	public float aperture = 10f;

	[Range(1f, 300f)]
	public float focalLength = 10f;

	[Range(3f, 9f)]
	public int bladeCount = 5;

	[Range(0f, 1f)]
	public float bladeCurvature = 1f;

	[Range(-180f, 180f)]
	public float bladeRotation;

	public float nearFocusStart;

	public float nearFocusEnd = 5f;

	public float farFocusStart = 10f;

	public float farFocusEnd = 20f;

	[Range(3f, 3f)]
	public int nearSampleCount = 3;

	[Range(0f, 8f)]
	public float nearMaxRadius = 4f;

	[Range(3f, 3f)]
	public int farSampleCount = 3;

	[Range(0f, 16f)]
	public float farMaxRadius = 8f;

	public bool isEnableAdvanceParam;

	[Range(1f, 3f)]
	public int iterNum = 2;

	[Range(0.01f, 100f)]
	public float transit = 1f;
}
