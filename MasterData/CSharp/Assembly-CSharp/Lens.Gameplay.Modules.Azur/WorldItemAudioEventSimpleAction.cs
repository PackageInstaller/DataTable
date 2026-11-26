using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAudioEventSimpleAction : WorldItemSimpleActionBase<WorldItemAudioEventSimpleActionConfig>
{
	private Dictionary<string, AudioSourceWrap> m_AudioSourceWrapDict;

	protected override void OnExecute(WorldItemAudioEventSimpleActionConfig config)
	{
		if (!string.IsNullOrEmpty(config.audioEventName))
		{
			if (m_AudioSourceWrapDict == null)
			{
				m_AudioSourceWrapDict = new Dictionary<string, AudioSourceWrap>(m_Configs.Count);
			}
			if (m_AudioSourceWrapDict.TryGetValue(config.audioEventName, out var value))
			{
				value.Stop();
			}
			if (config.isStart)
			{
				value = AudioManager.Play(config.audioEventName, gameObject);
				m_AudioSourceWrapDict.set_Item(config.audioEventName, value);
			}
		}
	}
}
