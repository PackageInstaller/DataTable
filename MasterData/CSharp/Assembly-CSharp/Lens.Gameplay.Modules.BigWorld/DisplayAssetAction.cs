namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayAssetAction : BattleDebugAction
{
	public DisplayAssetAction()
	{
		Group = "Preview";
		SaveKey = "AssetDebug_DisplayAssetAction";
		DisplayName = "显示AssetDebug界面";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.AssetPanel();
		extraPanelProvider.SetTitle("Asset Debug");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}
}
