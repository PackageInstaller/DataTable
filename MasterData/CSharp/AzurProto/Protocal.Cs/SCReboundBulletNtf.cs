using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCReboundBulletNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetId;

	private ulong? __pbn__castId;

	private uint? __pbn__skillId;

	private uint? __pbn__result;

	private ulong? __pbn__opTime;

	[ProtoMember(1, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	[ProtoMember(2, Name = "cast_id")]
	public ulong castId
	{
		get
		{
			return __pbn__castId.GetValueOrDefault();
		}
		set
		{
			__pbn__castId = value;
		}
	}

	[ProtoMember(3, Name = "skill_id")]
	public uint skillId
	{
		get
		{
			return __pbn__skillId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillId = value;
		}
	}

	[ProtoMember(4, Name = "result")]
	public uint result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(5, Name = "op_time")]
	public ulong opTime
	{
		get
		{
			return __pbn__opTime.GetValueOrDefault();
		}
		set
		{
			__pbn__opTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public void SetCastId(ulong castId)
	{
		if (!ProtoPoolBase.CheckDefault(castId))
		{
			this.castId = castId;
		}
	}

	public bool ShouldSerializeCastId()
	{
		return __pbn__castId.HasValue;
	}

	public void ResetCastId()
	{
		__pbn__castId = null;
	}

	public void SetSkillId(uint skillId)
	{
		if (!ProtoPoolBase.CheckDefault(skillId))
		{
			this.skillId = skillId;
		}
	}

	public bool ShouldSerializeSkillId()
	{
		return __pbn__skillId.HasValue;
	}

	public void ResetSkillId()
	{
		__pbn__skillId = null;
	}

	public void SetResult(uint result)
	{
		if (!ProtoPoolBase.CheckDefault(result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public void SetOpTime(ulong opTime)
	{
		if (!ProtoPoolBase.CheckDefault(opTime))
		{
			this.opTime = opTime;
		}
	}

	public bool ShouldSerializeOpTime()
	{
		return __pbn__opTime.HasValue;
	}

	public void ResetOpTime()
	{
		__pbn__opTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		ResetCastId();
		ResetSkillId();
		ResetResult();
		ResetOpTime();
	}
}
