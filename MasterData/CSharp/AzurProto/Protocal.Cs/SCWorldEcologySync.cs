using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldEcologySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "group_data")]
	public List<EcologyGroup> groupDatas { get; } = new List<EcologyGroup>();

	[ProtoMember(2, Name = "event_data")]
	public List<EcologyEvent> eventDatas { get; } = new List<EcologyEvent>();

	[ProtoMember(3, Name = "del_group")]
	public ulong[] delGroups { get; set; }

	[ProtoMember(4, Name = "del_event")]
	public uint[] delEvents { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (EcologyGroup groupData in groupDatas)
		{
			if (groupData != null)
			{
				ProtoFactory.Recycle(groupData);
			}
		}
		groupDatas.Clear();
		foreach (EcologyEvent eventData in eventDatas)
		{
			if (eventData != null)
			{
				ProtoFactory.Recycle(eventData);
			}
		}
		eventDatas.Clear();
		delGroups = null;
		delEvents = null;
	}
}
