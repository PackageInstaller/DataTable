using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class IncubationPoolInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__eggGuid;

	private uint? __pbn__finishTime;

	private uint? __pbn__useNum;

	private uint? __pbn__lastUseTime;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "egg_guid")]
	public uint eggGuid
	{
		get
		{
			return __pbn__eggGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__eggGuid = value;
		}
	}

	[ProtoMember(3, Name = "finish_time")]
	public uint finishTime
	{
		get
		{
			return __pbn__finishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__finishTime = value;
		}
	}

	[ProtoMember(4, Name = "use_num")]
	public uint useNum
	{
		get
		{
			return __pbn__useNum.GetValueOrDefault();
		}
		set
		{
			__pbn__useNum = value;
		}
	}

	[ProtoMember(5, Name = "last_use_time")]
	public uint lastUseTime
	{
		get
		{
			return __pbn__lastUseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastUseTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetEggGuid(uint eggGuid)
	{
		if (!ProtoPoolBase.CheckDefault(eggGuid))
		{
			this.eggGuid = eggGuid;
		}
	}

	public bool ShouldSerializeEggGuid()
	{
		return __pbn__eggGuid.HasValue;
	}

	public void ResetEggGuid()
	{
		__pbn__eggGuid = null;
	}

	public void SetFinishTime(uint finishTime)
	{
		if (!ProtoPoolBase.CheckDefault(finishTime))
		{
			this.finishTime = finishTime;
		}
	}

	public bool ShouldSerializeFinishTime()
	{
		return __pbn__finishTime.HasValue;
	}

	public void ResetFinishTime()
	{
		__pbn__finishTime = null;
	}

	public void SetUseNum(uint useNum)
	{
		if (!ProtoPoolBase.CheckDefault(useNum))
		{
			this.useNum = useNum;
		}
	}

	public bool ShouldSerializeUseNum()
	{
		return __pbn__useNum.HasValue;
	}

	public void ResetUseNum()
	{
		__pbn__useNum = null;
	}

	public void SetLastUseTime(uint lastUseTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastUseTime))
		{
			this.lastUseTime = lastUseTime;
		}
	}

	public bool ShouldSerializeLastUseTime()
	{
		return __pbn__lastUseTime.HasValue;
	}

	public void ResetLastUseTime()
	{
		__pbn__lastUseTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetEggGuid();
		ResetFinishTime();
		ResetUseNum();
		ResetLastUseTime();
	}
}
