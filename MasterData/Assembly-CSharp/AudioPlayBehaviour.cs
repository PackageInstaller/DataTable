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

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		base.OnBehaviourPlay(p1, p2);
		eventIsPlaying = false;
	}

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		base.ProcessFrame(p1, p2, p3);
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
