using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherCharacter : WeatherBaseModule
{
	public delegate void CallbackFunction(ref Color upperbound, ref Color lowerbound);

	[SerializeField]
	private CharacterOutput m_output = new CharacterOutput();

	[SerializeField]
	public CharacterSetting m_setting = new CharacterSetting();

	[SerializeField]
	[NonReorderable]
	public List<CharacterTheme> m_themes = new List<CharacterTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		CharacterTheme characterTheme = new CharacterTheme
		{
			themeName = title
		};
		m_themes.Add(characterTheme);
		return characterTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as CharacterTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	public override void OnCalibration()
	{
		if (calibration != null)
		{
			Color upperbound = m_output.upperbound;
			Color lowerbound = m_output.lowerbound;
			calibration(ref upperbound, ref lowerbound);
			m_output.upperbound = upperbound;
			m_output.lowerbound = lowerbound;
		}
	}
}
