using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class BarrackFrameMessageClip : PlayableAsset, ITimelineClipAsset
{
	protected BarrackFrameMessageBehaviour template = new BarrackFrameMessageBehaviour();

	private string[] facilityBarrackTimelineEvents;

	public string StartEventName;

	public string StopEventName;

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
		ScriptPlayable<BarrackFrameMessageBehaviour> scriptPlayable = ScriptPlayable<BarrackFrameMessageBehaviour>.Create(AGPJGJBJACB, template);
		BarrackFrameMessageBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.StartEventId = FMGAKCMOKGF(StartEventName);
		behaviour.StopEventId = FMGAKCMOKGF(StopEventName);
		return scriptPlayable;
	}

	public uint FMGAKCMOKGF(string DINDLIEBJGP)
	{
		FieldInfo field = typeof(PFDFKOPFLHK).GetField(DINDLIEBJGP);
		if (null == field)
		{
			return 0u;
		}
		return (uint)field.GetValue(new PFDFKOPFLHK());
	}

	public BarrackFrameMessageClip()
	{
		FieldInfo[] fields = typeof(PFDFKOPFLHK).GetFields();
		facilityBarrackTimelineEvents = new string[fields.Length];
		for (int i = 0; i < fields.Length; i++)
		{
			facilityBarrackTimelineEvents[i] = fields[i].Name;
		}
	}
}
