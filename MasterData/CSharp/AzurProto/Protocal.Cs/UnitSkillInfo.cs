using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class UnitSkillInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private uint? __pbn__skillLv;

	private uint? __pbn__skillSlot;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "skill_id")]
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

	[ProtoMember(2, Name = "skill_lv")]
	public uint skillLv
	{
		get
		{
			return __pbn__skillLv.GetValueOrDefault();
		}
		set
		{
			__pbn__skillLv = value;
		}
	}

	[ProtoMember(3, Name = "skill_slot")]
	public uint skillSlot
	{
		get
		{
			return __pbn__skillSlot.GetValueOrDefault();
		}
		set
		{
			__pbn__skillSlot = value;
		}
	}

	[ProtoMember(4, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSkillLv(uint skillLv)
	{
		if (!ProtoPoolBase.CheckDefault(skillLv))
		{
			this.skillLv = skillLv;
		}
	}

	public bool ShouldSerializeSkillLv()
	{
		return __pbn__skillLv.HasValue;
	}

	public void ResetSkillLv()
	{
		__pbn__skillLv = null;
	}

	public void SetSkillSlot(uint skillSlot)
	{
		if (!ProtoPoolBase.CheckDefault(skillSlot))
		{
			this.skillSlot = skillSlot;
		}
	}

	public bool ShouldSerializeSkillSlot()
	{
		return __pbn__skillSlot.HasValue;
	}

	public void ResetSkillSlot()
	{
		__pbn__skillSlot = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetSkillLv();
		ResetSkillSlot();
		ResetType();
	}
}
