using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ConfReloadEventEscBg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "removed_ids")]
	public uint[] removedIds { get; set; }

	[ProtoMember(2, Name = "opend_ids")]
	public uint[] opendIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		removedIds = null;
		opendIds = null;
	}
}
