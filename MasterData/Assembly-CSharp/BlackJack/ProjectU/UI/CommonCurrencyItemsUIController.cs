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

	public void Init(int _1, List<int> _1, bool _1 = false)
	{
		m_currencyCtrl.Clear();
		m_energyCtrl = null;
		int num = 0;
		for (int i = 0; i < _1; i++)
		{
			Transform transform = base.transform.Find("Currency" + (i + 1));
			if (transform != null)
			{
				CurrencyItemUIController item = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(transform.gameObject);
				m_currencyCtrl.Add(item);
				num++;
			}
		}
		if (_1 && m_currencyCtrl.Count > 0)
		{
			for (int j = 0; j < _1 - num; j++)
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
		m_showItems = _1;
	}

	public void RegisterItemClick(Action<int, ItemType> _1)
	{
		m_eventOnItemClick = _1;
	}

	public void RefreshItems(List<int> _1, bool _1 = false, bool _1 = true)
	{
		if (_1.Count > m_currencyCtrl.Count)
		{
			Init(_1.Count, _1, _1: true);
		}
		m_showItems = _1;
		Refresh(_1, _1);
	}

	public void Refresh(bool _1 = false, bool _1 = true)
	{
		if (_1 && !gameObject.activeSelf)
		{
			Debug.LogWarning("in CommonCurrencyItemsUIController, refresh ");
			return;
		}
		for (int i = 0; i < m_currencyCtrl.Count; i++)
		{
			CurrencyItemUIController currencyItemUIController = m_currencyCtrl.get_Item(i);
			if (m_showItems != null && i < m_showItems.Count)
			{
				currencyItemUIController.SetActiveSafely(_1: true);
				currencyItemUIController.ShowItem(m_showItems.get_Item(i), _1, m_eventOnItemClick);
			}
			else
			{
				currencyItemUIController.SetActiveSafely(_1: false);
			}
		}
		if ((bool)m_energyCtrl)
		{
			m_energyCtrl.ShowEnergy();
		}
	}

	public void ResetEnergy(CurrencyItemUIController _1)
	{
		if (!(_1 == null))
		{
			m_energyCtrl = _1;
			_1.ShowEnergy();
		}
	}

	private void Awake()
	{
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024iJd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd += UpdatePlayerResource;
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, UpdatePlayerResource);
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
			m_playerContext.GamePlayer._0024IJd(PlayerContext_OnEnergyChange);
			m_playerContext.EventOnPlayerInfoInitEnd -= UpdatePlayerResource;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, UpdatePlayerResource);
	}

	private void UpdatePlayerResource()
	{
		Refresh();
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		Refresh();
	}
}
