using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCurrency : UIModule
{
	private LList m_resList;

	private TableComponent<CellCurrency> m_tableCurrency;

	private List<int> m_currency;

	private Dictionary<int, int> m_dicCurrency;

	private bool m_isRogueInside;

	public override void Created()
	{
		m_resList = bind.GetComponent<LList>("resList");
		LList resList = m_resList;
		resList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(resList.onAddHandler, new Action<GameObject, int, bool>(OnAddCurrencyItem));
		m_currency = new List<int>();
		m_dicCurrency = new Dictionary<int, int>();
		m_tableCurrency = AddComponent<TableComponent<CellCurrency>>();
	}

	public override void Destroy()
	{
		base.Destroy();
		LList resList = m_resList;
		resList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(resList.onAddHandler, new Action<GameObject, int, bool>(OnAddCurrencyItem));
	}

	private void OnAddCurrencyItem(GameObject go, int index, bool isAnim)
	{
		CellCurrency cellCurrency = m_tableCurrency.Spawn(go, index);
		int num = LuaShitManager.L_PlayerStore.DoFunc<int, int>("getCurrencyNum", m_currency.get_Item(index));
		int key = m_currency.get_Item(index);
		if (m_dicCurrency.ContainsKey(key))
		{
			num = m_dicCurrency.get_Item(key);
		}
		cellCurrency.SetCurrency(m_currency.get_Item(index), num, m_isRogueInside);
	}

	public void AddCurrency(int id, int num = 0, bool isRogueInside = false)
	{
		if (!m_currency.Contains(id))
		{
			m_currency.Add(id);
			m_dicCurrency.Add(id, num);
		}
		else
		{
			m_dicCurrency.set_Item(id, num);
		}
		m_isRogueInside = isRogueInside;
		m_resList.totalCount = m_currency.Count;
		m_resList.ReloadData();
	}
}
