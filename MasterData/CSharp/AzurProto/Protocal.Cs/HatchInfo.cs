using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HatchInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eggGuid;

	private uint? __pbn__startTime;

	private uint? __pbn__finishTime;

	private uint? __pbn__state;

	private uint? __pbn__slot;

	[ProtoMember(1, Name = "egg_guid")]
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

	[ProtoMember(2, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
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

	[ProtoMember(4, Name = "state")]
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

	[ProtoMember(5, Name = "slot")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEggGuid();
		ResetStartTime();
		ResetFinishTime();
		ResetState();
		ResetSlot();
	}
}
