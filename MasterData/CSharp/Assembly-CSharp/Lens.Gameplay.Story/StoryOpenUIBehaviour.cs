using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryOpenUIBehaviour : PlayableBehaviour
{
	public StoryOpenUIConfig config;

	private bool m_isOpen;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (Application.isPlaying && !string.IsNullOrEmpty(config.UIPageName))
		{
			m_isOpen = true;
			WorldAdapter.StoryOpenUI(config.UIPageName, config.OpenParams);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_isOpen)
		{
			UIManager.Close(config.UIPageName);
		}
	}
}
