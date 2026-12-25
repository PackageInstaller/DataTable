using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CurrencyItemUIController : UIControllerBase
{
	private bool m_isShowMaxCount;

	public Button m_button;

	public Button m_clickArea;

	public Image m_icon;

	public Text m_text;

	public Button m_addButton;

	public int ItemId { get; private set; }

	public long ItemCount { get; private set; }

	public ItemType ItemType { get; private set; }

	public CurrencyItemType CurrencyItemType { get; private set; }

	private event Action<int, ItemType> EventOnItemClick;

	public void ShowItem(int p1, bool p2 = false, Action<int, ItemType> p3 = null)
	{
		ShowItem(p1, null, p2, p3);
	}

	public void ShowItem(int p1, long? p2, bool p3 = false, Action<int, ItemType> p4 = null)
	{
		EventOnItemClick = p4;
		m_isShowMaxCount = p3;
		ItemId = p1;
		ItemType = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1)?.ItemType ?? ItemType.ItemType_Unknow;
		CurrencyItemType = CurrencyItemType.Item;
		ShowImpl(p2);
	}

	public void InitEnergy()
	{
		ButtonEx buttonEx = UIUtility.FindChildComponent<ButtonEx>(gameObject, "ClickAreaButton", p3: false);
		if (null != buttonEx)
		{
			buttonEx.onClick.RemoveAllListeners();
			buttonEx.OnClick.AddListener(OnEnergyTipButtonClick);
		}
	}

	public void ShowEnergy()
	{
		CurrencyItemType = CurrencyItemType.Energy;
		if ((bool)m_text)
		{
			m_text.text = GameStaticVar.gamePlayer._0024AJD() + "/" + GameStaticVar.gamePlayer._0024cJD();
		}
	}

	private void ShowImpl(long? p1)
	{
		UIUtility.SetItemIcon(m_icon, ItemId, ItemType);
		ItemCount = p1 ?? BagUtilty.GetItemNum(ItemId, ItemType);
		if ((bool)m_text)
		{
			m_text.text = (m_isShowMaxCount ? $"{ItemCount}/{GameStaticVar.gamePlayer._0024IID(ItemType, ItemId)}" : ItemCount.ToString());
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Transform transform = base.transform.Find("Icon");
		if (transform != null)
		{
			m_icon = transform.GetComponent<Image>();
		}
		m_text = base.transform.Find("Text").GetComponent<Text>();
		m_button = base.transform.GetComponent<Button>();
		if ((bool)m_button)
		{
			m_button.onClick.AddListener(OnButtonClick);
		}
		m_clickArea = UIUtility.FindChildComponent<Button>(gameObject, "ClickAreaButton");
		if (m_clickArea != null)
		{
			if (gameObject.name.Equals("Energy"))
			{
				m_clickArea.onClick.AddListener(OnEnergyTipButtonClick);
			}
			else
			{
				m_clickArea.onClick.AddListener(OnButtonClick);
			}
		}
		m_addButton = UIUtility.FindChildComponent<Button>(base.transform.gameObject, "AddButton", p3: false);
		if (m_addButton != null)
		{
			m_addButton.onClick.AddListener(OnButtonClick);
		}
	}

	private void OnEnergyTipButtonClick()
	{
		Vector3[] array = new Vector3[4];
		gameObject.GetComponent<RectTransform>().GetWorldCorners(array);
		EnergyDescUITask.StartTask(array);
	}

	private void OnButtonClick()
	{
		if (CurrencyItemType == CurrencyItemType.Energy)
		{
			BuyEnergyUITask.StartUITask();
		}
		else
		{
			if (ItemId == 0)
			{
				return;
			}
			if (EventOnItemClick != null)
			{
				EventOnItemClick(ItemId, ItemType);
				return;
			}
			GameObject p = gameObject;
			if ((bool)m_button)
			{
				p = m_button.gameObject;
			}
			else if ((bool)m_clickArea)
			{
				p = m_clickArea.gameObject;
			}
			CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType, ItemId, p);
		}
	}
}
