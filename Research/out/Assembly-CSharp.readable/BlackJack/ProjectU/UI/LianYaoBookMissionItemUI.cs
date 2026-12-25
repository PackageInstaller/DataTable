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

	public void UpdateView(ILBGamePlayerProcessingMissionBase p1)
	{
		ConfigDataMissionInfo missionInfo = p1._0024Gje();
		if (m_achievementTitleText.text == null)
		{
			Debug.LogError("m_achievementTitleText.text is null!");
			return;
		}
		SetMissionInfo(missionInfo);
		ShowProgress(p1._0024Ije(), p1._0024jje());
		if (p1._0024ije())
		{
			m_receiveBtnUIState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_receiveBtnUIState.SetToUIStateExtra("Grey");
		}
	}

	public void UpdateView(ConfigDataMissionInfo p1)
	{
		SetMissionInfo(p1);
		int num = p1._0024zJb(0);
		ShowProgress(num, num);
		m_receiveBtnUIState.SetToUIStateExtra("Got");
	}

	public void SetMissionInfo(ConfigDataMissionInfo p1)
	{
		m_achievementTitleText.text = ConfigDataUtils._0024Shb(p1.TitleStrKey);
		m_achievementDes.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		m_missionId = p1.ID;
		FillRewardItem(p1.DropReward);
	}

	public void InitController()
	{
		m_itemUIControllers = new List<CommonItemIconUIController>();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, p2: true, p3: false);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, p2: true, p3: false);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, p2: true, p3: false);
		CommonItemIconUIController item4 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, p2: true, p3: false);
		m_itemUIControllers.Add(item);
		m_itemUIControllers.Add(item2);
		m_itemUIControllers.Add(item3);
		m_itemUIControllers.Add(item4);
	}

	private void FillRewardItem(int p1)
	{
		if (m_itemUIControllers == null)
		{
			Debug.LogError("m_itemUIControllers is null");
			return;
		}
		foreach (CommonItemIconUIController itemUIController in m_itemUIControllers)
		{
			itemUIController.SetActiveSafely(p2: false);
		}
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1) != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
			for (int i = 0; i < p2.Count && i < 4; i++)
			{
				m_itemUIControllers.get_Item(i).SetActiveSafely(p2: true);
				m_itemUIControllers.get_Item(i).SetItemInfo(p2.get_Item(i));
				m_itemUIControllers.get_Item(i).RegisterDefaultItemClick();
			}
		}
	}

	private void ShowProgress(int p1, int p2)
	{
		m_progressBar.fillAmount = (float)p1 / (float)p2;
		m_valueText.text = $"{p1.ToString()}/{p2.ToString()}";
	}
}
