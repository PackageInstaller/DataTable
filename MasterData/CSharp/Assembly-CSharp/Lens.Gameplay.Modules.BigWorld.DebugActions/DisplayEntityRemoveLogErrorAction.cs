namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayEntityRemoveLogErrorAction : BattleDebugAction
{
	public DisplayEntityRemoveLogErrorAction()
	{
		Group = "Preview";
		SaveKey = "DisplayEntityRemoveLogErrorAction";
		DisplayName = "开启entityRemove LogError";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		Macro.OPEN_ENTITY_REMOVE_LOGERROR = active;
	}

	private void Update(float dt)
	{
	}
}
