using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapViewSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "enter_infos")]
	public List<MapViewEnterInfo> enterInfos { get; } = new List<MapViewEnterInfo>();

	[ProtoMember(2, Name = "leave_ids")]
	public uint[] leaveIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MapViewEnterInfo enterInfo in enterInfos)
		{
			if (enterInfo != null)
			{
				ProtoFactory.Recycle(enterInfo);
			}
		}
		enterInfos.Clear();
		leaveIds = null;
	}
}
