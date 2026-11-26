using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioCurrencyDesc : UIModule
{
	protected const string LIST_CONTENT = "list_content";

	protected const string TXT_NUM = "txt_num";

	protected LListBinderModuleWrap<CellScenarioCurrencyCost> m_listContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private int _difCurrency;

	private List<CreditCardBillInfo> _mergedCreditCardBills = new List<CreditCardBillInfo>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listContent = new LListBinderModuleWrap<CellScenarioCurrencyCost>("list_content", bind, this);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listContent.Dispose();
	}

	public override void Created()
	{
		m_listContent.SetOnAddAction(OnAddCurrency);
		_mergedCreditCardBills.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CreditCardBillInfo creditCardBill in AzurWorld.scenarioManager.RuntimeData.CreditCardBills)
		{
			if (dictionary.TryGetValue(creditCardBill.type, out var value))
			{
				CreditCardBillInfo creditCardBillInfo = _mergedCreditCardBills.get_Item(value);
				_mergedCreditCardBills.set_Item(value, new CreditCardBillInfo(creditCardBillInfo.day, creditCardBillInfo.stage, creditCardBillInfo.money + creditCardBill.money, creditCardBillInfo.type));
			}
			else
			{
				dictionary.Add(creditCardBill.type, _mergedCreditCardBills.Count);
				_mergedCreditCardBills.Add(creditCardBill);
			}
		}
		m_listContent.Count = _mergedCreditCardBills.Count;
		m_txtNum.Value = _difCurrency.ToString();
	}

	private void OnAddCurrency(GameObject go, int index, bool _, CellScenarioCurrencyCost cell)
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (_mergedCreditCardBills.Count > 0)
		{
			CreditCardBillInfo data = _mergedCreditCardBills.get_Item(Math.Clamp(index, 0, _mergedCreditCardBills.Count - 1));
			cell.SetData(data);
			_difCurrency += data.money;
		}
		else
		{
			cell.SetValue(runtimeData.Currency);
		}
	}
}
