using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntityDetailedStatsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__configId;

	private uint? __pbn__level;

	private ulong? __pbn__dmg;

	private ulong? __pbn__heal;

	private ulong? __pbn__takeDmg;

	private ulong? __pbn__bossDmg;

	private ulong? __pbn__bossHeal;

	private ulong? __pbn__bossTakeDmg;

	private byte[] __pbn__petName;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	[ProtoMember(3, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(4, Name = "dmg")]
	public ulong dmg
	{
		get
		{
			return __pbn__dmg.GetValueOrDefault();
		}
		set
		{
			__pbn__dmg = value;
		}
	}

	[ProtoMember(5, Name = "heal")]
	public ulong heal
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

	[ProtoMember(6, Name = "take_dmg")]
	public ulong takeDmg
	{
		get
		{
			return __pbn__takeDmg.GetValueOrDefault();
		}
		set
		{
			__pbn__takeDmg = value;
		}
	}

	[ProtoMember(7, Name = "boss_dmg")]
	public ulong bossDmg
	{
		get
		{
			return __pbn__bossDmg.GetValueOrDefault();
		}
		set
		{
			__pbn__bossDmg = value;
		}
	}

	[ProtoMember(8, Name = "boss_heal")]
	public ulong bossHeal
	{
		get
		{
			return __pbn__bossHeal.GetValueOrDefault();
		}
		set
		{
			__pbn__bossHeal = value;
		}
	}

	[ProtoMember(9, Name = "boss_take_dmg")]
	public ulong bossTakeDmg
	{
		get
		{
			return __pbn__bossTakeDmg.GetValueOrDefault();
		}
		set
		{
			__pbn__bossTakeDmg = value;
		}
	}

	[ProtoMember(10, Name = "pet_name")]
	public byte[] petName
	{
		get
		{
			return __pbn__petName;
		}
		set
		{
			__pbn__petName = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetDmg(ulong dmg)
	{
		if (!ProtoPoolBase.CheckDefault(dmg))
		{
			this.dmg = dmg;
		}
	}

	public bool ShouldSerializeDmg()
	{
		return __pbn__dmg.HasValue;
	}

	public void ResetDmg()
	{
		__pbn__dmg = null;
	}

	public void SetHeal(ulong heal)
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

	public void SetTakeDmg(ulong takeDmg)
	{
		if (!ProtoPoolBase.CheckDefault(takeDmg))
		{
			this.takeDmg = takeDmg;
		}
	}

	public bool ShouldSerializeTakeDmg()
	{
		return __pbn__takeDmg.HasValue;
	}

	public void ResetTakeDmg()
	{
		__pbn__takeDmg = null;
	}

	public void SetBossDmg(ulong bossDmg)
	{
		if (!ProtoPoolBase.CheckDefault(bossDmg))
		{
			this.bossDmg = bossDmg;
		}
	}

	public bool ShouldSerializeBossDmg()
	{
		return __pbn__bossDmg.HasValue;
	}

	public void ResetBossDmg()
	{
		__pbn__bossDmg = null;
	}

	public void SetBossHeal(ulong bossHeal)
	{
		if (!ProtoPoolBase.CheckDefault(bossHeal))
		{
			this.bossHeal = bossHeal;
		}
	}

	public bool ShouldSerializeBossHeal()
	{
		return __pbn__bossHeal.HasValue;
	}

	public void ResetBossHeal()
	{
		__pbn__bossHeal = null;
	}

	public void SetBossTakeDmg(ulong bossTakeDmg)
	{
		if (!ProtoPoolBase.CheckDefault(bossTakeDmg))
		{
			this.bossTakeDmg = bossTakeDmg;
		}
	}

	public bool ShouldSerializeBossTakeDmg()
	{
		return __pbn__bossTakeDmg.HasValue;
	}

	public void ResetBossTakeDmg()
	{
		__pbn__bossTakeDmg = null;
	}

	public void SetPetName(byte[] petName)
	{
		if (!ProtoPoolBase.CheckDefault(petName))
		{
			this.petName = petName;
		}
	}

	public bool ShouldSerializePetName()
	{
		return __pbn__petName != null;
	}

	public void ResetPetName()
	{
		__pbn__petName = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetConfigId();
		ResetLevel();
		ResetDmg();
		ResetHeal();
		ResetTakeDmg();
		ResetBossDmg();
		ResetBossHeal();
		ResetBossTakeDmg();
		ResetPetName();
	}
}
