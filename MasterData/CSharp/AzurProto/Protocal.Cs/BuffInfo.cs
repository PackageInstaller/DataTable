using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BuffInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__bufId;

	private uint? __pbn__cfgId;

	private uint? __pbn__layer;

	private ulong? __pbn__beginTime;

	private ulong? __pbn__durationTimeP;

	private ulong? __pbn__attackerId;

	private ulong? __pbn__executorId;

	private ulong? __pbn__sourceId;

	private ulong? __pbn__creatorId;

	private ulong? __pbn__sourceBehaviorId;

	private uint? __pbn__collisionType;

	private uint? __pbn__fromType;

	private uint? __pbn__fromParams;

	private uint? __pbn__colliderIndex;

	private int? __pbn__changeValue;

	private int? __pbn__attributeId;

	private int? __pbn__calculateType;

	private bool? __pbn__removeWhenSwitchClient;

	private uint? __pbn__damageCriPct;

	private ulong? __pbn__totalTime;

	private ulong? __pbn__pauseTime;

	private ulong? __pbn__customReboundId;

	private uint? __pbn__customReboundType;

	private uint? __pbn__currentLinkId;

	private uint? __pbn__bulletConfigId;

	private uint? __pbn__skillIndex;

	private ulong? __pbn__buffMask;

	[ProtoMember(1, Name = "buf_id")]
	public uint bufId
	{
		get
		{
			return __pbn__bufId.GetValueOrDefault();
		}
		set
		{
			__pbn__bufId = value;
		}
	}

	[ProtoMember(4, Name = "cfg_id")]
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

	[ProtoMember(5, Name = "layer")]
	public uint layer
	{
		get
		{
			return __pbn__layer.GetValueOrDefault();
		}
		set
		{
			__pbn__layer = value;
		}
	}

	[ProtoMember(6, Name = "begin_time")]
	public ulong beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(7, Name = "duration_time_p")]
	public ulong durationTimeP
	{
		get
		{
			return __pbn__durationTimeP.GetValueOrDefault();
		}
		set
		{
			__pbn__durationTimeP = value;
		}
	}

	[ProtoMember(8, Name = "attacker_id")]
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

	[ProtoMember(9, Name = "executor_id")]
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

	[ProtoMember(10, Name = "source_id")]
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

	[ProtoMember(11, Name = "creator_id")]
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

	[ProtoMember(12, Name = "source_behavior_id")]
	public ulong sourceBehaviorId
	{
		get
		{
			return __pbn__sourceBehaviorId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceBehaviorId = value;
		}
	}

	[ProtoMember(13, Name = "collision_type")]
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

	[ProtoMember(14, Name = "random")]
	public List<BuffRandomInfo> randoms { get; } = new List<BuffRandomInfo>();

	[ProtoMember(15, Name = "from_type")]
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

	[ProtoMember(16, Name = "from_params")]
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

	[ProtoMember(17, Name = "collider_index")]
	public uint colliderIndex
	{
		get
		{
			return __pbn__colliderIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__colliderIndex = value;
		}
	}

	[ProtoMember(18, Name = "collider_point")]
	public Position colliderPoint { get; set; }

	[ProtoMember(19, Name = "attack_point")]
	public Position attackPoint { get; set; }

	[ProtoMember(20, Name = "attack_dir")]
	public Position attackDir { get; set; }

	[ProtoMember(21, Name = "entrys")]
	public List<AttributeEntry> entrys { get; } = new List<AttributeEntry>();

	[ProtoMember(22, Name = "change_value", DataFormat = DataFormat.ZigZag)]
	public int changeValue
	{
		get
		{
			return __pbn__changeValue.GetValueOrDefault();
		}
		set
		{
			__pbn__changeValue = value;
		}
	}

	[ProtoMember(23, Name = "attribute_id")]
	public int attributeId
	{
		get
		{
			return __pbn__attributeId.GetValueOrDefault();
		}
		set
		{
			__pbn__attributeId = value;
		}
	}

	[ProtoMember(24, Name = "calculate_type")]
	public int calculateType
	{
		get
		{
			return __pbn__calculateType.GetValueOrDefault();
		}
		set
		{
			__pbn__calculateType = value;
		}
	}

	[ProtoMember(25, Name = "remove_when_switch_client")]
	public bool removeWhenSwitchClient
	{
		get
		{
			return __pbn__removeWhenSwitchClient == true;
		}
		set
		{
			__pbn__removeWhenSwitchClient = value;
		}
	}

	[ProtoMember(26, Name = "damage_cri_pct")]
	public uint damageCriPct
	{
		get
		{
			return __pbn__damageCriPct.GetValueOrDefault();
		}
		set
		{
			__pbn__damageCriPct = value;
		}
	}

	[ProtoMember(27, Name = "total_time")]
	public ulong totalTime
	{
		get
		{
			return __pbn__totalTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalTime = value;
		}
	}

	[ProtoMember(28, Name = "pause_time")]
	public ulong pauseTime
	{
		get
		{
			return __pbn__pauseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__pauseTime = value;
		}
	}

	[ProtoMember(29, Name = "custom_rebound_id")]
	public ulong customReboundId
	{
		get
		{
			return __pbn__customReboundId.GetValueOrDefault();
		}
		set
		{
			__pbn__customReboundId = value;
		}
	}

	[ProtoMember(30, Name = "custom_rebound_type")]
	public uint customReboundType
	{
		get
		{
			return __pbn__customReboundType.GetValueOrDefault();
		}
		set
		{
			__pbn__customReboundType = value;
		}
	}

	[ProtoMember(31, Name = "server_data")]
	public SCElementDataSync serverData { get; set; }

	[ProtoMember(32, Name = "link_nodes")]
	public List<BattleLinkNode> linkNodes { get; } = new List<BattleLinkNode>();

	[ProtoMember(33, Name = "current_link_id")]
	public uint currentLinkId
	{
		get
		{
			return __pbn__currentLinkId.GetValueOrDefault();
		}
		set
		{
			__pbn__currentLinkId = value;
		}
	}

	[ProtoMember(34, Name = "bullet_config_id")]
	public uint bulletConfigId
	{
		get
		{
			return __pbn__bulletConfigId.GetValueOrDefault();
		}
		set
		{
			__pbn__bulletConfigId = value;
		}
	}

	[ProtoMember(35, Name = "skill_index")]
	public uint skillIndex
	{
		get
		{
			return __pbn__skillIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__skillIndex = value;
		}
	}

	[ProtoMember(36, Name = "buff_mask")]
	public ulong buffMask
	{
		get
		{
			return __pbn__buffMask.GetValueOrDefault();
		}
		set
		{
			__pbn__buffMask = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBufId(uint bufId)
	{
		if (!ProtoPoolBase.CheckDefault(bufId))
		{
			this.bufId = bufId;
		}
	}

	public bool ShouldSerializeBufId()
	{
		return __pbn__bufId.HasValue;
	}

	public void ResetBufId()
	{
		__pbn__bufId = null;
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

	public void SetLayer(uint layer)
	{
		if (!ProtoPoolBase.CheckDefault(layer))
		{
			this.layer = layer;
		}
	}

	public bool ShouldSerializeLayer()
	{
		return __pbn__layer.HasValue;
	}

	public void ResetLayer()
	{
		__pbn__layer = null;
	}

	public void SetBeginTime(ulong beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetDurationTimeP(ulong durationTimeP)
	{
		if (!ProtoPoolBase.CheckDefault(durationTimeP))
		{
			this.durationTimeP = durationTimeP;
		}
	}

	public bool ShouldSerializeDurationTimeP()
	{
		return __pbn__durationTimeP.HasValue;
	}

	public void ResetDurationTimeP()
	{
		__pbn__durationTimeP = null;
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

	public void SetSourceBehaviorId(ulong sourceBehaviorId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceBehaviorId))
		{
			this.sourceBehaviorId = sourceBehaviorId;
		}
	}

	public bool ShouldSerializeSourceBehaviorId()
	{
		return __pbn__sourceBehaviorId.HasValue;
	}

	public void ResetSourceBehaviorId()
	{
		__pbn__sourceBehaviorId = null;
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

	public void SetColliderIndex(uint colliderIndex)
	{
		if (!ProtoPoolBase.CheckDefault(colliderIndex))
		{
			this.colliderIndex = colliderIndex;
		}
	}

	public bool ShouldSerializeColliderIndex()
	{
		return __pbn__colliderIndex.HasValue;
	}

	public void ResetColliderIndex()
	{
		__pbn__colliderIndex = null;
	}

	public void SetChangeValue(int changeValue)
	{
		if (!ProtoPoolBase.CheckDefault(changeValue))
		{
			this.changeValue = changeValue;
		}
	}

	public bool ShouldSerializeChangeValue()
	{
		return __pbn__changeValue.HasValue;
	}

	public void ResetChangeValue()
	{
		__pbn__changeValue = null;
	}

	public void SetAttributeId(int attributeId)
	{
		if (!ProtoPoolBase.CheckDefault(attributeId))
		{
			this.attributeId = attributeId;
		}
	}

	public bool ShouldSerializeAttributeId()
	{
		return __pbn__attributeId.HasValue;
	}

	public void ResetAttributeId()
	{
		__pbn__attributeId = null;
	}

	public void SetCalculateType(int calculateType)
	{
		if (!ProtoPoolBase.CheckDefault(calculateType))
		{
			this.calculateType = calculateType;
		}
	}

	public bool ShouldSerializeCalculateType()
	{
		return __pbn__calculateType.HasValue;
	}

	public void ResetCalculateType()
	{
		__pbn__calculateType = null;
	}

	public void SetRemoveWhenSwitchClient(bool removeWhenSwitchClient)
	{
		if (!ProtoPoolBase.CheckDefault(removeWhenSwitchClient))
		{
			this.removeWhenSwitchClient = removeWhenSwitchClient;
		}
	}

	public bool ShouldSerializeRemoveWhenSwitchClient()
	{
		return __pbn__removeWhenSwitchClient.HasValue;
	}

	public void ResetRemoveWhenSwitchClient()
	{
		__pbn__removeWhenSwitchClient = null;
	}

	public void SetDamageCriPct(uint damageCriPct)
	{
		if (!ProtoPoolBase.CheckDefault(damageCriPct))
		{
			this.damageCriPct = damageCriPct;
		}
	}

	public bool ShouldSerializeDamageCriPct()
	{
		return __pbn__damageCriPct.HasValue;
	}

	public void ResetDamageCriPct()
	{
		__pbn__damageCriPct = null;
	}

	public void SetTotalTime(ulong totalTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalTime))
		{
			this.totalTime = totalTime;
		}
	}

	public bool ShouldSerializeTotalTime()
	{
		return __pbn__totalTime.HasValue;
	}

	public void ResetTotalTime()
	{
		__pbn__totalTime = null;
	}

	public void SetPauseTime(ulong pauseTime)
	{
		if (!ProtoPoolBase.CheckDefault(pauseTime))
		{
			this.pauseTime = pauseTime;
		}
	}

	public bool ShouldSerializePauseTime()
	{
		return __pbn__pauseTime.HasValue;
	}

	public void ResetPauseTime()
	{
		__pbn__pauseTime = null;
	}

	public void SetCustomReboundId(ulong customReboundId)
	{
		if (!ProtoPoolBase.CheckDefault(customReboundId))
		{
			this.customReboundId = customReboundId;
		}
	}

	public bool ShouldSerializeCustomReboundId()
	{
		return __pbn__customReboundId.HasValue;
	}

	public void ResetCustomReboundId()
	{
		__pbn__customReboundId = null;
	}

	public void SetCustomReboundType(uint customReboundType)
	{
		if (!ProtoPoolBase.CheckDefault(customReboundType))
		{
			this.customReboundType = customReboundType;
		}
	}

	public bool ShouldSerializeCustomReboundType()
	{
		return __pbn__customReboundType.HasValue;
	}

	public void ResetCustomReboundType()
	{
		__pbn__customReboundType = null;
	}

	public void SetCurrentLinkId(uint currentLinkId)
	{
		if (!ProtoPoolBase.CheckDefault(currentLinkId))
		{
			this.currentLinkId = currentLinkId;
		}
	}

	public bool ShouldSerializeCurrentLinkId()
	{
		return __pbn__currentLinkId.HasValue;
	}

	public void ResetCurrentLinkId()
	{
		__pbn__currentLinkId = null;
	}

	public void SetBulletConfigId(uint bulletConfigId)
	{
		if (!ProtoPoolBase.CheckDefault(bulletConfigId))
		{
			this.bulletConfigId = bulletConfigId;
		}
	}

	public bool ShouldSerializeBulletConfigId()
	{
		return __pbn__bulletConfigId.HasValue;
	}

	public void ResetBulletConfigId()
	{
		__pbn__bulletConfigId = null;
	}

	public void SetSkillIndex(uint skillIndex)
	{
		if (!ProtoPoolBase.CheckDefault(skillIndex))
		{
			this.skillIndex = skillIndex;
		}
	}

	public bool ShouldSerializeSkillIndex()
	{
		return __pbn__skillIndex.HasValue;
	}

	public void ResetSkillIndex()
	{
		__pbn__skillIndex = null;
	}

	public void SetBuffMask(ulong buffMask)
	{
		if (!ProtoPoolBase.CheckDefault(buffMask))
		{
			this.buffMask = buffMask;
		}
	}

	public bool ShouldSerializeBuffMask()
	{
		return __pbn__buffMask.HasValue;
	}

	public void ResetBuffMask()
	{
		__pbn__buffMask = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBufId();
		ResetCfgId();
		ResetLayer();
		ResetBeginTime();
		ResetDurationTimeP();
		ResetAttackerId();
		ResetExecutorId();
		ResetSourceId();
		ResetCreatorId();
		ResetSourceBehaviorId();
		ResetCollisionType();
		foreach (BuffRandomInfo random in randoms)
		{
			if (random != null)
			{
				ProtoFactory.Recycle(random);
			}
		}
		randoms.Clear();
		ResetFromType();
		ResetFromParams();
		ResetColliderIndex();
		if (colliderPoint != null)
		{
			ProtoFactory.Recycle(colliderPoint);
			colliderPoint = null;
		}
		if (attackPoint != null)
		{
			ProtoFactory.Recycle(attackPoint);
			attackPoint = null;
		}
		if (attackDir != null)
		{
			ProtoFactory.Recycle(attackDir);
			attackDir = null;
		}
		foreach (AttributeEntry entry in entrys)
		{
			if (entry != null)
			{
				ProtoFactory.Recycle(entry);
			}
		}
		entrys.Clear();
		ResetChangeValue();
		ResetAttributeId();
		ResetCalculateType();
		ResetRemoveWhenSwitchClient();
		ResetDamageCriPct();
		ResetTotalTime();
		ResetPauseTime();
		ResetCustomReboundId();
		ResetCustomReboundType();
		if (serverData != null)
		{
			ProtoFactory.Recycle(serverData);
			serverData = null;
		}
		foreach (BattleLinkNode linkNode in linkNodes)
		{
			if (linkNode != null)
			{
				ProtoFactory.Recycle(linkNode);
			}
		}
		linkNodes.Clear();
		ResetCurrentLinkId();
		ResetBulletConfigId();
		ResetSkillIndex();
		ResetBuffMask();
	}
}
