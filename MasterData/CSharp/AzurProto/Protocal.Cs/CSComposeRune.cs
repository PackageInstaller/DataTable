using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSComposeRune : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__num;

	private bool? __pbn__equip;

	private bool? __pbn__oneKey;

	private bool? __pbn__useGiftItem;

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

	[ProtoMember(2, Name = "num")]
	public uint num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	[ProtoMember(3, Name = "equip")]
	public bool equip
	{
		get
		{
			return __pbn__equip == true;
		}
		set
		{
			__pbn__equip = value;
		}
	}

	[ProtoMember(4)]
	public bool oneKey
	{
		get
		{
			return __pbn__oneKey == true;
		}
		set
		{
			__pbn__oneKey = value;
		}
	}

	[ProtoMember(5)]
	public List<TypeItem> costItems { get; } = new List<TypeItem>();

	[ProtoMember(6)]
	public bool useGiftItem
	{
		get
		{
			return __pbn__useGiftItem == true;
		}
		set
		{
			__pbn__useGiftItem = value;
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

	public void SetNum(uint num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public void SetEquip(bool equip)
	{
		if (!ProtoPoolBase.CheckDefault(equip))
		{
			this.equip = equip;
		}
	}

	public bool ShouldSerializeEquip()
	{
		return __pbn__equip.HasValue;
	}

	public void ResetEquip()
	{
		__pbn__equip = null;
	}

	public void SetOneKey(bool oneKey)
	{
		if (!ProtoPoolBase.CheckDefault(oneKey))
		{
			this.oneKey = oneKey;
		}
	}

	public bool ShouldSerializeOneKey()
	{
		return __pbn__oneKey.HasValue;
	}

	public void ResetOneKey()
	{
		__pbn__oneKey = null;
	}

	public void SetUseGiftItem(bool useGiftItem)
	{
		if (!ProtoPoolBase.CheckDefault(useGiftItem))
		{
			this.useGiftItem = useGiftItem;
		}
	}

	public bool ShouldSerializeUseGiftItem()
	{
		return __pbn__useGiftItem.HasValue;
	}

	public void ResetUseGiftItem()
	{
		__pbn__useGiftItem = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetNum();
		ResetEquip();
		ResetOneKey();
		foreach (TypeItem costItem in costItems)
		{
			if (costItem != null)
			{
				ProtoFactory.Recycle(costItem);
			}
		}
		costItems.Clear();
		ResetUseGiftItem();
	}
}
