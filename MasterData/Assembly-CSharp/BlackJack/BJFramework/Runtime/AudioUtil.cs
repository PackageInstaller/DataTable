namespace BlackJack.BJFramework.Runtime;

public static class AudioUtil
{
	public static string GetDefaultButtonClickSoundName()
	{
		if (GameManager.Instance != null)
		{
			return GameManager.Instance.GameClientSetting.AudioSetting.DefaultButtonClickSoundName;
		}
		return "";
	}

	public static string GetDefaultToggleClickSoundName()
	{
		if (GameManager.Instance != null)
		{
			return GameManager.Instance.GameClientSetting.AudioSetting.DefaultToggleClickSoundName;
		}
		return "";
	}
}
