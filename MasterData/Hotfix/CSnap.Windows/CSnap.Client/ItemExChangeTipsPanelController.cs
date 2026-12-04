using System;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ItemExChangeTipsPanelController : APanelController
{
	private enum LanguageID
	{
		ExchangeContent = 165015
	}

	private MonoItemExChangeTipsPanelController monoData;

	private ComResourceBtnItemView _resourceItem;

	private int _exchangeTBIndex;

	private int _id;

	private int _count;

	private bool _canClose;

	private Action _action;

	protected override void OnOpen()
	{
		if (_resourceItem == null)
		{
			_resourceItem = monoData.transResource.GetComponent<ComResourceBtnItemView>();
		}
		Signals.Get<ShowItemExChangeTipsSignal>().AddListener(OnShowItemExChangeTipsSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<ShowItemExChangeTipsSignal>().RemoveListener(OnShowItemExChangeTipsSignal);
	}

	private void OnShowItemExChangeTipsSignal(int id, int count, Action action)
	{
		_canClose = false;
		_id = id;
		_count = count;
		_action = action;
		RefreshUI();
	}

	private void RefreshUI()
	{
		ExchangeFunction exchangeFunction = PbConfigManager.GetTables().TbExchangeFunction.Get(_id);
		int num = (int)math.ceil((float)_count / (float)exchangeFunction.RedeemQuantities.get_Item(0));
		LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.ExchangeContent), out var value);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_id);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(exchangeFunction.ConsumedItems.get_Item(0));
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase2.Name, out var value3);
		string text = string.Format(value, value2, exchangeFunction.ConsumptionRatio.get_Item(0) * num, value3, exchangeFunction.RedeemQuantities.get_Item(0) * num);
		monoData.txtDesc.SetText(text);
		_resourceItem.ClearItem();
		_resourceItem.SetItemId(_id);
		_resourceItem.SetItemId(exchangeFunction.ConsumedItems.get_Item(_exchangeTBIndex));
		_resourceItem.Apply();
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnCancelClick()
	{
		CloseUI();
	}

	private void OnBtnConfirmClick()
	{
		int id = _id;
		Action action = _action;
		ModelItem modelItem = ModelFacade4All.GetModel<ModelItem>();
		ExchangeFunction exchangeFunction = PbConfigManager.GetTables().TbExchangeFunction.Get(_id);
		int CalculatePurchases = (int)math.ceil((float)_count / (float)exchangeFunction.RedeemQuantities.get_Item(0));
		int num = (int)modelItem.GetItemCount(exchangeFunction.ConsumedItems.get_Item(0)) - exchangeFunction.ConsumptionRatio.get_Item(0) * CalculatePurchases;
		_canClose = true;
		if (num >= 0)
		{
			modelItem.Req_ExchangeItem(id, 0, CalculatePurchases, action);
		}
		else
		{
			modelItem.TrySimpleExchangeItem(exchangeFunction.ConsumedItems.get_Item(0), -num, () =>
			{
				modelItem.Req_ExchangeItem(id, 0, CalculatePurchases, action);
			});
		}
		if (_canClose)
		{
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemExChangeTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
