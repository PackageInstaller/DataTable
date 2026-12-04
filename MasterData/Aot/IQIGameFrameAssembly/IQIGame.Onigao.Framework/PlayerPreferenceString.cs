using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class PlayerPreferenceString : PreferenceBase<string>
{
	public PlayerPreferenceString(string key, string defaultValue)
		: base(key, defaultValue)
	{
	}

	protected override string ReadValue(string defaultValue)
	{
		return PlayerPrefs.GetString(key, defaultValue);
	}

	protected override void SaveValue(string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	public static implicit operator string(PlayerPreferenceString pref)
	{
		return pref.Value;
	}
}
