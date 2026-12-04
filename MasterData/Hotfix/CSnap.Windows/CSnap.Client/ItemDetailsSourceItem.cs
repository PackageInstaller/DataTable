using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class ItemDetailsSourceItem : AUIItemView
{
	private MonoItemDetailsSourceItem _monoData;

	private int _itemId;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoItemDetailsSourceItem>();
		}
	}

	public void SetData(int itemId)
	{
		BindUI();
		_itemId = itemId;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (_itemId == 0)
		{
			gameObject.SetActive(value: false);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null || itemsBase.ObtainId.Count == 0)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		_monoData.listSource.IdleAll();
		for (int i = 0; i < itemsBase.ObtainId.Count; i++)
		{
			int data = itemsBase.ObtainId.get_Item(i);
			_monoData.listSource.AddListItem().GetComponent<ItemDetailsSourceItemCell>().setData(data);
		}
	}
}
