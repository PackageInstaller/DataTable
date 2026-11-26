using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllStandPlatesBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "bags")]
	public List<StandPlatesBagInfo> bags { get; } = new List<StandPlatesBagInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (StandPlatesBagInfo bag in bags)
		{
			if (bag != null)
			{
				ProtoFactory.Recycle(bag);
			}
		}
		bags.Clear();
	}
}
