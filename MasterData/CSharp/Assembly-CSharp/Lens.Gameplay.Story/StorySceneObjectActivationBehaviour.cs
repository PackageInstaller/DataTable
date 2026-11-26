using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySceneObjectActivationBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	private enum HideStatus
	{
		None,
		IsHide,
		IsShow
	}

	[SerializeField]
	private string[] m_HideSceneLevelNames;

	[NonSerialized]
	private HideStatus m_HideStatus;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (m_HideStatus == HideStatus.None)
		{
			m_HideStatus = HideStatus.IsHide;
			AzurWorld.StoryMgr?.controller?.visibility?.SetSceneObjectActive(m_HideSceneLevelNames, active: false);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		if (!(playableDirector == null) && playableDirector.state == PlayState.Playing && m_HideStatus == HideStatus.IsHide)
		{
			m_HideStatus = HideStatus.IsShow;
			AzurWorld.StoryMgr?.controller?.visibility?.SetSceneObjectActive(m_HideSceneLevelNames, active: true);
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		if (m_HideStatus == HideStatus.IsHide)
		{
			m_HideStatus = HideStatus.IsShow;
			AzurWorld.StoryMgr?.controller?.visibility?.SetSceneObjectActive(m_HideSceneLevelNames, active: true);
		}
	}
}
