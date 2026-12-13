using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewMissionItemUIController : UIControllerBase
{
	public List<CommonItemIconUIController> m_itemUIControllers;

	private int m_missionID;

	private ConfigDataMissionInfo m_missionInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./AwardGroup/DrawDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_receiveButton;

	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementTitleText;

	[AutoBind("./AwardGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementDes;

	[AutoBind("./AwardGroup/ProgressBarGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./AwardGroup/BottleValue/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_completeItemImage;

	[AutoBind("./AwardGroup/BottleValue/Value1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentCupCountText;

	[AutoBind("./AwardGroup/BottleValue/Value2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalCupCountText;

	protected override void OnBindFiledsCompleted()
	{
		InitController();
	}

	public void UpdateView(ConfigDataMissionInfo _1)
	{
		m_achievementTitleText.text = ConfigDataUtils._0024MGb(_1.TitleStrKey);
		m_achievementDes.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		m_missionInfo = _1;
		m_missionID = _1.ID;
		UpdateUIState(_1);
		UpdateCompleteItem(_1);
		UpdateRewardItem(_1.DropReward);
	}

	public int GetMissionID()
	{
		return m_missionID;
	}

	public MissionStateEnum GetMissionState()
	{
		return m_missionInfo.m_missionState;
	}

	private void InitController()
	{
		m_itemUIControllers = new List<CommonItemIconUIController>();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, true, false);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, true, false);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, true, false);
		m_itemUIControllers.Add(item);
		m_itemUIControllers.Add(item2);
		m_itemUIControllers.Add(item3);
	}

	private void UpdateUIState(ConfigDataMissionInfo _1)
	{
		if (_1.m_missionState == MissionStateEnum.IsCompleted)
		{
			int num = _1._0024tjb(0);
			ShowProgress(num, num);
			m_uiStateController.SetToUIStateExtra("Done", true);
			return;
		}
		ShowProgress(_1.m_currentProgress, _1.m_maxProgress);
		if (_1.m_missionState == MissionStateEnum.CompletedWaitConfirm)
		{
			m_uiStateController.SetToUIStateExtra("Normal", true);
		}
		else
		{
			m_uiStateController.SetToUIStateExtra("Unavailable", true);
		}
	}

	private void UpdateCompleteItem(ConfigDataMissionInfo _1)
	{
		Sprite sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(_1.CompleteCondList.get_Item(0).P1, ItemType.ItemType_Item));
		if ((bool)sprite)
		{
			m_completeItemImage.sprite = sprite;
		}
	}

	private void UpdateRewardItem(int _1)
	{
		foreach (CommonItemIconUIController itemUIController in m_itemUIControllers)
		{
			itemUIController.SetActiveSafely(_1: false);
		}
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		if (configDataDropGroupInfo != null)
		{
			_ = configDataDropGroupInfo.ShowItems;
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
			for (int i = 0; i < _2.Count && i < 3; i++)
			{
				m_itemUIControllers.get_Item(i).SetActiveSafely(_1: true);
				m_itemUIControllers.get_Item(i).SetItemInfo(_2.get_Item(i));
				m_itemUIControllers.get_Item(i).RegisterDefaultItemClick();
			}
		}
	}

	private void ShowProgress(int _1, int _1)
	{
		m_progressBar.fillAmount = (float)_1 / (float)_1;
		m_currentCupCountText.text = _1.ToString();
		m_totalCupCountText.text = "/" + _1;
	}
}
