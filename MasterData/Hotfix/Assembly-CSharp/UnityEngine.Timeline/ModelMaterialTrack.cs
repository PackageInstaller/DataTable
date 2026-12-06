using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[TrackColor(0.53f, 0f, 0.08f)]
[TrackClipType(typeof(ModelMaterialPlayableAsset))]
[TrackBindingType(typeof(GameObject))]
public class ModelMaterialTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<EAALDBGJLFF>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}
}
