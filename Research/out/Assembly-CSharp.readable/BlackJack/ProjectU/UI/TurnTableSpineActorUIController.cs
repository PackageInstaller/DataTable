using System;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TurnTableSpineActorUIController : MonoBehaviour
{
	public const string m_animationName = "work";

	public SkeletonGraphic m_graphicCtrl;

	public SpineActor m_animatorCtrl;

	public float m_clipLength { get; private set; }

	public void Awake()
	{
		m_animatorCtrl = transform.GetComponentInChildren<SpineActor>();
		m_graphicCtrl = transform.GetComponentInChildren<SkeletonGraphic>();
		m_animatorCtrl.Init();
	}

	public void Play3DAnimator(Action p1 = null)
	{
		m_animatorCtrl.Play("work", 0.2f, p3: false);
		m_clipLength = ((m_clipLength < 0.001f) ? GetClipLength("work") : m_clipLength);
	}

	public void Reset3DAnimator()
	{
		m_animatorCtrl.Stop(0.2f);
	}

	public bool isPlaying()
	{
		TrackEntry trackEntry = null;
		try
		{
			trackEntry = m_graphicCtrl.AnimationState.GetCurrent(0);
		}
		catch
		{
		}
		if (trackEntry != null && trackEntry.Animation.Name == "work")
		{
			return true;
		}
		return false;
	}

	public float GetClipLength(string p1)
	{
		return (((null != m_graphicCtrl) ? m_graphicCtrl.AnimationState.Data : null)?.SkeletonData.FindAnimation("work"))?.Duration ?? 0f;
	}
}
