using System.Collections.Generic;

namespace CustomGamePlay;

public class TimelineSkillActionInitArgs : LogicTimelineInstantEventArgs
{
	public List<int> BindingActionList = new List<int>();

	public uint EntityID;

	public uint SenderID;

	public override void OnReset()
	{
		BindingActionList.Clear();
		EntityID = 0u;
		SenderID = 0u;
	}
}
