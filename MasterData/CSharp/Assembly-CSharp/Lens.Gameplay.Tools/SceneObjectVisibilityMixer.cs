using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class SceneObjectVisibilityMixer : PlayableBehaviour
{
	internal PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	internal TimelineSceneObject m_Go;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int num = 0;
		bool sceneObjectVisible = false;
		foreach (TimelineClip clip in m_Clips)
		{
			clip.displayName = "Show";
			if (((ScriptPlayable<SceneObjectVisibilityBehaviour>)playable.GetInput(num)).GetBehaviour() != null)
			{
				_ = clip.asset;
				if (playable.GetInputWeight(num) > 0f)
				{
					sceneObjectVisible = true;
				}
				num++;
			}
		}
		if ((bool)m_Go)
		{
			m_Go.SetSceneObjectVisible(sceneObjectVisible);
		}
	}
}
