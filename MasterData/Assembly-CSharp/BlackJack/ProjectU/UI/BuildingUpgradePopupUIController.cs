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

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshTime(HomeBuildingType _1)
	{
		TimeSpan timeSpan = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1).LevelUpEndTime - GameStaticVar.gamePlayer._0024Jpd();
		m_remainingTimeText.text = UIUtility.TimeSpanToStringHMS(timeSpan);
	}

	public void UpdateView(ConfigDataHomeBuildingInfo _1, ConfigDataHomeBuildingLevelInfo _1, HomeBuildingType _1, UIIntent _1)
	{
		m_titleText.text = _1.BuildingName;
		m_buildingDesc.text = ConfigDataUtils._0024kGb(_1.BuildingDescStrKey);
		m_buildingLevelDesc.text = ConfigDataUtils._0024kGb(_1.BuildingLevelFuncDescStrKey);
		m_bgImage.sprite = AssetUtility.GetSprite(_1.MainPageBuildingIconPath);
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
		ChangeState(homeBuilding, _1);
	}

	public void ChangeState(HomeBuilding _1, ConfigDataHomeBuildingLevelInfo _1)
	{
		m_buildingInterface = _1;
		string text;
		string text2;
		if (m_buildingInterface.IsInLevelUp() && !m_buildingInterface.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024Jpd()))
		{
			text = "Upgrading";
			text2 = "TimeRemain";
		}
		else if (m_buildingInterface.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024Jpd()))
		{
			Debug.Log("BuildingUpgradePopUpUIController :: UpgradeCompleted");
			text = "None";
			text2 = "Compelete";
		}
		else
		{
			text = ((!HomeUpgradeUtility.IsNeedMaterialSufficient(_1.Materials, out var _)) ? "None" : "AvailavleUpdate");
			text2 = "Upgrade";
		}
		if (m_buildingInterface.IsBuildingLevelMax())
		{
			text = "None";
			text2 = "FullLevel";
		}
		m_avaliableUpdateGroup.SetToUIStateExtra(text, false, false);
		m_bottomSection.SetToUIStateExtra(text2, false, false);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
