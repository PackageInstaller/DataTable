using System.Collections.Generic;
using System.ComponentModel;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[DisplayName("实体出场动作轨道")]
public class MontageAniClip : AvatarAnimationPlayableAsset
{
	public MontageAniPlayable playable = new MontageAniPlayable();

	public TrackAsset track;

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

	public List<string> m_ClipPaths = new List<string>();

	[FormerlySerializedAs("bodyClips")]
	public List<AnimationClip> baseClips = new List<AnimationClip>();

	public List<AnimationClip> faceClips = new List<AnimationClip>();

	public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion;

	[FormerlySerializedAs("aniPaths")]
	public List<string> basePaths = new List<string>();

	public List<string> facePaths = new List<string>();

	public string selectBodyClipName;

	public string selectFaceClipName;

	[SerializeField]
	private bool m_forceFinish;

	public new ClipCaps clipCaps { get; }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		PlayableDirector component = owner.GetComponent<PlayableDirector>();
		if (component == null)
		{
			return Playable.Null;
		}
		ScriptPlayable<MontageAniPlayable> scriptPlayable = ScriptPlayable<MontageAniPlayable>.Create(graph, playable);
		MontageAniPlayable behaviour = scriptPlayable.GetBehaviour();
		clips = GetNewAniClips();
		behaviour.clips = GetNewAniClips();
		behaviour.rootMotion = GetRootMotion();
		behaviour.paths = GetNewAniClipPaths();
		behaviour._trans = component.GetGenericBinding(track) as Transform;
		behaviour.ReopenStoryReplaceEntity();
		foreach (TimelineClip clip in track.GetClips())
		{
			if (clip.asset.GetInstanceID() == GetInstanceID())
			{
				behaviour.fusionTime = (float)clip.blendInDuration;
				behaviour.enterTime = (float)clip.clipIn;
				behaviour.exitTime = (float)clip.clipIn + (float)((clip.duration - clip.blendOutDuration) * clip.timeScale);
				behaviour.forceFinish = m_forceFinish;
			}
		}
		return scriptPlayable;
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

	public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion GetRootMotion()
	{
		return rootMotion;
	}

	public string[] GetNewAniClipPaths()
	{
		List<string> list = new List<string>();
		foreach (string basePath in basePaths)
		{
			list.Add(basePath);
		}
		foreach (string facePath in facePaths)
		{
			list.Add(facePath);
		}
		return list.ToArray();
	}
}
