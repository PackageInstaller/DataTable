using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class AvatarAnimPlayable : AvatarAnimationPlayableAsset
{
	[SerializeField]
	private AnimatorConfig m_AnimatorConfig;

	[SerializeField]
	private string m_SelectModule = "";

	[SerializeField]
	private string m_SelectFPS = "";

	[SerializeField]
	private string m_ConfigName = "";

	[SerializeField]
	private string m_AniName = "";

	[SerializeField]
	private int m_SelectIndex;

	public string animId;

	[FormerlySerializedAs("bodyClips")]
	public List<AnimationClip> baseClips = new List<AnimationClip>();

	public List<AnimationClip> faceClips = new List<AnimationClip>();

	public string selectBodyClipName;

	public string selectFaceClipName;

	public string aniName => m_AniName;

	public AnimationClip[] GetAniClips(AnimatorConfig config, int aniIndex)
	{
		List<AnimationClip> list = new List<AnimationClip>();
		if (aniIndex < config.allAnimations.Count)
		{
			list.Add(config.allAnimations.get_Item(aniIndex).clip);
			list.AddRange(config.allAnimations.get_Item(aniIndex).layerClips);
		}
		return list.ToArray();
	}

	public AnimationClip[] GetNewAniClips()
	{
		List<AnimationClip> list = new List<AnimationClip>();
		foreach (AnimationClip baseClip in baseClips)
		{
			list.Add(baseClip);
		}
		foreach (AnimationClip faceClip in faceClips)
		{
			list.Add(faceClip);
		}
		return list.ToArray();
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
	{
		clips = GetNewAniClips();
		return base.CreatePlayable(graph, go);
	}
}
