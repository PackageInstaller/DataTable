using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAudioEventBehaviour : WorldItemBehaviourBaseV2<WorldItemAudioEventPerformance>
{
	private Dictionary<string, AudioSourceWrap> m_AudioSourceWrapDict;

	protected override void OnTick(float deltaTime)
	{
		m_IsPlaying = false;
		if (TryGetPerform(m_CurrentPerformName, out var perform) && !string.IsNullOrEmpty(perform.audioEventName))
		{
			if (m_AudioSourceWrapDict == null)
			{
				m_AudioSourceWrapDict = new Dictionary<string, AudioSourceWrap>(m_Performs.Count);
			}
			if (m_AudioSourceWrapDict.TryGetValue(perform.audioEventName, out var value))
			{
				value.Stop();
			}
			if (perform.isStart)
			{
				value = AudioManager.Play(perform.audioEventName, gameObject);
				m_AudioSourceWrapDict.set_Item(perform.audioEventName, value);
			}
		}
	}

	protected override void OnStop(string performName)
	{
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
	}

	public override void Dispose()
	{
		StopAll();
		base.Dispose();
	}
}
