using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventTaskFinishedData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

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

	[ProtoMember(2, Name = "finished_task_id")]
	public uint[] finishedTaskIds { get; set; }

	[ProtoMember(3, Name = "task_data")]
	public RepeatEventTaskData taskData { get; set; }

	[ProtoMember(4, Name = "done_task_id")]
	public uint[] doneTaskIds { get; set; }

	[ProtoMember(5, Name = "detail_data")]
	public List<RepeatEventDetailTaskData> detailDatas { get; } = new List<RepeatEventDetailTaskData>();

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		finishedTaskIds = null;
		if (taskData != null)
		{
			ProtoFactory.Recycle(taskData);
			taskData = null;
		}
		doneTaskIds = null;
		foreach (RepeatEventDetailTaskData detailData in detailDatas)
		{
			if (detailData != null)
			{
				ProtoFactory.Recycle(detailData);
			}
		}
		detailDatas.Clear();
	}
}
