using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildBatchHatchSlot : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slot;

	private uint? __pbn__eggGuid;

	private uint? __pbn__remainTime;

	private uint? __pbn__lastUpdateTime;

	private uint? __pbn__state;

	private uint? __pbn__timeRatioPercent;

	[ProtoMember(1, Name = "slot")]
	public uint slot
	{
		get
		{
			return __pbn__slot.GetValueOrDefault();
		}
		set
		{
			__pbn__slot = value;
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

	[ProtoMember(3, Name = "remain_time")]
	public uint remainTime
	{
		get
		{
			return __pbn__remainTime.GetValueOrDefault();
		}
		set
		{
			__pbn__remainTime = value;
		}
	}

	[ProtoMember(4, Name = "last_update_time")]
	public uint lastUpdateTime
	{
		get
		{
			return __pbn__lastUpdateTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastUpdateTime = value;
		}
	}

	[ProtoMember(5, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(6, Name = "time_ratio_percent")]
	public uint timeRatioPercent
	{
		get
		{
			return __pbn__timeRatioPercent.GetValueOrDefault();
		}
		set
		{
			__pbn__timeRatioPercent = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlot(uint slot)
	{
		if (!ProtoPoolBase.CheckDefault(slot))
		{
			this.slot = slot;
		}
	}

	public bool ShouldSerializeSlot()
	{
		return __pbn__slot.HasValue;
	}

	public void ResetSlot()
	{
		__pbn__slot = null;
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

	public void SetRemainTime(uint remainTime)
	{
		if (!ProtoPoolBase.CheckDefault(remainTime))
		{
			this.remainTime = remainTime;
		}
	}

	public bool ShouldSerializeRemainTime()
	{
		return __pbn__remainTime.HasValue;
	}

	public void ResetRemainTime()
	{
		__pbn__remainTime = null;
	}

	public void SetLastUpdateTime(uint lastUpdateTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastUpdateTime))
		{
			this.lastUpdateTime = lastUpdateTime;
		}
	}

	public bool ShouldSerializeLastUpdateTime()
	{
		return __pbn__lastUpdateTime.HasValue;
	}

	public void ResetLastUpdateTime()
	{
		__pbn__lastUpdateTime = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetTimeRatioPercent(uint timeRatioPercent)
	{
		if (!ProtoPoolBase.CheckDefault(timeRatioPercent))
		{
			this.timeRatioPercent = timeRatioPercent;
		}
	}

	public bool ShouldSerializeTimeRatioPercent()
	{
		return __pbn__timeRatioPercent.HasValue;
	}

	public void ResetTimeRatioPercent()
	{
		__pbn__timeRatioPercent = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlot();
		ResetEggGuid();
		ResetRemainTime();
		ResetLastUpdateTime();
		ResetState();
		ResetTimeRatioPercent();
	}
}
