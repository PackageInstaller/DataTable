using System.Collections.Generic;
using MagicaCloth2;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Wind/pre_weatherwind.prefab")]
public class WeatherWind : WeatherBaseModule
{
	public delegate void CallbackFunction(ref WindCalibrationData data);

	[SerializeField]
	public WindSetting m_setting = new WindSetting();

	[SerializeField]
	private WindOutput m_output = new WindOutput();

	[SerializeField]
	[NonReorderable]
	public List<WindTheme> m_themes = new List<WindTheme>();

	private MagicaWindZone magicaWind;

	private Transform transWind;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override int Priority => 1;

	public event CallbackFunction calibration;

	public void Start()
	{
		transWind = GetComponentInChildren<WindZone>().transform;
	}

	public void Update()
	{
		if (magicaWind != null)
		{
			magicaWind.transform.localEulerAngles = transWind.localEulerAngles;
			if (m_setting.windStrengthMul == 0f)
			{
				magicaWind.main = 0f;
			}
			else
			{
				magicaWind.main = m_setting.windStrengthMul * 2.5f;
			}
		}
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void UpdateVolume()
	{
	}

	public override FunctionTheme AddTheme(string title)
	{
		WindTheme windTheme = new WindTheme();
		m_themes.Add(windTheme);
		return windTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as WindTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	public void SetPower(float val)
	{
		m_setting.windStrengthMul = val;
	}

	public float GetPower(float val)
	{
		return m_setting.windStrengthMul;
	}

	public void SetDirection(Vector3 angle)
	{
		if ((bool)m_setting.windZone)
		{
			m_setting.windZone.transform.eulerAngles = angle;
		}
	}

	public Vector3 GetDirection()
	{
		if ((bool)m_setting.windZone)
		{
			return m_setting.windZone.transform.eulerAngles;
		}
		return Vector3.zero;
	}

	public void SetMagicaWindZone(MagicaWindZone wind)
	{
		magicaWind = wind;
	}

	public override void OnCalibration()
	{
		m_output.calibrationData.noiseScaleMul = m_setting.noiseScaleMul;
		m_output.calibrationData.noiseSpeedMul = m_setting.noiseSpeedMul;
		m_output.calibrationData.windStrengthMul = m_setting.windStrengthMul;
		m_output.calibrationData.bendStrength = m_setting.bendStrength;
		m_output.calibrationData.windEnabled = 1f;
		m_output.calibrationData.windZone = m_setting.windZone;
		calibration?.Invoke(ref m_output.calibrationData);
	}
}
