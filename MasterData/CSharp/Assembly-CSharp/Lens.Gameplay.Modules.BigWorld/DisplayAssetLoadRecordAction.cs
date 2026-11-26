namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayAssetLoadRecordAction : BattleDebugAction
{
	public DisplayAssetLoadRecordAction()
	{
		Group = "Preview";
		SaveKey = "AssetDebug_DisplayAssetLoadRecordAction";
		DisplayName = "记录资源加载详情信息";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
	}
}
