using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RuneSkillLevelChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private uint? __pbn__addLevel;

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

	[ProtoMember(2, Name = "add_level")]
	public uint addLevel
	{
		get
		{
			return __pbn__addLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__addLevel = value;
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

	public void SetAddLevel(uint addLevel)
	{
		if (!ProtoPoolBase.CheckDefault(addLevel))
		{
			this.addLevel = addLevel;
		}
	}

	public bool ShouldSerializeAddLevel()
	{
		return __pbn__addLevel.HasValue;
	}

	public void ResetAddLevel()
	{
		__pbn__addLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetAddLevel();
	}
}
