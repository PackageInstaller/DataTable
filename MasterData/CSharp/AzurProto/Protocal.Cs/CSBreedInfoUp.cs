using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBreedInfoUp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "breed_infos")]
	public List<CSPetBreedInfo> breedInfos { get; } = new List<CSPetBreedInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CSPetBreedInfo breedInfo in breedInfos)
		{
			if (breedInfo != null)
			{
				ProtoFactory.Recycle(breedInfo);
			}
		}
		breedInfos.Clear();
	}
}
