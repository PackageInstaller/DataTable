using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReleasePetEgg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "egg_list")]
	public uint[] eggLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		eggLists = null;
	}
}
