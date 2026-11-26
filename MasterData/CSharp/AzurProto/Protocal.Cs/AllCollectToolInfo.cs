using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllCollectToolInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "bags")]
	public List<CollectToolItem> bags { get; } = new List<CollectToolItem>();

	[ProtoMember(2, Name = "dels")]
	public uint[] dels { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CollectToolItem bag in bags)
		{
			if (bag != null)
			{
				ProtoFactory.Recycle(bag);
			}
		}
		bags.Clear();
		dels = null;
	}
}
