using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerOnlineDataGetRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	private uint? __pbn__gsid;

	private uint? __pbn__isOnline;

	private uint? __pbn__zoneId;

	private uint? __pbn__banTime;

	[ProtoMember(1, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(2, Name = "gsid")]
	public uint gsid
	{
		get
		{
			return __pbn__gsid.GetValueOrDefault();
		}
		set
		{
			__pbn__gsid = value;
		}
	}

	[ProtoMember(3)]
	public uint isOnline
	{
		get
		{
			return __pbn__isOnline.GetValueOrDefault();
		}
		set
		{
			__pbn__isOnline = value;
		}
	}

	[ProtoMember(4)]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(5, Name = "ban_time")]
	public uint banTime
	{
		get
		{
			return __pbn__banTime.GetValueOrDefault();
		}
		set
		{
			__pbn__banTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetGsid(uint gsid)
	{
		if (!ProtoPoolBase.CheckDefault(gsid))
		{
			this.gsid = gsid;
		}
	}

	public bool ShouldSerializeGsid()
	{
		return __pbn__gsid.HasValue;
	}

	public void ResetGsid()
	{
		__pbn__gsid = null;
	}

	public void SetIsOnline(uint isOnline)
	{
		if (!ProtoPoolBase.CheckDefault(isOnline))
		{
			this.isOnline = isOnline;
		}
	}

	public bool ShouldSerializeIsOnline()
	{
		return __pbn__isOnline.HasValue;
	}

	public void ResetIsOnline()
	{
		__pbn__isOnline = null;
	}

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
	}

	public void SetBanTime(uint banTime)
	{
		if (!ProtoPoolBase.CheckDefault(banTime))
		{
			this.banTime = banTime;
		}
	}

	public bool ShouldSerializeBanTime()
	{
		return __pbn__banTime.HasValue;
	}

	public void ResetBanTime()
	{
		__pbn__banTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		ResetGsid();
		ResetIsOnline();
		ResetZoneId();
		ResetBanTime();
	}
}
