using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellRewardParamOptions : UIModuleOptions
{
	public int itemId;

	public int itemType;

	public int count;

	public int quality;

	public string name;

	public string icon;

	public string iconFilter;

	public bool interactLimitFlag;

	public int interactSourcetype;

	public int interactSourceToolType;

	public override void OnReset()
	{
		base.OnReset();
		itemId = 0;
	}

	public static CellRewardParamOptions GetRewardParam(int itemId, int itemType, int itemNum)
	{
		CellRewardParamOptions cellRewardParamOptions = ClassManager.Get<CellRewardParamOptions>();
		cellRewardParamOptions.itemId = itemId;
		cellRewardParamOptions.itemType = itemType;
		cellRewardParamOptions.count = itemNum;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		cellRewardParamOptions.name = itemConfig.name;
		cellRewardParamOptions.icon = itemConfig.icon;
		cellRewardParamOptions.quality = itemConfig.quality;
		cellRewardParamOptions.iconFilter = itemConfig.filterIcon;
		return cellRewardParamOptions;
	}
}
