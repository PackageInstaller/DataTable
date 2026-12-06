using System;
using Barrack.TimelineTool.TimelineBase;

[Serializable]
public class BarrackFrameMessageTimelineCameraBehaviour : BarrackFrameMessageBehaviour
{
	public BarrackFrameMessageTimelineCameraEvent StartEvent;

	public BarrackFrameMessageTimelineCameraEvent StopEvent;

	public override void LHKOAPGFNGG()
	{
		if (StopEventId != 0)
		{
			new DNJBEJGCEKM(StopEventId, this, StopEvent).LOICCCNFFCA();
		}
	}

	public override void JEEEBGNFKLB()
	{
		if (StartEventId != 0)
		{
			new DNJBEJGCEKM(StartEventId, this, StartEvent).LOICCCNFFCA();
		}
	}
}
