using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class SoundConfigData
{
	public string eventName;

	public string playaAudioName;

	public string stopAudioName;

	public List<SoundConfigSingle> m_soundConfigs;

	public SoundConfigData(string _eventName, string _playaAudioName, string _stopAudioName, List<SoundConfigSingle> _soundConfigs)
	{
		eventName = _eventName;
		playaAudioName = _playaAudioName;
		stopAudioName = _stopAudioName;
		m_soundConfigs = _soundConfigs;
	}
}
