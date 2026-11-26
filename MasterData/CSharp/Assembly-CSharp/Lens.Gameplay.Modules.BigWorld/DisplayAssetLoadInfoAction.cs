namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayAssetLoadInfoAction : BattleDebugAction
{
	public DisplayAssetLoadInfoAction()
	{
		Group = "Preview";
		SaveKey = "AssetDebug_DisplayAssetLoadInfoAction";
		DisplayName = "显示Asset加载信息界面";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.AssetLoadInfoPanel();
		extraPanelProvider.SetTitle("AssetLoadInfo");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}
}
