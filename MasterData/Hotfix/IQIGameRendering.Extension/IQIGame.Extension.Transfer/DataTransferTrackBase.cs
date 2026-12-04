using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

[TrackBindingType(typeof(GameObject))]
public abstract class DataTransferTrackBase : TrackAsset
{
	[HideInInspector]
	public int selectClassIndex;

	[HideInInspector]
	public int selectFieldIndex;

	public string PropertyKey;

	public DataTransferType transferType;

	public string volumeType;

	private DataTransferMixBehavior timelineBehaviorMixer;

	private TransferTimeline timeline;

	private GameObject timelineRoot;

	public abstract GameRender.PropertyType ValueType { get; }

	public virtual TransferMixKey GetMixerKey()
	{
		return new TransferMixKey
		{
			propertyKey = PropertyKey,
			transferType = transferType,
			valueType = ValueType,
			volumeType = volumeType,
			volumeLink = GameRenderPostProcess.LinkVolumeDefine(volumeType)
		};
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DataTransferMixBehavior> scriptPlayable = ScriptPlayable<DataTransferMixBehavior>.Create(graph, inputCount);
		DataTransferMixBehavior behaviour = scriptPlayable.GetBehaviour();
		GameObject target = go;
		PlayableDirector playableDirector = ((go != null) ? go.GetComponent<PlayableDirector>() : null);
		GameObject gameObject = null;
		if (playableDirector != null)
		{
			gameObject = playableDirector.GetGenericBinding(this) as GameObject;
			if (gameObject != null)
			{
				target = gameObject;
			}
		}
		if (Application.isPlaying && gameObject != null && !HasExternalRuntimeDriver(go))
		{
			behaviour.OnRuntimeCreated(this, target, GetClips());
		}
		return scriptPlayable;
	}

	private bool HasExternalRuntimeDriver(GameObject go)
	{
		if (go == null)
		{
			return false;
		}
		MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is ISceneEffectBehavior)
			{
				return true;
			}
		}
		return false;
	}
}
