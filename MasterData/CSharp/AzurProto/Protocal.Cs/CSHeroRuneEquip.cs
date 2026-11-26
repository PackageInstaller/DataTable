using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHeroRuneEquip : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private bool? __pbn__useGiftItem;

	[ProtoMember(1, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "slot_ids")]
	public uint[] slotIds { get; set; }

	[ProtoMember(3)]
	public List<TypeItem> costItems { get; } = new List<TypeItem>();

	[ProtoMember(4)]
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

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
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
		ResetHeroId();
		slotIds = null;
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
