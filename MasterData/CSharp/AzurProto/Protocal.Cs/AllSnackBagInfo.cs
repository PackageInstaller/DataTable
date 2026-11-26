using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllSnackBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "bags")]
	public List<SnackBag> bags { get; } = new List<SnackBag>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SnackBag bag in bags)
		{
			if (bag != null)
			{
				ProtoFactory.Recycle(bag);
			}
		}
		bags.Clear();
	}
}
