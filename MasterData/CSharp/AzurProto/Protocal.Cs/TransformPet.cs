using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TransformPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pet_data")]
	public PetbaseInfo petData { get; set; }

	[ProtoMember(2, Name = "pet_attr")]
	public HeroAttrInfo petAttr { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (petData != null)
		{
			ProtoFactory.Recycle(petData);
			petData = null;
		}
		if (petAttr != null)
		{
			ProtoFactory.Recycle(petAttr);
			petAttr = null;
		}
	}
}
