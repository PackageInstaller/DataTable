using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ComBtnV2ItemConsume : AUIItemView
{
	public UIList_New uiList;

	private List<ConsumeData> _consumeDataList = new List<ConsumeData>();

	private ModelItem _modelItem;

	private bool _isEnough;

	protected override void OnClose()
	{
		base.OnClose();
		ItemClear();
		_isEnough = false;
	}

	public void AddConsumeData(int itemId, int consumeNum, bool showCur = false)
	{
		ConsumeData item = new ConsumeData
		{
			id = itemId,
			num = consumeNum,
			showCur = showCur
		};
		_consumeDataList.Add(item);
	}

	public void Apply()
	{
		uiList.IdleAll();
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		CheckItemEnough();
		if (uiList == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (_consumeDataList.Count <= 0)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		for (int i = 0; i < _consumeDataList.Count; i++)
		{
			ConsumeData data = _consumeDataList.get_Item(i);
			if (PbConfigManager.GetTables().TbItemsBase.Get(data.id) == null)
			{
				break;
			}
			ComBtnV2ItemConsumeItem component = uiList.AddListItem().GetComponent<ComBtnV2ItemConsumeItem>();
			if (component != null)
			{
				component.SetData(data);
			}
		}
	}

	public bool IsItemEnough()
	{
		return _isEnough;
	}

	public void ItemClear()
	{
		_consumeDataList.Clear();
		uiList.IdleAll();
	}

	public void ClearData()
	{
		_consumeDataList.Clear();
	}

	private void CheckItemEnough()
	{
		if (_modelItem == null)
		{
			return;
		}
		for (int i = 0; i < _consumeDataList.Count; i++)
		{
			if (_modelItem.GetItemCount(_consumeDataList.get_Item(i).id) < _consumeDataList.get_Item(i).num)
			{
				_isEnough = false;
				return;
			}
		}
		_isEnough = true;
	}
}
