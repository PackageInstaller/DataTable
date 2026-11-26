using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(AudioSource))]
[TrackClipType(typeof(AudioPlayClip))]
[TrackColor(0f, 0f, 0f)]
[DisplayName("Lens.Gameplay.Tools/Obsolete/Audio Play Track")]
public class AudioPlayTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<AudioPlayPlayable> scriptPlayable = ScriptPlayable<AudioPlayPlayable>.Create(graph, inputCount);
		foreach (TimelineClip clip in GetClips())
		{
			AudioPlayClip audioPlayClip = clip.asset as AudioPlayClip;
			if ((bool)audioPlayClip)
			{
				audioPlayClip.AssetPlayabel.SetLength((float)clip.duration);
			}
		}
		return scriptPlayable;
	}
}
