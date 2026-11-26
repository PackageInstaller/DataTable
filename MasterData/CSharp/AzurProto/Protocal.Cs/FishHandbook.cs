using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FishHandbook : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__minWeight;

	private uint? __pbn__maxWeight;

	private uint? __pbn__historyCount;

	private bool? __pbn__read;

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

	[ProtoMember(2, Name = "min_weight")]
	public uint minWeight
	{
		get
		{
			return __pbn__minWeight.GetValueOrDefault();
		}
		set
		{
			__pbn__minWeight = value;
		}
	}

	[ProtoMember(3, Name = "max_weight")]
	public uint maxWeight
	{
		get
		{
			return __pbn__maxWeight.GetValueOrDefault();
		}
		set
		{
			__pbn__maxWeight = value;
		}
	}

	[ProtoMember(4, Name = "history_count")]
	public uint historyCount
	{
		get
		{
			return __pbn__historyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__historyCount = value;
		}
	}

	[ProtoMember(5, Name = "read")]
	public bool read
	{
		get
		{
			return __pbn__read == true;
		}
		set
		{
			__pbn__read = value;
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

	public void SetMinWeight(uint minWeight)
	{
		if (!ProtoPoolBase.CheckDefault(minWeight))
		{
			this.minWeight = minWeight;
		}
	}

	public bool ShouldSerializeMinWeight()
	{
		return __pbn__minWeight.HasValue;
	}

	public void ResetMinWeight()
	{
		__pbn__minWeight = null;
	}

	public void SetMaxWeight(uint maxWeight)
	{
		if (!ProtoPoolBase.CheckDefault(maxWeight))
		{
			this.maxWeight = maxWeight;
		}
	}

	public bool ShouldSerializeMaxWeight()
	{
		return __pbn__maxWeight.HasValue;
	}

	public void ResetMaxWeight()
	{
		__pbn__maxWeight = null;
	}

	public void SetHistoryCount(uint historyCount)
	{
		if (!ProtoPoolBase.CheckDefault(historyCount))
		{
			this.historyCount = historyCount;
		}
	}

	public bool ShouldSerializeHistoryCount()
	{
		return __pbn__historyCount.HasValue;
	}

	public void ResetHistoryCount()
	{
		__pbn__historyCount = null;
	}

	public void SetRead(bool read)
	{
		if (!ProtoPoolBase.CheckDefault(read))
		{
			this.read = read;
		}
	}

	public bool ShouldSerializeRead()
	{
		return __pbn__read.HasValue;
	}

	public void ResetRead()
	{
		__pbn__read = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetMinWeight();
		ResetMaxWeight();
		ResetHistoryCount();
		ResetRead();
	}
}
