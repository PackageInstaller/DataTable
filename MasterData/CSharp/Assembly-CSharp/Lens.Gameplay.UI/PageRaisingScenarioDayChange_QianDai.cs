using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageRaisingScenarioDayChange_QianDai")]
public class PageRaisingScenarioDayChange_QianDai : PageRaisingScenarioDayChange
{
	private enum EDayChangeStep
	{
		Day,
		Attribute,
		Currency
	}

	protected const string GO_ATTRIBUTE = "go_attribute";

	protected const string GO_CURRENCY = "go_currency";

	protected const string LIST_CURRENCY = "list_currency";

	protected const string TXT_TOTLE_NUM = "txt_totleNum";

	protected GameObjectBinderWrapBool m_goAttribute;

	protected GameObjectBinderWrapBool m_goCurrency;

	protected LListBinderModuleWrap<CellScenarioCurrencyCostDayChange> m_listCurrency;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTotleNum;

	private const int CREDIT_CARD_HISTORY_TYPE_REPAY = 1;

	private TimerComponent _timerComponent;

	private EDayChangeStep _step;

	private readonly List<CreditCardBillInfo> _mergedCreditCardBills = new List<CreditCardBillInfo>();

	private readonly Dictionary<int, int> _billTypeIndexes = new Dictionary<int, int>();

	protected override string PathImgDay => "UI/Texture/Scenario_Cul104001/DayChange__Cul104001/tex_cul104001_transition_text_0{0}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_goAttribute = new GameObjectBinderWrapBool("go_attribute", bind);
		m_goCurrency = new GameObjectBinderWrapBool("go_currency", bind);
		m_listCurrency = new LListBinderModuleWrap<CellScenarioCurrencyCostDayChange>("list_currency", bind, this);
		m_txtTotleNum = new LTextMeshProUGUIBinderWrap<string>("txt_totleNum", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCurrency.Dispose();
	}

	public override void Created()
	{
		m_btnHitArea.Add = BtnHandle_OnHitArea;
		m_listAttribute.SetOnAddAction(OnAddAttribute);
		m_listCurrency.SetOnAddAction(OnAddCurrency);
		_timerComponent = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		_step = EDayChangeStep.Day;
		m_toggleDayshow.Value = true;
		m_goAttribute.Value = false;
		m_goCurrency.Value = false;
	}

	protected override void BtnHandle_OnHitArea()
	{
		if (_step == EDayChangeStep.Day)
		{
			ShowAttribute();
		}
		else if (_step == EDayChangeStep.Attribute && AzurWorld.scenarioManager.RuntimeData.PreviousDayWasTrial)
		{
			ShowCurrency();
		}
		else
		{
			AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateMain);
		}
	}

	private void ShowAttribute()
	{
		_step = EDayChangeStep.Attribute;
		m_toggleDayshow.Value = false;
		m_goAttribute.Value = true;
		m_goCurrency.Value = false;
		m_listAttribute.Count = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
		PlayAttributeAnimations();
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Clear_Switch");
	}

	private void ShowCurrency()
	{
		_step = EDayChangeStep.Currency;
		m_goAttribute.Value = false;
		m_goCurrency.Value = true;
		RefreshCurrency();
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		if (_step == EDayChangeStep.Currency)
		{
			RefreshCurrency();
		}
	}

	private void RefreshCurrency()
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		int num = runtimeData.CurStage - 1;
		_mergedCreditCardBills.Clear();
		_billTypeIndexes.Clear();
		foreach (CreditCardHistoryInfo creditCardHistory in runtimeData.CreditCardHistories)
		{
			if (creditCardHistory.cardType == 1 && ((creditCardHistory.stage > 0) ? creditCardHistory.stage : runtimeData.GetStageByTrainDay(creditCardHistory.day)) == num)
			{
				if (_billTypeIndexes.TryGetValue(creditCardHistory.type, out var value))
				{
					CreditCardBillInfo creditCardBillInfo = _mergedCreditCardBills.get_Item(value);
					_mergedCreditCardBills.set_Item(value, new CreditCardBillInfo(creditCardBillInfo.day, creditCardBillInfo.stage, creditCardBillInfo.money + creditCardHistory.money, creditCardBillInfo.type));
				}
				else
				{
					_billTypeIndexes.Add(creditCardHistory.type, _mergedCreditCardBills.Count);
					_mergedCreditCardBills.Add(new CreditCardBillInfo(creditCardHistory.day, creditCardHistory.stage, creditCardHistory.money, creditCardHistory.type));
				}
			}
		}
		m_txtTotleNum.Value = runtimeData.Currency.ToString();
		m_listCurrency.Count = _mergedCreditCardBills.Count;
	}

	private void PlayAttributeAnimations()
	{
		_timerComponent.AddTimerOnce("AttributeAnimDelay", (float _) =>
		{
			int num = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				int cellIndex = num2;
				float interval = (float)(num - 1 - num2) * 0.033f;
				_timerComponent.AddTimerOnce($"CellAnim_{cellIndex}", (float num3) =>
				{
					if (m_listAttribute.ModuleTable.TryGetCell(cellIndex, out var cell))
					{
						cell.gameObject.SetActive(value: true);
						cell.PlayAnimation(cellIndex);
					}
				}, interval);
			}
		}, 0.1f);
	}

	private void OnAddAttribute(GameObject go, int index, bool _, CellScenarioAttrDayChange cell)
	{
		int[] attributeKeys = AzurWorld.scenarioManager.RuntimeData.attributeKeys;
		int attrId = attributeKeys[Math.Clamp(index, 0, attributeKeys.Length - 1)];
		cell.Init(attrId);
		cell.gameObject.SetActive(value: false);
	}

	private void OnAddCurrency(GameObject go, int index, bool _, CellScenarioCurrencyCostDayChange cell)
	{
		if (_mergedCreditCardBills.Count != 0)
		{
			CreditCardBillInfo data = _mergedCreditCardBills.get_Item(Math.Clamp(index, 0, _mergedCreditCardBills.Count - 1));
			cell.SetData(data);
		}
	}
}
