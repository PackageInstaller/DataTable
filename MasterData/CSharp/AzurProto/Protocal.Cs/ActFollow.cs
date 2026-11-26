using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActFollow : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "claimed_click_ids")]
	public uint[] claimedClickIds { get; set; }

	[ProtoMember(2, Name = "claimed_sdk_ids")]
	public uint[] claimedSdkIds { get; set; }

	[ProtoMember(3, Name = "claimed_types")]
	public uint[] claimedTypes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		claimedClickIds = null;
		claimedSdkIds = null;
		claimedTypes = null;
	}
}
