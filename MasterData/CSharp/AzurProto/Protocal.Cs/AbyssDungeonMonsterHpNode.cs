using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssDungeonMonsterHpNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyId;

	private uint? __pbn__hp;

	private uint? __pbn__maxHp;

	[ProtoMember(1, Name = "enemy_id")]
	public uint enemyId
	{
		get
		{
			return __pbn__enemyId.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyId = value;
		}
	}

	[ProtoMember(2, Name = "hp")]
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

	[ProtoMember(3, Name = "max_hp")]
	public uint maxHp
	{
		get
		{
			return __pbn__maxHp.GetValueOrDefault();
		}
		set
		{
			__pbn__maxHp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEnemyId(uint enemyId)
	{
		if (!ProtoPoolBase.CheckDefault(enemyId))
		{
			this.enemyId = enemyId;
		}
	}

	public bool ShouldSerializeEnemyId()
	{
		return __pbn__enemyId.HasValue;
	}

	public void ResetEnemyId()
	{
		__pbn__enemyId = null;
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

	public void SetMaxHp(uint maxHp)
	{
		if (!ProtoPoolBase.CheckDefault(maxHp))
		{
			this.maxHp = maxHp;
		}
	}

	public bool ShouldSerializeMaxHp()
	{
		return __pbn__maxHp.HasValue;
	}

	public void ResetMaxHp()
	{
		__pbn__maxHp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnemyId();
		ResetHp();
		ResetMaxHp();
	}
}
