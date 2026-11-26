using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelDamagRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private ulong? __pbn__ownerId;

	private uint? __pbn__damage;

	private uint? __pbn__takeDamage;

	private uint? __pbn__heal;

	private uint? __pbn__kill;

	private uint? __pbn__destroyTower;

	private uint? __pbn__destroyClam;

	private uint? __pbn__confId;

	private uint? __pbn__camp;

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

	[ProtoMember(2, Name = "owner_id")]
	public ulong ownerId
	{
		get
		{
			return __pbn__ownerId.GetValueOrDefault();
		}
		set
		{
			__pbn__ownerId = value;
		}
	}

	[ProtoMember(3, Name = "damage")]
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

	[ProtoMember(4, Name = "take_damage")]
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

	[ProtoMember(5, Name = "heal")]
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

	[ProtoMember(6, Name = "kill")]
	public uint kill
	{
		get
		{
			return __pbn__kill.GetValueOrDefault();
		}
		set
		{
			__pbn__kill = value;
		}
	}

	[ProtoMember(7, Name = "destroy_tower")]
	public uint destroyTower
	{
		get
		{
			return __pbn__destroyTower.GetValueOrDefault();
		}
		set
		{
			__pbn__destroyTower = value;
		}
	}

	[ProtoMember(8, Name = "destroy_clam")]
	public uint destroyClam
	{
		get
		{
			return __pbn__destroyClam.GetValueOrDefault();
		}
		set
		{
			__pbn__destroyClam = value;
		}
	}

	[ProtoMember(9, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(10, Name = "camp")]
	public uint camp
	{
		get
		{
			return __pbn__camp.GetValueOrDefault();
		}
		set
		{
			__pbn__camp = value;
		}
	}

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

	public void SetOwnerId(ulong ownerId)
	{
		if (!ProtoPoolBase.CheckDefault(ownerId))
		{
			this.ownerId = ownerId;
		}
	}

	public bool ShouldSerializeOwnerId()
	{
		return __pbn__ownerId.HasValue;
	}

	public void ResetOwnerId()
	{
		__pbn__ownerId = null;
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

	public void SetKill(uint kill)
	{
		if (!ProtoPoolBase.CheckDefault(kill))
		{
			this.kill = kill;
		}
	}

	public bool ShouldSerializeKill()
	{
		return __pbn__kill.HasValue;
	}

	public void ResetKill()
	{
		__pbn__kill = null;
	}

	public void SetDestroyTower(uint destroyTower)
	{
		if (!ProtoPoolBase.CheckDefault(destroyTower))
		{
			this.destroyTower = destroyTower;
		}
	}

	public bool ShouldSerializeDestroyTower()
	{
		return __pbn__destroyTower.HasValue;
	}

	public void ResetDestroyTower()
	{
		__pbn__destroyTower = null;
	}

	public void SetDestroyClam(uint destroyClam)
	{
		if (!ProtoPoolBase.CheckDefault(destroyClam))
		{
			this.destroyClam = destroyClam;
		}
	}

	public bool ShouldSerializeDestroyClam()
	{
		return __pbn__destroyClam.HasValue;
	}

	public void ResetDestroyClam()
	{
		__pbn__destroyClam = null;
	}

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public void SetCamp(uint camp)
	{
		if (!ProtoPoolBase.CheckDefault(camp))
		{
			this.camp = camp;
		}
	}

	public bool ShouldSerializeCamp()
	{
		return __pbn__camp.HasValue;
	}

	public void ResetCamp()
	{
		__pbn__camp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetOwnerId();
		ResetDamage();
		ResetTakeDamage();
		ResetHeal();
		ResetKill();
		ResetDestroyTower();
		ResetDestroyClam();
		ResetConfId();
		ResetCamp();
	}
}
