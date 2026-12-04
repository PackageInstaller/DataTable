using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

public abstract class DataTransferClipBase : PlayableAsset
{
	private DataTransferPlayableBehaviour behavior;

	public ClipCaps clipCaps => ClipCaps.All;

	public abstract TransferMixValue GetMixerValue();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
	{
		return ScriptPlayable<DataTransferPlayableBehaviour>.Create(graph, behavior);
	}
}
