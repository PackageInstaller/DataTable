using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[DefaultExecutionOrder(999)]
public class WeatherAnimCollectorUpdater : WeatherBaseModule
{
	[Serializable]
	public class AnimCollectorTheme : FunctionTheme
	{
	}

	[Serializable]
	public class AnimGroup
	{
		public string name;

		public int groupID;

		[Disable]
		public bool active;

		[WeatherMask]
		[Tooltip("-1=全部天气")]
		public int themeMask = -1;

		[GradientUsage(true)]
		public Gradient gradient = new Gradient
		{
			colorKeys = new GradientColorKey[2]
			{
				new GradientColorKey(Color.black, 0f),
				new GradientColorKey(Color.black, 1f)
			}
		};

		[Curve(0f, -5f, 1f, 15f)]
		public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));
	}

	[Serializable]
	public class AnimCollectorSetting : FunctionSetting
	{
		[Disable]
		public float animTime;

		[NonReorderable]
		public AnimGroup[] groups;
	}

	public AnimCollectorSetting m_setting = new AnimCollectorSetting();

	private List<AnimCollectorTheme> m_themes = new List<AnimCollectorTheme>();

	private Vector4[] colors;

	private float[] values;

	private float[] actives;

	private const int MAX_COUNT = 32;

	private RealWeatherController _controller;

	protected override FunctionOutput output => null;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	private int _WeatherAnimMat_Colors { get; } = Shader.PropertyToID("_WeatherAnimMat_Colors");

	private int _WeatherAnimMat_Values { get; } = Shader.PropertyToID("_WeatherAnimMat_Values");

	private int _WeatherAnimMat_Actives { get; } = Shader.PropertyToID("_WeatherAnimMat_Actives");

	public override void UpdateOutput(WeatherTimes time)
	{
		m_setting.animTime = time.animTime;
		if (_controller == null)
		{
			_controller = RealWeather.getCurrentWeatherController();
			return;
		}
		int currentThemeIndex = RealWeatherController.GetCurrentThemeIndex(groupType, _controller.curWeatherName);
		AnimGroup[] groups = m_setting.groups;
		float animTime = time.animTime;
		if (animTime < 0f || !isActiveAndEnabled || groups == null)
		{
			return;
		}
		int num = 32;
		if (colors == null || colors.Length != num)
		{
			colors = new Vector4[num];
		}
		if (values == null || values.Length != num)
		{
			values = new float[num];
		}
		if (actives == null || actives.Length != num)
		{
			actives = new float[num];
		}
		for (int i = 0; i < groups.Length; i++)
		{
			AnimGroup[] array = groups;
			int num2 = i;
			if (array[num2] == null)
			{
				array[num2] = new AnimGroup();
			}
			AnimGroup animGroup = groups[i];
			animGroup.active = ((1 << currentThemeIndex) & animGroup.themeMask) != 0;
			if (animGroup.active)
			{
				int groupID = animGroup.groupID;
				if (groupID < 32 && groupID >= 0)
				{
					colors[groupID] = animGroup.gradient.Evaluate(animTime);
					values[groupID] = animGroup.curve.Evaluate(animTime);
					actives[groupID] = (animGroup.active ? 1f : (-1f));
				}
			}
		}
		Shader.SetGlobalVectorArray(_WeatherAnimMat_Colors, colors);
		Shader.SetGlobalFloatArray(_WeatherAnimMat_Values, values);
		Shader.SetGlobalFloatArray(_WeatherAnimMat_Actives, actives);
	}

	public override FunctionTheme AddTheme(string title)
	{
		AnimCollectorTheme animCollectorTheme = new AnimCollectorTheme();
		m_themes.Add(animCollectorTheme);
		return animCollectorTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as AnimCollectorTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
