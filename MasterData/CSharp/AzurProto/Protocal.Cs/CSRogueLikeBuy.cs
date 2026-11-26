using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeBuy : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "carp_ids")]
	public uint[] carpIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		carpIds = null;
	}
}
