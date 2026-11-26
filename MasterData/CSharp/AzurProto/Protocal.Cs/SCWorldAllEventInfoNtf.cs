using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldAllEventInfoNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "all_event_info")]
	public List<WorldEventStepInfo> allEventInfoes { get; } = new List<WorldEventStepInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WorldEventStepInfo allEventInfo in allEventInfoes)
		{
			if (allEventInfo != null)
			{
				ProtoFactory.Recycle(allEventInfo);
			}
		}
		allEventInfoes.Clear();
	}
}
