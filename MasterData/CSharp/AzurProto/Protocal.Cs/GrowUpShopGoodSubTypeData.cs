using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpShopGoodSubTypeData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__subType;

	private uint? __pbn__dayBuyMaxTimes;

	private uint? __pbn__totalBuyTimes;

	private uint? __pbn__curDayBuyTimes;

	private uint? __pbn__curBuyTimes;

	[ProtoMember(1, Name = "sub_type")]
	public uint subType
	{
		get
		{
			return __pbn__subType.GetValueOrDefault();
		}
		set
		{
			__pbn__subType = value;
		}
	}

	[ProtoMember(2, Name = "day_buy_max_times")]
	public uint dayBuyMaxTimes
	{
		get
		{
			return __pbn__dayBuyMaxTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__dayBuyMaxTimes = value;
		}
	}

	[ProtoMember(3, Name = "total_buy_times")]
	public uint totalBuyTimes
	{
		get
		{
			return __pbn__totalBuyTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__totalBuyTimes = value;
		}
	}

	[ProtoMember(4, Name = "cur_day_buy_times")]
	public uint curDayBuyTimes
	{
		get
		{
			return __pbn__curDayBuyTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__curDayBuyTimes = value;
		}
	}

	[ProtoMember(5, Name = "cur_buy_times")]
	public uint curBuyTimes
	{
		get
		{
			return __pbn__curBuyTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__curBuyTimes = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSubType(uint subType)
	{
		if (!ProtoPoolBase.CheckDefault(subType))
		{
			this.subType = subType;
		}
	}

	public bool ShouldSerializeSubType()
	{
		return __pbn__subType.HasValue;
	}

	public void ResetSubType()
	{
		__pbn__subType = null;
	}

	public void SetDayBuyMaxTimes(uint dayBuyMaxTimes)
	{
		if (!ProtoPoolBase.CheckDefault(dayBuyMaxTimes))
		{
			this.dayBuyMaxTimes = dayBuyMaxTimes;
		}
	}

	public bool ShouldSerializeDayBuyMaxTimes()
	{
		return __pbn__dayBuyMaxTimes.HasValue;
	}

	public void ResetDayBuyMaxTimes()
	{
		__pbn__dayBuyMaxTimes = null;
	}

	public void SetTotalBuyTimes(uint totalBuyTimes)
	{
		if (!ProtoPoolBase.CheckDefault(totalBuyTimes))
		{
			this.totalBuyTimes = totalBuyTimes;
		}
	}

	public bool ShouldSerializeTotalBuyTimes()
	{
		return __pbn__totalBuyTimes.HasValue;
	}

	public void ResetTotalBuyTimes()
	{
		__pbn__totalBuyTimes = null;
	}

	public void SetCurDayBuyTimes(uint curDayBuyTimes)
	{
		if (!ProtoPoolBase.CheckDefault(curDayBuyTimes))
		{
			this.curDayBuyTimes = curDayBuyTimes;
		}
	}

	public bool ShouldSerializeCurDayBuyTimes()
	{
		return __pbn__curDayBuyTimes.HasValue;
	}

	public void ResetCurDayBuyTimes()
	{
		__pbn__curDayBuyTimes = null;
	}

	public void SetCurBuyTimes(uint curBuyTimes)
	{
		if (!ProtoPoolBase.CheckDefault(curBuyTimes))
		{
			this.curBuyTimes = curBuyTimes;
		}
	}

	public bool ShouldSerializeCurBuyTimes()
	{
		return __pbn__curBuyTimes.HasValue;
	}

	public void ResetCurBuyTimes()
	{
		__pbn__curBuyTimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSubType();
		ResetDayBuyMaxTimes();
		ResetTotalBuyTimes();
		ResetCurDayBuyTimes();
		ResetCurBuyTimes();
	}
}
