using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.KiboArea;

public sealed class ManyKiboCatchProgressBridge : IRealTimeCatchLifecycleListener
{
	private readonly Dictionary<int, ulong> m_catchTargetByEntityId = new Dictionary<int, ulong>();

	private readonly HashSet<int> m_catchSuccessEntityIds = new HashSet<int>();

	private readonly Dictionary<int, int> m_catchRebornPosByEntityId = new Dictionary<int, int>();

	private readonly HashSet<ulong> m_countedCatchUuids = new HashSet<ulong>();

	public void Bind(PetCatchManager petCatchManager)
	{
		petCatchManager.RegisterRealTimeCatchLifecycleListener(this);
	}

	public void Unbind(PetCatchManager petCatchManager)
	{
		petCatchManager.UnregisterRealTimeCatchLifecycleListener(this);
		ResetState();
	}

	public void OnCatchHit(int entityId, ulong targetUuid)
	{
		m_catchTargetByEntityId.set_Item(entityId, targetUuid);
		m_catchRebornPosByEntityId.set_Item(entityId, AzurWorld.KiboAreaManager?.FindKiboAreaRebornPosId(targetUuid) ?? 0);
		StoreManager.GetStore<MapStore>().RegisterManyKiboCatchTarget(targetUuid);
	}

	public void OnCatchResult(int entityId, bool success)
	{
		if (success)
		{
			m_catchSuccessEntityIds.Add(entityId);
			if (m_catchRebornPosByEntityId.TryGetValue(entityId, out var value) && value > 0 && m_catchTargetByEntityId.TryGetValue(entityId, out var value2) && m_countedCatchUuids.Add(value2))
			{
				AzurWorld.KiboAreaManager?.OnAreaEnemyCaught(value, value2);
			}
		}
	}

	public void OnCatchNetworkError(int entityId)
	{
		m_catchSuccessEntityIds.Remove(entityId);
		CancelProgress(entityId);
	}

	public void OnPerformEnd(int entityId)
	{
		if (entityId == -1)
		{
			ResetState();
			StoreManager.GetStore<MapStore>().CommitAllPendingManyKiboCatchProgress();
		}
		else if (m_catchSuccessEntityIds.Remove(entityId))
		{
			CommitProgress(entityId);
		}
		else
		{
			CancelProgress(entityId);
		}
	}

	public void OnRealTimeDispose()
	{
		ResetState();
		StoreManager.GetStore<MapStore>().CommitAllPendingManyKiboCatchProgress();
	}

	public void OnRealTimeFlowOver()
	{
		ResetState();
		StoreManager.GetStore<MapStore>().ClearManyKiboCatchProgress();
	}

	private void CommitProgress(int entityId)
	{
		if (m_catchTargetByEntityId.Remove(entityId, out var value))
		{
			StoreManager.GetStore<MapStore>().CommitManyKiboCatchProgress(value);
		}
	}

	private void CancelProgress(int entityId)
	{
		if (m_catchTargetByEntityId.Remove(entityId, out var value))
		{
			StoreManager.GetStore<MapStore>().CancelManyKiboCatchTarget(value);
		}
		m_catchRebornPosByEntityId.Remove(entityId);
	}

	private void ResetState()
	{
		m_catchTargetByEntityId.Clear();
		m_catchSuccessEntityIds.Clear();
		m_catchRebornPosByEntityId.Clear();
		m_countedCatchUuids.Clear();
	}
}
