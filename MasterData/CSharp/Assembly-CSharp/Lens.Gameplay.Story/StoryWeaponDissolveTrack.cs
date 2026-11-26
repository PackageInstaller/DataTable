using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryWeaponDissolveClip))]
[TrackBindingType(typeof(WeaponDissolve))]
[TrackColor(0.9f, 0.4f, 0.1f)]
[DisplayName("剧情编辑器/武器溶解")]
public class StoryWeaponDissolveTrack : TrackAsset
{
	public bool initialWeaponActive = true;

	public override bool CanCreateTrackMixer()
	{
		return true;
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryWeaponDissolveMixer> scriptPlayable = ScriptPlayable<StoryWeaponDissolveMixer>.Create(graph, inputCount);
		StoryWeaponDissolveMixer behaviour = scriptPlayable.GetBehaviour();
		WeaponDissolve weaponDissolve = (WeaponDissolve)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
		if (weaponDissolve != null)
		{
			behaviour.Initialize(this, weaponDissolve);
		}
		return scriptPlayable;
	}
}
