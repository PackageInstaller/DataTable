namespace Lens.Gameplay.Modules.BigWorld.UI;

public interface IHeadInfoComponent
{
	void SetEntity(EntityHandle aliveEntity);

	void Init(IHeadInfoComponent parent);

	void NotifyOtherComponentEvent(EBattleHeadInfoEventType type);

	void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type);

	void Release();

	void MonoUpdate();
}
