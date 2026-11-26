using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Task : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private bool? __pbn__clientTrace;

	private uint? __pbn__startTime;

	private uint? __pbn__finalTime;

	[ProtoMember(1, Name = "task_id")]
	public uint taskId
	{
		get
		{
			return __pbn__taskId.GetValueOrDefault();
		}
		set
		{
			__pbn__taskId = value;
		}
	}

	[ProtoMember(2, Name = "nodes")]
	public List<TaskNode> nodes { get; } = new List<TaskNode>();

	[ProtoMember(3, Name = "finish_nodes")]
	public uint[] finishNodes { get; set; }

	[ProtoMember(5, Name = "client_trace")]
	public bool clientTrace
	{
		get
		{
			return __pbn__clientTrace == true;
		}
		set
		{
			__pbn__clientTrace = value;
		}
	}

	[ProtoMember(6, Name = "reward_nodes")]
	public uint[] rewardNodes { get; set; }

	[ProtoMember(7, Name = "objs")]
	public List<WorldObj> objs { get; } = new List<WorldObj>();

	[ProtoMember(8, Name = "start_time")]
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

	[ProtoMember(9, Name = "extern_params")]
	public uint[] externParams { get; set; }

	[ProtoMember(10, Name = "final_time")]
	public uint finalTime
	{
		get
		{
			return __pbn__finalTime.GetValueOrDefault();
		}
		set
		{
			__pbn__finalTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTaskId(uint taskId)
	{
		if (!ProtoPoolBase.CheckDefault(taskId))
		{
			this.taskId = taskId;
		}
	}

	public bool ShouldSerializeTaskId()
	{
		return __pbn__taskId.HasValue;
	}

	public void ResetTaskId()
	{
		__pbn__taskId = null;
	}

	public void SetClientTrace(bool clientTrace)
	{
		if (!ProtoPoolBase.CheckDefault(clientTrace))
		{
			this.clientTrace = clientTrace;
		}
	}

	public bool ShouldSerializeClientTrace()
	{
		return __pbn__clientTrace.HasValue;
	}

	public void ResetClientTrace()
	{
		__pbn__clientTrace = null;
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

	public void SetFinalTime(uint finalTime)
	{
		if (!ProtoPoolBase.CheckDefault(finalTime))
		{
			this.finalTime = finalTime;
		}
	}

	public bool ShouldSerializeFinalTime()
	{
		return __pbn__finalTime.HasValue;
	}

	public void ResetFinalTime()
	{
		__pbn__finalTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		foreach (TaskNode node in nodes)
		{
			if (node != null)
			{
				ProtoFactory.Recycle(node);
			}
		}
		nodes.Clear();
		finishNodes = null;
		ResetClientTrace();
		rewardNodes = null;
		foreach (WorldObj obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		ResetStartTime();
		externParams = null;
		ResetFinalTime();
	}
}
