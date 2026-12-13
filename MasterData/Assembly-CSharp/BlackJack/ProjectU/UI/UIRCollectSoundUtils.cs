using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class UIRCollectSoundUtils
{
	public static int GetVoiceLength(int _1)
	{
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(_1);
		float eventLength = AudioPlayUtility.GetEventLength(configDataULRBoxCDVoiceInfo.VoiceAsset);
		if (eventLength > float.Epsilon)
		{
			return (int)eventLength + 1;
		}
		return configDataULRBoxCDVoiceInfo.VoiceLength + 1;
	}
}
