using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessMultiClipTransition : AnimancerTransition<DormProcessMultiClipState>, DormProcessMultiClipState.ITransition, ITransition<DormProcessMultiClipState>, ITransition, IHasKey, IPolymorphic
{
	private bool m_IsValid;

	private bool m_IsLooping;

	private float m_MaximumDuration;

	private float m_Length;

	private object m_Key;

	public IList<AnimationClip> clips { get; private set; }

	public override object Key => m_Key;

	public override bool IsValid => m_IsValid;

	public override bool IsLooping => m_IsLooping;

	public override float MaximumDuration => m_MaximumDuration;

	AnimancerState ITransition.CreateState()
	{
		return CreateState();
	}

	public DormProcessMultiClipTransition(IList<AnimationClip> aniClips)
	{
		m_IsValid = false;
		m_IsLooping = false;
		m_MaximumDuration = 0f;
		clips = new List<AnimationClip>();
		foreach (AnimationClip aniClip in aniClips)
		{
			if (!(aniClip == null) && !aniClip.legacy)
			{
				if (aniClip.isLooping)
				{
					m_IsLooping = true;
				}
				m_IsValid = true;
				m_MaximumDuration = Mathf.Max(m_MaximumDuration, aniClip.length);
				clips.Add(aniClip);
			}
		}
		m_Key = GetKey(aniClips);
	}

	public override DormProcessMultiClipState CreateState()
	{
		return new DormProcessMultiClipState(this);
	}

	public static string GetKey(IList<AnimationClip> aniClips)
	{
		string text = "";
		for (int i = 0; i < aniClips.Count; i++)
		{
			if (!(aniClips.get_Item(i) == null))
			{
				if (text != "")
				{
					text += "|";
				}
				text += aniClips.get_Item(i).GetHashCode();
			}
		}
		return text;
	}
}
