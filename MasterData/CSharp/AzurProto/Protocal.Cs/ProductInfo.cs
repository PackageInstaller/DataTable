using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ProductInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "queues")]
	public List<ProductQueue> queues { get; } = new List<ProductQueue>();

	[ProtoMember(3, Name = "records")]
	public List<ProductRecord> records { get; } = new List<ProductRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ProductQueue queue in queues)
		{
			if (queue != null)
			{
				ProtoFactory.Recycle(queue);
			}
		}
		queues.Clear();
		foreach (ProductRecord record in records)
		{
			if (record != null)
			{
				ProtoFactory.Recycle(record);
			}
		}
		records.Clear();
	}
}
