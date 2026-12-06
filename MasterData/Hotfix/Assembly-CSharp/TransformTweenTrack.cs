using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(TransformTweenClip))]
[TrackBindingType(typeof(Transform))]
[MenuCategory("未分类")]
public class TransformTweenTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<HMDCKIGGANI>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}

	public override void GatherProperties(PlayableDirector DGHDEHALJAN, IPropertyCollector OBPEBNBOJPJ)
	{
		base.GatherProperties(DGHDEHALJAN, OBPEBNBOJPJ);
	}
}
