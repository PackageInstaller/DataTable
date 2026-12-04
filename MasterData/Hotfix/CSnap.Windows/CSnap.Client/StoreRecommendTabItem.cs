using System.Collections;
using cfg.client;

namespace CSnap.Client;

public class StoreRecommendTabItem : AUISelectLoopCell
{
	private MonoStoreRecommendTabItem _monoData;

	private UIButton _button;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreRecommendTabItem>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		int key = (int)dataList.get_Item(index);
		ShopShow shopShow = PbConfigManager.GetTables().TbShopShow.Get(key);
		_monoData.txtTitle.SetTBText(shopShow.Title);
		UIUtils.SetImageAsync(UIUtils.GetImagePath(shopShow.Icon), _monoData.rawimgTab);
		OnSelected(IsSelect);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_button.interactable = !isSelect;
	}
}
