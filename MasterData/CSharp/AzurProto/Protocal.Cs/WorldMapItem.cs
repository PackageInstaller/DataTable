using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__doneStep;

	private uint? __pbn__doneStepIndex;

	private uint? __pbn__curStep;

	private uint? __pbn__count;

	private uint? __pbn__status;

	private uint? __pbn__triggerTime;

	private uint? __pbn__nextResetTime;

	[ProtoMember(1, Name = "item_id")]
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

	[ProtoMember(2, Name = "done_step")]
	public uint doneStep
	{
		get
		{
			return __pbn__doneStep.GetValueOrDefault();
		}
		set
		{
			__pbn__doneStep = value;
		}
	}

	[ProtoMember(3, Name = "done_step_index")]
	public uint doneStepIndex
	{
		get
		{
			return __pbn__doneStepIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__doneStepIndex = value;
		}
	}

	[ProtoMember(4)]
	public uint curStep
	{
		get
		{
			return __pbn__curStep.GetValueOrDefault();
		}
		set
		{
			__pbn__curStep = value;
		}
	}

	[ProtoMember(5, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	[ProtoMember(6, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(7, Name = "trigger_time")]
	public uint triggerTime
	{
		get
		{
			return __pbn__triggerTime.GetValueOrDefault();
		}
		set
		{
			__pbn__triggerTime = value;
		}
	}

	[ProtoMember(8, Name = "next_reset_time")]
	public uint nextResetTime
	{
		get
		{
			return __pbn__nextResetTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextResetTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetDoneStep(uint doneStep)
	{
		if (!ProtoPoolBase.CheckDefault(doneStep))
		{
			this.doneStep = doneStep;
		}
	}

	public bool ShouldSerializeDoneStep()
	{
		return __pbn__doneStep.HasValue;
	}

	public void ResetDoneStep()
	{
		__pbn__doneStep = null;
	}

	public void SetDoneStepIndex(uint doneStepIndex)
	{
		if (!ProtoPoolBase.CheckDefault(doneStepIndex))
		{
			this.doneStepIndex = doneStepIndex;
		}
	}

	public bool ShouldSerializeDoneStepIndex()
	{
		return __pbn__doneStepIndex.HasValue;
	}

	public void ResetDoneStepIndex()
	{
		__pbn__doneStepIndex = null;
	}

	public void SetCurStep(uint curStep)
	{
		if (!ProtoPoolBase.CheckDefault(curStep))
		{
			this.curStep = curStep;
		}
	}

	public bool ShouldSerializeCurStep()
	{
		return __pbn__curStep.HasValue;
	}

	public void ResetCurStep()
	{
		__pbn__curStep = null;
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetTriggerTime(uint triggerTime)
	{
		if (!ProtoPoolBase.CheckDefault(triggerTime))
		{
			this.triggerTime = triggerTime;
		}
	}

	public bool ShouldSerializeTriggerTime()
	{
		return __pbn__triggerTime.HasValue;
	}

	public void ResetTriggerTime()
	{
		__pbn__triggerTime = null;
	}

	public void SetNextResetTime(uint nextResetTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextResetTime))
		{
			this.nextResetTime = nextResetTime;
		}
	}

	public bool ShouldSerializeNextResetTime()
	{
		return __pbn__nextResetTime.HasValue;
	}

	public void ResetNextResetTime()
	{
		__pbn__nextResetTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetDoneStep();
		ResetDoneStepIndex();
		ResetCurStep();
		ResetCount();
		ResetStatus();
		ResetTriggerTime();
		ResetNextResetTime();
	}
}
