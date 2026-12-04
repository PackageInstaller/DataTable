using System;
using System.Collections.Generic;
using Flux;

[Serializable]
public class XCEventOwnerData<T> : IXCEventOwnerDataHolder where T : XCEvent
{
	public List<T> Events = new List<T>();

	public int XCEventCount()
	{
		return Events.Count;
	}

	public XCEvent GetXCEvent(int index)
	{
		if (index < Events.Count)
		{
			return Events.get_Item(index);
		}
		return null;
	}

	public List<XCEvent> ToXCEventList()
	{
		List<XCEvent> list = new List<XCEvent>();
		foreach (T @event in Events)
		{
			list.Add(@event);
		}
		return list;
	}
}
