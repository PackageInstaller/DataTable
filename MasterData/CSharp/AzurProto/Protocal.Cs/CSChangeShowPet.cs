using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeShowPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pet")]
	public List<ShowPetInfo> pets { get; } = new List<ShowPetInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShowPetInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
	}
}
