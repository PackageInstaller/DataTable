using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class RemoteSpecialStateBehavior : SkillBehaviorBase
{
	private ConfigSpecialStateBehaviorData m_data;

	private EntityHandle m_entity;

	private SpecialStateBehaviorData.ESpecialStateBehaviorType m_specialStateType;

	private int intParam;

	private int m_forceId = -1;

	private int m_collisionType;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "SpecialStateBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigSpecialStateBehaviorData>();
		m_specialStateType = SpecialStateBehaviorData.ESpecialStateBehaviorType.Immune;
		m_specialStateType = m_data.specialStateType;
		intParam = m_data.intParam;
		m_forceId = -1;
	}

	public override void Start()
	{
		base.Start();
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCollision)
		{
			m_collisionType = m_entity.GetEntity<AliveEntity>().data.collisionType;
			m_entity.GetEntity<AliveEntity>().data.SetCollisionType(1024);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideModel)
		{
			m_entity.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SpecialStateBehavior, EEffectHiddenType.ModelHidden);
			return;
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForbiddenBoneShake)
		{
			using (ForbiddenBoneShake forbiddenBoneShake = ClassManager.Get<ForbiddenBoneShake>())
			{
				forbiddenBoneShake.forbiddenBodyPart = intParam;
				forbiddenBoneShake.active = true;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ForbiddenBoneShake, forbiddenBoneShake);
				return;
			}
		}
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ChangeMeshActive)
		{
			List<string> list = AzurCollectionPool<List<string>, string>.Get();
			List<string> list2 = AzurCollectionPool<List<string>, string>.Get();
			list2.AddRange(m_data.stringParam.Split('|'));
			PresentationUtility.SyncSetPrefabEffectActive(m_entity, m_data.boolParam, list, list2);
			AzurCollectionPool<List<string>, string>.Release(list);
			AzurCollectionPool<List<string>, string>.Release(list2);
		}
	}

	public override void End()
	{
		base.End();
		if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.IgnoreCollision)
		{
			m_entity.GetEntity<AliveEntity>().data.SetCollisionType(m_collisionType);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.HideModel)
		{
			m_entity.GetEntity<AliveEntity>().SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.SpecialStateBehavior, EEffectHiddenType.ModelHidden);
		}
		else if (m_specialStateType == SpecialStateBehaviorData.ESpecialStateBehaviorType.ForbiddenBoneShake)
		{
			using (ForbiddenBoneShake forbiddenBoneShake = ClassManager.Get<ForbiddenBoneShake>())
			{
				forbiddenBoneShake.forbiddenBodyPart = intParam;
				forbiddenBoneShake.active = false;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ForbiddenBoneShake, forbiddenBoneShake);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
	}
}
