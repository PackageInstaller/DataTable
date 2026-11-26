using System;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[DefaultExecutionOrder(999)]
[CanMultiModule]
public class TimeMatUpdater : WeatherBaseModule
{
	[Serializable]
	public class TimeMatInput : FunctionInput
	{
		public Gradient color = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}
		};

		public override void Evaluate(FunctionOutput output, float animTime)
		{
			(output as TimeMatOutput).color = color.Evaluate(animTime);
		}
	}

	[Serializable]
	public class TimeMatOutput : FunctionOutput
	{
		public Color color;

		public override void Mul(float mul)
		{
			color *= mul;
		}

		public override void Mix(FunctionOutput output, float weight)
		{
			TimeMatOutput timeMatOutput = output as TimeMatOutput;
			color += timeMatOutput.color * weight;
		}
	}

	[Serializable]
	public class TimeMatFunctionTheme : FunctionTheme
	{
		[SerializeField]
		private TimeMatInput m_input = new TimeMatInput();

		[SerializeField]
		private TimeMatOutput m_output = new TimeMatOutput();

		public override FunctionInput input => m_input;

		public override FunctionOutput output => m_output;
	}

	public Renderer renderer;

	[SerializeField]
	private TimeMatFunctionTheme m_theme = new TimeMatFunctionTheme();

	[SerializeField]
	private TimeMatOutput m_output = new TimeMatOutput();

	private MaterialPropertyBlock props;

	private const string WeatherColorID = "_WeatherColor";

	private const string WeatherColorOnID = "_WeatherColorOn";

	protected override bool beyondTheme { get; set; } = true;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!Application.isPlaying && renderer == null)
		{
			renderer = GetComponentInChildren<Renderer>();
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		ClearpropertyBlock();
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		if (!(renderer == null))
		{
			m_output.Update(gameObject, null, time, isNull);
			UpdatepropertyBlock();
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		if (m_theme == null)
		{
			m_theme = new TimeMatFunctionTheme();
		}
		return m_theme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		ClearpropertyBlock();
		m_theme = null;
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_theme != null) ? m_theme : null);
		if (m_theme == null)
		{
			return 0;
		}
		return 1;
	}

	private void UpdatepropertyBlock()
	{
		if (!(renderer == null))
		{
			if (props == null)
			{
				props = new MaterialPropertyBlock();
			}
			else
			{
				props.Clear();
			}
			renderer.AZGetPropertyBlock("TimeMatUpdater", props);
			props.SetFloat("_WeatherColorOn", 1f);
			props.SetColor("_WeatherColor", m_output.color);
			renderer.AZSetPropertyBlock("TimeMatUpdater", props);
		}
	}

	private void ClearpropertyBlock()
	{
		if (!(renderer == null))
		{
			renderer.AZGetPropertyBlock("TimeMatUpdater", props);
			props?.SetFloat("_WeatherColorOn", 0f);
			props?.SetColor("_WeatherColor", Color.white);
			renderer.AZSetPropertyBlock("TimeMatUpdater", props);
		}
	}
}
