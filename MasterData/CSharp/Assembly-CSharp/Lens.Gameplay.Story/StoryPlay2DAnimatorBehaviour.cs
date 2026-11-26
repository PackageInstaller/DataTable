using System;
using Lens.Gameplay.Modules.Azur;
using Live2D.Cubism.Core;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryPlay2DAnimatorBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public bool isLast;

	public AnimationClip loopClip;

	[NonSerialized]
	private GameObject m_Obj;

	[NonSerialized]
	private Transform m_AssetRoot;

	[NonSerialized]
	private Transform m_Parent;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_Obj = info.output.GetUserData() as GameObject;
		if ((object)m_Obj == null)
		{
			Debug.LogError("2D Animator Track Not Bound");
			return;
		}
		SetGameObjectLayer(m_Obj, LayerMask.NameToLayer("UI"));
		StoryManager.StoryScreenMaskOn();
		m_Parent = m_Obj.transform.parent;
		m_Obj.SetActive(value: true);
		m_Obj.GetComponentInChildren<CubismModel>()?.CustomEnable();
		_ = m_Obj.GetComponentInChildren<CubismModel>() != null;
		_ = Application.isPlaying;
		SkeletonGraphic componentInChildren = m_Obj.GetComponentInChildren<SkeletonGraphic>();
		if ((bool)componentInChildren)
		{
			componentInChildren.PhysicsPositionInheritanceFactor = Vector2.zero;
		}
		if (Application.isPlaying)
		{
			StoryManager.SetStory2DParent(m_Obj.transform, Story2DRenderOrder.k2DAnimator);
		}
		StoryRuntimeHelper.SetFullScreen(m_Obj.GetComponent<RectTransform>());
		Transform transform = m_Obj.transform.Find("timeline");
		if ((bool)transform)
		{
			transform.gameObject.SetActive(value: false);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		GameObject gameObject = info.output.GetUserData() as GameObject;
		if (gameObject == null)
		{
			return;
		}
		SkeletonGraphic componentInChildren = gameObject.GetComponentInChildren<SkeletonGraphic>();
		if ((bool)componentInChildren)
		{
			componentInChildren.PhysicsPositionInheritanceFactor = Vector2.zero;
		}
		PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		StorySection storySection = AzurWorld.StoryMgr?.Section;
		if (Application.isPlaying && storySection != null && storySection.controlDirector != null && playableDirector == storySection.controlDirector)
		{
			double time = playable.GetTime();
			double duration = playable.GetDuration();
			if (duration > 0.0 && time < duration - 0.001)
			{
				return;
			}
		}
		if (!isLast)
		{
			StoryManager.StoryScreenMaskOff();
			gameObject.SetActive(value: false);
			if (Application.isPlaying && m_Parent != null)
			{
				gameObject.transform.SetParent(m_Parent);
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}

	public void OnFragmentEnd(StoryFragment fragment)
	{
		if (Application.isPlaying && m_Obj != null)
		{
			StoryManager.StoryScreenMaskOff();
			if (m_Parent != null)
			{
				m_Obj.transform.SetParent(m_Parent);
			}
		}
	}

	private void SetGameObjectLayer(GameObject obj, int layer)
	{
		if (!(obj == null))
		{
			obj.layer = layer;
			Transform transform = obj.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				GameObject gameObject = transform.GetChild(i).gameObject;
				SetGameObjectLayer(gameObject, layer);
			}
		}
	}
}
