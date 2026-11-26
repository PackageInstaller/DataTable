using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestLimitInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__currencyNum;

	private uint? __pbn__catchPetTimes;

	private uint? __pbn__specialPetTimes;

	[ProtoMember(1, Name = "currency_num")]
	public uint currencyNum
	{
		get
		{
			return __pbn__currencyNum.GetValueOrDefault();
		}
		set
		{
			__pbn__currencyNum = value;
		}
	}

	[ProtoMember(2, Name = "catch_pet_times")]
	public uint catchPetTimes
	{
		get
		{
			return __pbn__catchPetTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__catchPetTimes = value;
		}
	}

	[ProtoMember(3, Name = "special_pet_times")]
	public uint specialPetTimes
	{
		get
		{
			return __pbn__specialPetTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__specialPetTimes = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurrencyNum(uint currencyNum)
	{
		if (!ProtoPoolBase.CheckDefault(currencyNum))
		{
			this.currencyNum = currencyNum;
		}
	}

	public bool ShouldSerializeCurrencyNum()
	{
		return __pbn__currencyNum.HasValue;
	}

	public void ResetCurrencyNum()
	{
		__pbn__currencyNum = null;
	}

	public void SetCatchPetTimes(uint catchPetTimes)
	{
		if (!ProtoPoolBase.CheckDefault(catchPetTimes))
		{
			this.catchPetTimes = catchPetTimes;
		}
	}

	public bool ShouldSerializeCatchPetTimes()
	{
		return __pbn__catchPetTimes.HasValue;
	}

	public void ResetCatchPetTimes()
	{
		__pbn__catchPetTimes = null;
	}

	public void SetSpecialPetTimes(uint specialPetTimes)
	{
		if (!ProtoPoolBase.CheckDefault(specialPetTimes))
		{
			this.specialPetTimes = specialPetTimes;
		}
	}

	public bool ShouldSerializeSpecialPetTimes()
	{
		return __pbn__specialPetTimes.HasValue;
	}

	public void ResetSpecialPetTimes()
	{
		__pbn__specialPetTimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurrencyNum();
		ResetCatchPetTimes();
		ResetSpecialPetTimes();
	}
}
