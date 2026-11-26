using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjGroupKey : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private uint? __pbn__battleGroupId;

	private uint? __pbn__taskId;

	private uint? __pbn__groupType;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(2, Name = "battle_group_id")]
	public uint battleGroupId
	{
		get
		{
			return __pbn__battleGroupId.GetValueOrDefault();
		}
		set
		{
			__pbn__battleGroupId = value;
		}
	}

	[ProtoMember(3, Name = "task_id")]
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

	[ProtoMember(4, Name = "group_type")]
	public uint groupType
	{
		get
		{
			return __pbn__groupType.GetValueOrDefault();
		}
		set
		{
			__pbn__groupType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetBattleGroupId(uint battleGroupId)
	{
		if (!ProtoPoolBase.CheckDefault(battleGroupId))
		{
			this.battleGroupId = battleGroupId;
		}
	}

	public bool ShouldSerializeBattleGroupId()
	{
		return __pbn__battleGroupId.HasValue;
	}

	public void ResetBattleGroupId()
	{
		__pbn__battleGroupId = null;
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

	public void SetGroupType(uint groupType)
	{
		if (!ProtoPoolBase.CheckDefault(groupType))
		{
			this.groupType = groupType;
		}
	}

	public bool ShouldSerializeGroupType()
	{
		return __pbn__groupType.HasValue;
	}

	public void ResetGroupType()
	{
		__pbn__groupType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetBattleGroupId();
		ResetTaskId();
		ResetGroupType();
	}
}
