using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoBookMissionItemUI : UIControllerBase
{
	public List<CommonItemIconUIController> m_itemUIControllers;

	public int m_missionId;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_receiveButton;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementTitleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementDes;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_receiveBtnUIState;

	public event Action<int> EventOnRewardBtnClick;

	public void UpdateView(ILBGamePlayerProcessingMissionBase _1)
	{
		ConfigDataMissionInfo missionInfo = _1._0024FBe();
		if (m_achievementTitleText.text == null)
		{
			Debug.LogError("m_achievementTitleText.text is null!");
			return;
		}
		SetMissionInfo(missionInfo);
		ShowProgress(_1._0024HBe(), _1._0024iBe());
		if (_1._0024hBe())
		{
			m_receiveBtnUIState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_receiveBtnUIState.SetToUIStateExtra("Grey");
		}
	}

	public void UpdateView(ConfigDataMissionInfo _1)
	{
		SetMissionInfo(_1);
		int num = _1._0024Pjb(0);
		ShowProgress(num, num);
		m_receiveBtnUIState.SetToUIStateExtra("Got");
	}

	public void SetMissionInfo(ConfigDataMissionInfo _1)
	{
		m_achievementTitleText.text = ConfigDataUtils._0024kGb(_1.TitleStrKey);
		m_achievementDes.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
		m_missionId = _1.ID;
		FillRewardItem(_1.DropReward);
	}

	public void InitController()
	{
		m_itemUIControllers = new List<CommonItemIconUIController>();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, true, false);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, true, false);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, true, false);
		CommonItemIconUIController item4 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, true, false);
		m_itemUIControllers.Add(item);
		m_itemUIControllers.Add(item2);
		m_itemUIControllers.Add(item3);
		m_itemUIControllers.Add(item4);
	}

	private void FillRewardItem(int _1)
	{
		if (m_itemUIControllers == null)
		{
			Debug.LogError("m_itemUIControllers is null");
			return;
		}
		foreach (CommonItemIconUIController itemUIController in m_itemUIControllers)
		{
			itemUIController.SetActiveSafely(_1: false);
		}
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1) != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
			for (int i = 0; i < _2.Count && i < 4; i++)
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
		m_valueText.text = $"{_1.ToString()}/{_1.ToString()}";
	}
}
