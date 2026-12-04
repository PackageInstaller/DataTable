using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Performance;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class VFXService : IVFXService, IService, IUpdateableService, IExecuteableService
{
	private readonly BaseVFXFactory _vfxFactory = new BaseVFXFactory();

	private CullingGroupManager _cullingGroupManager;

	private readonly int[] _resultIndexes = new int[256];

	private World _world;

	private Action<IVFX> SpawnAsyncCompletedAction;

	public EServiceType ServiceType => World.GetServiceType("VFXService");

	public Dictionary<long, VfxTask> AllVFX => _vfxFactory.GetAllVfx();

	public Dictionary<int, List<long>> AllActiveVFX => _vfxFactory.GetActiveVFXCollection();

	public VFXService(World world, PoolService poolService, IPbConfigService pbConfigService)
	{
		_world = world;
		_vfxFactory.Initialize(world, poolService, pbConfigService);
	}

	public void Initialize()
	{
		IdFactory.Reset();
		SetupCullingGroup();
		for (int i = 0; i < 300; i++)
		{
			VfxTask obj = new VfxTask();
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		for (int j = 0; j < 200; j++)
		{
			GenericPool<MaterialPropertyBlock>.Release(new MaterialPropertyBlock());
		}
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		VFXBase.DetachAllFromPlayer();
		_vfxFactory.ShutDown();
		TearDownCullingGroup();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public void Update(float deltaTime)
	{
		_vfxFactory.Update(deltaTime);
	}

	public void UpdateVFXsLifeCycle(float deltaTime)
	{
		_vfxFactory.UpdateVFXsLifeCycle(deltaTime);
	}

	public void Execute(float deltaTime)
	{
		_vfxFactory.Execute();
	}

	private void OnPerformanceCheck()
	{
		int curVfxParticleSystemLimitCount = MonoSingleton<QualityManager>.Instance.CurVfxParticleSystemLimitCount;
		int curVfxParticleLimitCount = MonoSingleton<QualityManager>.Instance.CurVfxParticleLimitCount;
		if (curVfxParticleSystemLimitCount < 0 && curVfxParticleLimitCount < 0)
		{
			return;
		}
		int allVisibleParticleSystemCount = VFXBase.AllVisibleParticleSystemCount;
		int num = VFXBase.AllVisibleParticleCount;
		int num2 = 0;
		int num3 = allVisibleParticleSystemCount - curVfxParticleSystemLimitCount;
		if (num3 > 0)
		{
			for (int num4 = 3; num4 >= 0; num4--)
			{
				num2 = num4;
				int num5 = _cullingGroupManager.QueryIndices(CullingGroupType.VFX, visible: true, num4, _resultIndexes);
				for (int i = 0; i < num5; i++)
				{
					int index = _resultIndexes[i];
					if (_cullingGroupManager.GetElement(CullingGroupType.VFX, index) is VFXBase vFXBase && (vFXBase.cullingPriority & VFXBase.CullingPriority.IgnoreQualityCulling) == 0)
					{
						vFXBase.ForceMarkInactive();
						num3--;
						num -= vFXBase.VisibleParticleCount;
						if (num3 == 0)
						{
							break;
						}
					}
				}
				if (num3 == 0)
				{
					break;
				}
			}
		}
		int num6 = num - curVfxParticleLimitCount;
		if (num6 <= 0)
		{
			return;
		}
		int num7 = num2;
		while (num7 >= 0)
		{
			int num8 = _cullingGroupManager.QueryIndices(CullingGroupType.VFX, visible: true, num7, _resultIndexes);
			for (int j = 0; j < num8; j++)
			{
				int index2 = _resultIndexes[j];
				if (_cullingGroupManager.GetElement(CullingGroupType.VFX, index2) is VFXBase vFXBase2)
				{
					vFXBase2.ForceMarkInactive();
					num6 -= vFXBase2.VisibleParticleCount;
					if (num6 <= 0)
					{
						break;
					}
				}
			}
			if (num6 > 0)
			{
				num7--;
				continue;
			}
			break;
		}
	}

	public long SpawnVFX(World world, VFXBaseSpawnParam vfxSpawnParam)
	{
		return _vfxFactory.SpawnVFX(world, vfxSpawnParam);
	}

	public long SpawnAsyncVFX(World world, VFXBaseSpawnParam vfxSpawnParam)
	{
		vfxSpawnParam.CompletedAction += SpawnAsyncCompletedAction;
		return _vfxFactory.SpawnAsync(world, vfxSpawnParam);
	}

	public void DeSpawnVFX(World world, long vfxIndex)
	{
		_vfxFactory.DeSpawnVFX(world, vfxIndex);
	}

	public IVFX GetVFX(World world, long vfxIndex)
	{
		VfxTask vFX = _vfxFactory.GetVFX(vfxIndex);
		if (vFX != null && vFX.VFXBase != null)
		{
			return vFX.VFXBase;
		}
		return null;
	}

	public void PreloadVFX()
	{
	}

	private void SetupCullingGroup()
	{
		Camera main = Camera.main;
		_cullingGroupManager = MonoSingleton<CullingGroupManager>.Instance;
		_cullingGroupManager.SetupCullingGroup(CullingGroupType.VFX, main, main.transform);
	}

	private void TearDownCullingGroup()
	{
		_cullingGroupManager.TearDownCullingGroup(CullingGroupType.VFX);
	}

	public void UpdateInsightHashSet(HashSet<uint> newInSightEntitySet)
	{
		_vfxFactory.UpdateInsightHashSet(newInSightEntitySet);
	}
}
