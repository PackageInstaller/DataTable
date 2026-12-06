using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class GFLightSettingClip : PlayableAsset, ITimelineClipAsset
{
	private GFLightSettingBehaviour template = new GFLightSettingBehaviour();

	public bool active;

	public ClipCaps clipCaps
	{
		get
		{
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<GFLightSettingBehaviour> scriptPlayable = ScriptPlayable<GFLightSettingBehaviour>.Create(AGPJGJBJACB, template);
		scriptPlayable.GetBehaviour().active = active;
		return scriptPlayable;
	}
}
