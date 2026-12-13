using System;
using System.Collections.Generic;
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

public class BuildingUpgradeDescUIController : UIControllerBase
{
	private GameObjectPool<ConsumeItemController> m_consumePool = new GameObjectPool<ConsumeItemController>();

	private GameObjectPool<ConditionItemController> m_conditionPool = new GameObjectPool<ConditionItemController>();

	private BuildingGroupController m_leftGroupCtrl;

	private BuildingGroupController m_rightGroupCtrl;

	private BuildingDescPanelController m_leftPanelCtrl;

	private BuildingDescPanelController m_rightPanelCtrl;

	private int m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Root/Detail/BuildingGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftBuildingGroup;

	[AutoBind("./Root/Detail/DescriptionPannel1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftBuildingDescPanel;

	[AutoBind("./Root/Detail/BuildingGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightBuildingGroup;

	[AutoBind("./Root/Detail/DescriptionPannel2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightBuildingDescPanel;

	[AutoBind("./Root/Detail/LevelUpGroup/NameWithLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionTemplate;

	[AutoBind("./Root/Detail/LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionRoot;

	[AutoBind("./Root/Detail/ConsumeSection", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_consumeSectionState;

	[AutoBind("./Root/Detail/ConsumeSection/BottomSection/UpgradeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_upgradeButton;

	[AutoBind("./Root/Detail/ConsumeSection/GiveUpButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_giveUpButton;

	[AutoBind("./Root/Detail/ConsumeSection/BottomSection/TimeRemainingText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_consumeTimeText;

	[AutoBind("./Root/Detail/ConsumeSection/ConsumeGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_consumeTemplate;

	[AutoBind("./Root/Detail/ConsumeSection/ConsumeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_consumeGroupRoot;

	[AutoBind("./Root/Detail/ConsumeSection/UpdateCompeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_updateCompleteButton;

	[AutoBind("./Root/Detail/ConsumeSection/BottomSection/UpgradeGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_redMark;

	[AutoBind("./Root/Detail/ConsumeSection/TimeRemainGroup/UpdateRemainTimeNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainingTimeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_consumePool.Setup(m_consumeTemplate.gameObject, m_consumeGroupRoot);
		m_conditionPool.Setup(m_conditionTemplate.gameObject, m_conditionRoot);
		m_consumeTemplate.SetActiveSafely(_1: false);
		m_conditionTemplate.SetActiveSafely(_1: false);
		m_leftGroupCtrl = GameObjectUtility.AddControllerToGameObject<BuildingGroupController>(m_leftBuildingGroup);
		m_leftGroupCtrl.m_btnCtrl = HomeUpgradeLevelCtrl.CreateUpgradeLevelCtrl(m_leftGroupCtrl.m_homeCommonItemUIDummy.transform, null, _1: true);
		m_rightGroupCtrl = GameObjectUtility.AddControllerToGameObject<BuildingGroupController>(m_rightBuildingGroup);
		m_rightGroupCtrl.m_btnCtrl = HomeUpgradeLevelCtrl.CreateUpgradeLevelCtrl(m_rightGroupCtrl.m_homeCommonItemUIDummy.transform, null, _1: false);
		m_leftPanelCtrl = GameObjectUtility.AddControllerToGameObject<BuildingDescPanelController>(m_leftBuildingDescPanel);
		m_rightPanelCtrl = GameObjectUtility.AddControllerToGameObject<BuildingDescPanelController>(m_rightBuildingDescPanel);
	}

	public void UpdateView(HomeBuildingType _1, ConfigDataHomeBuildingInfo _1, ConfigDataHomeBuildingLevelInfo _1, ConfigDataHomeBuildingLevelInfo _1, UIIntent _1)
	{
		m_id = (int)_1;
		m_titleText.text = _1.BuildingName;
		m_leftGroupCtrl.Refresh(_1, _1, _1);
		m_rightGroupCtrl.Refresh(_1, _1, _1);
		m_leftPanelCtrl.Refresh(_1, _1);
		m_rightPanelCtrl.Refresh(_1, _1);
		UpdateConditionList(_1);
		UpdateConsumeList(_1, _1);
		RefreshUpdateSection(_1);
		UpdateRedPoint();
	}

	private void UpdateConditionList(ConfigDataHomeBuildingLevelInfo _1)
	{
		m_conditionPool.Deactive();
		RepeatedField<ConditionInfo> conditions = _1.Conditions;
		if (conditions.Count == 0)
		{
			ConditionItemController conditionItemController = m_conditionPool.Allocate();
			conditionItemController.UpdateText(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeNoCondition));
			conditionItemController.SwitchState(_1: true);
			return;
		}
		string text = ConfigDataUtils._0024MGb(_1.ConditioStringStrKey);
		Debug.Log(text);
		string[] array = text.Split(';');
		foreach (ConditionInfo item in conditions)
		{
			m_conditionPool.Allocate().SwitchState(GameStaticVar.gamePlayer._0024ZpD(item, out var _));
		}
		List<ConditionItemController> list = m_conditionPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			ConditionItemController conditionItemController2 = list.get_Item(i);
			if (i < array.Length)
			{
				conditionItemController2.UpdateText(array[i]);
			}
		}
	}

	private void UpdateConsumeList(ConfigDataHomeBuildingLevelInfo _1, UIIntent _1)
	{
		m_consumePool.Deactive();
		foreach (ItemInfo material in _1.Materials)
		{
			ConsumeItemController consumeItemController = m_consumePool.Allocate();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(material.ItemId);
			consumeItemController.RefreshItem(material, configDataItemInfo, _1);
		}
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTip5);
		m_consumeTimeText.text = string.Format(format, UIUtility.TimeSpanToString(TimeSpan.FromSeconds(_1.NeedTime), true));
	}

	private void UpdateRedPoint()
	{
		if (GameStaticVar.gamePlayer._0024abe(m_id, out var _))
		{
			m_redMark.SetActiveSafely(_1: true);
		}
		else
		{
			m_redMark.SetActiveSafely(_1: false);
		}
	}

	public void RefreshUpdateSection(HomeBuildingType _1)
	{
		TimeSpan timeSpan = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(_1).LevelUpEndTime - GameStaticVar.gamePlayer._0024NTd();
		m_remainingTimeText.text = UIUtility.TimeSpanToStringHMS(timeSpan);
		RefreshUpdateState(_1);
	}

	public void RefreshUpdateState(HomeBuildingType _1)
	{
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(_1);
		string empty = string.Empty;
		empty = ((!homeBuilding.IsInLevelUp()) ? "Update" : "UpdateRemain");
		if (homeBuilding.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024NTd()))
		{
			empty = "UpdateCompelete";
		}
		m_consumeSectionState.SetToUIStateExtra(empty);
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
