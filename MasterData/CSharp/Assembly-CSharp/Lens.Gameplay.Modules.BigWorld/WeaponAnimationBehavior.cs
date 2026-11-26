using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(30)]
public class WeaponAnimationBehavior : SkillBehaviorBase
{
	private ConfigWeaponAnimationBehaviorData m_data;

	private string m_animationName;

	private MyQuaternion m_startRotation;

	private EntityHandle m_entity;

	private int m_startFrame;

	private WeaponFollow m_weaponFollow;

	private float m_playSpeed;

	private bool m_segmentedAnimation;

	private string m_moveDirX = "MoveDirX";

	private string m_moveDirZ = "MoveDirZ";

	private AnimatorCullingMode m_cullingMode;

	public override string behaviorName { get; set; } = "WeaponAnimationBehavior";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigWeaponAnimationBehaviorData>();
		m_entity = entity;
		m_animationName = m_data.selectedStateName;
		m_startFrame = m_data.aniStartFrame;
		m_playSpeed = m_data.aniPlaySpeed;
		m_segmentedAnimation = m_data.segmentedAnimation;
		m_playSpeed = (m_segmentedAnimation ? m_playSpeed : 1f);
	}

	public override void Start()
	{
		base.Start();
		EEntityType entityType = m_entity.GetEntity<AliveEntity>().data.entityType;
		if (entityType == EEntityType.Hero || entityType == EEntityType.Monster)
		{
			int num = 0;
			if (entityType == EEntityType.Hero)
			{
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				num = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(entity.data.UUID, entity.data.configId)).weaponDefault;
			}
			else if (m_entity.GetEntity<AliveEntity>().data is MonsterData { config: var config })
			{
				num = config.weaponDefault;
			}
			if (num > 0)
			{
				string weaponAvatar = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(num).GetAvatar().get_Item(m_data.weaponIndex - 1)
					.get_Item(0);
				m_weaponFollow = m_entity.GetEntity<AliveEntity>().GetSystem<WeaponSystem>().GetWeaponAnimator(weaponAvatar);
			}
		}
		if (m_weaponFollow?.weaponAnimator == null)
		{
			return;
		}
		if (m_segmentedAnimation)
		{
			if (m_startFrame == 0)
			{
				m_weaponFollow.weaponAnimator.CrossFadeInFixedTime(m_animationName, (float)m_data.fadeTime / 1000f, -1, (float)m_startFrame / (float)m_data.defaultAniLength);
			}
			else
			{
				m_weaponFollow.weaponAnimator.Play(m_animationName, -1, (float)m_startFrame / (float)m_data.defaultAniLength);
			}
		}
		else
		{
			m_weaponFollow.weaponAnimator.CrossFadeInFixedTime(m_animationName, (float)m_data.fadeTime / 1000f);
		}
		m_cullingMode = m_weaponFollow.weaponAnimator.cullingMode;
		m_weaponFollow.weaponAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		m_weaponFollow.LockWeaponAnimation(flag: true);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		m_entity.GetEntity<AliveEntity>().data.animator.speed = m_playSpeed;
	}

	public override void End()
	{
		base.End();
		m_weaponFollow.LockWeaponAnimation(flag: false);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		m_weaponFollow?.LockWeaponAnimation(flag: false);
		m_weaponFollow = null;
	}
}
