using Azur.Core.MMap;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class CreateBulletBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private AliveData m_aliveData;

	private ConfigCreateBulletBehaviorData m_data;

	public override string behaviorName { get; set; } = "CreateBulletBehavior";

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		m_entity = null;
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_aliveData = m_entity.GetEntity<AliveEntity>().data;
		m_data = data.ReadAs<ConfigCreateBulletBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		if (!(m_data != null) || !(m_data.bulletShootDataConfigs != null) || m_data.bulletShootDataConfigs.Count <= 0)
		{
			return;
		}
		int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
		SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(skillId);
		int count = m_data.bulletShootDataConfigs.Count;
		for (int i = 0; i < count; i++)
		{
			BulletShootOwner bulletShootOwner = ClassManager.Get<BulletShootOwner>();
			bulletShootOwner.skillId = originalSkillId;
			bulletShootOwner.skillIndex = skillIndex;
			bulletShootOwner.damageEffectId = m_data.damageEffectId;
			bulletShootOwner.Init(m_data.bulletShootDataConfigs[i], m_entity, m_entity);
			if (skill.hasLockTarget)
			{
				bulletShootOwner.skillTargetPosition = skill.lockTargetPosition;
				bulletShootOwner.skillTargetRotation = Quaternion.LookRotation(skill.lockTargetForward);
			}
			else if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
			{
				bulletShootOwner.skillTargetPosition = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.transform.position;
				bulletShootOwner.skillTargetRotation = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.transform.rotation;
			}
			BulletShootManager.CreateBulletShot(bulletShootOwner, m_data.bulletShootDataConfigs[i], new BulletShootManager.BulletSourceInfo
			{
				relatedIndex = subSkillPlayer.skillVerifyInfo.battleIndex,
				sourceId = behaviorIndex,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill
			}, 0, subSkillPlayer.detectTarget);
		}
	}
}
