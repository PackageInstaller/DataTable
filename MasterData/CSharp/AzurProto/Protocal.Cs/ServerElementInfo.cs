using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ServerElementInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__elementTempId;

	private uint? __pbn__elementConfId;

	private ulong? __pbn__attackerId;

	private ulong? __pbn__executorId;

	private ulong? __pbn__sourceId;

	private ulong? __pbn__creatorId;

	private uint? __pbn__skillId;

	private uint? __pbn__numberLayers;

	[ProtoMember(1, Name = "element_temp_id")]
	public uint elementTempId
	{
		get
		{
			return __pbn__elementTempId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementTempId = value;
		}
	}

	[ProtoMember(2, Name = "element_conf_id")]
	public uint elementConfId
	{
		get
		{
			return __pbn__elementConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementConfId = value;
		}
	}

	[ProtoMember(3, Name = "attacker_id")]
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

	[ProtoMember(4, Name = "executor_id")]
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

	[ProtoMember(5, Name = "source_id")]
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

	[ProtoMember(6, Name = "creator_id")]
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

	[ProtoMember(7, Name = "skill_id")]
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

	[ProtoMember(8, Name = "number_layers")]
	public uint numberLayers
	{
		get
		{
			return __pbn__numberLayers.GetValueOrDefault();
		}
		set
		{
			__pbn__numberLayers = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetElementTempId(uint elementTempId)
	{
		if (!ProtoPoolBase.CheckDefault(elementTempId))
		{
			this.elementTempId = elementTempId;
		}
	}

	public bool ShouldSerializeElementTempId()
	{
		return __pbn__elementTempId.HasValue;
	}

	public void ResetElementTempId()
	{
		__pbn__elementTempId = null;
	}

	public void SetElementConfId(uint elementConfId)
	{
		if (!ProtoPoolBase.CheckDefault(elementConfId))
		{
			this.elementConfId = elementConfId;
		}
	}

	public bool ShouldSerializeElementConfId()
	{
		return __pbn__elementConfId.HasValue;
	}

	public void ResetElementConfId()
	{
		__pbn__elementConfId = null;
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

	public void SetNumberLayers(uint numberLayers)
	{
		if (!ProtoPoolBase.CheckDefault(numberLayers))
		{
			this.numberLayers = numberLayers;
		}
	}

	public bool ShouldSerializeNumberLayers()
	{
		return __pbn__numberLayers.HasValue;
	}

	public void ResetNumberLayers()
	{
		__pbn__numberLayers = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetElementTempId();
		ResetElementConfId();
		ResetAttackerId();
		ResetExecutorId();
		ResetSourceId();
		ResetCreatorId();
		ResetSkillId();
		ResetNumberLayers();
	}
}
