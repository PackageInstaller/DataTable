using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBreedRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "egg_info")]
	public PetEggbaseInfo eggInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (eggInfo != null)
		{
			ProtoFactory.Recycle(eggInfo);
			eggInfo = null;
		}
	}
}
