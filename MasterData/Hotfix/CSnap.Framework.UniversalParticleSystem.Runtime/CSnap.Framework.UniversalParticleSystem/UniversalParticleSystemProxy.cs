using System.Collections.Generic;
using CSnap.Framework.PrefabPool;
using UnityEngine;
using UnityEngine.Pool;

namespace CSnap.Framework.UniversalParticleSystem;

[DisallowMultipleComponent]
public class UniversalParticleSystemProxy : MonoBehaviour
{
	private const string UNIVERSAL_PARTICLE_SYSTEM_PREFAB_PATH = "Assets/Test/UniversalParticleSystem.prefab";

	public TextAsset bin;

	public int[] offsets;

	public bool[] subEmitters;

	public ParticleSystemSerializationContext[] contexts;

	public Matrix4x4[] localMatrices;

	private List<ParticleSystem> _particleSystems;

	private bool _initialized;

	private static Dictionary<int, byte[]> _binBytesCache = new Dictionary<int, byte[]>(256);

	public List<ParticleSystem> ParticleSystems => _particleSystems;

	public bool Initialized => _initialized;

	public static void ClearBinBytesCache()
	{
		_binBytesCache.Clear();
	}

	public void Setup(IObjectPool pool)
	{
		int num = offsets?.Length ?? 0;
		if (num != 0)
		{
			_particleSystems = CollectionPool<List<ParticleSystem>, ParticleSystem>.Get();
			int hashCode = bin.GetHashCode();
			if (!_binBytesCache.TryGetValue(hashCode, out var value))
			{
				value = bin.bytes;
				_binBytesCache.Add(hashCode, value);
			}
			NativeByteReader nativeByteReader = GenericPool<NativeByteReader>.Get();
			nativeByteReader.Init(value);
			for (int i = 0; i < num; i++)
			{
				SpawnParticleSystem(nativeByteReader, i, pool);
			}
			nativeByteReader.Dispose();
			GenericPool<NativeByteReader>.Release(nativeByteReader);
			_initialized = true;
		}
	}

	public void Cleanup(IObjectPool pool)
	{
		_initialized = false;
		foreach (ParticleSystem particleSystem in _particleSystems)
		{
			particleSystem.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			pool.Release(particleSystem.gameObject);
		}
		if (_particleSystems != null)
		{
			CollectionPool<List<ParticleSystem>, ParticleSystem>.Release(_particleSystems);
			_particleSystems = null;
		}
	}

	internal bool TryGetParticleSystem(int index, out ParticleSystem ps)
	{
		if (index >= _particleSystems.Count)
		{
			ps = null;
			return false;
		}
		ps = _particleSystems.get_Item(index);
		return true;
	}

	private void SpawnParticleSystem(NativeByteReader reader, int index, IObjectPool pool)
	{
		ParticleSystem component = pool.Spawn("Assets/Test/UniversalParticleSystem.prefab", null).GetGameObject().GetComponent<ParticleSystem>();
		component.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
		reader.Seek(offsets[index]);
		component.Read(reader, index, this);
		_particleSystems.Add(component);
	}
}
