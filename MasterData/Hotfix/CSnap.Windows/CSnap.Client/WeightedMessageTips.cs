using System;

namespace CSnap.Client;

public class WeightedMessageTips : IComparable<WeightedMessageTips>
{
	public MessageTips MessageTips { get; set; }

	public int Priority { get; set; }

	public WeightedMessageTips(MessageTips messageTips)
	{
		MessageTips = messageTips;
		Priority = messageTips.priority;
	}

	public int CompareTo(WeightedMessageTips other)
	{
		return other.Priority.CompareTo(Priority);
	}
}
