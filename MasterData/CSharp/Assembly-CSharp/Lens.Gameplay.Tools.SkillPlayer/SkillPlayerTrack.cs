using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.SkillPlayer;

[TrackClipType(typeof(SkillPlayerClip))]
[TrackBindingType(typeof(Animator))]
[TrackColor(0f, 0f, 0f)]
[DisplayName("技能动画/普攻连段动画播放轨")]
public class SkillPlayerTrack : TrackAsset
{
	public PlayableDirector director;

	public GameObject avatar;

	public int entityType;

	public int configID;

	public int skillID;

	public List<ClipInfo> clipInfos;

	public List<int> loadedSkillID;

	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		return base.CreatePlayable(graph, gameObject, clip);
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		director = playableDirector;
		base.OnCreateTrack(playableDirector);
	}
}
