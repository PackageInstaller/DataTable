using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapViewPlayerIdList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "player_ids")]
	public uint[] playerIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		playerIds = null;
	}
}
