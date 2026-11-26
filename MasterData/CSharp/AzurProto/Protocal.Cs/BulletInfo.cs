using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BulletInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__skillId;

	private ulong? __pbn__bulletId;

	private uint? __pbn__configId;

	private int? __pbn__posX;

	private int? __pbn__posY;

	private int? __pbn__posZ;

	private int? __pbn__dirX;

	private int? __pbn__dirY;

	private int? __pbn__dirZ;

	private ulong? __pbn__targetId;

	private ulong? __pbn__creatorId;

	private int? __pbn__reboundBulletConfigId;

	private uint? __pbn__linkTargetCount;

	private int? __pbn__damageEffectId;

	[ProtoMember(1, Name = "skill_id")]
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

	[ProtoMember(2, Name = "bullet_id")]
	public ulong bulletId
	{
		get
		{
			return __pbn__bulletId.GetValueOrDefault();
		}
		set
		{
			__pbn__bulletId = value;
		}
	}

	[ProtoMember(3, Name = "config_id")]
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

	[ProtoMember(4, Name = "pos_x", DataFormat = DataFormat.ZigZag)]
	public int posX
	{
		get
		{
			return __pbn__posX.GetValueOrDefault();
		}
		set
		{
			__pbn__posX = value;
		}
	}

	[ProtoMember(5, Name = "pos_y", DataFormat = DataFormat.ZigZag)]
	public int posY
	{
		get
		{
			return __pbn__posY.GetValueOrDefault();
		}
		set
		{
			__pbn__posY = value;
		}
	}

	[ProtoMember(6, Name = "pos_z", DataFormat = DataFormat.ZigZag)]
	public int posZ
	{
		get
		{
			return __pbn__posZ.GetValueOrDefault();
		}
		set
		{
			__pbn__posZ = value;
		}
	}

	[ProtoMember(7, Name = "dir_x", DataFormat = DataFormat.ZigZag)]
	public int dirX
	{
		get
		{
			return __pbn__dirX.GetValueOrDefault();
		}
		set
		{
			__pbn__dirX = value;
		}
	}

	[ProtoMember(8, Name = "dir_y", DataFormat = DataFormat.ZigZag)]
	public int dirY
	{
		get
		{
			return __pbn__dirY.GetValueOrDefault();
		}
		set
		{
			__pbn__dirY = value;
		}
	}

	[ProtoMember(9, Name = "dir_z", DataFormat = DataFormat.ZigZag)]
	public int dirZ
	{
		get
		{
			return __pbn__dirZ.GetValueOrDefault();
		}
		set
		{
			__pbn__dirZ = value;
		}
	}

	[ProtoMember(10, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	[ProtoMember(11, Name = "shoot_pos")]
	public Position shootPos { get; set; }

	[ProtoMember(12, Name = "shoot_dir")]
	public Position shootDir { get; set; }

	[ProtoMember(13, Name = "owner_pos")]
	public Position ownerPos { get; set; }

	[ProtoMember(14, Name = "owner_dir")]
	public Position ownerDir { get; set; }

	[ProtoMember(15, Name = "skill_target_pos")]
	public Position skillTargetPos { get; set; }

	[ProtoMember(16, Name = "skill_target_dir")]
	public Position skillTargetDir { get; set; }

	[ProtoMember(17, Name = "rotation")]
	public Position rotation { get; set; }

	[ProtoMember(18, Name = "creator_id")]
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

	[ProtoMember(19, Name = "rebound_bullet_config_id")]
	public int reboundBulletConfigId
	{
		get
		{
			return __pbn__reboundBulletConfigId.GetValueOrDefault();
		}
		set
		{
			__pbn__reboundBulletConfigId = value;
		}
	}

	[ProtoMember(20, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	[ProtoMember(21, Name = "link_target_count")]
	public uint linkTargetCount
	{
		get
		{
			return __pbn__linkTargetCount.GetValueOrDefault();
		}
		set
		{
			__pbn__linkTargetCount = value;
		}
	}

	[ProtoMember(22, Name = "damage_effect_id")]
	public int damageEffectId
	{
		get
		{
			return __pbn__damageEffectId.GetValueOrDefault();
		}
		set
		{
			__pbn__damageEffectId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetBulletId(ulong bulletId)
	{
		if (!ProtoPoolBase.CheckDefault(bulletId))
		{
			this.bulletId = bulletId;
		}
	}

	public bool ShouldSerializeBulletId()
	{
		return __pbn__bulletId.HasValue;
	}

	public void ResetBulletId()
	{
		__pbn__bulletId = null;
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

	public void SetPosX(int posX)
	{
		if (!ProtoPoolBase.CheckDefault(posX))
		{
			this.posX = posX;
		}
	}

	public bool ShouldSerializePosX()
	{
		return __pbn__posX.HasValue;
	}

	public void ResetPosX()
	{
		__pbn__posX = null;
	}

	public void SetPosY(int posY)
	{
		if (!ProtoPoolBase.CheckDefault(posY))
		{
			this.posY = posY;
		}
	}

	public bool ShouldSerializePosY()
	{
		return __pbn__posY.HasValue;
	}

	public void ResetPosY()
	{
		__pbn__posY = null;
	}

	public void SetPosZ(int posZ)
	{
		if (!ProtoPoolBase.CheckDefault(posZ))
		{
			this.posZ = posZ;
		}
	}

	public bool ShouldSerializePosZ()
	{
		return __pbn__posZ.HasValue;
	}

	public void ResetPosZ()
	{
		__pbn__posZ = null;
	}

	public void SetDirX(int dirX)
	{
		if (!ProtoPoolBase.CheckDefault(dirX))
		{
			this.dirX = dirX;
		}
	}

	public bool ShouldSerializeDirX()
	{
		return __pbn__dirX.HasValue;
	}

	public void ResetDirX()
	{
		__pbn__dirX = null;
	}

	public void SetDirY(int dirY)
	{
		if (!ProtoPoolBase.CheckDefault(dirY))
		{
			this.dirY = dirY;
		}
	}

	public bool ShouldSerializeDirY()
	{
		return __pbn__dirY.HasValue;
	}

	public void ResetDirY()
	{
		__pbn__dirY = null;
	}

	public void SetDirZ(int dirZ)
	{
		if (!ProtoPoolBase.CheckDefault(dirZ))
		{
			this.dirZ = dirZ;
		}
	}

	public bool ShouldSerializeDirZ()
	{
		return __pbn__dirZ.HasValue;
	}

	public void ResetDirZ()
	{
		__pbn__dirZ = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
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

	public void SetReboundBulletConfigId(int reboundBulletConfigId)
	{
		if (!ProtoPoolBase.CheckDefault(reboundBulletConfigId))
		{
			this.reboundBulletConfigId = reboundBulletConfigId;
		}
	}

	public bool ShouldSerializeReboundBulletConfigId()
	{
		return __pbn__reboundBulletConfigId.HasValue;
	}

	public void ResetReboundBulletConfigId()
	{
		__pbn__reboundBulletConfigId = null;
	}

	public void SetLinkTargetCount(uint linkTargetCount)
	{
		if (!ProtoPoolBase.CheckDefault(linkTargetCount))
		{
			this.linkTargetCount = linkTargetCount;
		}
	}

	public bool ShouldSerializeLinkTargetCount()
	{
		return __pbn__linkTargetCount.HasValue;
	}

	public void ResetLinkTargetCount()
	{
		__pbn__linkTargetCount = null;
	}

	public void SetDamageEffectId(int damageEffectId)
	{
		if (!ProtoPoolBase.CheckDefault(damageEffectId))
		{
			this.damageEffectId = damageEffectId;
		}
	}

	public bool ShouldSerializeDamageEffectId()
	{
		return __pbn__damageEffectId.HasValue;
	}

	public void ResetDamageEffectId()
	{
		__pbn__damageEffectId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSkillId();
		ResetBulletId();
		ResetConfigId();
		ResetPosX();
		ResetPosY();
		ResetPosZ();
		ResetDirX();
		ResetDirY();
		ResetDirZ();
		ResetTargetId();
		if (shootPos != null)
		{
			ProtoFactory.Recycle(shootPos);
			shootPos = null;
		}
		if (shootDir != null)
		{
			ProtoFactory.Recycle(shootDir);
			shootDir = null;
		}
		if (ownerPos != null)
		{
			ProtoFactory.Recycle(ownerPos);
			ownerPos = null;
		}
		if (ownerDir != null)
		{
			ProtoFactory.Recycle(ownerDir);
			ownerDir = null;
		}
		if (skillTargetPos != null)
		{
			ProtoFactory.Recycle(skillTargetPos);
			skillTargetPos = null;
		}
		if (skillTargetDir != null)
		{
			ProtoFactory.Recycle(skillTargetDir);
			skillTargetDir = null;
		}
		if (rotation != null)
		{
			ProtoFactory.Recycle(rotation);
			rotation = null;
		}
		ResetCreatorId();
		ResetReboundBulletConfigId();
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
		ResetLinkTargetCount();
		ResetDamageEffectId();
	}
}
