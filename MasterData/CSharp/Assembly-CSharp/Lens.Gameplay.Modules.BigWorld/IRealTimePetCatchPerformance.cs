namespace Lens.Gameplay.Modules.BigWorld;

public interface IRealTimePetCatchPerformance
{
	void Enter();

	void Exit();

	void TriggerLocalHit(EntityHandle hitMonster, int ballType = 1);

	void TriggerServerSuccess(int entityId, int ballType = 1, bool forceNotify = false);

	void TriggerServerFail(int entityId);

	void OnCloseCatchResultUI();
}
