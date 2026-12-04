using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

internal class InstantFireBulletEffectSystem : SystemBase, IMonoUpdateSystem, ISystem, IInitializeSystem, ICleanupSystem
{
	private WeaponEffectCue _weaponEffectCue;

	private InstantFireBulletSystem _instantFireBulletSystem;

	private List<ImpactInfo> _impactInfos;

	private const int MAX_TASK_NUM = 10;

	public void Initialize()
	{
		_impactInfos = new List<ImpactInfo>(20);
		_weaponEffectCue = new WeaponEffectCue();
		_instantFireBulletSystem = new InstantFireBulletSystem(GetWorld());
	}

	public void Cleanup()
	{
		_impactInfos.Clear();
		_weaponEffectCue = null;
		_instantFireBulletSystem = null;
	}

	public void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		InstantHitEffectComponent singletonComponent = world.GetSingletonComponent<InstantHitEffectComponent>();
		if (singletonComponent.RequestFireEffects.Count <= 0)
		{
			return;
		}
		int num = math.min(10, singletonComponent.RequestFireEffects.Count);
		for (int i = 0; i < num; i++)
		{
			_impactInfos.Clear();
			InstantHitEvent instantHitEvent = singletonComponent.RequestFireEffects.get_Item(i);
			if (WeaponFireUtil.StartCalcWeaponFire_LineTrace_V2(world, instantHitEvent.WeaponAssetId, instantHitEvent.SourceEntityId, instantHitEvent.ShooterEntityId, instantHitEvent.TeamGroupId, instantHitEvent.TraceOrigin, instantHitEvent.TraceDirection, ref _impactInfos, _instantFireBulletSystem, instantHitEvent.ProjectileId))
			{
				_weaponEffectCue.PlayOneBulletTrackEffectByImpactInfo(world, instantHitEvent, _impactInfos);
			}
			else
			{
				_weaponEffectCue.PlayOneBulletTrackEffectByDir(world, instantHitEvent);
			}
		}
		singletonComponent.RequestFireEffects.RemoveRange(0, num);
	}
}
