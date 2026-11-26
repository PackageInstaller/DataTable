using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTaskSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__traceId;

	private uint? __pbn__nextMainId;

	[ProtoMember(1, Name = "tasks")]
	public List<Task> tasks { get; } = new List<Task>();

	[ProtoMember(2, Name = "del_tasks")]
	public uint[] delTasks { get; set; }

	[ProtoMember(3, Name = "task_records")]
	public List<TaskRecord> taskRecords { get; } = new List<TaskRecord>();

	[ProtoMember(4, Name = "trace_id")]
	public uint traceId
	{
		get
		{
			return __pbn__traceId.GetValueOrDefault();
		}
		set
		{
			__pbn__traceId = value;
		}
	}

	[ProtoMember(5, Name = "task_items")]
	public List<TaskItem> taskItems { get; } = new List<TaskItem>();

	[ProtoMember(6, Name = "del_task_items")]
	public uint[] delTaskItems { get; set; }

	[ProtoMember(7, Name = "del_task_records")]
	public uint[] delTaskRecords { get; set; }

	[ProtoMember(8, Name = "trace_list")]
	public uint[] traceLists { get; set; }

	[ProtoMember(9, Name = "del_trace_list")]
	public uint[] delTraceLists { get; set; }

	[ProtoMember(10, Name = "next_main_id")]
	public uint nextMainId
	{
		get
		{
			return __pbn__nextMainId.GetValueOrDefault();
		}
		set
		{
			__pbn__nextMainId = value;
		}
	}

	[ProtoMember(11, Name = "journey_rewards")]
	public uint[] journeyRewards { get; set; }

	[ProtoMember(12, Name = "new_task_ids")]
	public uint[] newTaskIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTraceId(uint traceId)
	{
		if (!ProtoPoolBase.CheckDefault(traceId))
		{
			this.traceId = traceId;
		}
	}

	public bool ShouldSerializeTraceId()
	{
		return __pbn__traceId.HasValue;
	}

	public void ResetTraceId()
	{
		__pbn__traceId = null;
	}

	public void SetNextMainId(uint nextMainId)
	{
		if (!ProtoPoolBase.CheckDefault(nextMainId))
		{
			this.nextMainId = nextMainId;
		}
	}

	public bool ShouldSerializeNextMainId()
	{
		return __pbn__nextMainId.HasValue;
	}

	public void ResetNextMainId()
	{
		__pbn__nextMainId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Task task in tasks)
		{
			if (task != null)
			{
				ProtoFactory.Recycle(task);
			}
		}
		tasks.Clear();
		delTasks = null;
		foreach (TaskRecord taskRecord in taskRecords)
		{
			if (taskRecord != null)
			{
				ProtoFactory.Recycle(taskRecord);
			}
		}
		taskRecords.Clear();
		ResetTraceId();
		foreach (TaskItem taskItem in taskItems)
		{
			if (taskItem != null)
			{
				ProtoFactory.Recycle(taskItem);
			}
		}
		taskItems.Clear();
		delTaskItems = null;
		delTaskRecords = null;
		traceLists = null;
		delTraceLists = null;
		ResetNextMainId();
		journeyRewards = null;
		newTaskIds = null;
	}
}
