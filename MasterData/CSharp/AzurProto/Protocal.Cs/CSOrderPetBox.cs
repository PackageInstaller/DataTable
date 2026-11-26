using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOrderPetBox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__box;

	private bool? __pbn__isAll;

	private bool? __pbn__isSeqOrder;

	[ProtoMember(1, Name = "box")]
	public uint box
	{
		get
		{
			return __pbn__box.GetValueOrDefault();
		}
		set
		{
			__pbn__box = value;
		}
	}

	[ProtoMember(2, Name = "is_all")]
	public bool isAll
	{
		get
		{
			return __pbn__isAll == true;
		}
		set
		{
			__pbn__isAll = value;
		}
	}

	[ProtoMember(3, Name = "is_seq_order")]
	public bool isSeqOrder
	{
		get
		{
			return __pbn__isSeqOrder == true;
		}
		set
		{
			__pbn__isSeqOrder = value;
		}
	}

	[ProtoMember(4, Name = "order_id")]
	public uint[] orderIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBox(uint box)
	{
		if (!ProtoPoolBase.CheckDefault(box))
		{
			this.box = box;
		}
	}

	public bool ShouldSerializeBox()
	{
		return __pbn__box.HasValue;
	}

	public void ResetBox()
	{
		__pbn__box = null;
	}

	public void SetIsAll(bool isAll)
	{
		if (!ProtoPoolBase.CheckDefault(isAll))
		{
			this.isAll = isAll;
		}
	}

	public bool ShouldSerializeIsAll()
	{
		return __pbn__isAll.HasValue;
	}

	public void ResetIsAll()
	{
		__pbn__isAll = null;
	}

	public void SetIsSeqOrder(bool isSeqOrder)
	{
		if (!ProtoPoolBase.CheckDefault(isSeqOrder))
		{
			this.isSeqOrder = isSeqOrder;
		}
	}

	public bool ShouldSerializeIsSeqOrder()
	{
		return __pbn__isSeqOrder.HasValue;
	}

	public void ResetIsSeqOrder()
	{
		__pbn__isSeqOrder = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBox();
		ResetIsAll();
		ResetIsSeqOrder();
		orderIds = null;
	}
}
