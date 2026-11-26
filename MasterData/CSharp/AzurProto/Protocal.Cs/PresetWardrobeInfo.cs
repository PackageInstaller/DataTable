using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PresetWardrobeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info_list")]
	public List<WardrobeInfo> infoLists { get; } = new List<WardrobeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WardrobeInfo infoList in infoLists)
		{
			if (infoList != null)
			{
				ProtoFactory.Recycle(infoList);
			}
		}
		infoLists.Clear();
	}
}
