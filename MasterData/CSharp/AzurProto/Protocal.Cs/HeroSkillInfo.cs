using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroSkillInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private uint? __pbn__skillLevel;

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

	[ProtoMember(2, Name = "skill_level")]
	public uint skillLevel
	{
		get
		{
			return __pbn__skillLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__skillLevel = value;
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

	public void SetSkillLevel(uint skillLevel)
	{
		if (!ProtoPoolBase.CheckDefault(skillLevel))
		{
			this.skillLevel = skillLevel;
		}
	}

	public bool ShouldSerializeSkillLevel()
	{
		return __pbn__skillLevel.HasValue;
	}

	public void ResetSkillLevel()
	{
		__pbn__skillLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetSkillLevel();
	}
}
