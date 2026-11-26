using Lens.Gameplay.Story;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

public class StorySkipControlBehaviour : PlayableBehaviour
{
	private bool m_IsForbidSkip;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!m_IsForbidSkip)
		{
			m_IsForbidSkip = true;
			StoryManager.GetPageStory()?.SetExternalForbidSkip(isForbid: true);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (m_IsForbidSkip)
		{
			m_IsForbidSkip = false;
			StoryManager.GetPageStory()?.SetExternalForbidSkip(isForbid: false);
		}
	}
}
