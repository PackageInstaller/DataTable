using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudBlock : MonoBehaviour, IBlock
{
	private const string HUD_PREFAB_PATH = "Program/HudMsg/pre_hudMsgRoot.prefab";

	private AssetOperation m_petOperation;

	private LruGameObjectPool<HudComponent> m_hudPool = new LruGameObjectPool<HudComponent>();

	private static int m_idGenerator;

	private Dictionary<int, HudComponent> m_AllHudComponents = new Dictionary<int, HudComponent>();

	private HashSet<int> m_ActiveCompIds = new HashSet<int>();

	private HashSet<int> m_ActiveDirty = new HashSet<int>();

	private List<HashSet<int>> m_updateBatches = new List<HashSet<int>>();

	private const int BatchesCount = 10;

	private HashSet<string> lockMap = new HashSet<string>();

	void IBlock.Initialize()
	{
		m_petOperation = AssetManager.Instance.LoadAssetSync<GameObject>("Program/HudMsg/pre_hudMsgRoot.prefab", EAssetOperationModule.UI);
		GameObject asset = m_petOperation.GetAsset<GameObject>();
		if (asset != null)
		{
			m_hudPool.Init(asset, transform, PoolConst.LruStrategy.SlowReact);
		}
		m_updateBatches.Clear();
		for (int i = 0; i < 10; i++)
		{
			m_updateBatches.Add(new HashSet<int>());
		}
	}

	void IBlock.OnStart()
	{
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	void IBlock.OnReset()
	{
		foreach (HashSet<int> updateBatch in m_updateBatches)
		{
			updateBatch.Clear();
		}
		m_ActiveDirty.Clear();
		RecycleAllHud();
		m_hudPool.Dispose();
		lockMap.Clear();
		gameObject.SetActive(value: true);
	}

	void IBlock.Dispose()
	{
		foreach (HashSet<int> updateBatch in m_updateBatches)
		{
			updateBatch.Clear();
		}
		m_ActiveDirty.Clear();
		RecycleAllHud();
		m_hudPool.Dispose();
		if (m_petOperation.IsValid)
		{
			m_petOperation.Dispose();
		}
		lockMap.Clear();
		gameObject.SetActive(value: true);
	}

	public HudComponent RegisterHudComponent(EntityHandle unit)
	{
		HudComponent hudComponent = m_hudPool.Get();
		m_idGenerator++;
		hudComponent.Initialize(unit, m_idGenerator);
		hudComponent.onActiveChange = (Action<bool, int>)Delegate.Combine(hudComponent.onActiveChange, new Action<bool, int>(OnCompActiveChange));
		m_AllHudComponents.Add(hudComponent.Uuid, hudComponent);
		m_ActiveCompIds.Add(hudComponent.Uuid);
		AddToBatch(hudComponent);
		hudComponent.DoCulling();
		return hudComponent;
	}

	public void UnregisterHudComponent(HudComponent hudComponent)
	{
		if (!(hudComponent == null))
		{
			m_AllHudComponents.Remove(hudComponent.Uuid);
			m_ActiveCompIds.Remove(hudComponent.Uuid);
			RemoveFromBatch(hudComponent);
			m_hudPool.Free(hudComponent);
		}
	}

	private void AddToBatch(HudComponent hudComponent)
	{
		int num = 0;
		int num2 = int.MaxValue;
		for (int i = 0; i < m_updateBatches.Count; i++)
		{
			if (m_updateBatches.get_Item(i).Count < num2)
			{
				num2 = m_updateBatches.get_Item(i).Count;
				num = i;
			}
		}
		m_updateBatches.get_Item(num).Add(hudComponent.Uuid);
		hudComponent.BatchIdx = num;
	}

	private void RemoveFromBatch(HudComponent hudComponent)
	{
		m_updateBatches.get_Item(hudComponent.BatchIdx).Remove(hudComponent.Uuid);
		hudComponent.BatchIdx = 0;
	}

	public void UpdateAllHudComponent()
	{
		bool flag = lockMap.Count == 0;
		bool force = false;
		if (flag != gameObject.activeSelf)
		{
			gameObject.SetActive(flag);
			force = true;
		}
		if (!IsVisible())
		{
			return;
		}
		foreach (int item in m_ActiveDirty)
		{
			if (m_AllHudComponents.TryGetValue(item, out var value))
			{
				if (value.canvas.enabled)
				{
					m_ActiveCompIds.Add(item);
				}
				else
				{
					m_ActiveCompIds.Remove(item);
				}
			}
		}
		m_ActiveDirty.Clear();
		foreach (int activeCompId in m_ActiveCompIds)
		{
			if (m_AllHudComponents.TryGetValue(activeCompId, out var value2))
			{
				value2.ResetScaleDirty();
				value2.CalculateTransform(force);
			}
		}
		int index = TimeManager.frameCount % 10;
		foreach (int item2 in m_updateBatches.get_Item(index))
		{
			if (m_AllHudComponents.TryGetValue(item2, out var value3))
			{
				value3.DoCulling();
			}
		}
	}

	private void OnCompActiveChange(bool active, int uuid)
	{
		m_ActiveDirty.Add(uuid);
	}

	public void DoGc()
	{
		m_hudPool.ClearCached();
	}

	private void RecycleAllHud()
	{
		foreach (HudComponent value in m_AllHudComponents.Values)
		{
			m_hudPool.Free(value);
		}
		m_AllHudComponents.Clear();
		m_ActiveCompIds.Clear();
	}

	public void SetHudLock(string key, bool state)
	{
		if (state)
		{
			lockMap.Add(key);
		}
		else
		{
			lockMap.Remove(key);
		}
		if (lockMap.Count != 0 && gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	public bool IsVisible()
	{
		if (lockMap.Count == 0)
		{
			return gameObject.activeInHierarchy;
		}
		return false;
	}
}
