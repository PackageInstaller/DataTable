using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCClothesInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "unlock_clothes")]
	public uint[] unlockClothes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		unlockClothes = null;
	}
}
