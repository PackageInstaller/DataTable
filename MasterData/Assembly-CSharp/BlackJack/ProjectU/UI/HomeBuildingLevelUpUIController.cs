using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingLevelUpUIController : UIControllerBase
{
	public HomeBuildingLevelUpItemUIController m_beforeCtrl;

	public HomeBuildingLevelUpItemUIController m_afterCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/UnlockInfoGroup/UnlockFunctionGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockFunctionGroup1;

	[AutoBind("./Detail/UnlockInfoGroup/UnlockFunctionGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockFunctionGroup2;

	[AutoBind("./Detail/UnlockInfoGroup/UnlockFunctionGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockFunctionGroup3;

	[AutoBind("./Detail/ArenaLevelGroup/Before", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_before;

	[AutoBind("./Detail/ArenaLevelGroup/After", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_after;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showEndButton;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(HomeBuildingType _1)
	{
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(_1);
		if (homeBuilding == null)
		{
			Debug.LogError("===================HomeBuildingLevelUpUIController , get HomeBuilding error !!!");
			return;
		}
		m_beforeCtrl.ShowItem((homeBuilding.GetLevel() - 1 >= 0) ? (homeBuilding.GetLevel() - 1) : 0, homeBuilding.GetConfig());
		m_afterCtrl.ShowItem((homeBuilding.GetLevel() >= 0) ? homeBuilding.GetLevel() : 0, homeBuilding.GetConfig());
		m_titleText.text = homeBuilding.GetConfig().BuildingName + ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTip4);
		RepeatedField<int> buildingDescGroupPerLevel = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel()).BuildingDescGroupPerLevel;
		SetSingleFunDes(m_unlockFunctionGroup1, (buildingDescGroupPerLevel.Count > 0) ? buildingDescGroupPerLevel.get_Item(0) : 0);
		SetSingleFunDes(m_unlockFunctionGroup2, (buildingDescGroupPerLevel.Count > 1) ? buildingDescGroupPerLevel.get_Item(1) : 0);
		SetSingleFunDes(m_unlockFunctionGroup3, (buildingDescGroupPerLevel.Count > 2) ? buildingDescGroupPerLevel.get_Item(2) : 0);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_beforeCtrl = GameObjectUtility.AddControllerToGameObject<HomeBuildingLevelUpItemUIController>(m_before);
		m_afterCtrl = GameObjectUtility.AddControllerToGameObject<HomeBuildingLevelUpItemUIController>(m_after);
		m_showEndButton.SetActiveSafely(_1: false);
	}

	private void SetSingleFunDes(GameObject _1, int _1)
	{
		ConfigDataHomeBuildingDescInfo configDataHomeBuildingDescInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingDescInfo(_1);
		if (configDataHomeBuildingDescInfo == null)
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		_1.SetActiveSafely(_1: true);
		Text text = GameObjectUtility.FindChildComponent<Text>(_1, "TitleGroup/TitleText", _1: false);
		Text text2 = GameObjectUtility.FindChildComponent<Text>(_1, "TextGroup/Text", _1: false);
		if (text != null)
		{
			text.text = ConfigDataUtils._0024MGb(configDataHomeBuildingDescInfo.TitleStrKey);
		}
		if (text2 != null)
		{
			text2.text = ConfigDataUtils._0024MGb(configDataHomeBuildingDescInfo.DescriptionStrKey);
		}
	}
}
