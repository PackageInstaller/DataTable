using System;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using UnityEngine;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class VFXSpawner
{
	private PoolService _poolService;

	private World _world;

	private TBVFXConfig _tbvfxConfig;

	private VFXManager _vfxManager;

	private Action<GameObject, object> SpawnAsyncCompletedAction;

	public VFXSpawner(World world, TBVFXConfig tbvfxConfig, PoolService poolService, VFXManager vfxManager)
	{
		_world = world;
		_tbvfxConfig = tbvfxConfig;
		_poolService = poolService;
		_vfxManager = vfxManager;
		SpawnAsyncCompletedAction = AfterLoadAsset;
	}

	public IRecycleObject Spawn(World world, VfxTask vfxTask, VFXBaseSpawnParam vfxSpawnParam, TBVFXBean vfxBean, string assetName)
	{
		IRecycleObject recycleObject = _poolService.GetDefault().Spawn(assetName, null, worldPositionStays: false, RecycleType.OutScreen);
		GameObject gameObject = recycleObject.GetGameObject();
		if (gameObject == null)
		{
			return null;
		}
		VFXBase orAddVFXComponent = GetOrAddVFXComponent(gameObject);
		orAddVFXComponent.VFXBean = vfxBean;
		SetupVFX(world, orAddVFXComponent, vfxSpawnParam);
		vfxTask.VFXBase = orAddVFXComponent;
		vfxTask.AssetTask = recycleObject;
		vfxSpawnParam.InvokeCompletionEvent(orAddVFXComponent);
		return recycleObject;
	}

	public IRecycleObject SpawnAsync(World world, VfxTask vfxTask, VFXBaseSpawnParam vfxSpawnParam, string assetName)
	{
		return vfxTask.AssetTask = _poolService.GetDefault().SpawnAsync(assetName, SpawnAsyncCompletedAction, vfxSpawnParam, null, worldPositionStays: false, RecycleType.OutScreen);
	}

	private void AfterLoadAsset(GameObject go, object param)
	{
		if (!(go != null))
		{
			return;
		}
		VFXBaseSpawnParam obj = param as VFXBaseSpawnParam;
		if (obj != null)
		{
			VFXBase orAddVFXComponent = GetOrAddVFXComponent(go);
			orAddVFXComponent.VFXBean = _tbvfxConfig.Get(obj.VFXIndexId);
			SetupVFX(_world, orAddVFXComponent, obj);
			VfxTask vFX = _vfxManager.GetVFX(obj.VFXIndex);
			if (vFX != null)
			{
				vFX.VFXBase = orAddVFXComponent;
				obj.InvokeCompletionEvent(orAddVFXComponent);
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}

	public void DeSpawn(World world, IRecycleObject vfx)
	{
		_poolService.GetDefault().Release(vfx);
	}

	private VFXBase GetOrAddVFXComponent(GameObject vfxObject)
	{
		if (!vfxObject.TryGetComponent<VFXBase>(out var component))
		{
			return vfxObject.AddComponent<VFXBase>();
		}
		return component;
	}

	public void SetupVFX(World world, VFXBase vfx, VFXBaseSpawnParam vfxSpawnParam)
	{
		vfx.InitVFXParam(world, vfxSpawnParam, vfxSpawnParam.VFXIndex);
		vfx.PoolRootParent = vfx.transform.parent;
		if (_vfxManager != null)
		{
			vfx.SetTimeScale(_vfxManager.TimeScale);
		}
		if (vfxSpawnParam.Parent != null)
		{
			vfx.transform.SetParent(vfxSpawnParam.Parent);
			vfx.LocalScale = vfxSpawnParam.Scale.ToVector3();
			vfx.LocalPosition = vfxSpawnParam.BiasPosition.ToVector3();
			vfx.LocalRotation = vfxSpawnParam.BiasRotation.ToQuaternion();
		}
	}
}
