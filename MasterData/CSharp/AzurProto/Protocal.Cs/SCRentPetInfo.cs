using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRentPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rentNums;

	private uint? __pbn__todayRentNum;

	private uint? __pbn__todayDrawNum;

	private uint? __pbn__receiveNum;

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

	[ProtoMember(3, Name = "today_draw_num")]
	public uint todayDrawNum
	{
		get
		{
			return __pbn__todayDrawNum.GetValueOrDefault();
		}
		set
		{
			__pbn__todayDrawNum = value;
		}
	}

	[ProtoMember(4, Name = "receive_num")]
	public uint receiveNum
	{
		get
		{
			return __pbn__receiveNum.GetValueOrDefault();
		}
		set
		{
			__pbn__receiveNum = value;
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

	public void SetTodayDrawNum(uint todayDrawNum)
	{
		if (!ProtoPoolBase.CheckDefault(todayDrawNum))
		{
			this.todayDrawNum = todayDrawNum;
		}
	}

	public bool ShouldSerializeTodayDrawNum()
	{
		return __pbn__todayDrawNum.HasValue;
	}

	public void ResetTodayDrawNum()
	{
		__pbn__todayDrawNum = null;
	}

	public void SetReceiveNum(uint receiveNum)
	{
		if (!ProtoPoolBase.CheckDefault(receiveNum))
		{
			this.receiveNum = receiveNum;
		}
	}

	public bool ShouldSerializeReceiveNum()
	{
		return __pbn__receiveNum.HasValue;
	}

	public void ResetReceiveNum()
	{
		__pbn__receiveNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRentNums();
		ResetTodayRentNum();
		ResetTodayDrawNum();
		ResetReceiveNum();
	}
}
