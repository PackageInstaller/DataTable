using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CollectItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__itemType;

	private uint? __pbn__itemNum;

	private uint? __pbn__sourceProductId;

	private uint? __pbn__sortArg1;

	private uint? __pbn__sortArg2;

	[ProtoMember(1, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	[ProtoMember(2, Name = "item_type")]
	public uint itemType
	{
		get
		{
			return __pbn__itemType.GetValueOrDefault();
		}
		set
		{
			__pbn__itemType = value;
		}
	}

	[ProtoMember(3, Name = "item_num")]
	public uint itemNum
	{
		get
		{
			return __pbn__itemNum.GetValueOrDefault();
		}
		set
		{
			__pbn__itemNum = value;
		}
	}

	[ProtoMember(4, Name = "source_product_id")]
	public uint sourceProductId
	{
		get
		{
			return __pbn__sourceProductId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceProductId = value;
		}
	}

	[ProtoMember(5, Name = "sort_arg1")]
	public uint sortArg1
	{
		get
		{
			return __pbn__sortArg1.GetValueOrDefault();
		}
		set
		{
			__pbn__sortArg1 = value;
		}
	}

	[ProtoMember(6, Name = "sort_arg2")]
	public uint sortArg2
	{
		get
		{
			return __pbn__sortArg2.GetValueOrDefault();
		}
		set
		{
			__pbn__sortArg2 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public void SetItemType(uint itemType)
	{
		if (!ProtoPoolBase.CheckDefault(itemType))
		{
			this.itemType = itemType;
		}
	}

	public bool ShouldSerializeItemType()
	{
		return __pbn__itemType.HasValue;
	}

	public void ResetItemType()
	{
		__pbn__itemType = null;
	}

	public void SetItemNum(uint itemNum)
	{
		if (!ProtoPoolBase.CheckDefault(itemNum))
		{
			this.itemNum = itemNum;
		}
	}

	public bool ShouldSerializeItemNum()
	{
		return __pbn__itemNum.HasValue;
	}

	public void ResetItemNum()
	{
		__pbn__itemNum = null;
	}

	public void SetSourceProductId(uint sourceProductId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceProductId))
		{
			this.sourceProductId = sourceProductId;
		}
	}

	public bool ShouldSerializeSourceProductId()
	{
		return __pbn__sourceProductId.HasValue;
	}

	public void ResetSourceProductId()
	{
		__pbn__sourceProductId = null;
	}

	public void SetSortArg1(uint sortArg1)
	{
		if (!ProtoPoolBase.CheckDefault(sortArg1))
		{
			this.sortArg1 = sortArg1;
		}
	}

	public bool ShouldSerializeSortArg1()
	{
		return __pbn__sortArg1.HasValue;
	}

	public void ResetSortArg1()
	{
		__pbn__sortArg1 = null;
	}

	public void SetSortArg2(uint sortArg2)
	{
		if (!ProtoPoolBase.CheckDefault(sortArg2))
		{
			this.sortArg2 = sortArg2;
		}
	}

	public bool ShouldSerializeSortArg2()
	{
		return __pbn__sortArg2.HasValue;
	}

	public void ResetSortArg2()
	{
		__pbn__sortArg2 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetItemType();
		ResetItemNum();
		ResetSourceProductId();
		ResetSortArg1();
		ResetSortArg2();
	}
}
