using System;
using BlackJack.ProjectU.Utility;
using UnityEngine.Playables;

[Serializable]
public class AudioPlayBehaviour : PlayableBehaviour
{
	public enum AudioType
	{
		Sound,
		MusicId,
		MusicName
	}

	private bool eventIsPlaying;

	public AudioType m_audioType;

	public string m_bgmName;

	public int m_bgmId;

	public string m_soundName;

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		base.OnBehaviourPlay(_1, _1);
		eventIsPlaying = false;
	}

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		base.ProcessFrame(_1, _1, _1);
		if (!eventIsPlaying)
		{
			switch (m_audioType)
			{
			case AudioType.Sound:
				AudioPlayUtility.PlaySoundIndependently(m_soundName);
				break;
			case AudioType.MusicName:
				AudioPlayUtility.PlayBackGroundMusic(m_bgmName);
				break;
			}
			eventIsPlaying = true;
		}
	}
}
