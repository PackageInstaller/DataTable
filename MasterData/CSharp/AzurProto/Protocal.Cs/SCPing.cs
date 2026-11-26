using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPing : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__timeZone;

	private uint? __pbn__time;

	private uint? __pbn__timeMsec;

	private ulong? __pbn__clientTs;

	[ProtoMember(1, Name = "time_zone")]
	public int timeZone
	{
		get
		{
			return __pbn__timeZone.GetValueOrDefault();
		}
		set
		{
			__pbn__timeZone = value;
		}
	}

	[ProtoMember(2, Name = "time", DataFormat = DataFormat.FixedSize)]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(3, Name = "time_msec", DataFormat = DataFormat.FixedSize)]
	public uint timeMsec
	{
		get
		{
			return __pbn__timeMsec.GetValueOrDefault();
		}
		set
		{
			__pbn__timeMsec = value;
		}
	}

	[ProtoMember(4, Name = "client_ts")]
	public ulong clientTs
	{
		get
		{
			return __pbn__clientTs.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTs = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTimeZone(int timeZone)
	{
		if (!ProtoPoolBase.CheckDefault(timeZone))
		{
			this.timeZone = timeZone;
		}
	}

	public bool ShouldSerializeTimeZone()
	{
		return __pbn__timeZone.HasValue;
	}

	public void ResetTimeZone()
	{
		__pbn__timeZone = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetTimeMsec(uint timeMsec)
	{
		if (!ProtoPoolBase.CheckDefault(timeMsec))
		{
			this.timeMsec = timeMsec;
		}
	}

	public bool ShouldSerializeTimeMsec()
	{
		return __pbn__timeMsec.HasValue;
	}

	public void ResetTimeMsec()
	{
		__pbn__timeMsec = null;
	}

	public void SetClientTs(ulong clientTs)
	{
		if (!ProtoPoolBase.CheckDefault(clientTs))
		{
			this.clientTs = clientTs;
		}
	}

	public bool ShouldSerializeClientTs()
	{
		return __pbn__clientTs.HasValue;
	}

	public void ResetClientTs()
	{
		__pbn__clientTs = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTimeZone();
		ResetTime();
		ResetTimeMsec();
		ResetClientTs();
	}
}
