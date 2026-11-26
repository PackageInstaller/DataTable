using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHatchOutPetEggRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pet")]
	public PetbaseInfo pet { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (pet != null)
		{
			ProtoFactory.Recycle(pet);
			pet = null;
		}
	}
}
