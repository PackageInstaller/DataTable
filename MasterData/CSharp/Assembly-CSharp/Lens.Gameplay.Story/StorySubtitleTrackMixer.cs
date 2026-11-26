using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StorySubtitleTrackMixer : PlayableBehaviour
{
	private StorySubtitleBehaviour m_curPlaySubtitle;

	private StorySubtitleBehaviour m_lastPlaySubtitle;

	private bool m_isHaveClipPlayed;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int inputCount = playable.GetInputCount();
		m_isHaveClipPlayed = false;
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				StorySubtitleBehaviour behaviour = ((ScriptPlayable<StorySubtitleBehaviour>)playable.GetInput(i)).GetBehaviour();
				m_isHaveClipPlayed = true;
				m_curPlaySubtitle = behaviour;
				break;
			}
		}
		if (m_isHaveClipPlayed)
		{
			if (m_curPlaySubtitle != null && m_lastPlaySubtitle != m_curPlaySubtitle)
			{
				m_curPlaySubtitle.ShowSubTitle();
				m_lastPlaySubtitle = m_curPlaySubtitle;
			}
		}
		else if (m_lastPlaySubtitle != null)
		{
			m_lastPlaySubtitle.HideSubTitle();
			m_lastPlaySubtitle = null;
		}
	}
}
