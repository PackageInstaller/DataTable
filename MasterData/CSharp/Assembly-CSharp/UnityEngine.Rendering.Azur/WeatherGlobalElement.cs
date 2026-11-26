using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherGlobalElement : WeatherBaseModule
{
	public delegate void CallbackFunction(ref Color shadowEdgeColor, ref Color shadowColor, ref Color splitToningShadows, ref Color splitToningHighlights, ref float splitToningBalance);

	[SerializeField]
	private GlobalElementSeason m_season = new GlobalElementSeason();

	[SerializeField]
	private GlobalElementOutput m_output = new GlobalElementOutput();

	[SerializeField]
	private GlobalElementSetting m_setting = new GlobalElementSetting();

	[SerializeField]
	[NonReorderable]
	private List<GlobalElementTheme> m_themes = new List<GlobalElementTheme>();

	[Tooltip("Sets the main direction from a gameobject.")]
	public GameObject mainDirection;

	private Uber _uber;

	private CsmCascadeOverride _csmCascadeOverride;

	private ShadowQualityProxy _shadowQualityProxy;

	private ShadowASMProxy _shadowASMProxy;

	public Color shadow_edge_color;

	public bool enable_shadow_color;

	public Color shadow_color;

	public bool enable_split_toning_shadows;

	public Color split_toning_shadows;

	public bool enable_split_toning_highlights;

	public Color split_toning_highlights;

	public bool enable_split_toning_balance;

	[Range(0f, 1f)]
	public float split_toning_balance;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season => m_season;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<Uber>(out _uber);
		ctrl.RegisterVolumeComponent<CsmCascadeOverride>(out _csmCascadeOverride);
		ctrl.RegisterVolumeComponent<ShadowQualityProxy>(out _shadowQualityProxy);
		ctrl.RegisterVolumeComponent<ShadowASMProxy>(out _shadowASMProxy);
		UpdateVolume();
	}

	public override void UpdateVolume()
	{
		_csmCascadeOverride?.Apply(m_setting.isOverrideEnable, m_setting.overrideCascade, m_setting.center, m_setting.radius, m_setting.rangeZ, m_setting.overrideBias, m_setting.constantBias, m_setting.normalBias);
		_shadowQualityProxy?.Apply(m_setting.isOverrideCSMQuality, m_setting.csmDistance, m_setting.csmCascadeCount, m_setting.isOnlyOverrideMinValue);
		_shadowASMProxy?.Apply(m_setting.isOverrideASM, m_setting.asmEnable);
		if ((object)_uber != null)
		{
			Uber uber = _uber;
			GlobalElementOutput globalElementOutput = m_output;
			uber.active = true;
			uber.SplitToningEnable.Override(x: true);
			uber.splitToningShadows.overrideState = true;
			uber.splitToningHighlights.overrideState = true;
			uber.splitToningBalance.overrideState = true;
			uber.splitToningShadows.value = globalElementOutput.splitToningShadows;
			uber.splitToningHighlights.value = globalElementOutput.splitToningHighlights;
			uber.splitToningBalance.value = globalElementOutput.splitToningBalance;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		GlobalElementTheme globalElementTheme = new GlobalElementTheme();
		m_themes.Add(globalElementTheme);
		return globalElementTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as GlobalElementTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	public override void OnCalibration()
	{
		if (calibration != null)
		{
			Color shadowEdgeColor = m_output.shadowEdgeColor;
			Color shadowColor = m_output.shadowColor;
			Color splitToningShadows = m_output.splitToningShadows;
			Color splitToningHighlights = m_output.splitToningHighlights;
			float splitToningBalance = m_output.splitToningBalance;
			calibration(ref shadowEdgeColor, ref shadowColor, ref splitToningShadows, ref splitToningHighlights, ref splitToningBalance);
			m_output.shadowEdgeColor = shadowEdgeColor;
			m_output.shadowColor = shadowColor;
			m_output.splitToningShadows = splitToningShadows;
			m_output.splitToningHighlights = splitToningHighlights;
			m_output.splitToningBalance = splitToningBalance;
		}
	}
}
