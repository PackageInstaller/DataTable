using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class ClipMotion : Motion
{
	[SerializeReference]
	public RootMotion rootMotion;

	public AnimationClip clip;

	public float m_length = 1f;

	public bool m_isLooping;

	public bool hasReferenceClipGroup;

	[NonSerialized]
	public AnimationClip referenceClip;

	public ReferenceClipGroup referenceClipGroup;

	public bool hasRootMotion;

	public float length
	{
		get
		{
			return m_length;
		}
		set
		{
			m_length = value;
		}
	}

	public bool isLooping
	{
		get
		{
			return m_isLooping;
		}
		set
		{
			m_isLooping = value;
		}
	}

	public AnimationClip GetClip()
	{
		if (hasReferenceClipGroup)
		{
			return referenceClip;
		}
		return clip;
	}

	public ClipMotion Copy()
	{
		return new ClipMotion
		{
			motionName = motionName,
			hasReferenceClipGroup = hasReferenceClipGroup,
			referenceClipGroup = referenceClipGroup.Copy()
		};
	}

	public override Motion DeepCopy()
	{
		ClipMotion clipMotion = new ClipMotion();
		clipMotion.motionName = motionName;
		if (rootMotion != null)
		{
			clipMotion.rootMotion = rootMotion.DeepCopy();
		}
		clipMotion.clip = clip;
		clipMotion.m_length = m_length;
		clipMotion.m_isLooping = m_isLooping;
		clipMotion.hasReferenceClipGroup = hasReferenceClipGroup;
		clipMotion.referenceClipGroup = referenceClipGroup.DeepCopy();
		clipMotion.hasRootMotion = hasRootMotion;
		clipMotion.overrideClipMotions = new OverrideClipMotion[overrideClipMotions.Length];
		for (int i = 0; i < overrideClipMotions.Length; i++)
		{
			clipMotion.overrideClipMotions[i] = overrideClipMotions[i].DeepCopy();
		}
		return clipMotion;
	}
}
