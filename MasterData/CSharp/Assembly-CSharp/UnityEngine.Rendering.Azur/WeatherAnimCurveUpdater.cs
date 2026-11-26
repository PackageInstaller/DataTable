using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[CanMultiModule]
[DefaultExecutionOrder(999)]
public class WeatherAnimCurveUpdater : WeatherBaseModule
{
	[Serializable]
	public class AnimCurveInput : FunctionInput
	{
		[SerializeField]
		[Curve(0f, 0f, 1f, 1f)]
		public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[SerializeField]
		public AnimationCurve mul = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			(output as AnimCurveOutput).value = curve.Evaluate(animTime) * mul.Evaluate(animTime);
		}
	}

	[Serializable]
	public class AnimCurveOutput : FunctionOutput
	{
		public float value;

		public override void Mix(FunctionOutput output, float weight)
		{
			AnimCurveOutput animCurveOutput = output as AnimCurveOutput;
			value = animCurveOutput.value * weight;
		}
	}

	[Serializable]
	public class AnimCurveFunctionTheme : FunctionTheme
	{
		[SerializeField]
		public AnimCurveInput m_input = new AnimCurveInput();

		[SerializeField]
		private AnimCurveOutput m_output = new AnimCurveOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[SerializeField]
	private AnimCurveOutput m_output = new AnimCurveOutput();

	[Disable]
	public float animTime;

	[SerializeField]
	public List<AnimCurveFunctionTheme> m_themes = new List<AnimCurveFunctionTheme>();

	[Space(4f)]
	public UnityEvent<float> OnUpdateTime;

	[Space(4f)]
	public UnityEvent<int> OnUpdateTime2;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	public override FunctionTheme AddTheme(string title)
	{
		AnimCurveFunctionTheme animCurveFunctionTheme = new AnimCurveFunctionTheme();
		m_themes.Add(animCurveFunctionTheme);
		return animCurveFunctionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as AnimCurveFunctionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	public override void UpdateOutput(WeatherTimes times)
	{
		animTime = times.animTime;
		m_output.Update(gameObject, null, times, isNull);
		OnUpdateTime?.Invoke(m_output.value);
		OnUpdateTime2?.Invoke((int)m_output.value);
	}
}
