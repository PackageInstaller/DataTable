using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookSeriesUIController : UIControllerBase
{
	public Action<FlopGameTreasureHandbookSeriesUIController> EventOnBoxRewardBtnClick;

	public Action<FlopGameTreasureHandbookItemUIController, FlopGameTreasureHandbookSeriesData> EventOnItemClick;

	public GameObject m_itemPrefab;

	public GameObject m_layoutGroup;

	private static string s_titleNumFormat = "{0}<size=35>/{1}</size>";

	private FlopGameTreasureHandbookSeriesData m_seriesData;

	private List<FlopGameTreasureHandbookItemUIController> m_itemCtrls = new List<FlopGameTreasureHandbookItemUIController>();

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./RewardGroup/AmoutGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./RewardGroup/TreasureBox", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_boxStateCtrl;

	[AutoBind("./RewardGroup/TreasureBox", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_boxBtn;

	public FlopGameTreasureHandbookSeriesData seriesData => m_seriesData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_boxBtn", OnBoxRewardBtnClick);
	}

	public void OnCreate()
	{
		m_itemPrefab = m_layoutGroup.transform.Find("JeweryItemPrefab").gameObject;
		FlopGameTreasureHandbookItemUIController flopGameTreasureHandbookItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookItemUIController>(m_itemPrefab);
		flopGameTreasureHandbookItemUIController.OnCreate();
		flopGameTreasureHandbookItemUIController.EventOnItemClick = OnHandbookItemClick;
		m_itemCtrls.Clear();
		m_itemCtrls.Add(flopGameTreasureHandbookItemUIController);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnBoxRewardBtnClick = null;
		EventOnItemClick = null;
		m_seriesData = null;
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).Clear();
		}
		m_itemCtrls.Clear();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActive(p1);
		m_layoutGroup.SetActiveSafely(p1);
	}

	public void SetSiblingIndex(int p1)
	{
		transform.SetSiblingIndex(2 * p1);
		if ((bool)m_layoutGroup)
		{
			m_layoutGroup.transform.SetSiblingIndex(2 * p1 + 1);
		}
	}

	public void SetSelectItem(int p1)
	{
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			if (m_itemCtrls.get_Item(i).gameObject.activeSelf)
			{
				m_itemCtrls.get_Item(i).SetSelect(p1);
			}
		}
	}

	public void Refresh(FlopGameTreasureHandbookSeriesData p1)
	{
		m_seriesData = p1;
		RefreshTitle();
		RefreshItemGroup();
	}

	private void RefreshTitle()
	{
		if (m_seriesData != null)
		{
			int num = 0;
			for (int i = 0; i < seriesData.items.Count; i++)
			{
				if (seriesData.items.get_Item(i).isOwned)
				{
					num++;
				}
			}
			m_titleTxt.text = m_seriesData.seriesName;
			m_numTxt.text = string.Format(s_titleNumFormat, num, seriesData.items.Count);
		}
		else
		{
			m_titleTxt.text = string.Empty;
			m_numTxt.text = string.Format(s_titleNumFormat, 0, 0);
		}
		switch ((m_seriesData != null) ? m_seriesData.rewardState : FlopGameRewardState.CanNotGet)
		{
		case FlopGameRewardState.CanGet:
			m_boxStateCtrl.SetToUIStateExtra("CanOpen", p2: true, p3: false);
			break;
		case FlopGameRewardState.HasGot:
			m_boxStateCtrl.SetToUIStateExtra("Open", p2: true, p3: false);
			break;
		default:
			m_boxStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			break;
		}
	}

	private void RefreshItemGroup()
	{
		int p = 0;
		if (m_seriesData != null && m_seriesData.items != null)
		{
			for (int i = 0; i < m_seriesData.items.Count; i++)
			{
				FlopGameTreasureHandbookItemData flopGameTreasureHandbookItemData = m_seriesData.items.get_Item(i);
				if (flopGameTreasureHandbookItemData != null)
				{
					GetOrCreateItem(ref p).Refresh(flopGameTreasureHandbookItemData);
				}
			}
		}
		for (int j = p; j < m_itemCtrls.Count; j++)
		{
			m_itemCtrls.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private FlopGameTreasureHandbookItemUIController GetOrCreateItem(ref int p1)
	{
		int num = p1 - m_itemCtrls.Count + 1;
		for (int i = 0; i < num; i++)
		{
			m_itemCtrls.Add(CreateItem());
		}
		m_itemCtrls.get_Item(p1).SetActiveSafely(p2: true);
		return m_itemCtrls.get_Item(p1++);
	}

	private FlopGameTreasureHandbookItemUIController CreateItem()
	{
		FlopGameTreasureHandbookItemUIController flopGameTreasureHandbookItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookItemUIController>(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_layoutGroup.transform, p3: false));
		flopGameTreasureHandbookItemUIController.OnCreate();
		flopGameTreasureHandbookItemUIController.EventOnItemClick = OnHandbookItemClick;
		return flopGameTreasureHandbookItemUIController;
	}

	private void OnBoxRewardBtnClick(UIControllerBase p1)
	{
		if (EventOnBoxRewardBtnClick != null)
		{
			EventOnBoxRewardBtnClick(this);
		}
	}

	private void OnHandbookItemClick(FlopGameTreasureHandbookItemUIController p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1, m_seriesData);
		}
	}
}
