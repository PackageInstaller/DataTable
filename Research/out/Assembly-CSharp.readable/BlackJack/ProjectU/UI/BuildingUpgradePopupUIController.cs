using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuildingUpgradePopupUIController : UIControllerBase
{
	private HomeBuilding m_buildingInterface;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/DescriptionPanel/TopPannel/AvaliableUpdateGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_avaliableUpdateGroup;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_emptyBg;

	[AutoBind("./Root/Detail/DescriptionPanel/BGGroup/PaperImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./Root/Detail/DescriptionPanel/TopPannel/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Root/Detail/DescriptionPanel/TopPannel/DescriptionScrollView/Viewport/Content/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buildingDesc;

	[AutoBind("./Root/Detail/DescriptionPanel/TopPannel/HomeCommonUpgradeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeCommonUpgradeDummy;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomPannel/Detail/DescriptionScrollView/Viewport/Content/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buildingLevelDesc;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomSection", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bottomSection;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomSection/TimeNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainingTimeText;

	[AutoBind("./Root/Detail/DescriptionPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomSection/UpgradeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_upgradeButton;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomSection/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_checkButton;

	[AutoBind("./Root/Detail/DescriptionPanel/BottomSection/UpdateCompeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_updateCompeleteButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshTime(HomeBuildingType p1)
	{
		TimeSpan p2 = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p1).LevelUpEndTime - GameStaticVar.gamePlayer._0024PUd();
		m_remainingTimeText.text = UIUtility.TimeSpanToStringHMS(p2);
	}

	public void UpdateView(ConfigDataHomeBuildingInfo p1, ConfigDataHomeBuildingLevelInfo p2, HomeBuildingType p3, UIIntent p4)
	{
		m_titleText.text = p1.BuildingName;
		m_buildingDesc.text = ConfigDataUtils._0024Shb(p1.BuildingDescStrKey);
		m_buildingLevelDesc.text = ConfigDataUtils._0024Shb(p2.BuildingLevelFuncDescStrKey);
		m_bgImage.sprite = AssetUtility.GetSprite(p2.MainPageBuildingIconPath);
		HomeBuilding p5 = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p3);
		ChangeState(p5, p2);
	}

	public void ChangeState(HomeBuilding p1, ConfigDataHomeBuildingLevelInfo p2)
	{
		m_buildingInterface = p1;
		string p3;
		string p4;
		if (m_buildingInterface.IsInLevelUp() && !m_buildingInterface.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024PUd()))
		{
			p3 = "Upgrading";
			p4 = "TimeRemain";
		}
		else if (m_buildingInterface.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024PUd()))
		{
			Debug.Log("BuildingUpgradePopUpUIController :: UpgradeCompleted");
			p3 = "None";
			p4 = "Compelete";
		}
		else
		{
			p3 = ((!HomeUpgradeUtility.IsNeedMaterialSufficient(p2.Materials, out var _)) ? "None" : "AvailavleUpdate");
			p4 = "Upgrade";
		}
		if (m_buildingInterface.IsBuildingLevelMax())
		{
			p3 = "None";
			p4 = "FullLevel";
		}
		m_avaliableUpdateGroup.SetToUIStateExtra(p3, p2: false, p3: false);
		m_bottomSection.SetToUIStateExtra(p4, p2: false, p3: false);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
