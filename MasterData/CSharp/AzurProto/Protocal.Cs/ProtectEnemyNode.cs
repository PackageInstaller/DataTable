using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ProtectEnemyNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyId;

	private uint? __pbn__curHp;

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

	[ProtoMember(2, Name = "cur_hp")]
	public uint curHp
	{
		get
		{
			return __pbn__curHp.GetValueOrDefault();
		}
		set
		{
			__pbn__curHp = value;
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

	public void SetCurHp(uint curHp)
	{
		if (!ProtoPoolBase.CheckDefault(curHp))
		{
			this.curHp = curHp;
		}
	}

	public bool ShouldSerializeCurHp()
	{
		return __pbn__curHp.HasValue;
	}

	public void ResetCurHp()
	{
		__pbn__curHp = null;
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
		ResetCurHp();
		ResetMaxHp();
	}
}
