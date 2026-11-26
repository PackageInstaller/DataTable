using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBatchUseItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "items")]
	public List<CSUseItem> items { get; } = new List<CSUseItem>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CSUseItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
	}
}
