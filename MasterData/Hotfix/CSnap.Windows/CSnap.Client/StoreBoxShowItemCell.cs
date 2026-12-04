#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using Model;

namespace CSnap.Client;

public class StoreBoxShowItemCell : AUISelectLoopCell
{
	private MonoStoreBoxShowItemCell monoData;

	private int itemId;

	private ComItem comItem;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoStoreBoxShowItemCell>();
		}
		if (comItem == null)
		{
			comItem = monoData.ComItem.GetComponent<ComItem>();
		}
		comItem.SetClickItemAction(ClearClickFunction);
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		monoData.goFree.SetActive(value: false);
		RewardData data = (RewardData)dataList.get_Item(index);
		itemId = (int)data.id;
		if (PbConfigManager.GetTables().TbItemsBase.Get(itemId) == null)
		{
			CSnapLogInstance.Error("这个商品在配表中找不到：" + IntToStringCache.ToStringCached(itemId));
			return;
		}
		comItem.ShowItemView(data, hideName: true);
		bool flag = ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(itemId);
		UIUtils.SetActive(monoData.goOwned, flag);
		if (_selectHandler != null)
		{
			OnSelected(IsSelect);
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_btn.interactable = !IsSelect;
	}

	public void ClearClickFunction()
	{
	}

	public void SetIsFree(bool isFree)
	{
		monoData.goFree.SetActive(isFree);
	}
}
