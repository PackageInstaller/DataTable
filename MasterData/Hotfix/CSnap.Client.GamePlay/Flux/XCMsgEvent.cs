using System;

namespace Flux;

[Serializable]
public class XCMsgEvent : XCEvent
{
	public MsgType msgEType;

	public string msgName;

	public string strMsg;

	public float floatdMsg;

	public bool boolMsg;

	public bool setOppositeOnFinish;

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
	}

	public override void OnFinish()
	{
		if (msgEType == MsgType.Bool)
		{
			_ = setOppositeOnFinish;
		}
		base.OnFinish();
	}
}
