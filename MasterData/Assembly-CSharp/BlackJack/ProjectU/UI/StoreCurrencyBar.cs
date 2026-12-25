using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class StoreCurrencyBar : UIControllerBase
{
	public List<int> m_showCurrency = new List<int>(2);

	private List<StoreCurrencySlot> m_currencySlotCtrl = new List<StoreCurrencySlot>();

	private StoreFameCurrencySlot m_currencyFameSlotCtrl;

	private StoreVoucherCurrencySlot m_voucherSlotCtrl;

	[AutoBind("./Money", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CurrencySlot1;

	[AutoBind("./Gold", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CurrencySlot2;

	[AutoBind("./Reputation", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CurrencySlot3;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CurrencyFameSlot;

	[AutoBind("./Voucher", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_voucherSlot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_CurrencySlot1 != null)
		{
			m_currencySlotCtrl.Add(GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_CurrencySlot1));
		}
		if (m_CurrencySlot2 != null)
		{
			m_currencySlotCtrl.Add(GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_CurrencySlot2));
		}
		if (m_CurrencySlot3 != null)
		{
			m_currencySlotCtrl.Add(GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_CurrencySlot3));
		}
		if (m_CurrencyFameSlot != null)
		{
			m_currencyFameSlotCtrl = GameObjectUtility.AddControllerToGameObject<StoreFameCurrencySlot>(m_CurrencyFameSlot);
		}
		if (m_voucherSlot != null)
		{
			m_voucherSlotCtrl = GameObjectUtility.AddControllerToGameObject<StoreVoucherCurrencySlot>(m_voucherSlot);
		}
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024lpd(OnChange);
	}

	public override void Clear()
	{
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024Lpd(OnChange);
		base.Clear();
	}

	public void OnChange(CurrencyType p1, long p2)
	{
		for (int i = 0; i < m_currencySlotCtrl.Count; i++)
		{
			if (!(m_currencySlotCtrl.get_Item(i) == null))
			{
				m_currencySlotCtrl.get_Item(i).OnChange(p1, p2);
			}
		}
	}

	public void Show(List<CurrencyType> p1, bool p2 = false)
	{
		List<int> list = new List<int>();
		if (p1 != null)
		{
			foreach (CurrencyType item in p1)
			{
				list.Add((int)item);
			}
		}
		ShowItems(list);
		if (m_voucherSlotCtrl != null)
		{
			m_voucherSlotCtrl.SetShowState(p2);
		}
	}

	public void ShowItems(List<int> p1)
	{
		m_showCurrency.Clear();
		m_currencyFameSlotCtrl.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				int num = p1.get_Item(i);
				if (m_currencyFameSlotCtrl != null && num == 34)
				{
					m_currencyFameSlotCtrl.Show();
				}
				m_showCurrency.Add(num);
			}
		}
		m_showCurrency.Sort((int num2, int num3) => num2 - num3);
		if (m_showCurrency.Count < 1)
		{
			m_showCurrency.Add(1);
			m_showCurrency.Add(2);
		}
		else if (m_showCurrency.Count < 2)
		{
			if (!m_showCurrency.Contains(2))
			{
				m_showCurrency.Add(2);
			}
			else if (!m_showCurrency.Contains(1))
			{
				m_showCurrency.Add(1);
			}
		}
		Refresh();
	}

	public void Refresh()
	{
		for (int i = 0; i < m_currencySlotCtrl.Count; i++)
		{
			if (!(m_currencySlotCtrl.get_Item(i) == null))
			{
				if (i >= m_showCurrency.Count)
				{
					m_currencySlotCtrl.get_Item(i).SetActiveSafely(p2: false);
					continue;
				}
				m_currencySlotCtrl.get_Item(i).SetActiveSafely(p2: true);
				m_currencySlotCtrl.get_Item(i).ShowItem(m_showCurrency.get_Item(i));
			}
		}
		if (m_voucherSlotCtrl != null && m_voucherSlotCtrl.gameObject.activeSelf)
		{
			m_voucherSlotCtrl.Refresh();
		}
	}
}
