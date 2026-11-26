namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayRogueDebugAction : BattleDebugAction
{
	public DisplayRogueDebugAction()
	{
		Group = "Preview";
		SaveKey = "RogueDebug_DisplayRogueDebugAction";
		DisplayName = "显示RogueDebug界面";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.RogueDebugPanel();
		extraPanelProvider.SetTitle("Rogue Debug");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}
}
