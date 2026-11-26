using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillTimelinePosInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__skillId;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "skill_id")]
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

	[ProtoMember(3, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(4, Name = "rotation")]
	public Position rotation { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetSkillId();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		if (rotation != null)
		{
			ProtoFactory.Recycle(rotation);
			rotation = null;
		}
	}
}
