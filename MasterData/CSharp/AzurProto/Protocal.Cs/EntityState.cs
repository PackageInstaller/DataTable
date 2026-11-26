using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntityState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__entityId;

	private uint? __pbn__entityType;

	private uint? __pbn__hp;

	private uint? __pbn__mp;

	[ProtoMember(1, Name = "entity_id")]
	public ulong entityId
	{
		get
		{
			return __pbn__entityId.GetValueOrDefault();
		}
		set
		{
			__pbn__entityId = value;
		}
	}

	[ProtoMember(2, Name = "entity_type")]
	public uint entityType
	{
		get
		{
			return __pbn__entityType.GetValueOrDefault();
		}
		set
		{
			__pbn__entityType = value;
		}
	}

	[ProtoMember(3, Name = "position")]
	public Position position { get; set; }

	[ProtoMember(4, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(5, Name = "mp")]
	public uint mp
	{
		get
		{
			return __pbn__mp.GetValueOrDefault();
		}
		set
		{
			__pbn__mp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntityId(ulong entityId)
	{
		if (!ProtoPoolBase.CheckDefault(entityId))
		{
			this.entityId = entityId;
		}
	}

	public bool ShouldSerializeEntityId()
	{
		return __pbn__entityId.HasValue;
	}

	public void ResetEntityId()
	{
		__pbn__entityId = null;
	}

	public void SetEntityType(uint entityType)
	{
		if (!ProtoPoolBase.CheckDefault(entityType))
		{
			this.entityType = entityType;
		}
	}

	public bool ShouldSerializeEntityType()
	{
		return __pbn__entityType.HasValue;
	}

	public void ResetEntityType()
	{
		__pbn__entityType = null;
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetMp(uint mp)
	{
		if (!ProtoPoolBase.CheckDefault(mp))
		{
			this.mp = mp;
		}
	}

	public bool ShouldSerializeMp()
	{
		return __pbn__mp.HasValue;
	}

	public void ResetMp()
	{
		__pbn__mp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntityId();
		ResetEntityType();
		if (position != null)
		{
			ProtoFactory.Recycle(position);
			position = null;
		}
		ResetHp();
		ResetMp();
	}
}
