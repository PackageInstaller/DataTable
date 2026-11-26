using System;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class TimelineEventData
{
	public bool skipCanEmit;

	public int timelineEventType;

	public int uuid;

	public string strParam1;

	public string strParam2;

	public string strParam3;

	public int intParam1;

	public int intParam2;

	public int intParam3;
}
