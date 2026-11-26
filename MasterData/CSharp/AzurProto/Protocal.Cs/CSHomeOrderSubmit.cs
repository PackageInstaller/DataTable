using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeOrderSubmit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__orderGuid;

	[ProtoMember(1, Name = "order_guid")]
	public uint orderGuid
	{
		get
		{
			return __pbn__orderGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__orderGuid = value;
		}
	}

	[ProtoMember(2, Name = "items")]
	public List<ItemParam> items { get; } = new List<ItemParam>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOrderGuid(uint orderGuid)
	{
		if (!ProtoPoolBase.CheckDefault(orderGuid))
		{
			this.orderGuid = orderGuid;
		}
	}

	public bool ShouldSerializeOrderGuid()
	{
		return __pbn__orderGuid.HasValue;
	}

	public void ResetOrderGuid()
	{
		__pbn__orderGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOrderGuid();
		foreach (ItemParam item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
	}
}
