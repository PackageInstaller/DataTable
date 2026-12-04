using CSnap.Client;
using CSnap.UIFramework;
using Model;
using cfg.common;

public class ComResourceBtnItem : AUIItemView
{
	private MonoComResourceBtnItem _monoData;

	private ModelItem _modelItem;

	private UIButton _button;

	private ResourceBarData _data;

	private bool _isInit;

	private bool _isBind;

	public void ItemInit()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoComResourceBtnItem>();
			}
			if (_modelItem == null)
			{
				_modelItem = ModelFacade4All.GetModel<ModelItem>();
			}
			if (_button == null)
			{
				_button = GetComponent<UIButton>();
			}
		}
		if (!_isBind && isActiveAndEnabled)
		{
			_isBind = true;
			Signals.Get<RefreshResourcesItem>().AddListener(RefreshUI);
			_button.onClick.AddListener(OnItemClick);
			_monoData.btnAdd.onClick.AddListener(OnBtnAddClick);
		}
	}

	protected override void OnOpen()
	{
		ItemInit();
	}

	protected override void OnClose()
	{
		if (_isBind)
		{
			Signals.Get<RefreshResourcesItem>().RemoveListener(RefreshUI);
			_button.onClick.RemoveListener(OnItemClick);
			_monoData.btnAdd.onClick.RemoveListener(OnBtnAddClick);
			_isBind = false;
		}
	}

	public void SetData(ResourceBarData data)
	{
		_data = data;
		ItemInit();
		RefreshUI();
	}

	public void RefreshUI()
	{
		int itemID = (int)_data.itemID;
		long itemCount = _modelItem.GetItemCount(itemID);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemID);
		if (itemsBase != null)
		{
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItemIcon, small: true);
		}
		if (!_data.isShowNumeralUint)
		{
			_monoData.txtNum.SetText(itemCount.ToString());
		}
		else
		{
			_monoData.txtNum.SetText(295uL, itemCount.ToString());
		}
		bool flag = ModelFacade4All.GetModel<ModelItem>().CheckExchangeItem(itemID);
		_monoData.btnAdd.gameObject.SetActive(flag && _data.isShowAddBtn);
	}

	private void OnItemClick()
	{
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips((int)_data.itemID, 0L, transform);
	}

	private void OnBtnAddClick()
	{
		ModelFacade4All.GetModel<ModelItem>()?.TryExchangeItem((int)_data.itemID);
	}
}
