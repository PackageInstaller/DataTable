using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PresetClothesInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info_list")]
	public List<ClothesInfo> infoLists { get; } = new List<ClothesInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ClothesInfo infoList in infoLists)
		{
			if (infoList != null)
			{
				ProtoFactory.Recycle(infoList);
			}
		}
		infoLists.Clear();
	}
}
