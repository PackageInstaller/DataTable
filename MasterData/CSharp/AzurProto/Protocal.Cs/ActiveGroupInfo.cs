using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActiveGroupInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activeValue;

	private uint? __pbn__taskType;

	[ProtoMember(1, Name = "task_infos")]
	public List<PlayerActiveTaskInfo> taskInfos { get; } = new List<PlayerActiveTaskInfo>();

	[ProtoMember(2, Name = "reward_ids")]
	public uint[] rewardIds { get; set; }

	[ProtoMember(3, Name = "active_value")]
	public uint activeValue
	{
		get
		{
			return __pbn__activeValue.GetValueOrDefault();
		}
		set
		{
			__pbn__activeValue = value;
		}
	}

	[ProtoMember(4, Name = "task_type")]
	public uint taskType
	{
		get
		{
			return __pbn__taskType.GetValueOrDefault();
		}
		set
		{
			__pbn__taskType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActiveValue(uint activeValue)
	{
		if (!ProtoPoolBase.CheckDefault(activeValue))
		{
			this.activeValue = activeValue;
		}
	}

	public bool ShouldSerializeActiveValue()
	{
		return __pbn__activeValue.HasValue;
	}

	public void ResetActiveValue()
	{
		__pbn__activeValue = null;
	}

	public void SetTaskType(uint taskType)
	{
		if (!ProtoPoolBase.CheckDefault(taskType))
		{
			this.taskType = taskType;
		}
	}

	public bool ShouldSerializeTaskType()
	{
		return __pbn__taskType.HasValue;
	}

	public void ResetTaskType()
	{
		__pbn__taskType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerActiveTaskInfo taskInfo in taskInfos)
		{
			if (taskInfo != null)
			{
				ProtoFactory.Recycle(taskInfo);
			}
		}
		taskInfos.Clear();
		rewardIds = null;
		ResetActiveValue();
		ResetTaskType();
	}
}
