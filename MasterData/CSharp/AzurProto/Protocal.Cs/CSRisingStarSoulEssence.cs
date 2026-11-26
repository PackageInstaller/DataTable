using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRisingStarSoulEssence : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__itemNum;

	private bool? __pbn__useUnlock;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "item_num")]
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

	[ProtoMember(3, Name = "guids")]
	public uint[] guids { get; set; }

	[ProtoMember(4, Name = "cost_items")]
	public List<SoulEssenceAddLvCost> costItems { get; } = new List<SoulEssenceAddLvCost>();

	[ProtoMember(5, Name = "use_unlock")]
	public bool useUnlock
	{
		get
		{
			return __pbn__useUnlock == true;
		}
		set
		{
			__pbn__useUnlock = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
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

	public void SetUseUnlock(bool useUnlock)
	{
		if (!ProtoPoolBase.CheckDefault(useUnlock))
		{
			this.useUnlock = useUnlock;
		}
	}

	public bool ShouldSerializeUseUnlock()
	{
		return __pbn__useUnlock.HasValue;
	}

	public void ResetUseUnlock()
	{
		__pbn__useUnlock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetItemNum();
		guids = null;
		foreach (SoulEssenceAddLvCost costItem in costItems)
		{
			if (costItem != null)
			{
				ProtoFactory.Recycle(costItem);
			}
		}
		costItems.Clear();
		ResetUseUnlock();
	}
}
