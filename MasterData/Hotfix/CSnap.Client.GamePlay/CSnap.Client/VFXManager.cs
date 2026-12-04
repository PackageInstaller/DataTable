using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Math;
using CustomGamePlay;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class VFXManager
{
	public delegate void VFXDestroyHandler(long vfxIndex);

	private object listLock = new object();

	private readonly Dictionary<long, VfxTask> _allVFX = new Dictionary<long, VfxTask>(300);

	private readonly Dictionary<int, List<long>> _assetEffectCount = new Dictionary<int, List<long>>(300);

	private List<long> _delayedDestroyList = new List<long>(50);

	private PoolService _poolService;

	public VFXSpawner VfxSpawner;

	private World _world;

	private TBVFXConfig _tbvfxConfig;

	private float _timeScale = 1f;

	private object inSightEntityHashLock = new object();

	private bool isInSightEntityHashDirty;

	private HashSet<uint> _inSightEntitySetWrite = new HashSet<uint>();

	private HashSet<uint> _inSightEntityHashRead = new HashSet<uint>();

	public float TimeScale => _timeScale;

	private HashSet<uint> InSightEntityHashWrite => _inSightEntitySetWrite;

	public HashSet<uint> InSightEntityHashRead => _inSightEntityHashRead;

	public event VFXDestroyHandler OnVFXDestroy;

	public VFXManager(World world, TBVFXConfig tbvfxConfig, PoolService poolService)
	{
		_world = world;
		_tbvfxConfig = tbvfxConfig;
		VfxSpawner = new VFXSpawner(world, tbvfxConfig, poolService, this);
	}

	public IRecycleObject Spawn(World world, VfxTask vfxTask, VFXBaseSpawnParam vfxSpawnParam, TBVFXBean tbvfxBean, string assetName)
	{
		return VfxSpawner.Spawn(world, vfxTask, vfxSpawnParam, tbvfxBean, assetName);
	}

	public IRecycleObject SpawnAsync(World world, VfxTask vfxTask, VFXBaseSpawnParam vfxSpawnParam, string assetName)
	{
		return VfxSpawner.SpawnAsync(world, vfxTask, vfxSpawnParam, assetName);
	}

	public Dictionary<long, VfxTask> GetAllVfx()
	{
		return _allVFX;
	}

	public VfxTask GetReusableVFX(int vfxId, int effectMaxCount)
	{
		if (!_assetEffectCount.TryGetValue(vfxId, out var _))
		{
			_assetEffectCount.Add(vfxId, CollectionPool<List<long>, long>.Get());
		}
		if (_assetEffectCount.get_Item(vfxId).Count > 0 && _assetEffectCount.get_Item(vfxId).Count >= effectMaxCount)
		{
			long num = _assetEffectCount.get_Item(vfxId).get_Item(0);
			VfxTask vfxTask = _allVFX.get_Item(num);
			if (vfxTask.AssetTask != null && vfxTask.VFXBase != null)
			{
				RemoveVFX(num);
				return vfxTask;
			}
		}
		return null;
	}

	public VfxTask AllocationVfxTask(IRecycleObject recycleObject, VFXBase vfxBase, int vFXIndexId, long vfxIndex)
	{
		VfxTask oneObject = CommonObjectPool.Instance().GetOneObject<VfxTask>();
		oneObject.Init(recycleObject, vfxBase, vFXIndexId, vfxIndex);
		AddVFX(oneObject);
		return oneObject;
	}

	public void AddVFX(int vFXIndexId, long vfxIndex, IRecycleObject recycleObject)
	{
		lock (listLock)
		{
			VfxTask oneObject = CommonObjectPool.Instance().GetOneObject<VfxTask>();
			oneObject.Init(recycleObject, null, vFXIndexId, vfxIndex);
			_allVFX.Add(vfxIndex, oneObject);
			if (!_assetEffectCount.ContainsKey(vFXIndexId))
			{
				_assetEffectCount.set_Item(vFXIndexId, new List<long>());
			}
			_assetEffectCount.get_Item(vFXIndexId).Add(vfxIndex);
		}
	}

	public void AddVFX(VFXBaseSpawnParam spawnParam, VfxTask vfxTask)
	{
		lock (listLock)
		{
			_allVFX.Add(spawnParam.VFXIndex, vfxTask);
			if (!_assetEffectCount.ContainsKey(spawnParam.VFXIndexId))
			{
				_assetEffectCount.set_Item(spawnParam.VFXIndexId, new List<long>());
			}
			_assetEffectCount.get_Item(spawnParam.VFXIndexId).Add(spawnParam.VFXIndex);
		}
	}

	public void AddVFX(VfxTask vfxTask)
	{
		lock (listLock)
		{
			_allVFX.Add(vfxTask.VfxIndex, vfxTask);
			if (!_assetEffectCount.ContainsKey(vfxTask.VfxID))
			{
				_assetEffectCount.set_Item(vfxTask.VfxID, new List<long>());
			}
			_assetEffectCount.get_Item(vfxTask.VfxID).Add(vfxTask.VfxIndex);
		}
	}

	public void RemoveVFX(long vfxIndex)
	{
		lock (listLock)
		{
			if (vfxIndex >= 0 && _allVFX.Count > 0 && _allVFX.TryGetValue(vfxIndex, out var value))
			{
				if (_assetEffectCount.TryGetValue(value.VfxID, out var value2))
				{
					value2.Remove(vfxIndex);
				}
				_allVFX.Remove(vfxIndex);
			}
		}
	}

	public VfxTask GetVFX(long vfxIndex)
	{
		if (_allVFX.TryGetValue(vfxIndex, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<int, List<long>> GetActiveVFXCollection()
	{
		return _assetEffectCount;
	}

	public void Update(float deltaTime)
	{
		deltaTime *= _timeScale;
		lock (listLock)
		{
			foreach (long delayedDestroy in _delayedDestroyList)
			{
				if (_allVFX.TryGetValue(delayedDestroy, out var value))
				{
					if (value.VFXBase != null)
					{
						value.VFXBase.CheckResetParent();
					}
					OnVFXDestroy?.Invoke(delayedDestroy);
				}
			}
			_delayedDestroyList.Clear();
			foreach (KeyValuePair<long, VfxTask> item in _allVFX)
			{
				if (item.Value.VFXBase != null && item.Value.VFXBase.VfxIndex > 0)
				{
					if (GameExportDefine.CurrentQuality >= QualityForDevice.Low)
					{
						item.Value.VFXBase.UpdateVFX(deltaTime);
					}
					if (!item.Value.VFXBase.VFXIsActive)
					{
						_delayedDestroyList.Add(item.Key);
					}
				}
			}
		}
	}

	public void UpdateLifeCycles(float deltaTime)
	{
		deltaTime *= _timeScale;
		lock (inSightEntityHashLock)
		{
			if (isInSightEntityHashDirty)
			{
				HashSet<uint> inSightEntitySetWrite = _inSightEntitySetWrite;
				HashSet<uint> inSightEntityHashRead = _inSightEntityHashRead;
				_inSightEntityHashRead = inSightEntitySetWrite;
				_inSightEntitySetWrite = inSightEntityHashRead;
				isInSightEntityHashDirty = false;
			}
		}
		lock (listLock)
		{
			foreach (VfxTask value in _allVFX.Values)
			{
				if (value.ResultState && value.VFXBase != null)
				{
					value.VFXBase.UpdateLifeCycle(deltaTime);
					value.VFXBase.UpdateEntityInsightThread(InSightEntityHashRead);
				}
			}
		}
	}

	public void Execute()
	{
		float num = 1f;
		TimeScaleComponent singletonComponent = _world.GetSingletonComponent<TimeScaleComponent>();
		if (singletonComponent != null)
		{
			num = singletonComponent.TimeScale;
		}
		if (!(math.abs(num - _timeScale) > 0.001f))
		{
			return;
		}
		_timeScale = num;
		lock (listLock)
		{
			foreach (VfxTask value in _allVFX.Values)
			{
				if (value.ResultState && value.VFXBase != null)
				{
					value.VFXBase.SetTimeScale(_timeScale);
				}
			}
		}
	}

	public bool ProcessCoexistVFX(VFXBaseSpawnParam spawnParam, TBVFXBean tbVfxBean, out long outVfxIndex)
	{
		outVfxIndex = -1L;
		if (tbVfxBean.Coexist == 0)
		{
			return true;
		}
		if ((tbVfxBean.Coexist == 1 || tbVfxBean.Coexist == 2) && _assetEffectCount.TryGetValue(tbVfxBean.Id, out var value))
		{
			foreach (long item in value)
			{
				VfxTask vfxTask = _allVFX.get_Item(item);
				if (vfxTask.VFXBase != null && vfxTask.VFXBase.VFXIsActive && vfxTask.VFXBase.ReceiverEntityID == spawnParam.ReceiverEntityId)
				{
					if (tbVfxBean.Coexist == 1)
					{
						vfxTask.VFXBase.ReplayVFX(stop: true);
					}
					return false;
				}
			}
		}
		return true;
	}

	public void UpdateInsightHashSet(HashSet<uint> newInSightEntitySet)
	{
		lock (inSightEntityHashLock)
		{
			InSightEntityHashWrite.Clear();
			InSightEntityHashWrite.UnionWith(newInSightEntitySet);
			isInSightEntityHashDirty = true;
		}
	}

	public void ShutDown()
	{
		List<long> list = new List<long>(_allVFX.Keys.ToList());
		for (int num = list.Count - 1; num >= 0; num--)
		{
			long vfxIndex = list.get_Item(num);
			OnVFXDestroy?.Invoke(vfxIndex);
		}
		_allVFX.Clear();
		_assetEffectCount.Clear();
		_delayedDestroyList.Clear();
	}
}
