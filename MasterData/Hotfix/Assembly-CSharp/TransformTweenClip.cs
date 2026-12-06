using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class TransformTweenClip : PlayableAsset, ITimelineClipAsset
{
	public TransformTweenBehaviour template = new TransformTweenBehaviour();

	public ExposedReference<Transform> startLocation;

	public ExposedReference<Transform> endLocation;

	public ClipCaps clipCaps
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<TransformTweenBehaviour> scriptPlayable = ScriptPlayable<TransformTweenBehaviour>.Create(AGPJGJBJACB, template);
		TransformTweenBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.startLocation = startLocation.Resolve(AGPJGJBJACB.GetResolver());
		behaviour.endLocation = endLocation.Resolve(AGPJGJBJACB.GetResolver());
		return scriptPlayable;
	}
}
