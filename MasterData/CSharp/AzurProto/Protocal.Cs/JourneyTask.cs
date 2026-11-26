using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class JourneyTask : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private bool? __pbn__taskIsUnlock;

	private uint? __pbn__taskRewardStatus;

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

	[ProtoMember(2, Name = "task_progress")]
	public List<ProgressVal> taskProgresses { get; } = new List<ProgressVal>();

	[ProtoMember(3, Name = "task_is_unlock")]
	public bool taskIsUnlock
	{
		get
		{
			return __pbn__taskIsUnlock == true;
		}
		set
		{
			__pbn__taskIsUnlock = value;
		}
	}

	[ProtoMember(4, Name = "task_reward_status")]
	public uint taskRewardStatus
	{
		get
		{
			return __pbn__taskRewardStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__taskRewardStatus = value;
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

	public void SetTaskIsUnlock(bool taskIsUnlock)
	{
		if (!ProtoPoolBase.CheckDefault(taskIsUnlock))
		{
			this.taskIsUnlock = taskIsUnlock;
		}
	}

	public bool ShouldSerializeTaskIsUnlock()
	{
		return __pbn__taskIsUnlock.HasValue;
	}

	public void ResetTaskIsUnlock()
	{
		__pbn__taskIsUnlock = null;
	}

	public void SetTaskRewardStatus(uint taskRewardStatus)
	{
		if (!ProtoPoolBase.CheckDefault(taskRewardStatus))
		{
			this.taskRewardStatus = taskRewardStatus;
		}
	}

	public bool ShouldSerializeTaskRewardStatus()
	{
		return __pbn__taskRewardStatus.HasValue;
	}

	public void ResetTaskRewardStatus()
	{
		__pbn__taskRewardStatus = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		foreach (ProgressVal taskProgress in taskProgresses)
		{
			if (taskProgress != null)
			{
				ProtoFactory.Recycle(taskProgress);
			}
		}
		taskProgresses.Clear();
		ResetTaskIsUnlock();
		ResetTaskRewardStatus();
	}
}
