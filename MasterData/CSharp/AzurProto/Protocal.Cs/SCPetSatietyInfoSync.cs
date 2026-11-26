using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetSatietyInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pet_eat_infos")]
	public List<PetEatInfo> petEatInfos { get; } = new List<PetEatInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetEatInfo petEatInfo in petEatInfos)
		{
			if (petEatInfo != null)
			{
				ProtoFactory.Recycle(petEatInfo);
			}
		}
		petEatInfos.Clear();
	}
}
