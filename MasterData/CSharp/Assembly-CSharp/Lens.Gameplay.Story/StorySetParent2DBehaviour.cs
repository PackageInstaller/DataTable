using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySetParent2DBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public Story2DRenderOrder order = Story2DRenderOrder.kFullPic;

	public bool isLast;

	[NonSerialized]
	private GameObject m_Obj;

	[NonSerialized]
	private Transform m_Parent;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_Obj = info.output.GetUserData() as GameObject;
		if (m_Obj == null)
		{
			Debug.LogError("StorySetParent2D Track Not Bound");
			return;
		}
		m_Parent = m_Obj.transform.parent;
		m_Obj.SetActive(value: true);
		if (Application.isPlaying)
		{
			StoryManager.SetStory2DParent(m_Obj.transform, order);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		GameObject gameObject = info.output.GetUserData() as GameObject;
		if (!(gameObject == null) && !isLast)
		{
			gameObject.SetActive(value: false);
			if (Application.isPlaying && m_Parent != null)
			{
				gameObject.transform.SetParent(m_Parent, worldPositionStays: false);
			}
		}
	}

	public void OnFragmentEnd(StoryFragment fragment)
	{
	}
}
