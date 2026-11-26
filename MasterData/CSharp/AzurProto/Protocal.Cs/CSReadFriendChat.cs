using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReadFriendChat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__order;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "order")]
	public uint order
	{
		get
		{
			return __pbn__order.GetValueOrDefault();
		}
		set
		{
			__pbn__order = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetOrder(uint order)
	{
		if (!ProtoPoolBase.CheckDefault(order))
		{
			this.order = order;
		}
	}

	public bool ShouldSerializeOrder()
	{
		return __pbn__order.HasValue;
	}

	public void ResetOrder()
	{
		__pbn__order = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetOrder();
	}
}
