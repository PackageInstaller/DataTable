using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDayWeatherSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__weather;

	[ProtoMember(1, Name = "weather")]
	public uint weather
	{
		get
		{
			return __pbn__weather.GetValueOrDefault();
		}
		set
		{
			__pbn__weather = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetWeather(uint weather)
	{
		if (!ProtoPoolBase.CheckDefault(weather))
		{
			this.weather = weather;
		}
	}

	public bool ShouldSerializeWeather()
	{
		return __pbn__weather.HasValue;
	}

	public void ResetWeather()
	{
		__pbn__weather = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetWeather();
	}
}
