using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldEventStepInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cfgId;

	private uint? __pbn__step;

	private uint? __pbn__nextTriggerTime;

	private uint? __pbn__beginTime;

	[ProtoMember(1, Name = "cfg_id")]
	public uint cfgId
	{
		get
		{
			return __pbn__cfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__cfgId = value;
		}
	}

	[ProtoMember(2, Name = "step")]
	public uint step
	{
		get
		{
			return __pbn__step.GetValueOrDefault();
		}
		set
		{
			__pbn__step = value;
		}
	}

	[ProtoMember(3, Name = "next_trigger_time")]
	public uint nextTriggerTime
	{
		get
		{
			return __pbn__nextTriggerTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextTriggerTime = value;
		}
	}

	[ProtoMember(4, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCfgId(uint cfgId)
	{
		if (!ProtoPoolBase.CheckDefault(cfgId))
		{
			this.cfgId = cfgId;
		}
	}

	public bool ShouldSerializeCfgId()
	{
		return __pbn__cfgId.HasValue;
	}

	public void ResetCfgId()
	{
		__pbn__cfgId = null;
	}

	public void SetStep(uint step)
	{
		if (!ProtoPoolBase.CheckDefault(step))
		{
			this.step = step;
		}
	}

	public bool ShouldSerializeStep()
	{
		return __pbn__step.HasValue;
	}

	public void ResetStep()
	{
		__pbn__step = null;
	}

	public void SetNextTriggerTime(uint nextTriggerTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextTriggerTime))
		{
			this.nextTriggerTime = nextTriggerTime;
		}
	}

	public bool ShouldSerializeNextTriggerTime()
	{
		return __pbn__nextTriggerTime.HasValue;
	}

	public void ResetNextTriggerTime()
	{
		__pbn__nextTriggerTime = null;
	}

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCfgId();
		ResetStep();
		ResetNextTriggerTime();
		ResetBeginTime();
	}
}
