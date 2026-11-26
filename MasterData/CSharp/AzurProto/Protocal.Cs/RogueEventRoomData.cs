using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueEventRoomData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rooms")]
	public List<RogueEventRoomInfo> rooms { get; } = new List<RogueEventRoomInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueEventRoomInfo room in rooms)
		{
			if (room != null)
			{
				ProtoFactory.Recycle(room);
			}
		}
		rooms.Clear();
	}
}
