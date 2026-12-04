#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class VFXAttachHelper
{
	private BaseMeshLoaderLogicSocket _meshLoaderLogicSocket;

	private Entity _ownerEntity;

	private IViewExtend _viewExtend;

	private List<VFXBaseSpawnParam> _cachedInfoList;

	private World _world;

	public void Init(World world, Entity ownerEntity, IViewExtend viewExtend, BaseMeshLoaderLogicSocket loaderLogicSocket)
	{
		_world = world;
		_ownerEntity = ownerEntity;
		_viewExtend = viewExtend;
		_meshLoaderLogicSocket = loaderLogicSocket;
		if (_cachedInfoList != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(_cachedInfoList);
			CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Release(_cachedInfoList);
		}
		_cachedInfoList = CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Get();
	}

	public void ShutDown()
	{
		_world = null;
		_ownerEntity = null;
		_viewExtend = null;
		_meshLoaderLogicSocket = null;
		if (_cachedInfoList != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(_cachedInfoList);
			CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Release(_cachedInfoList);
		}
		_cachedInfoList = null;
	}

	public void DelayAttachEffect()
	{
		if (_meshLoaderLogicSocket == null || _ownerEntity == null || _cachedInfoList == null)
		{
			return;
		}
		for (int num = _cachedInfoList.Count - 1; num >= 0; num--)
		{
			if (ProcessAttachVFXInfo(_cachedInfoList.get_Item(num)) > 0)
			{
				_cachedInfoList.RemoveAt(num);
			}
		}
	}

	public long AttachEffectTo(VFXBaseSpawnParam spawnParam)
	{
		if (_meshLoaderLogicSocket == null || (!_viewExtend.IsMeshLoadComplete() && _cachedInfoList == null))
		{
			Log.Warning($"[Role]{_ownerEntity.ID}  AttachEffectTo return -1 AvatarLoaderLogicSocket == null {_meshLoaderLogicSocket == null}|| cachedInfoList == null {_cachedInfoList == null}");
			return -1L;
		}
		if (string.IsNullOrEmpty(spawnParam.SocketName))
		{
			spawnParam.SocketName = "Root";
		}
		if (!_viewExtend.IsMeshLoadComplete())
		{
			_cachedInfoList.Add(spawnParam);
			return -1L;
		}
		if (_viewExtend.GetTransformSocket(spawnParam.SocketName) == null)
		{
			_cachedInfoList.Add(spawnParam);
			return -1L;
		}
		return ProcessAttachVFXInfo(spawnParam);
	}

	private long ProcessAttachVFXInfo(VFXBaseSpawnParam spawnParam)
	{
		if (!_viewExtend.IsMeshLoadComplete())
		{
			return -1L;
		}
		Transform transformSocket = _viewExtend.GetTransformSocket(spawnParam.SocketName);
		if (transformSocket == null)
		{
			LogErrorForMissingTransform(spawnParam.SocketName);
			return -1L;
		}
		return AttachEffectTo(spawnParam, transformSocket);
	}

	public long AttachEffectTo(VFXBaseSpawnParam spawnParam, Transform targetTransform)
	{
		if (!_viewExtend.IsMeshLoadComplete())
		{
			return -1L;
		}
		if (targetTransform == null)
		{
			LogErrorForMissingTransform(spawnParam.SocketName);
			return -1L;
		}
		Action<IVFX> action = (IVFX vfxObj) =>
		{
			VFXBase vFXBase = (VFXBase)vfxObj;
			if (spawnParam.IsNeedParentSocket)
			{
				Transform transform = vFXBase.transform;
				transform.parent = targetTransform;
				Vector3 localPosition = Matrix4x4.Scale(targetTransform.lossyScale).inverse.MultiplyPoint(spawnParam.BiasPosition.ToVector3());
				transform.localPosition = localPosition;
				transform.localRotation = Quaternion.identity;
			}
			else
			{
				Transform transform2 = vFXBase.transform;
				TransformRotationComponent component = _ownerEntity.GetComponent<TransformRotationComponent, Game>();
				Vector3 vector;
				Vector3 vector2;
				Vector3 vector3;
				if (component != null)
				{
					quaternion q = quaternion.Euler(math.radians(component.LogicRotation));
					vector = math.mul(q, float3.forward).ToVector3();
					vector2 = math.mul(q, float3.up).ToVector3();
					vector3 = math.mul(q, float3.right).ToVector3();
				}
				else
				{
					vector = targetTransform.forward;
					vector2 = targetTransform.up;
					vector3 = targetTransform.right;
				}
				transform2.position = targetTransform.position + vector3 * spawnParam.BiasPosition.x + vector2 * spawnParam.BiasPosition.y + vector * spawnParam.BiasPosition.z;
				transform2.rotation = Quaternion.identity;
			}
		};
		spawnParam.CompletedAction += action;
		return VFXUtils.SpawnAsyncVFX(_world, spawnParam);
	}

	private void LogErrorForMissingTransform(string socketName)
	{
	}
}
