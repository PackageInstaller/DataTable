using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopDamagRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private ulong? __pbn__npcId;

	private ulong? __pbn__uuid;

	private uint? __pbn__damage;

	private uint? __pbn__takeDamage;

	private uint? __pbn__heal;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(7, Name = "npc_id")]
	public ulong npcId
	{
		get
		{
			return __pbn__npcId.GetValueOrDefault();
		}
		set
		{
			__pbn__npcId = value;
		}
	}

	[ProtoMember(2, Name = "uuid")]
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

	[ProtoMember(4, Name = "damage")]
	public uint damage
	{
		get
		{
			return __pbn__damage.GetValueOrDefault();
		}
		set
		{
			__pbn__damage = value;
		}
	}

	[ProtoMember(5, Name = "take_damage")]
	public uint takeDamage
	{
		get
		{
			return __pbn__takeDamage.GetValueOrDefault();
		}
		set
		{
			__pbn__takeDamage = value;
		}
	}

	[ProtoMember(6, Name = "heal")]
	public uint heal
	{
		get
		{
			return __pbn__heal.GetValueOrDefault();
		}
		set
		{
			__pbn__heal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetNpcId(ulong npcId)
	{
		if (!ProtoPoolBase.CheckDefault(npcId))
		{
			this.npcId = npcId;
		}
	}

	public bool ShouldSerializeNpcId()
	{
		return __pbn__npcId.HasValue;
	}

	public void ResetNpcId()
	{
		__pbn__npcId = null;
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

	public void SetDamage(uint damage)
	{
		if (!ProtoPoolBase.CheckDefault(damage))
		{
			this.damage = damage;
		}
	}

	public bool ShouldSerializeDamage()
	{
		return __pbn__damage.HasValue;
	}

	public void ResetDamage()
	{
		__pbn__damage = null;
	}

	public void SetTakeDamage(uint takeDamage)
	{
		if (!ProtoPoolBase.CheckDefault(takeDamage))
		{
			this.takeDamage = takeDamage;
		}
	}

	public bool ShouldSerializeTakeDamage()
	{
		return __pbn__takeDamage.HasValue;
	}

	public void ResetTakeDamage()
	{
		__pbn__takeDamage = null;
	}

	public void SetHeal(uint heal)
	{
		if (!ProtoPoolBase.CheckDefault(heal))
		{
			this.heal = heal;
		}
	}

	public bool ShouldSerializeHeal()
	{
		return __pbn__heal.HasValue;
	}

	public void ResetHeal()
	{
		__pbn__heal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetNpcId();
		ResetUuid();
		ResetDamage();
		ResetTakeDamage();
		ResetHeal();
	}
}
