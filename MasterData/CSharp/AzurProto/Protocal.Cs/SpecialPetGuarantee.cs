using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SpecialPetGuarantee : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__specialType;

	private uint? __pbn__guaranteeTime;

	private uint? __pbn__guaranteeDay;

	[ProtoMember(1, Name = "special_type")]
	public uint specialType
	{
		get
		{
			return __pbn__specialType.GetValueOrDefault();
		}
		set
		{
			__pbn__specialType = value;
		}
	}

	[ProtoMember(2, Name = "guarantee_time")]
	public uint guaranteeTime
	{
		get
		{
			return __pbn__guaranteeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__guaranteeTime = value;
		}
	}

	[ProtoMember(3, Name = "guarantee_day")]
	public uint guaranteeDay
	{
		get
		{
			return __pbn__guaranteeDay.GetValueOrDefault();
		}
		set
		{
			__pbn__guaranteeDay = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSpecialType(uint specialType)
	{
		if (!ProtoPoolBase.CheckDefault(specialType))
		{
			this.specialType = specialType;
		}
	}

	public bool ShouldSerializeSpecialType()
	{
		return __pbn__specialType.HasValue;
	}

	public void ResetSpecialType()
	{
		__pbn__specialType = null;
	}

	public void SetGuaranteeTime(uint guaranteeTime)
	{
		if (!ProtoPoolBase.CheckDefault(guaranteeTime))
		{
			this.guaranteeTime = guaranteeTime;
		}
	}

	public bool ShouldSerializeGuaranteeTime()
	{
		return __pbn__guaranteeTime.HasValue;
	}

	public void ResetGuaranteeTime()
	{
		__pbn__guaranteeTime = null;
	}

	public void SetGuaranteeDay(uint guaranteeDay)
	{
		if (!ProtoPoolBase.CheckDefault(guaranteeDay))
		{
			this.guaranteeDay = guaranteeDay;
		}
	}

	public bool ShouldSerializeGuaranteeDay()
	{
		return __pbn__guaranteeDay.HasValue;
	}

	public void ResetGuaranteeDay()
	{
		__pbn__guaranteeDay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSpecialType();
		ResetGuaranteeTime();
		ResetGuaranteeDay();
	}
}
