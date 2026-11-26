using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EnemyHandbookInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyId;

	private bool? __pbn__discovered;

	private ulong? __pbn__killCount;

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

	[ProtoMember(2, Name = "discovered")]
	public bool discovered
	{
		get
		{
			return __pbn__discovered == true;
		}
		set
		{
			__pbn__discovered = value;
		}
	}

	[ProtoMember(3, Name = "kill_count")]
	public ulong killCount
	{
		get
		{
			return __pbn__killCount.GetValueOrDefault();
		}
		set
		{
			__pbn__killCount = value;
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

	public void SetDiscovered(bool discovered)
	{
		if (!ProtoPoolBase.CheckDefault(discovered))
		{
			this.discovered = discovered;
		}
	}

	public bool ShouldSerializeDiscovered()
	{
		return __pbn__discovered.HasValue;
	}

	public void ResetDiscovered()
	{
		__pbn__discovered = null;
	}

	public void SetKillCount(ulong killCount)
	{
		if (!ProtoPoolBase.CheckDefault(killCount))
		{
			this.killCount = killCount;
		}
	}

	public bool ShouldSerializeKillCount()
	{
		return __pbn__killCount.HasValue;
	}

	public void ResetKillCount()
	{
		__pbn__killCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnemyId();
		ResetDiscovered();
		ResetKillCount();
	}
}
