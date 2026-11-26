using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpShopGoodData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__startSellDay;

	private GrowUpShopGoodStateType? __pbn__state;

	private bool? __pbn__isSold;

	private uint? __pbn__cost;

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

	[ProtoMember(2, Name = "start_sell_day")]
	public uint startSellDay
	{
		get
		{
			return __pbn__startSellDay.GetValueOrDefault();
		}
		set
		{
			__pbn__startSellDay = value;
		}
	}

	[ProtoMember(3, Name = "state")]
	[DefaultValue(GrowUpShopGoodStateType.GrowupShopGoodStateInvalid)]
	public GrowUpShopGoodStateType state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(4, Name = "is_sold")]
	public bool isSold
	{
		get
		{
			return __pbn__isSold == true;
		}
		set
		{
			__pbn__isSold = value;
		}
	}

	[ProtoMember(5, Name = "cost")]
	public uint cost
	{
		get
		{
			return __pbn__cost.GetValueOrDefault();
		}
		set
		{
			__pbn__cost = value;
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

	public void SetStartSellDay(uint startSellDay)
	{
		if (!ProtoPoolBase.CheckDefault(startSellDay))
		{
			this.startSellDay = startSellDay;
		}
	}

	public bool ShouldSerializeStartSellDay()
	{
		return __pbn__startSellDay.HasValue;
	}

	public void ResetStartSellDay()
	{
		__pbn__startSellDay = null;
	}

	public void SetState(GrowUpShopGoodStateType state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetIsSold(bool isSold)
	{
		if (!ProtoPoolBase.CheckDefault(isSold))
		{
			this.isSold = isSold;
		}
	}

	public bool ShouldSerializeIsSold()
	{
		return __pbn__isSold.HasValue;
	}

	public void ResetIsSold()
	{
		__pbn__isSold = null;
	}

	public void SetCost(uint cost)
	{
		if (!ProtoPoolBase.CheckDefault(cost))
		{
			this.cost = cost;
		}
	}

	public bool ShouldSerializeCost()
	{
		return __pbn__cost.HasValue;
	}

	public void ResetCost()
	{
		__pbn__cost = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetStartSellDay();
		ResetState();
		ResetIsSold();
		ResetCost();
	}
}
