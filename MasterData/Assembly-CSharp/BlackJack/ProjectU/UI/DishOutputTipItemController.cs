using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DishOutputTipItemController : UIControllerBase
{
	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[Header("耕地Icon")]
	[AutoBind("./BuildingGroup1/BuildingImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_plantBuildingImage;

	[Header("耕种等级")]
	[AutoBind("./BuildingGroup1/Level/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plantLevelText;

	[Header("烹饪Icon")]
	[AutoBind("./BuildingGroup2/BuildingImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cookingBuildingImage;

	[Header("烹饪等级")]
	[AutoBind("./BuildingGroup2/Level/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cookingLevelText;

	[Header("产出菜肴图标")]
	[AutoBind("./OutPutSpeed/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_outputIcon;

	[Header("产出效率")]
	[AutoBind("./OutPutSpeed/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_outputText;

	public void UpdateInfo(int _1, int _1, int _1)
	{
		m_mainUIStateController.SetToUIStateExtra((_1 == _1) ? "InUse" : "Normal", true);
		ConfigDataHomeAutoProductFoodRate configDataHomeAutoProductFoodRate = ConfigDataLoader.Instance.GetConfigDataHomeAutoProductFoodRate(_1);
		if (configDataHomeAutoProductFoodRate == null)
		{
			Debug.LogWarning("菜肴自动产出效率表 id为: " + _1 + " 的数据为空");
			return;
		}
		int cookLevel = configDataHomeAutoProductFoodRate.CookLevel;
		string buildingIconPath = GameStaticVar.gamePlayer._0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetConfig().GetLevelConfInfo(_1)
			.BuildingIconPath;
		m_plantBuildingImage.sprite = AssetUtility.GetSprite(buildingIconPath);
		string buildingIconPath2 = GameStaticVar.gamePlayer._0024HVD<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetConfig().GetLevelConfInfo(cookLevel)
			.BuildingIconPath;
		m_cookingBuildingImage.sprite = AssetUtility.GetSprite(buildingIconPath2);
		ItemInfo itemInfo = configDataHomeAutoProductFoodRate.RateProduct.get_Item(0);
		Sprite sprite = AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId).ItemIcon);
		int num = itemInfo.Count * 3600 / configDataHomeAutoProductFoodRate.ProductIntervalTime;
		string text = ((_1 > 10) ? (ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerPower11) + ConfigDataUtils._0024KGb((StringTableId)(114 + _1 - 10))) : ConfigDataUtils._0024KGb((StringTableId)(114 + _1)));
		string text2 = ConfigDataUtils._0024KGb((StringTableId)(114 + cookLevel));
		m_plantLevelText.SetTextSafely(text);
		m_cookingLevelText.SetTextSafely(text2);
		m_outputIcon.sprite = sprite;
		m_outputText.SetTextSafely("+" + num + "/" + ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour));
	}
}
