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
		m_stateController.SetToUIStateExtra("Close", true);
		SetButtonClickListener("m_bgButton", OnBgButtonClick);
	}

	public void ShowOrHidePanel(bool _1, bool _1 = false, Action<bool> _1 = null)
	{
		if (_1)
		{
			RefreshSelectState(m_curLevel);
		}
		m_stateController.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1: true, _1);
	}

	public void UpdatePanel(JiuruTowerType _1, int _1, Dictionary<int, int> _1, int _1)
	{
		m_curLevel = _1;
		m_curBuffStateCtrl.SetToUIStateExtra((m_curBuffStateCtrl.GetUIStateDescByName(_1.ToString()) == null) ? "1" : _1.ToString());
		m_levelText.text = _1.ToString();
		m_decText.text = string.Empty;
		List<ConfigDataCondBufInfo> formationFetterInfoListByTowerType = JiuRuTowerUtil.GetFormationFetterInfoListByTowerType(_1);
		for (int i = 0; i < formationFetterInfoListByTowerType.Count; i++)
		{
			if (i < m_itemList.Count)
			{
				ConfigDataCondBufInfo configDataCondBufInfo = formationFetterInfoListByTowerType.get_Item(i);
				m_itemList.get_Item(i).UpdateBuffItem(_1, configDataCondBufInfo.Param3, _1.get_Item(configDataCondBufInfo.ID), configDataCondBufInfo.DescStrKey, _1);
			}
		}
		RefreshSelectState(_1);
	}

	private void RefreshSelectState(int _1)
	{
		foreach (JiuRuTowerBuffPanelItemController item in m_itemList)
		{
			item.UpdateButtonState(_1 == item.Level);
			if (_1 == item.Level)
			{
				m_decText.text = ((m_curLevel >= item.Level) ? ConfigDataUtils._0024MGb(item.DescStr) : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowerCondBuffUnlockTip), item.UnlockLevel));
			}
		}
	}

	private void OnBgButtonClick(UIControllerBase _1)
	{
		ShowOrHidePanel(false);
	}

	private void OnBuffItemButtonClick(UIControllerBase _1)
	{
		JiuRuTowerBuffPanelItemController jiuRuTowerBuffPanelItemController = _1 as JiuRuTowerBuffPanelItemController;
		if (!(jiuRuTowerBuffPanelItemController == null))
		{
			RefreshSelectState(jiuRuTowerBuffPanelItemController.Level);
		}
	}
}
