using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerActiveTaskInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private uint? __pbn__taskValue;

	private uint? __pbn__taskStatus;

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

	[ProtoMember(2, Name = "task_value")]
	public uint taskValue
	{
		get
		{
			return __pbn__taskValue.GetValueOrDefault();
		}
		set
		{
			__pbn__taskValue = value;
		}
	}

	[ProtoMember(3, Name = "task_status")]
	public uint taskStatus
	{
		get
		{
			return __pbn__taskStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__taskStatus = value;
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

	public void SetTaskValue(uint taskValue)
	{
		if (!ProtoPoolBase.CheckDefault(taskValue))
		{
			this.taskValue = taskValue;
		}
	}

	public bool ShouldSerializeTaskValue()
	{
		return __pbn__taskValue.HasValue;
	}

	public void ResetTaskValue()
	{
		__pbn__taskValue = null;
	}

	public void SetTaskStatus(uint taskStatus)
	{
		if (!ProtoPoolBase.CheckDefault(taskStatus))
		{
			this.taskStatus = taskStatus;
		}
	}

	public bool ShouldSerializeTaskStatus()
	{
		return __pbn__taskStatus.HasValue;
	}

	public void ResetTaskStatus()
	{
		__pbn__taskStatus = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetTaskValue();
		ResetTaskStatus();
	}
}
