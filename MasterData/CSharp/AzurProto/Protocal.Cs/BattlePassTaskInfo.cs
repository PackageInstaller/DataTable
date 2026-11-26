using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattlePassTaskInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum TaskState
	{
		[ProtoEnum(Name = "BEGIN")]
		Begin,
		[ProtoEnum(Name = "FINISH")]
		Finish,
		[ProtoEnum(Name = "REWARD")]
		Reward,
		[ProtoEnum(Name = "EXPIRED")]
		Expired,
		[ProtoEnum(Name = "INVALID")]
		Invalid
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private uint? __pbn__currCount;

	private TaskState? __pbn__state;

	private ulong? __pbn__endTime;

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

	[ProtoMember(2, Name = "curr_count")]
	public uint currCount
	{
		get
		{
			return __pbn__currCount.GetValueOrDefault();
		}
		set
		{
			__pbn__currCount = value;
		}
	}

	[ProtoMember(3, Name = "state")]
	[DefaultValue(TaskState.Begin)]
	public TaskState state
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

	[ProtoMember(4, Name = "end_time")]
	public ulong endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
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

	public void SetCurrCount(uint currCount)
	{
		if (!ProtoPoolBase.CheckDefault(currCount))
		{
			this.currCount = currCount;
		}
	}

	public bool ShouldSerializeCurrCount()
	{
		return __pbn__currCount.HasValue;
	}

	public void ResetCurrCount()
	{
		__pbn__currCount = null;
	}

	public void SetState(TaskState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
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

	public void SetEndTime(ulong endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetCurrCount();
		ResetState();
		ResetEndTime();
	}
}
