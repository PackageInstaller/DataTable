using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOperateSnackBag : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sourceBag;

	private uint? __pbn__targetBag;

	private uint? __pbn__operateType;

	private uint? __pbn__itemId;

	private uint? __pbn__itemNum;

	private uint? __pbn__sourceSlot;

	private uint? __pbn__targetSlot;

	[ProtoMember(1, Name = "source_bag")]
	public uint sourceBag
	{
		get
		{
			return __pbn__sourceBag.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceBag = value;
		}
	}

	[ProtoMember(2, Name = "target_bag")]
	public uint targetBag
	{
		get
		{
			return __pbn__targetBag.GetValueOrDefault();
		}
		set
		{
			__pbn__targetBag = value;
		}
	}

	[ProtoMember(3, Name = "operate_type")]
	public uint operateType
	{
		get
		{
			return __pbn__operateType.GetValueOrDefault();
		}
		set
		{
			__pbn__operateType = value;
		}
	}

	[ProtoMember(4, Name = "item_id")]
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

	[ProtoMember(5, Name = "item_num")]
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

	[ProtoMember(6, Name = "source_slot")]
	public uint sourceSlot
	{
		get
		{
			return __pbn__sourceSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceSlot = value;
		}
	}

	[ProtoMember(7, Name = "target_slot")]
	public uint targetSlot
	{
		get
		{
			return __pbn__targetSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__targetSlot = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSourceBag(uint sourceBag)
	{
		if (!ProtoPoolBase.CheckDefault(sourceBag))
		{
			this.sourceBag = sourceBag;
		}
	}

	public bool ShouldSerializeSourceBag()
	{
		return __pbn__sourceBag.HasValue;
	}

	public void ResetSourceBag()
	{
		__pbn__sourceBag = null;
	}

	public void SetTargetBag(uint targetBag)
	{
		if (!ProtoPoolBase.CheckDefault(targetBag))
		{
			this.targetBag = targetBag;
		}
	}

	public bool ShouldSerializeTargetBag()
	{
		return __pbn__targetBag.HasValue;
	}

	public void ResetTargetBag()
	{
		__pbn__targetBag = null;
	}

	public void SetOperateType(uint operateType)
	{
		if (!ProtoPoolBase.CheckDefault(operateType))
		{
			this.operateType = operateType;
		}
	}

	public bool ShouldSerializeOperateType()
	{
		return __pbn__operateType.HasValue;
	}

	public void ResetOperateType()
	{
		__pbn__operateType = null;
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

	public void SetSourceSlot(uint sourceSlot)
	{
		if (!ProtoPoolBase.CheckDefault(sourceSlot))
		{
			this.sourceSlot = sourceSlot;
		}
	}

	public bool ShouldSerializeSourceSlot()
	{
		return __pbn__sourceSlot.HasValue;
	}

	public void ResetSourceSlot()
	{
		__pbn__sourceSlot = null;
	}

	public void SetTargetSlot(uint targetSlot)
	{
		if (!ProtoPoolBase.CheckDefault(targetSlot))
		{
			this.targetSlot = targetSlot;
		}
	}

	public bool ShouldSerializeTargetSlot()
	{
		return __pbn__targetSlot.HasValue;
	}

	public void ResetTargetSlot()
	{
		__pbn__targetSlot = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSourceBag();
		ResetTargetBag();
		ResetOperateType();
		ResetItemId();
		ResetItemNum();
		ResetSourceSlot();
		ResetTargetSlot();
	}
}
