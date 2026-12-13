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

	public void ShowItem(int _1, bool _1 = false, Action<int, ItemType> _1 = null)
	{
		ShowItem(_1, null, _1, _1);
	}

	public void ShowItem(int _1, long? _1, bool _1 = false, Action<int, ItemType> _1 = null)
	{
		EventOnItemClick = _1;
		m_isShowMaxCount = _1;
		ItemId = _1;
		ItemType = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1)?.ItemType ?? ItemType.ItemType_Unknow;
		CurrencyItemType = CurrencyItemType.Item;
		ShowImpl(_1);
	}

	public void InitEnergy()
	{
		ButtonEx buttonEx = UIUtility.FindChildComponent<ButtonEx>(gameObject, "ClickAreaButton", _1: false);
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
			m_text.text = GameStaticVar.gamePlayer._0024YiD() + "/" + GameStaticVar.gamePlayer._0024aID();
		}
	}

	private void ShowImpl(long? _1)
	{
		UIUtility.SetItemIcon(m_icon, ItemId, ItemType);
		ItemCount = _1 ?? BagUtilty.GetItemNum(ItemId, ItemType);
		if ((bool)m_text)
		{
			m_text.text = (m_isShowMaxCount ? $"{ItemCount}/{GameStaticVar.gamePlayer._0024GHD(ItemType, ItemId)}" : ItemCount.ToString());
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
		m_addButton = UIUtility.FindChildComponent<Button>(base.transform.gameObject, "AddButton", _1: false);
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
			GameObject gameObject = base.gameObject;
			if ((bool)m_button)
			{
				gameObject = m_button.gameObject;
			}
			else if ((bool)m_clickArea)
			{
				gameObject = m_clickArea.gameObject;
			}
			CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType, ItemId, gameObject);
		}
	}
}
