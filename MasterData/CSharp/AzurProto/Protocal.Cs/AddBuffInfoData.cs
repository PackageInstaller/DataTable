using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AddBuffInfoData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cfgId;

	private ulong? __pbn__attackerId;

	private ulong? __pbn__executorId;

	private ulong? __pbn__sourceId;

	private ulong? __pbn__creatorId;

	private uint? __pbn__fromType;

	private uint? __pbn__fromParams;

	private ulong? __pbn__uniqueId;

	private uint? __pbn__collisionType;

	[ProtoMember(1, Name = "cfg_id")]
	public uint cfgId
	{
		get
		{
			return __pbn__cfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__cfgId = value;
		}
	}

	[ProtoMember(2, Name = "attacker_id")]
	public ulong attackerId
	{
		get
		{
			return __pbn__attackerId.GetValueOrDefault();
		}
		set
		{
			__pbn__attackerId = value;
		}
	}

	[ProtoMember(3, Name = "executor_id")]
	public ulong executorId
	{
		get
		{
			return __pbn__executorId.GetValueOrDefault();
		}
		set
		{
			__pbn__executorId = value;
		}
	}

	[ProtoMember(4, Name = "source_id")]
	public ulong sourceId
	{
		get
		{
			return __pbn__sourceId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceId = value;
		}
	}

	[ProtoMember(5, Name = "creator_id")]
	public ulong creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(6, Name = "from_type")]
	public uint fromType
	{
		get
		{
			return __pbn__fromType.GetValueOrDefault();
		}
		set
		{
			__pbn__fromType = value;
		}
	}

	[ProtoMember(7, Name = "from_params")]
	public uint fromParams
	{
		get
		{
			return __pbn__fromParams.GetValueOrDefault();
		}
		set
		{
			__pbn__fromParams = value;
		}
	}

	[ProtoMember(8)]
	public ulong uniqueId
	{
		get
		{
			return __pbn__uniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__uniqueId = value;
		}
	}

	[ProtoMember(9)]
	public uint collisionType
	{
		get
		{
			return __pbn__collisionType.GetValueOrDefault();
		}
		set
		{
			__pbn__collisionType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCfgId(uint cfgId)
	{
		if (!ProtoPoolBase.CheckDefault(cfgId))
		{
			this.cfgId = cfgId;
		}
	}

	public bool ShouldSerializeCfgId()
	{
		return __pbn__cfgId.HasValue;
	}

	public void ResetCfgId()
	{
		__pbn__cfgId = null;
	}

	public void SetAttackerId(ulong attackerId)
	{
		if (!ProtoPoolBase.CheckDefault(attackerId))
		{
			this.attackerId = attackerId;
		}
	}

	public bool ShouldSerializeAttackerId()
	{
		return __pbn__attackerId.HasValue;
	}

	public void ResetAttackerId()
	{
		__pbn__attackerId = null;
	}

	public void SetExecutorId(ulong executorId)
	{
		if (!ProtoPoolBase.CheckDefault(executorId))
		{
			this.executorId = executorId;
		}
	}

	public bool ShouldSerializeExecutorId()
	{
		return __pbn__executorId.HasValue;
	}

	public void ResetExecutorId()
	{
		__pbn__executorId = null;
	}

	public void SetSourceId(ulong sourceId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceId))
		{
			this.sourceId = sourceId;
		}
	}

	public bool ShouldSerializeSourceId()
	{
		return __pbn__sourceId.HasValue;
	}

	public void ResetSourceId()
	{
		__pbn__sourceId = null;
	}

	public void SetCreatorId(ulong creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetFromType(uint fromType)
	{
		if (!ProtoPoolBase.CheckDefault(fromType))
		{
			this.fromType = fromType;
		}
	}

	public bool ShouldSerializeFromType()
	{
		return __pbn__fromType.HasValue;
	}

	public void ResetFromType()
	{
		__pbn__fromType = null;
	}

	public void SetFromParams(uint fromParams)
	{
		if (!ProtoPoolBase.CheckDefault(fromParams))
		{
			this.fromParams = fromParams;
		}
	}

	public bool ShouldSerializeFromParams()
	{
		return __pbn__fromParams.HasValue;
	}

	public void ResetFromParams()
	{
		__pbn__fromParams = null;
	}

	public void SetUniqueId(ulong uniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(uniqueId))
		{
			this.uniqueId = uniqueId;
		}
	}

	public bool ShouldSerializeUniqueId()
	{
		return __pbn__uniqueId.HasValue;
	}

	public void ResetUniqueId()
	{
		__pbn__uniqueId = null;
	}

	public void SetCollisionType(uint collisionType)
	{
		if (!ProtoPoolBase.CheckDefault(collisionType))
		{
			this.collisionType = collisionType;
		}
	}

	public bool ShouldSerializeCollisionType()
	{
		return __pbn__collisionType.HasValue;
	}

	public void ResetCollisionType()
	{
		__pbn__collisionType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCfgId();
		ResetAttackerId();
		ResetExecutorId();
		ResetSourceId();
		ResetCreatorId();
		ResetFromType();
		ResetFromParams();
		ResetUniqueId();
		ResetCollisionType();
	}
}
