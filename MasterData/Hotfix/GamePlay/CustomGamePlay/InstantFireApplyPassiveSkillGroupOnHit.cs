#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[InstantFireBehaviorType(EInstantFireBehaviorType.EInstantBulletOnHit, 6)]
public class InstantFireApplyPassiveSkillGroupOnHit : InstantFireOnHitBehaviorBase
{
	public int PassiveGroupId;

	public float Rate;

	protected override void OnReset()
	{
		PassiveGroupId = 0;
		Rate = 0f;
	}

	public override void AnalysisParam(InstantFireBullet instantFireBullet, List<int> paramA, List<int> paramB, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		PassiveGroupId = paramA[0];
		Rate = ((paramA.Count > 1) ? ((float)paramA[1] * 0.001f) : 1f);
	}

	public override FInstantFireOnHitResult DoHit()
	{
		if (Bullet == null)
		{
			Log.Error("[InstantFireBullet] Bullet == null");
			return default;
		}
		if (World.GetEntity(Bullet.OwnerEntityId).IsAutonomousEntity(World))
		{
			Entity entity = World.GetEntity(Bullet.HitResults[0].HitEntityId);
			if (entity != null && entity.HasTag(36) && RandomUtil.worldRandomFloat(0f, 1f) < Rate)
			{
				PassiveSkillUtils.AddPassiveSkill_ClientRequest(World, World.GetEntity(entity.ID), World.GetEntity(Bullet.CasterEntityId), PassiveGroupId, default);
			}
		}
		return new FInstantFireOnHitResult
		{
			bIsNeedDestroyThisHit = true,
			bIsInterruptOnHit = false
		};
	}
}
