using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActivityGrowUpEventInfoRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__eventId;

	private uint? __pbn__curStep;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "event_id")]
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

	[ProtoMember(3, Name = "cur_step")]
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

	[ProtoMember(4, Name = "event_option_infos")]
	public List<GrowUpEventInfo> eventOptionInfos { get; } = new List<GrowUpEventInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetEventId();
		ResetCurStep();
		foreach (GrowUpEventInfo eventOptionInfo in eventOptionInfos)
		{
			if (eventOptionInfo != null)
			{
				ProtoFactory.Recycle(eventOptionInfo);
			}
		}
		eventOptionInfos.Clear();
	}
}
