using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetCatchPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dayWeather;

	private uint? __pbn__reason;

	private uint? __pbn__petLenId;

	[ProtoMember(1, Name = "tar_id")]
	public ulong[] tarIds { get; set; }

	[ProtoMember(2, Name = "day_weather")]
	public uint dayWeather
	{
		get
		{
			return __pbn__dayWeather.GetValueOrDefault();
		}
		set
		{
			__pbn__dayWeather = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(4, Name = "pet_len_id")]
	public uint petLenId
	{
		get
		{
			return __pbn__petLenId.GetValueOrDefault();
		}
		set
		{
			__pbn__petLenId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDayWeather(uint dayWeather)
	{
		if (!ProtoPoolBase.CheckDefault(dayWeather))
		{
			this.dayWeather = dayWeather;
		}
	}

	public bool ShouldSerializeDayWeather()
	{
		return __pbn__dayWeather.HasValue;
	}

	public void ResetDayWeather()
	{
		__pbn__dayWeather = null;
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetPetLenId(uint petLenId)
	{
		if (!ProtoPoolBase.CheckDefault(petLenId))
		{
			this.petLenId = petLenId;
		}
	}

	public bool ShouldSerializePetLenId()
	{
		return __pbn__petLenId.HasValue;
	}

	public void ResetPetLenId()
	{
		__pbn__petLenId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		tarIds = null;
		ResetDayWeather();
		ResetReason();
		ResetPetLenId();
	}
}
