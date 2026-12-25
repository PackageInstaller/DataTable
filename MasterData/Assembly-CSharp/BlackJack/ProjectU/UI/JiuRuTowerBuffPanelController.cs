using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerBuffPanelController : UIControllerBase
{
	private int m_curLevel;

	private List<JiuRuTowerBuffPanelItemController> m_itemList = new List<JiuRuTowerBuffPanelItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./Fetter1/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Fetter1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_curBuffStateCtrl;

	[AutoBind("./IconGroup/Fetter5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetter1;

	[AutoBind("./IconGroup/Fetter4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetter2;

	[AutoBind("./IconGroup/Fetter3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetter3;

	[AutoBind("./IconGroup/Fetter2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetter4;

	[AutoBind("./IconGroup/Fetter1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetter5;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./LayoutGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Clear();
		m_itemList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelItemController>(m_fetter5));
		m_itemList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelItemController>(m_fetter4));
		m_itemList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelItemController>(m_fetter3));
		m_itemList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelItemController>(m_fetter2));
		m_itemList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelItemController>(m_fetter1));
		foreach (JiuRuTowerBuffPanelItemController item in m_itemList)
		{
			item.SetButtonClickListener("m_button", OnBuffItemButtonClick);
		}
		m_stateController.SetToUIStateExtra("Close", p2: true);
		SetButtonClickListener("m_bgButton", OnBgButtonClick);
	}

	public void ShowOrHidePanel(bool p1, bool p2 = false, Action<bool> p3 = null)
	{
		if (p1)
		{
			RefreshSelectState(m_curLevel);
		}
		m_stateController.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, p3);
	}

	public void UpdatePanel(JiuruTowerType p1, int p2, Dictionary<int, int> p3, int p4)
	{
		m_curLevel = p2;
		m_curBuffStateCtrl.SetToUIStateExtra((m_curBuffStateCtrl.GetUIStateDescByName(p2.ToString()) == null) ? "1" : p2.ToString());
		m_levelText.text = p2.ToString();
		m_decText.text = string.Empty;
		List<ConfigDataCondBufInfo> formationFetterInfoListByTowerType = JiuRuTowerUtil.GetFormationFetterInfoListByTowerType(p1);
		for (int i = 0; i < formationFetterInfoListByTowerType.Count; i++)
		{
			if (i < m_itemList.Count)
			{
				ConfigDataCondBufInfo configDataCondBufInfo = formationFetterInfoListByTowerType.get_Item(i);
				m_itemList.get_Item(i).UpdateBuffItem(p2, configDataCondBufInfo.Param3, p3.get_Item(configDataCondBufInfo.ID), configDataCondBufInfo.DescStrKey, p4);
			}
		}
		RefreshSelectState(p4);
	}

	private void RefreshSelectState(int p1)
	{
		foreach (JiuRuTowerBuffPanelItemController item in m_itemList)
		{
			item.UpdateButtonState(p1 == item.Level);
			if (p1 == item.Level)
			{
				m_decText.text = ((m_curLevel >= item.Level) ? ConfigDataUtils._0024Shb(item.DescStr) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuTowerCondBuffUnlockTip), item.UnlockLevel));
			}
		}
	}

	private void OnBgButtonClick(UIControllerBase p1)
	{
		ShowOrHidePanel(p1: false);
	}

	private void OnBuffItemButtonClick(UIControllerBase p1)
	{
		JiuRuTowerBuffPanelItemController jiuRuTowerBuffPanelItemController = p1 as JiuRuTowerBuffPanelItemController;
		if (!(jiuRuTowerBuffPanelItemController == null))
		{
			RefreshSelectState(jiuRuTowerBuffPanelItemController.Level);
		}
	}
}
