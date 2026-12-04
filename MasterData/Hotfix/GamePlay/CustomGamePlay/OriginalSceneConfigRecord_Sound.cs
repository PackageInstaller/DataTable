using System.Collections.Generic;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_Sound : OriginalSceneConfigBase
{
	public bool BeInit;

	public Dictionary<string, List<SoundConfigSingle>> event2Data = new Dictionary<string, List<SoundConfigSingle>>();

	public Dictionary<string, (string, string)> event2DefaultName = new Dictionary<string, (string, string)>();

	public void Init(SoundConfig? allSoundConfig)
	{
		Clear();
		if (allSoundConfig != null)
		{
			foreach (SoundConfigData soundConfig in allSoundConfig.SoundConfigs)
			{
				event2Data[soundConfig.eventName] = soundConfig.m_soundConfigs;
				event2DefaultName[soundConfig.eventName] = (soundConfig.playaAudioName, soundConfig.stopAudioName);
			}
		}
		BeInit = true;
	}

	public void Clear()
	{
		event2Data.Clear();
		BeInit = false;
	}
}
