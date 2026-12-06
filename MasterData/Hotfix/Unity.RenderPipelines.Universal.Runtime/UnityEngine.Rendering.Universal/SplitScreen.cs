using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Split Screen")]
public class SplitScreen : VolumeComponent, IPostProcessComponent
{
	[Tooltip("0 restores the original single view. Framing, zoom and the separator are blended between the original view and the configured values.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Header("Source framing (UV origin: bottom left)")]
	[Tooltip("Source point placed at the centre of the left half of the output.")]
	public Vector2Parameter leftCenter = new Vector2Parameter(new Vector2(0.25f, 0.5f));

	[Tooltip("Magnification of the left half. 1 keeps the original framing.")]
	public MinFloatParameter leftZoom = new MinFloatParameter(1f, 1f);

	[Tooltip("Source point placed at the centre of the right half of the output.")]
	public Vector2Parameter rightCenter = new Vector2Parameter(new Vector2(0.75f, 0.5f));

	[Tooltip("Magnification of the right half. 1 keeps the original framing.")]
	public MinFloatParameter rightZoom = new MinFloatParameter(1f, 1f);

	[Header("Split line")]
	[Tooltip("Point on the split line in output UV. May move outside 0..1 for a wipe.")]
	public Vector2Parameter splitPosition = new Vector2Parameter(new Vector2(0.5f, 0.5f));

	[Tooltip("Degrees from vertical. Positive angles move the top of the line to the left.")]
	public ClampedFloatParameter angle = new ClampedFloatParameter(15f, -89f, 89f);

	[Tooltip("Full line width in output pixels. Zero hides the line.")]
	public MinFloatParameter lineWidth = new MinFloatParameter(4f, 0f);

	public ColorParameter lineColor = new ColorParameter(Color.black, hdr: true, showAlpha: true, showEyeDropper: true);

	[Tooltip("Additional edge softness in output pixels.")]
	public MinFloatParameter feather = new MinFloatParameter(0f, 0f);

	public bool IsActive()
	{
		return intensity.value > 0f;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
