using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldObjAIHeroInfoRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyPackId;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "enemy_pack_id")]
	public uint enemyPackId
	{
		get
		{
			return __pbn__enemyPackId.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyPackId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEnemyPackId(uint enemyPackId)
	{
		if (!ProtoPoolBase.CheckDefault(enemyPackId))
		{
			this.enemyPackId = enemyPackId;
		}
	}

	public bool ShouldSerializeEnemyPackId()
	{
		return __pbn__enemyPackId.HasValue;
	}

	public void ResetEnemyPackId()
	{
		__pbn__enemyPackId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnemyPackId();
		ResetUuid();
	}
}
