using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayableGetSaveDataReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "play_ids")]
	public uint[] playIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		playIds = null;
	}
}
