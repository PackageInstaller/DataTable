using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelPlayerSkillCastRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private ulong? __pbn__ts;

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

	[ProtoMember(2, Name = "ts")]
	public ulong ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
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

	public void SetTs(ulong ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetTs();
	}
}
