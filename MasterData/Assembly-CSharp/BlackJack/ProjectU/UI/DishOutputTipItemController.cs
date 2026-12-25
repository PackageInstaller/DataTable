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

	public void UpdateInfo(int p1, int p2, int p3)
	{
		m_mainUIStateController.SetToUIStateExtra((p1 == p2) ? "InUse" : "Normal", p2: true);
		ConfigDataHomeAutoProductFoodRate configDataHomeAutoProductFoodRate = ConfigDataLoader.Instance.GetConfigDataHomeAutoProductFoodRate(p1);
		if (configDataHomeAutoProductFoodRate == null)
		{
			Debug.LogWarning("菜肴自动产出效率表 id为: " + p1 + " 的数据为空");
			return;
		}
		int cookLevel = configDataHomeAutoProductFoodRate.CookLevel;
		string buildingIconPath = GameStaticVar.gamePlayer._0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetConfig().GetLevelConfInfo(p1)
			.BuildingIconPath;
		m_plantBuildingImage.sprite = AssetUtility.GetSprite(buildingIconPath);
		string buildingIconPath2 = GameStaticVar.gamePlayer._0024bce<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetConfig().GetLevelConfInfo(cookLevel)
			.BuildingIconPath;
		m_cookingBuildingImage.sprite = AssetUtility.GetSprite(buildingIconPath2);
		ItemInfo itemInfo = configDataHomeAutoProductFoodRate.RateProduct.get_Item(0);
		Sprite sprite = AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId).ItemIcon);
		int num = itemInfo.Count * 3600 / configDataHomeAutoProductFoodRate.ProductIntervalTime;
		string p4 = ((p1 > 10) ? (ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerPower11) + ConfigDataUtils._0024thb((StringTableId)(114 + p1 - 10))) : ConfigDataUtils._0024thb((StringTableId)(114 + p1)));
		string p5 = ConfigDataUtils._0024thb((StringTableId)(114 + cookLevel));
		m_plantLevelText.SetTextSafely(p4);
		m_cookingLevelText.SetTextSafely(p5);
		m_outputIcon.sprite = sprite;
		m_outputText.SetTextSafely("+" + num + "/" + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour));
	}
}
