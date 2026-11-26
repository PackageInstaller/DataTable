using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[CanMultiModule]
[DefaultExecutionOrder(999)]
public class WeatherParticleUpdater : WeatherBaseModule
{
	[Serializable]
	public class ParticleInput : FunctionInput
	{
		public Gradient color = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(new Color(0.35f, 0.18f, 0.1f, 1f), 0f),
				new GradientColorKey(new Color(0.35f, 0.18f, 0.1f, 1f), 1f)
			}
		};

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			(output as ParticleOutput).color = color.Evaluate(animTime);
		}
	}

	[Serializable]
	public class ParticleOutput : FunctionOutput
	{
		public Color color { get; set; }

		public override void Mul(float mul)
		{
			color *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			ParticleOutput particleOutput = output as ParticleOutput;
			color += particleOutput.color * weight;
		}
	}

	[Serializable]
	public class ParticleFunctionTheme : FunctionTheme
	{
		[SerializeField]
		private ParticleInput m_input = new ParticleInput();

		[SerializeField]
		private ParticleOutput m_output = new ParticleOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	public ParticleSystem particle;

	[SerializeField]
	private ParticleOutput m_output = new ParticleOutput();

	[SerializeField]
	private List<ParticleFunctionTheme> m_themes = new List<ParticleFunctionTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		if (!(particle == null))
		{
			m_output.Update(gameObject, null, time, isNull);
			Color color = m_output.color;
			ParticleSystem.MainModule main = particle.main;
			main.startColor = color;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		ParticleFunctionTheme particleFunctionTheme = new ParticleFunctionTheme();
		m_themes.Add(particleFunctionTheme);
		return particleFunctionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as ParticleFunctionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
