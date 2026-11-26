using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEventData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__curStep;

	private bool? __pbn__finish;

	private uint? __pbn__duration;

	[ProtoMember(1, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	[ProtoMember(2, Name = "cur_step")]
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

	[ProtoMember(3, Name = "finish")]
	public bool finish
	{
		get
		{
			return __pbn__finish == true;
		}
		set
		{
			__pbn__finish = value;
		}
	}

	[ProtoMember(4, Name = "event_option_ids")]
	public uint[] eventOptionIds { get; set; }

	[ProtoMember(5, Name = "duration")]
	public uint duration
	{
		get
		{
			return __pbn__duration.GetValueOrDefault();
		}
		set
		{
			__pbn__duration = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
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

	public void SetFinish(bool finish)
	{
		if (!ProtoPoolBase.CheckDefault(finish))
		{
			this.finish = finish;
		}
	}

	public bool ShouldSerializeFinish()
	{
		return __pbn__finish.HasValue;
	}

	public void ResetFinish()
	{
		__pbn__finish = null;
	}

	public void SetDuration(uint duration)
	{
		if (!ProtoPoolBase.CheckDefault(duration))
		{
			this.duration = duration;
		}
	}

	public bool ShouldSerializeDuration()
	{
		return __pbn__duration.HasValue;
	}

	public void ResetDuration()
	{
		__pbn__duration = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetCurStep();
		ResetFinish();
		eventOptionIds = null;
		ResetDuration();
	}
}
