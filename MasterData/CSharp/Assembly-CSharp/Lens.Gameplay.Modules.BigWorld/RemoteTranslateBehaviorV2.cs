using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;

namespace Lens.Gameplay.Modules.BigWorld;

public class RemoteTranslateBehaviorV2 : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigTranslateBehaviorV2Data m_data;

	private int lastFrame;

	private bool m_stop;

	private TranslateBehaviorV2Data.ETranslateType m_type;

	private Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.CollidedEventHandler m_collidedEventHandler;

	private bool m_ignoreEntityCollision;

	private int m_collisionType;

	private CapsuleRaycast m_capsuleRaycast;

	private float m_capsuleOffset;

	private int m_reboundCount;

	public override string behaviorName { get; set; } = "TranslateBehaviorV2";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PreFrameUpdate;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigTranslateBehaviorV2Data>();
		m_ignoreEntityCollision = m_data.ignoreEntityCollision;
		m_type = m_data.type;
	}

	public override void Start()
	{
		base.Start();
		if (m_type == TranslateBehaviorV2Data.ETranslateType.FixedDistance || m_type == TranslateBehaviorV2Data.ETranslateType.FollowTarget || m_type == TranslateBehaviorV2Data.ETranslateType.AnimationRootMotion)
		{
			if (m_ignoreEntityCollision)
			{
				m_collisionType = m_entity.GetEntity<AliveEntity>().data.collisionType;
				m_entity.GetEntity<AliveEntity>().data.SetCollisionType(1024);
			}
		}
		else
		{
			if (m_type == TranslateBehaviorV2Data.ETranslateType.Teleportation)
			{
				return;
			}
			if (m_type == TranslateBehaviorV2Data.ETranslateType.MoveTowardsPoint)
			{
				if (m_ignoreEntityCollision)
				{
					m_collisionType = m_entity.GetEntity<AliveEntity>().data.collisionType;
					m_entity.GetEntity<AliveEntity>().data.SetCollisionType(1024);
				}
			}
			else if (m_type != TranslateBehaviorV2Data.ETranslateType.MoveThroughUnit && m_type != TranslateBehaviorV2Data.ETranslateType.RealTimeFollowTarget && m_type == TranslateBehaviorV2Data.ETranslateType.DuangDuangDuangMove && m_ignoreEntityCollision)
			{
				m_collisionType = m_entity.GetEntity<AliveEntity>().data.collisionType;
				m_entity.GetEntity<AliveEntity>().data.SetCollisionType(1024);
			}
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void End()
	{
		base.End();
		if (m_ignoreEntityCollision)
		{
			m_entity.GetEntity<AliveEntity>().data.SetCollisionType(m_collisionType);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
