using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PGSkillInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private uint? __pbn__skillLv;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetSkillLv();
	}
}
