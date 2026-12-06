using System;
using Barrack.TimelineTool.TimelineBase;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class BarrackFrameMessageTimelineCameraClip : BarrackFrameMessageClip
{
	public BarrackFrameMessageTimelineCameraEvent StartEvent;

	public BarrackFrameMessageTimelineCameraEvent StopEvent;

	public BarrackFrameMessageTimelineCameraClip()
	{
		StartEventName = "CameraOffset";
		StopEventName = "CameraReset";
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<BarrackFrameMessageTimelineCameraBehaviour> scriptPlayable = ScriptPlayable<BarrackFrameMessageTimelineCameraBehaviour>.Create(AGPJGJBJACB);
		BarrackFrameMessageTimelineCameraBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.StartEventId = FMGAKCMOKGF(StartEventName);
		behaviour.StartEvent = StartEvent;
		behaviour.StopEventId = FMGAKCMOKGF(StopEventName);
		behaviour.StopEvent = StopEvent;
		return scriptPlayable;
	}
}
