using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Edge Detect")]
public sealed class EdgeDetect : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Only show line for debug")]
	public BoolParameter lineOnly = new BoolParameter(value: false);

	[Tooltip("Use Blur to remove noise")]
	public BlurModeParameter blurMode = new BlurModeParameter(BlurMode.Off);

	[Tooltip("Algorithm color uses color texture and depth uses depth texture")]
	public EdgeDetectModeParameter edgeDetectMode = new EdgeDetectModeParameter(EdgeDetectMode.None);

	[Tooltip("Line thickness")]
	public ClampedFloatParameter lineThick = new ClampedFloatParameter(1f, 0f, 10f);

	[Tooltip("Line color")]
	public ColorParameter lineColor = new ColorParameter(new Color(0.106f, 0.0902f, 0.0784f, 1f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("Strengthen the brightness of edges, More edges if the value is bigger")]
	public ClampedFloatParameter edgeMulti = new ClampedFloatParameter(10f, 0f, 10f);

	[Tooltip("Strengthen the contrast of edges, More edges if the value is smaller")]
	public ClampedFloatParameter edgeBias = new ClampedFloatParameter(0.2f, 0f, 10f);

	[Tooltip("Edges smaller than threshhold will be removed. Calculate after EdgeMulti and EdgeBias. More edges if the value is smaller")]
	public ClampedFloatParameter edgeThreshhold = new ClampedFloatParameter(0.5f, 0f, 1f);

	[Tooltip("Checked means edges will be 0 or 1 compared to EdgeThreshhold")]
	public BoolParameter stepEdgeThreshhold = new BoolParameter(value: false);

	public bool IsActive()
	{
		if (active)
		{
			return edgeDetectMode.value != EdgeDetectMode.None;
		}
		return false;
	}

	public bool IsRequireDepth()
	{
		return edgeDetectMode.value >= EdgeDetectMode.SobelDepth;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
