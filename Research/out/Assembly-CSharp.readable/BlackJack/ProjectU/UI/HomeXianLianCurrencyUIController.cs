using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLianCurrencyUIController : UIControllerBase
{
	public class XianLianResourceInfo
	{
		public int m_itemId;

		public GameObject m_materialObj;

		public Image m_itemIcon;

		public Text m_curText;

		public Text m_curMax;

		public Button m_btn;

		public Text m_valText;

		public GameObject m_outGroup;

		public Action<XianLianResourceInfo> actionOnAddBtnClick;

		public void Init()
		{
			if (m_materialObj == null)
			{
				Debug.LogWarning("In Init , ge error ");
				return;
			}
			m_itemIcon = UIUtility.FindChildComponent<Image>(m_materialObj, "CoinIcon");
			m_curText = UIUtility.FindChildComponent<Text>(m_materialObj, "Text1");
			m_curMax = UIUtility.FindChildComponent<Text>(m_materialObj, "Text2");
			m_btn = UIUtility.FindChildComponent<Button>(m_materialObj, "ClickAreaButton");
			m_valText = UIUtility.FindChildComponent<Text>(m_materialObj, "OutputGroup/ValueText");
			m_outGroup = UIUtility.FindChildGameObject(m_materialObj, "OutputGroup");
			if (m_btn != null)
			{
				m_btn.onClick.AddListener(OnClick);
			}
		}

		private void OnClick()
		{
			if (actionOnAddBtnClick != null)
			{
				actionOnAddBtnClick(this);
			}
		}
	}

	private UITask m_task;

	private List<ItemInfo> m_itemInfo = new List<ItemInfo>();

	[SerializeField]
	private List<XianLianResourceInfo> m_infoList = new List<XianLianResourceInfo>();

	public void SetHomeList(GameObject p1)
	{
		List<int> list = new List<int> { 402081001, 402081002, 402081003, 402081004, 402081005, 402081006 };
		List<XianLianResourceInfo> list2 = new List<XianLianResourceInfo>();
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = UIUtility.FindChildGameObject(p1, "MaterialGroup" + (i + 1));
			if (!(gameObject == null))
			{
				XianLianResourceInfo xianLianResourceInfo = new XianLianResourceInfo();
				xianLianResourceInfo.m_itemId = list.get_Item(i);
				xianLianResourceInfo.m_materialObj = gameObject;
				list2.Add(xianLianResourceInfo);
			}
		}
		SetInfoList(list2);
	}

	public void SetInfoList(List<XianLianResourceInfo> p1)
	{
		m_infoList = p1;
		for (int i = 0; i < m_infoList.Count; i++)
		{
			if (m_infoList.get_Item(i) != null)
			{
				m_infoList.get_Item(i).Init();
				m_infoList.get_Item(i).actionOnAddBtnClick = OnAddBtnClick;
			}
		}
		Refresh();
	}

	public void SetBelongTask(UITask p1)
	{
		m_task = p1;
	}

	public void Refresh()
	{
		m_itemInfo.Clear();
		m_itemInfo.AddRange(GameStaticVar.gamePlayer._0024CYd());
		RefreshItems();
	}

	public void RefreshAddItems(List<ItemInfo> p1)
	{
		m_itemInfo.Clear();
		m_itemInfo.AddRange(p1);
		RefreshItems();
	}

	private void RefreshItems()
	{
		for (int i = 0; i < m_infoList.Count; i++)
		{
			if (m_infoList.get_Item(i) != null)
			{
				UpdateItem(m_infoList.get_Item(i));
			}
		}
	}

	private void UpdateItem(XianLianResourceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		int num = GameStaticVar.gamePlayer._0024tud(configDataItemInfo.ItemType, p1.m_itemId);
		int num2 = GameStaticVar.gamePlayer._0024IID(configDataItemInfo.ItemType, p1.m_itemId);
		p1.m_curText.text = num.ToString();
		p1.m_curText.color = Color.white;
		p1.m_curMax.text = num2.ToString();
		p1.m_itemIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		if (num >= num2)
		{
			p1.m_curText.text = string.Format("<color={0}>{1}</color>", "#FF0000FF", num);
		}
		ItemInfo itemInfo = m_itemInfo.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == p1.m_itemId);
		if (itemInfo != null && GameStaticVar.gamePlayer._0024nce().IsAuto)
		{
			p1.m_outGroup.SetActiveSafely(p2: true);
			if (itemInfo.Count < 0)
			{
				p1.m_valText.text = string.Format("<color={0}>{1}</color>", "#FF0000FF", itemInfo.Count);
			}
			else
			{
				p1.m_valText.text = string.Format("<color={0}>{1}</color>", "#D5CEA9FF", itemInfo.Count);
			}
		}
		else
		{
			p1.m_outGroup.SetActiveSafely(p2: false);
		}
	}

	private void OnAddBtnClick(XianLianResourceInfo p1)
	{
		ItemGetApproachUITask.StartFromCurrency(ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId).ItemType, p1.m_itemId, (m_task != null) ? m_task.CurrentIntent : null);
	}
}
