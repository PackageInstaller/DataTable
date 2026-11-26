using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeCreateGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "hero_uids")]
	public ulong[] heroUids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		heroUids = null;
	}
}
