using System.Collections.Generic;
using CSnap.Framework.PrefabPool;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace CSnap.Framework.UniversalParticleSystem;

public class UniversalParticleSystemScheduler
{
	private BatchSetTransformJob _updateTransformJob;

	private JobHandle _updateTransformJobHandle;

	private TransformAccessArray _universalPSTransformsAccessArray;

	private Dictionary<int, int> _universalPS2AccessArrayIndexDict;

	private Dictionary<int, Matrix4x4> _universalPS2LocalMatrixDict;

	private NativeArray<Vector3> _positions;

	private NativeArray<Quaternion> _rotations;

	private NativeArray<Vector3> _scales;

	private Dictionary<int, UniversalParticleSystemProxy> _universalParticleSystem2ProxyDict;

	private const int DEFAULT_ARRAY_CAPACITY = 512;

	public void Init()
	{
		_universalPSTransformsAccessArray = new TransformAccessArray(512);
		_positions = new NativeArray<Vector3>(512, Allocator.Persistent);
		_rotations = new NativeArray<Quaternion>(512, Allocator.Persistent);
		_scales = new NativeArray<Vector3>(512, Allocator.Persistent);
		_universalPS2AccessArrayIndexDict = new Dictionary<int, int>(512);
		_universalParticleSystem2ProxyDict = new Dictionary<int, UniversalParticleSystemProxy>(512);
		_universalPS2LocalMatrixDict = new Dictionary<int, Matrix4x4>(512);
	}

	public void Dispose()
	{
		if (_universalPSTransformsAccessArray.isCreated)
		{
			_universalPSTransformsAccessArray.Dispose();
		}
		if (_positions.IsCreated)
		{
			_positions.Dispose();
		}
		if (_rotations.IsCreated)
		{
			_rotations.Dispose();
		}
		if (_scales.IsCreated)
		{
			_scales.Dispose();
		}
		_universalPS2AccessArrayIndexDict.Clear();
		_universalParticleSystem2ProxyDict.Clear();
		_universalPS2LocalMatrixDict.Clear();
	}

	public void Tick()
	{
		if (_updateTransformJobHandle.IsCompleted)
		{
			GetProxyTransforms();
			ScheduleUpdateTransformJob();
		}
	}

	public void AddProxy(UniversalParticleSystemProxy proxy, IObjectPool pool)
	{
		if (proxy.Initialized)
		{
			return;
		}
		proxy.Setup(pool);
		for (int i = 0; i < proxy.ParticleSystems.Count; i++)
		{
			if (!proxy.subEmitters[i])
			{
				ParticleSystem particleSystem = proxy.ParticleSystems.get_Item(i);
				Matrix4x4 value = proxy.localMatrices[i];
				int length = _universalPSTransformsAccessArray.length;
				int hashCode = particleSystem.transform.GetHashCode();
				_universalPSTransformsAccessArray.Add(particleSystem.transform);
				_universalPS2AccessArrayIndexDict.Add(hashCode, length);
				_universalPS2LocalMatrixDict.Add(hashCode, value);
				_universalParticleSystem2ProxyDict.Add(hashCode, proxy);
			}
		}
	}

	public void RemoveProxy(UniversalParticleSystemProxy proxy, IObjectPool pool)
	{
		if (!proxy.Initialized)
		{
			return;
		}
		for (int i = 0; i < proxy.ParticleSystems.Count; i++)
		{
			if (proxy.subEmitters[i])
			{
				continue;
			}
			int hashCode = proxy.ParticleSystems.get_Item(i).transform.GetHashCode();
			if (_universalPS2AccessArrayIndexDict.Remove(hashCode, out var value))
			{
				_universalPSTransformsAccessArray.RemoveAtSwapBack(value);
				int hashCode2 = _universalPSTransformsAccessArray.get_Item(value).GetHashCode();
				if (value == _universalPSTransformsAccessArray.length - 1)
				{
					_universalPS2AccessArrayIndexDict.Remove(hashCode2);
				}
				else
				{
					_universalPS2AccessArrayIndexDict.set_Item(hashCode2, value);
				}
			}
			_universalParticleSystem2ProxyDict.Remove(hashCode);
			_universalPS2LocalMatrixDict.Remove(hashCode);
		}
		proxy.Cleanup(pool);
	}

	private void GetProxyTransforms()
	{
		for (int i = 0; i < _universalPSTransformsAccessArray.length; i++)
		{
			int hashCode = _universalPSTransformsAccessArray.get_Item(i).GetHashCode();
			if (_universalParticleSystem2ProxyDict.TryGetValue(hashCode, out var value) && _universalPS2LocalMatrixDict.TryGetValue(hashCode, out var value2))
			{
				Matrix4x4 matrix4x = value.transform.localToWorldMatrix * value2;
				_positions.set_Item(i, (Vector3)matrix4x.GetColumn(3));
				_rotations.set_Item(i, matrix4x.rotation);
				_scales.set_Item(i, matrix4x.lossyScale);
			}
		}
	}

	private void ScheduleUpdateTransformJob()
	{
		_updateTransformJob = new BatchSetTransformJob
		{
			positions = _positions,
			rotations = _rotations,
			scales = _scales
		};
		_updateTransformJobHandle = _updateTransformJob.Schedule(_universalPSTransformsAccessArray);
		_updateTransformJobHandle.Complete();
	}
}
