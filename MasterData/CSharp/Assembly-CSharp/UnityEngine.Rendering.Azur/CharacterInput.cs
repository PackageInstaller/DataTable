using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CharacterInput : FunctionInput
{
	[Header("角色主光源")]
	[Tooltip("主光颜色")]
	[WeatherHelpBox("主光颜色", "角色受到主光源照明的颜色倾向")]
	public Gradient lightColorCh = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(82, 152, 185, byte.MaxValue), 0.4f),
			new GradientColorKey(new Color32(217, 146, 0, byte.MaxValue), 0.503f),
			new GradientColorKey(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.75f)
		}
	};

	[Tooltip("暗部补偿")]
	[WeatherHelpBox("暗部补偿", "角色暗部的亮度补偿", 0f, 0f, 1f, 1f)]
	public AnimationCurve darkSideValueCh = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("角色边缘光")]
	[WeatherHelpBox("边缘光颜色", "角色受光时的边缘光颜色\n(需开启后处理边缘光)")]
	public Gradient upperbound = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color(0.179f, 0.7214128f, 1f, 1f), 0.4f),
			new GradientColorKey(new Color(1.498039f, 0.5434354f, 0f, 1f), 0.503f),
			new GradientColorKey(new Color(1f, 1f, 1f, 1f), 0.75f)
		}
	};

	[WeatherHelpBox("背光边缘光颜色", "角色背光时的边缘光颜色\n(需开启后处理边缘光)")]
	public Gradient lowerbound = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color(0.4475941f, 0.5107499f, 191f / 255f, 1f), 0f),
			new GradientColorKey(new Color(0.4486628f, 0.5115947f, 191f / 255f, 1f), 1f)
		}
	};

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		CharacterOutput obj = output as CharacterOutput;
		obj.upperbound = upperbound.Evaluate(animTime);
		obj.lowerbound = lowerbound.Evaluate(animTime);
		obj.lightColorCh = lightColorCh.Evaluate(animTime);
		obj.darkSideValueCh = darkSideValueCh.Evaluate(animTime);
	}
}
