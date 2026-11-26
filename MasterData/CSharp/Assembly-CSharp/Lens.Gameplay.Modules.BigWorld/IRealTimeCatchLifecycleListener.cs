namespace Lens.Gameplay.Modules.BigWorld;

public interface IRealTimeCatchLifecycleListener
{
	void OnCatchHit(int entityId, ulong targetUuid);

	void OnCatchResult(int entityId, bool success);

	void OnCatchNetworkError(int entityId);

	void OnPerformEnd(int entityId);

	void OnRealTimeDispose();

	void OnRealTimeFlowOver();
}
