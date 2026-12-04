#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.client;

namespace CSnap.Client;

public class ComResourceBtnItemView : AUIItemView
{
	private UIList_New _uiList;

	public int resourceBarId = 1;

	private List<ResourceBarData> _barData = new List<ResourceBarData>();

	private bool _isTakeover;

	protected override void OnOpen()
	{
		if (_uiList == null)
		{
			_uiList = GetComponent<UIList_New>();
		}
		if (_isTakeover)
		{
			RefreshUI();
		}
		else
		{
			SetResourceBarId(resourceBarId);
		}
	}

	protected override void OnClose()
	{
		if (_uiList != null)
		{
			_uiList.IdleAll();
		}
	}

	private void RefreshUI()
	{
		if (_uiList == null)
		{
			return;
		}
		_uiList.IdleAll();
		if (_barData.Count != 0)
		{
			for (int i = 0; i < _barData.Count; i++)
			{
				_uiList.AddListItem().GetComponent<ComResourceBtnItem>().SetData(_barData.get_Item(i));
			}
		}
	}

	public void SetResourceBarId(int resourceBarId)
	{
		_isTakeover = true;
		if (resourceBarId == 0)
		{
			return;
		}
		ResourceBar resourceBar = PbConfigManager.GetTables().TbResourceBar.Get(resourceBarId);
		if (resourceBar == null)
		{
			CSnapLogInstance.Error("！！资源栏配置查询不到，id：" + resourceBarId);
			return;
		}
		_barData.Clear();
		List<List<int>> resourceShow = resourceBar.ResourceShow;
		for (int i = 0; i < resourceShow.Count; i++)
		{
			_barData.Add(Config2BarData(resourceShow.get_Item(i)));
		}
		RefreshUI();
	}

	public void SetItemId(int itemID, bool isShowAddBtn = false)
	{
		_isTakeover = true;
		if (itemID != 0)
		{
			ResourceBarData item = new ResourceBarData
			{
				itemID = (uint)itemID,
				isShowAddBtn = (isShowAddBtn && ModelFacade4All.GetModel<ModelItem>().CheckExchangeItem(itemID))
			};
			_barData.Add(item);
		}
	}

	public void Apply()
	{
		RefreshUI();
	}

	public void ClearItem()
	{
		_barData.Clear();
		RefreshUI();
	}

	private ResourceBarData Config2BarData(List<int> configData)
	{
		ResourceBarData result = default;
		if (configData.Count < 3)
		{
			CSnapLogInstance.Error("！！资源栏配置不完整");
			return result;
		}
		result.itemID = (uint)configData.get_Item(0);
		result.isShowNumeralUint = configData.get_Item(1) != 1;
		result.isShowAddBtn = configData.get_Item(2) == 1 && ModelFacade4All.GetModel<ModelItem>().CheckExchangeItem(configData.get_Item(0));
		return result;
	}
}
