using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[CanMultiModule]
[DefaultExecutionOrder(999)]
public class WeatherVolumeLightUpdater : WeatherBaseModule
{
	[Serializable]
	public class VolumeLightInput : FunctionInput
	{
		[GradientUsage(true, ColorSpace.Linear)]
		public Gradient color = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(new Color(0.35f, 0.18f, 0.1f, 1f), 0f),
				new GradientColorKey(new Color(0.35f, 0.18f, 0.1f, 1f), 1f)
			}
		};

		[Curve(0f, 0f, 1f, 10f)]
		public AnimationCurve intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			VolumeLightOutput obj = output as VolumeLightOutput;
			obj.color = color.Evaluate(animTime);
			obj.intensity = intensity.Evaluate(animTime);
		}
	}

	[Serializable]
	public class VolumeLightOutput : FunctionOutput
	{
		public Color color { get; set; }

		public float intensity { get; set; }

		public override void Mul(float mul)
		{
			color *= mul;
			intensity *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			VolumeLightOutput volumeLightOutput = output as VolumeLightOutput;
			color += volumeLightOutput.color * weight;
			intensity += volumeLightOutput.intensity * weight;
		}
	}

	[Serializable]
	public class VolumeLightFunctionTheme : FunctionTheme
	{
		[SerializeField]
		private VolumeLightInput m_input = new VolumeLightInput();

		[SerializeField]
		private VolumeLightOutput m_output = new VolumeLightOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[Header("Anim")]
	public Renderer render;

	[SerializeField]
	private VolumeLightOutput m_output = new VolumeLightOutput();

	[SerializeField]
	private List<VolumeLightFunctionTheme> m_themes = new List<VolumeLightFunctionTheme>();

	private MaterialPropertyBlock props;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	private int _Color { get; } = Shader.PropertyToID("_Color");

	private int _BaseColor { get; } = Shader.PropertyToID("_BaseColor");

	private int _Intensity { get; } = Shader.PropertyToID("_Intensity");

	private new void OnDisable()
	{
		if (!(render == null))
		{
			render.AZSetPropertyBlock("WeatherVolumeLightUpdater", null);
		}
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		if (!(render == null))
		{
			m_output.Update(gameObject, null, time, isNull);
			if (props == null)
			{
				props = new MaterialPropertyBlock();
				render.AZGetPropertyBlock("WeatherVolumeLightUpdater", props);
			}
			Color color = m_output.color;
			float intensity = m_output.intensity;
			props.SetVector(_BaseColor, color);
			props.SetVector(_Color, color);
			props.SetFloat(_Intensity, intensity);
			render.AZSetPropertyBlock("WeatherVolumeLightUpdater", props);
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		VolumeLightFunctionTheme volumeLightFunctionTheme = new VolumeLightFunctionTheme();
		m_themes.Add(volumeLightFunctionTheme);
		return volumeLightFunctionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as VolumeLightFunctionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
