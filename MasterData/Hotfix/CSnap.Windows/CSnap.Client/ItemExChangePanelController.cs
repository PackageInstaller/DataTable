#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ItemExChangePanelController : APanelController
{
	private enum LanguageID
	{
		CurBuyCount = 507,
		Tips = 711
	}

	private MonoItemExChangePanelController monoData;

	private ModelItem _modelItem;

	private QuantitySelectorItem _quantitySelectorItem;

	private ComResourceBtnItemView _resourceItem;

	private int _itemId;

	private ExchangeFunction _tbExchange;

	private int _exchangeTBIndex;

	private int _sltCount = 1;

	private ComItem _comItemLeft;

	private ComItem _comItemRight;

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_quantitySelectorItem == null)
		{
			_quantitySelectorItem = monoData.QuantitySelectorItem.GetComponent<QuantitySelectorItem>();
		}
		if (_resourceItem == null)
		{
			_resourceItem = monoData.transResource.GetComponent<ComResourceBtnItemView>();
		}
		if (_comItemLeft == null)
		{
			_comItemLeft = monoData.ComItemLeft.GetComponent<ComItem>();
		}
		if (_comItemRight == null)
		{
			_comItemRight = monoData.ComItemRight.GetComponent<ComItem>();
		}
		_quantitySelectorItem.OnValueChanged = OnValueChanged;
		if (Data != null)
		{
			ItemExChangeUIParamData itemExChangeUIParamData = Data as ItemExChangeUIParamData;
			_itemId = itemExChangeUIParamData.itemId;
			_sltCount = 1;
		}
		Signals.Get<OnItemDataRefresh>().AddListener(RefreshUI);
		RefreshUI();
	}

	protected override void OnClose()
	{
		Signals.Get<OnItemDataRefresh>().RemoveListener(RefreshUI);
	}

	private void RefreshUI()
	{
		if (_itemId <= 0)
		{
			CSnapLogInstance.Error($"Error, ItemExChangePanelController 参数有误:{_itemId} !");
			return;
		}
		_tbExchange = PbConfigManager.GetTables().TbExchangeFunction.Get(_itemId);
		if (_tbExchange == null)
		{
			CSnapLogInstance.Error($"Error, TbExchangeFunction can't found the key:{_tbExchange} !");
			return;
		}
		RefreshResource();
		RefreshItem();
		RefreshFunction();
	}

	private void RefreshFunction()
	{
		int max = (int)_modelItem.GetItemCount(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex)) / _tbExchange.ConsumptionRatio.get_Item(_exchangeTBIndex);
		_quantitySelectorItem.SetData(_sltCount, 1, max);
	}

	private void RefreshResource()
	{
		_resourceItem.ClearItem();
		_resourceItem.SetItemId(_itemId);
		_resourceItem.SetItemId(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex));
		_resourceItem.Apply();
	}

	private void RefreshItem()
	{
		_comItemLeft.ShowItemView(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex), 0L);
		_comItemRight.ShowItemView(_itemId, 0L);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex));
		monoData.txtItemNameLeft.SetTBText(itemsBase.Name);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		monoData.txtItemNameRight.SetTBText(itemsBase2.Name);
	}

	private void RefreshItemNum()
	{
		string textCost = UIUtils.GetTextCost(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex), _sltCount * _tbExchange.ConsumptionRatio.get_Item(_exchangeTBIndex));
		_comItemLeft.SetNumStr(textCost);
		_comItemRight.SetNumStr(UIUtils.Number2String(_sltCount * _tbExchange.RedeemQuantities.get_Item(_exchangeTBIndex)));
	}

	private void OnValueChanged(int res)
	{
		_sltCount = res;
		RefreshItemNum();
	}

	private void OnBtnConfirmClick()
	{
		if (!_modelItem.CheckIsEnough(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex), _tbExchange.ConsumptionRatio.get_Item(_exchangeTBIndex) * _sltCount))
		{
			if (!_modelItem.TrySimpleExchangeItemAutoDiff(_tbExchange.ConsumedItems.get_Item(_exchangeTBIndex), _tbExchange.ConsumptionRatio.get_Item(_exchangeTBIndex) * _sltCount))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(249uL);
			}
		}
		else
		{
			_modelItem.Req_ExchangeItem(_itemId, 0, _sltCount);
			CloseUI();
		}
	}

	private void OnBtnCancelClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemExChangePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
	}
}
