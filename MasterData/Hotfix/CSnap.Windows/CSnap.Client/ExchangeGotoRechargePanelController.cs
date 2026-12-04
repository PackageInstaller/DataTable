using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ExchangeGotoRechargePanelController : APanelController
{
	private enum LanguageID
	{
		TipsTitle = 711,
		ExchangeContent = 165018
	}

	private MonoExchangeGotoRechargePanelController monoData;

	private ModelPay _modelPay;

	private int _diff;

	private ComPayItem _comPayItem;

	protected override void OnOpen()
	{
		if (_modelPay == null)
		{
			_modelPay = ModelFacade4All.GetModel<ModelPay>();
		}
		if (_comPayItem == null)
		{
			_comPayItem = monoData.ComPayItem.gameObject.AddComponent<ComPayItem>();
		}
		if (Data != null)
		{
			_diff = ((GotoRechargeUIParamData)Data).diff;
		}
		LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.ExchangeContent), out var value);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(2);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
		string text = string.Format(value, IntToStringCache.ToStringCached(_diff), value2);
		monoData.txtContent.SetText(text);
		UIUtils.SetActive(_comPayItem.gameObject, flag: false);
		Signals.Get<RechargeRebateEndSignal>().AddListener(OnRechargeRebateEndSignal);
		Signals.Get<RefreshStoreRechargeRebateUISignal>().AddListener(OnRefreshStoreRechargeRebateUISignal);
		Signals.Get<RefreshStoreRechargeRebateSignal>().Dispatch();
	}

	protected override void OnClose()
	{
		Signals.Get<RechargeRebateEndSignal>().RemoveListener(OnRechargeRebateEndSignal);
		Signals.Get<RefreshStoreRechargeRebateUISignal>().RemoveListener(OnRefreshStoreRechargeRebateUISignal);
	}

	protected override void OnReset()
	{
	}

	private void InitPayItemUI()
	{
		UIUtils.SetActive(_comPayItem.gameObject, flag: true);
		int num = 0;
		List<RechargeRebate> dataList = PbConfigManager.GetTables().TbRechargeRebate.DataList;
		if (dataList == null || dataList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			RechargeRebate rechargeRebate = dataList.get_Item(i);
			bool flag = _modelPay.CheckRechargeRebate(rechargeRebate.Id);
			int num2 = 0;
			if (rechargeRebate.PaidCurrency.Count > 0)
			{
				num2 += rechargeRebate.PaidCurrency.First().Value;
			}
			if (flag)
			{
				if (rechargeRebate.PermanentGiftCurrency.Count > 0)
				{
					num2 += rechargeRebate.PermanentGiftCurrency.First().Value;
				}
			}
			else if (rechargeRebate.DoubleGiftCurrency.Count > 0)
			{
				num2 += rechargeRebate.DoubleGiftCurrency.First().Value;
			}
			if (num2 > _diff)
			{
				num = rechargeRebate.Id;
				break;
			}
		}
		if (num == 0)
		{
			num = dataList.Last().Id;
		}
		_comPayItem.SetData(num);
	}

	private void OnBtnCancelClick()
	{
		CloseUI();
	}

	private void OnBtnConfirmClick()
	{
		ModelFacade4Lobby.GetModel<ModelShop>().ShowRechargeWindow();
		MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
	}

	private void OnRefreshStoreRechargeRebateUISignal()
	{
		InitPayItemUI();
	}

	private void OnRechargeRebateEndSignal()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoExchangeGotoRechargePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
