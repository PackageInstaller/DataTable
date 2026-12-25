using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonCurrencyItemsUIController : UIControllerBase
{
	private List<CurrencyItemUIController> m_currencyCtrl = new List<CurrencyItemUIController>();

	private CurrencyItemUIController m_energyCtrl;

	private List<int> m_showItems = new List<int>();

	protected ProjectUPlayerContext m_playerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	private event Action<int, ItemType> m_eventOnItemClick;

	public void Init(int p1, List<int> p2, bool p3 = false)
	{
		m_currencyCtrl.Clear();
		m_energyCtrl = null;
		int num = 0;
		for (int i = 0; i < p1; i++)
		{
			Transform transform = base.transform.Find("Currency" + (i + 1));
			if (transform != null)
			{
				CurrencyItemUIController item = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(transform.gameObject);
				m_currencyCtrl.Add(item);
				num++;
			}
		}
		if (p3 && m_currencyCtrl.Count > 0)
		{
			for (int j = 0; j < p1 - num; j++)
			{
				CurrencyItemUIController component = GameObjectInstanteUtil.Instantiate(m_currencyCtrl.get_Item(0).gameObject, base.transform).GetComponent<CurrencyItemUIController>();
				component.BindFields();
				m_currencyCtrl.Add(component);
			}
		}
		Transform transform2 = base.transform.Find("Energy");
		if (transform2 != null)
		{
			m_energyCtrl = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(transform2.gameObject);
		}
		m_showItems = p2;
	}

	public void RegisterItemClick(Action<int, ItemType> p1)
	{
		m_eventOnItemClick = p1;
	}

	public void RefreshItems(List<int> p1, bool p2 = false, bool p3 = true)
	{
		if (p1.Count > m_currencyCtrl.Count)
		{
			Init(p1.Count, p1, p3: true);
		}
		m_showItems = p1;
		Refresh(p2, p3);
	}

	public void Refresh(bool p1 = false, bool p2 = true)
	{
		if (p2 && !gameObject.activeSelf)
		{
			Debug.LogWarning("in CommonCurrencyItemsUIController, refresh ");
			return;
		}
		for (int i = 0; i < m_currencyCtrl.Count; i++)
		{
			CurrencyItemUIController currencyItemUIController = m_currencyCtrl.get_Item(i);
			if (m_showItems != null && i < m_showItems.Count)
			{
				currencyItemUIController.SetActiveSafely(p2: true);
				currencyItemUIController.ShowItem(m_showItems.get_Item(i), p1, m_eventOnItemClick);
			}
			else
			{
				currencyItemUIController.SetActiveSafely(p2: false);
			}
		}
		if ((bool)m_energyCtrl)
		{
			m_energyCtrl.ShowEnergy();
		}
	}

	public void ResetEnergy(CurrencyItemUIController p1)
	{
		if (!(p1 == null))
		{
			m_energyCtrl = p1;
			p1.ShowEnergy();
		}
	}

	private void Awake()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd += UpdatePlayerResource;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, UpdatePlayerResource);
	}

	protected override void OnDestroy()
	{
		UnRegisterListner();
		m_energyCtrl = null;
		m_currencyCtrl.Clear();
		base.OnDestroy();
	}

	protected void UnRegisterListner()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd -= UpdatePlayerResource;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, UpdatePlayerResource);
	}

	private void UpdatePlayerResource()
	{
		Refresh();
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		Refresh();
	}
}
