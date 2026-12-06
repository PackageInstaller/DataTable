using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Color Grading/Color Curves")]
public sealed class ColorCurves : VolumeComponent, IPostProcessComponent
{
	public TextureCurveParameter master = new TextureCurveParameter(new TextureCurve(new Keyframe[2]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	}, 0f, loop: false, new Vector2(0f, 1f)));

	public TextureCurveParameter red = new TextureCurveParameter(new TextureCurve(new Keyframe[2]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	}, 0f, loop: false, new Vector2(0f, 1f)));

	public TextureCurveParameter green = new TextureCurveParameter(new TextureCurve(new Keyframe[2]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	}, 0f, loop: false, new Vector2(0f, 1f)));

	public TextureCurveParameter blue = new TextureCurveParameter(new TextureCurve(new Keyframe[2]
	{
		new Keyframe(0f, 0f, 1f, 1f),
		new Keyframe(1f, 1f, 1f, 1f)
	}, 0f, loop: false, new Vector2(0f, 1f)));

	public TextureCurveParameter hueVsHue = new TextureCurveParameter(new TextureCurve(new Keyframe[0], 0.5f, loop: true, new Vector2(0f, 1f)));

	public TextureCurveParameter hueVsSat = new TextureCurveParameter(new TextureCurve(new Keyframe[0], 0.5f, loop: true, new Vector2(0f, 1f)));

	public TextureCurveParameter satVsSat = new TextureCurveParameter(new TextureCurve(new Keyframe[0], 0.5f, loop: false, new Vector2(0f, 1f)));

	public TextureCurveParameter lumVsSat = new TextureCurveParameter(new TextureCurve(new Keyframe[0], 0.5f, loop: false, new Vector2(0f, 1f)));

	public bool IsActive()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public bool IsTileCompatible()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public ColorCurves()
	{
		displayName = "Color Curves(Color Grading)";
	}
}
