using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryRootMotionClip))]
[TrackBindingType(typeof(Animator))]
[TrackColor(0.45f, 0.22f, 0.11f)]
[DisplayName("剧情编辑器/添加RootMotion轨道")]
public class StoryRootMotionTrack : TrackAsset
{
	public enum PostPlaybackState
	{
		True,
		False,
		Revert,
		LeaveAsIs
	}

	[SerializeField]
	private PostPlaybackState m_PostPlaybackState = PostPlaybackState.LeaveAsIs;

	private StoryRootMotionMixer m_Mixer;

	public PostPlaybackState postPlaybackState
	{
		get
		{
			return m_PostPlaybackState;
		}
		set
		{
			m_PostPlaybackState = value;
			UpdateTrackMode();
		}
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		base.OnCreateTrack(playableDirector);
		CreateClip<StoryRootMotionClip>().duration = playableDirector.duration;
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		clip.displayName = "True";
		base.OnCreateClip(clip);
	}

	public override bool CanCreateTrackMixer()
	{
		if (hasClips)
		{
			return base.CanCreateTrackMixer();
		}
		return true;
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryRootMotionMixer> scriptPlayable = ScriptPlayable<StoryRootMotionMixer>.Create(graph, inputCount);
		m_Mixer = scriptPlayable.GetBehaviour();
		UpdateTrackMode();
		return scriptPlayable;
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
		Animator animator = director?.GetGenericBinding(this) as Animator;
		if (animator != null)
		{
			driver.AddFromName(animator, "m_ApplyRootMotion");
		}
	}

	internal void UpdateTrackMode()
	{
		if (m_Mixer != null)
		{
			m_Mixer.postPlaybackState = m_PostPlaybackState;
		}
	}
}
