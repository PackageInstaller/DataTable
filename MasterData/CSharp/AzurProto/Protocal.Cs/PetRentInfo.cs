using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetRentInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rentNums;

	private uint? __pbn__todayRentNum;

	private uint? __pbn__lastRentTime;

	[ProtoMember(1, Name = "rent_nums")]
	public uint rentNums
	{
		get
		{
			return __pbn__rentNums.GetValueOrDefault();
		}
		set
		{
			__pbn__rentNums = value;
		}
	}

	[ProtoMember(2, Name = "today_rent_num")]
	public uint todayRentNum
	{
		get
		{
			return __pbn__todayRentNum.GetValueOrDefault();
		}
		set
		{
			__pbn__todayRentNum = value;
		}
	}

	[ProtoMember(3, Name = "last_rent_time")]
	public uint lastRentTime
	{
		get
		{
			return __pbn__lastRentTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastRentTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRentNums(uint rentNums)
	{
		if (!ProtoPoolBase.CheckDefault(rentNums))
		{
			this.rentNums = rentNums;
		}
	}

	public bool ShouldSerializeRentNums()
	{
		return __pbn__rentNums.HasValue;
	}

	public void ResetRentNums()
	{
		__pbn__rentNums = null;
	}

	public void SetTodayRentNum(uint todayRentNum)
	{
		if (!ProtoPoolBase.CheckDefault(todayRentNum))
		{
			this.todayRentNum = todayRentNum;
		}
	}

	public bool ShouldSerializeTodayRentNum()
	{
		return __pbn__todayRentNum.HasValue;
	}

	public void ResetTodayRentNum()
	{
		__pbn__todayRentNum = null;
	}

	public void SetLastRentTime(uint lastRentTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastRentTime))
		{
			this.lastRentTime = lastRentTime;
		}
	}

	public bool ShouldSerializeLastRentTime()
	{
		return __pbn__lastRentTime.HasValue;
	}

	public void ResetLastRentTime()
	{
		__pbn__lastRentTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRentNums();
		ResetTodayRentNum();
		ResetLastRentTime();
	}
}
