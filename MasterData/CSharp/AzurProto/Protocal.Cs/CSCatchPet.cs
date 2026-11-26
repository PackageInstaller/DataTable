using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCatchPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private uint? __pbn__itemId;

	private uint? __pbn__dayWeather;

	private uint? __pbn__catchKey;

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

	[ProtoMember(2, Name = "item_id")]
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

	[ProtoMember(3, Name = "day_weather")]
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

	[ProtoMember(4, Name = "position")]
	public EntityPosition position { get; set; }

	[ProtoMember(5, Name = "catch_key")]
	public uint catchKey
	{
		get
		{
			return __pbn__catchKey.GetValueOrDefault();
		}
		set
		{
			__pbn__catchKey = value;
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

	public void SetCatchKey(uint catchKey)
	{
		if (!ProtoPoolBase.CheckDefault(catchKey))
		{
			this.catchKey = catchKey;
		}
	}

	public bool ShouldSerializeCatchKey()
	{
		return __pbn__catchKey.HasValue;
	}

	public void ResetCatchKey()
	{
		__pbn__catchKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		ResetItemId();
		ResetDayWeather();
		if (position != null)
		{
			ProtoFactory.Recycle(position);
			position = null;
		}
		ResetCatchKey();
	}
}
