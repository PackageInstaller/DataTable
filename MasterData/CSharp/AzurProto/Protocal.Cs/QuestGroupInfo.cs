using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class QuestGroupInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__groupId;

	private bool? __pbn__isFinish;

	private uint? __pbn__step;

	[ProtoMember(1, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(3, Name = "is_finish")]
	public bool isFinish
	{
		get
		{
			return __pbn__isFinish == true;
		}
		set
		{
			__pbn__isFinish = value;
		}
	}

	[ProtoMember(4, Name = "step")]
	public uint step
	{
		get
		{
			return __pbn__step.GetValueOrDefault();
		}
		set
		{
			__pbn__step = value;
		}
	}

	[ProtoMember(5, Name = "quests")]
	public List<QuestInfo> quests { get; } = new List<QuestInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetIsFinish(bool isFinish)
	{
		if (!ProtoPoolBase.CheckDefault(isFinish))
		{
			this.isFinish = isFinish;
		}
	}

	public bool ShouldSerializeIsFinish()
	{
		return __pbn__isFinish.HasValue;
	}

	public void ResetIsFinish()
	{
		__pbn__isFinish = null;
	}

	public void SetStep(uint step)
	{
		if (!ProtoPoolBase.CheckDefault(step))
		{
			this.step = step;
		}
	}

	public bool ShouldSerializeStep()
	{
		return __pbn__step.HasValue;
	}

	public void ResetStep()
	{
		__pbn__step = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGroupId();
		ResetIsFinish();
		ResetStep();
		foreach (QuestInfo quest in quests)
		{
			if (quest != null)
			{
				ProtoFactory.Recycle(quest);
			}
		}
		quests.Clear();
	}
}
