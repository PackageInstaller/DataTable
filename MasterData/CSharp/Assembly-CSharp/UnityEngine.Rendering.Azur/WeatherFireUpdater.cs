using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[DefaultExecutionOrder(999)]
[CanMultiModule]
public class WeatherFireUpdater : WeatherBaseModule
{
	[Serializable]
	public class FireInput : FunctionInput
	{
		[SerializeField]
		[Curve(0f, 0f, 1f, 2f)]
		private AnimationCurve intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		[SerializeField]
		[Curve(0f, 0f, 1f, 100f)]
		private AnimationCurve lightIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			FireOutput obj = output as FireOutput;
			obj.intensity = intensity.Evaluate(animTime);
			obj.lightIntensity = lightIntensity.Evaluate(animTime);
		}
	}

	[Serializable]
	public class FireOutput : FunctionOutput
	{
		public float intensity { get; set; }

		public float lightIntensity { get; set; }

		public override void Mul(float mul)
		{
			intensity *= mul;
			lightIntensity *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			FireOutput fireOutput = output as FireOutput;
			intensity += fireOutput.intensity * weight;
			lightIntensity += fireOutput.lightIntensity * weight;
		}
	}

	[Serializable]
	public class FireFunctionTheme : FunctionTheme
	{
		[SerializeField]
		private FireInput m_input = new FireInput();

		[SerializeField]
		private FireOutput m_output = new FireOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	[SerializeField]
	private List<ParticleSystem> particle;

	[SerializeField]
	private List<Renderer> renders;

	[SerializeField]
	private List<Light> lights;

	[SerializeField]
	[Curve(0f, 0f, 1f, 2f)]
	private AnimationCurve lightNoise = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[SerializeField]
	[Min(0.01f)]
	public float noiseSpeed = 5f;

	[SerializeField]
	private FireOutput m_output = new FireOutput();

	private List<FireFunctionTheme> m_themes = new List<FireFunctionTheme>();

	private int _Layer1Intensity = Shader.PropertyToID("_Layer1Intensity");

	private MaterialPropertyBlock props;

	[SerializeField]
	private List<Renderer> Renderers => renders;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, null, time, isNull);
		float animTime = time.animTime;
		float intensity = m_output.intensity;
		bool active = intensity > 0.01f;
		UpdateParticle(active);
		UpdateRender(intensity);
		UpdateLight(animTime);
	}

	public override FunctionTheme AddTheme(string title)
	{
		FireFunctionTheme fireFunctionTheme = new FireFunctionTheme();
		m_themes.Add(fireFunctionTheme);
		return fireFunctionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as FireFunctionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	private void UpdateParticle(bool active)
	{
		if (particle == null)
		{
			return;
		}
		for (int i = 0; i < particle.Count; i++)
		{
			ParticleSystem particleSystem = particle.get_Item(i);
			if (!(particleSystem == null))
			{
				ParticleSystem.EmissionModule emission = particleSystem.emission;
				if (emission.enabled != active)
				{
					emission.enabled = active;
				}
			}
		}
	}

	private void UpdateRender(float f)
	{
		if (renders == null)
		{
			return;
		}
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		props.SetFloat(_Layer1Intensity, f);
		for (int i = 0; i < renders.Count; i++)
		{
			Renderer renderer = renders.get_Item(i);
			if (!(renderer == null))
			{
				if (Application.isPlaying)
				{
					renderer.MaterialGet("WeatherFireUpdater").SetFloat(_Layer1Intensity, f);
				}
				else
				{
					renderer.AZSetPropertyBlock("WeatherFireUpdater", props);
				}
			}
		}
	}

	private void UpdateLight(float f)
	{
		if (lights == null)
		{
			return;
		}
		float time = Time.realtimeSinceStartup % noiseSpeed / noiseSpeed;
		f *= lightNoise.Evaluate(time);
		if (lights == null)
		{
			return;
		}
		for (int i = 0; i < lights.Count; i++)
		{
			Light light = lights.get_Item(i);
			if (!(light == null))
			{
				light.intensity = f;
			}
		}
	}

	private new void OnDisable()
	{
		if (renders == null)
		{
			return;
		}
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		foreach (Renderer render in renders)
		{
			render.AZSetPropertyBlock("WeatherFireUpdater", null);
		}
	}

	private void OnDestroy()
	{
		if (renders == null)
		{
			return;
		}
		foreach (Renderer render in renders)
		{
			if (render != null)
			{
				render.MaterialDestroy();
			}
		}
	}

	[ContextMenu("RandomNoise")]
	private void RandomNoise()
	{
		lightNoise = new AnimationCurve();
		lightNoise.AddKey(0f, 1f);
		for (int i = 1; i < 16; i++)
		{
			float time = (float)i / 16f;
			lightNoise.AddKey(time, Random.Range(0.5f, 1.25f));
		}
		lightNoise.AddKey(1f, 1f);
	}
}
