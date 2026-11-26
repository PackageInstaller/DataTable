using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonTime : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__timeZone;

	private long? __pbn__time;

	private uint? __pbn__timeUsec;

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

	[ProtoMember(2, Name = "time")]
	public long time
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

	[ProtoMember(3, Name = "time_usec")]
	public uint timeUsec
	{
		get
		{
			return __pbn__timeUsec.GetValueOrDefault();
		}
		set
		{
			__pbn__timeUsec = value;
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

	public void SetTime(long time)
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

	public void SetTimeUsec(uint timeUsec)
	{
		if (!ProtoPoolBase.CheckDefault(timeUsec))
		{
			this.timeUsec = timeUsec;
		}
	}

	public bool ShouldSerializeTimeUsec()
	{
		return __pbn__timeUsec.HasValue;
	}

	public void ResetTimeUsec()
	{
		__pbn__timeUsec = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTimeZone();
		ResetTime();
		ResetTimeUsec();
	}
}
