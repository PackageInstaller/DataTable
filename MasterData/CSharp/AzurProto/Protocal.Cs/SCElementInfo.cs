using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCElementInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__elementGuid;

	private uint? __pbn__elementConfId;

	private ulong? __pbn__attackerId;

	private ulong? __pbn__executorId;

	private ulong? __pbn__sourceId;

	private ulong? __pbn__creatorId;

	private uint? __pbn__skillId;

	private uint? __pbn__numberLayers;

	private uint? __pbn__verifySourceId;

	private SkillVerifyType? __pbn__verifySourceType;

	[ProtoMember(1, Name = "element_guid")]
	public ulong elementGuid
	{
		get
		{
			return __pbn__elementGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__elementGuid = value;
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

	[ProtoMember(9, Name = "verify_source_id")]
	public uint verifySourceId
	{
		get
		{
			return __pbn__verifySourceId.GetValueOrDefault();
		}
		set
		{
			__pbn__verifySourceId = value;
		}
	}

	[ProtoMember(10, Name = "verify_source_type")]
	[DefaultValue(SkillVerifyType.SkillVerifyTypeNone)]
	public SkillVerifyType verifySourceType
	{
		get
		{
			return __pbn__verifySourceType.GetValueOrDefault();
		}
		set
		{
			__pbn__verifySourceType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetElementGuid(ulong elementGuid)
	{
		if (!ProtoPoolBase.CheckDefault(elementGuid))
		{
			this.elementGuid = elementGuid;
		}
	}

	public bool ShouldSerializeElementGuid()
	{
		return __pbn__elementGuid.HasValue;
	}

	public void ResetElementGuid()
	{
		__pbn__elementGuid = null;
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

	public void SetVerifySourceId(uint verifySourceId)
	{
		if (!ProtoPoolBase.CheckDefault(verifySourceId))
		{
			this.verifySourceId = verifySourceId;
		}
	}

	public bool ShouldSerializeVerifySourceId()
	{
		return __pbn__verifySourceId.HasValue;
	}

	public void ResetVerifySourceId()
	{
		__pbn__verifySourceId = null;
	}

	public void SetVerifySourceType(SkillVerifyType verifySourceType)
	{
		if (!ProtoPoolBase.CheckDefault(in verifySourceType))
		{
			this.verifySourceType = verifySourceType;
		}
	}

	public bool ShouldSerializeVerifySourceType()
	{
		return __pbn__verifySourceType.HasValue;
	}

	public void ResetVerifySourceType()
	{
		__pbn__verifySourceType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetElementGuid();
		ResetElementConfId();
		ResetAttackerId();
		ResetExecutorId();
		ResetSourceId();
		ResetCreatorId();
		ResetSkillId();
		ResetNumberLayers();
		ResetVerifySourceId();
		ResetVerifySourceType();
	}
}
