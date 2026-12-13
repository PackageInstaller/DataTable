using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinItemCtrl : HomeXianLinItemBaseCtrl
{
	[AutoBind("./BuildingImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buildingImage1;

	[AutoBind("./Level/LevelText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelText1;

	[AutoBind("./ArrowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_arrowState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void ShowInternal()
	{
		if (m_levelText1 != null)
		{
			m_levelText1.text = UIUtility.GetComplexChineseNumber(m_building.GetLevel());
		}
		string buildingIconPath = m_building.GetConfig().GetLevelConfInfo(m_building.GetLevel()).BuildingIconPath;
		bool flag = m_building.GetBuildingType() == HomeBuildingType.HomeBuildingType_Travel;
		if (!string.IsNullOrEmpty(buildingIconPath) && !flag)
		{
			m_buildingImage1.sprite = AssetUtility.GetSprite(buildingIconPath);
		}
		bool flag2 = GameStaticVar.gamePlayer._0024TVD().IsAutoDataFull();
		if (!flag)
		{
			m_arrowState.SetToUIStateExtra(flag2 ? "Gray" : "Normal");
		}
		else
		{
			m_arrowState.SetToUIStateExtra((!flag2 && GameStaticVar.gamePlayer._0024TVD().TravelDatas.Count > 0 && !HomeUtility.IsAutoTravalEnd()) ? "Normal" : "Gray");
		}
	}
}
