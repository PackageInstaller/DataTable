using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSListShopItemsArray : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "shop_ids")]
	public uint[] shopIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		shopIds = null;
	}
}
