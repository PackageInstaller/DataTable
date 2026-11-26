using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCatchPetPlayOver : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private uint? __pbn__dayWeather;

	[ProtoMember(1, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		ResetDayWeather();
	}
}
