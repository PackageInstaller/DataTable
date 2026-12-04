using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class BaseVFXFactory : IVFXFactory
{
	private VFXManager _vfxManager;

	private VFXLimiter _vfxLimiter;

	private IPbConfigService _pbConfigService;

	private TBVFXConfig _tbvfxConfig;

	private int _spawnedCountThisFrame;

	private World _world;

	public void Initialize(World world, PoolService poolService, IPbConfigService pbConfigService)
	{
		_world = world;
		_pbConfigService = pbConfigService;
		_tbvfxConfig = pbConfigService.GetTables().TBVFXConfig;
		_vfxManager = new VFXManager(world, _tbvfxConfig, poolService);
		_vfxManager.OnVFXDestroy += OnDeSpawnVFX;
		_vfxLimiter = new VFXLimiter();
	}

	public Dictionary<long, VfxTask> GetAllVfx()
	{
		return _vfxManager.GetAllVfx();
	}

	public Dictionary<int, List<long>> GetActiveVFXCollection()
	{
		return _vfxManager.GetActiveVFXCollection();
	}

	private long SpawnVFXInternal(World world, VFXBaseSpawnParam vfxSpawnParam, bool isAsync)
	{
		long num = -1L;
		int vFXIndexId = vfxSpawnParam.VFXIndexId;
		TBVFXBean tBVFXBean = _tbvfxConfig.Get(vfxSpawnParam.VFXIndexId);
		if (tBVFXBean == null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref vfxSpawnParam);
			return num;
		}
		if (!_vfxManager.ProcessCoexistVFX(vfxSpawnParam, tBVFXBean, out var outVfxIndex))
		{
			CommonObjectPool.Instance().RecycleToPool(ref vfxSpawnParam);
			return outVfxIndex;
		}
		if (_vfxLimiter.CanSpawnVFX(world, vfxSpawnParam, _spawnedCountThisFrame, tBVFXBean))
		{
			num = (vfxSpawnParam.VFXIndex = IdFactory.GetId());
			int effectMaxCount = _vfxLimiter.GetEffectMaxCount(tBVFXBean);
			VfxTask reusableVFX = _vfxManager.GetReusableVFX(vfxSpawnParam.VFXIndexId, effectMaxCount);
			if (reusableVFX != null)
			{
				if (!(reusableVFX.VFXBase == null))
				{
					reusableVFX.VFXBase.OnDespawn();
					_vfxManager.VfxSpawner.SetupVFX(world, reusableVFX.VFXBase, vfxSpawnParam);
					reusableVFX.VFXBase.ReplayVFX();
					_vfxManager.AddVFX(vfxSpawnParam, reusableVFX);
					_spawnedCountThisFrame++;
					CommonObjectPool.Instance().RecycleToPool(ref vfxSpawnParam);
					return num;
				}
				OnDeSpawnVFX(reusableVFX.VfxIndex);
			}
			if (!string.IsNullOrEmpty(tBVFXBean.AssetName))
			{
				IRecycleObject recycleObject = null;
				reusableVFX = _vfxManager.AllocationVfxTask(recycleObject, null, vFXIndexId, num);
				if (isAsync)
				{
					_vfxManager.SpawnAsync(world, reusableVFX, vfxSpawnParam, tBVFXBean.AssetName);
				}
				else
				{
					_vfxManager.Spawn(world, reusableVFX, vfxSpawnParam, tBVFXBean, tBVFXBean.AssetName);
					CommonObjectPool.Instance().RecycleToPool(ref vfxSpawnParam);
				}
				_spawnedCountThisFrame++;
			}
		}
		return num;
	}

	public virtual long SpawnVFX(World world, VFXBaseSpawnParam vfxSpawnParam)
	{
		return SpawnVFXInternal(world, vfxSpawnParam, isAsync: false);
	}

	public virtual long SpawnAsync(World world, VFXBaseSpawnParam vfxSpawnParam)
	{
		return SpawnVFXInternal(world, vfxSpawnParam, isAsync: true);
	}

	private void OnDeSpawnVFX(long vfxIndex)
	{
		DeSpawnVFX(_world, vfxIndex);
	}

	public virtual void DeSpawnVFX(World world, long vfxIndex)
	{
		if (_vfxManager != null)
		{
			VfxTask obj = _vfxManager.GetVFX(vfxIndex);
			if (obj != null)
			{
				_vfxManager.RemoveVFX(vfxIndex);
				_vfxManager.VfxSpawner.DeSpawn(_world, obj.AssetTask);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
	}

	public VfxTask GetVFX(long vfxIndex)
	{
		return _vfxManager.GetVFX(vfxIndex);
	}

	public virtual void Update(float deltaTime)
	{
		_vfxManager.Update(deltaTime);
		_spawnedCountThisFrame = 0;
	}

	public void Execute()
	{
		_vfxManager.Execute();
	}

	public void UpdateVFXsLifeCycle(float deltaTime)
	{
		_vfxManager.UpdateLifeCycles(deltaTime);
	}

	public void ShutDown()
	{
		_vfxManager.ShutDown();
		_vfxLimiter.Clear();
	}

	public void UpdateInsightHashSet(HashSet<uint> newInSightEntitySet)
	{
		_vfxManager.UpdateInsightHashSet(newInSightEntitySet);
	}
}
