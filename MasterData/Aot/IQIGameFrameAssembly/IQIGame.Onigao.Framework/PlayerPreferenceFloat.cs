using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class PlayerPreferenceFloat : PreferenceBase<float>
{
	public PlayerPreferenceFloat(string key, float defaultValue = 0f)
		: base(key, defaultValue)
	{
	}

	protected override float ReadValue(float defaultValue)
	{
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	protected override void SaveValue(float value)
	{
		PlayerPrefs.SetFloat(key, value);
	}

	public static implicit operator float(PlayerPreferenceFloat pref)
	{
		return pref.Value;
	}
}
