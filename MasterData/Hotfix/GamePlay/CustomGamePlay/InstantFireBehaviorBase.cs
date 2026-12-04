#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class InstantFireBehaviorBase : IResetable
{
	public InstantFireBullet Bullet;

	public World World;

	public void Init(World world, InstantFireBullet instantFireBullet, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		if (instantFireBullet == null)
		{
			Log.Error("[InstantFireBullet] instantFireBullet == null");
			return;
		}
		Bullet = instantFireBullet;
		World = world;
		OnInit(instantFireBullet, ref fInstantFireBulletModel);
	}

	protected virtual void OnInit(InstantFireBullet instantFireBullet, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
	}

	public virtual void InitPostAnalysisParam(World world, InstantFireBullet instantFireBullet, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		OnInitPostAnalysisParam(instantFireBullet, ref fInstantFireBulletModel);
	}

	protected virtual void OnInitPostAnalysisParam(InstantFireBullet instantFireBullet, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
	}

	public void Reset()
	{
		Bullet = null;
		World = null;
		OnReset();
	}

	protected abstract void OnReset();

	public abstract void AnalysisParam(InstantFireBullet instantFireBullet, List<int> paramA, List<int> paramB, ref FInstantFireBulletModel fInstantFireBulletModel);
}
