using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetSkinInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "skin_infos")]
	public List<PetSkinInfo> skinInfos { get; } = new List<PetSkinInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetSkinInfo skinInfo in skinInfos)
		{
			if (skinInfo != null)
			{
				ProtoFactory.Recycle(skinInfo);
			}
		}
		skinInfos.Clear();
	}
}
