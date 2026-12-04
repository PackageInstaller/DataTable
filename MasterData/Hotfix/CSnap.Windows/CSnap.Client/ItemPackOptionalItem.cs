using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ItemPackOptionalItem : AUISelectLoopCell
{
	private MonoItemPackOptionalItem _monoData;

	private UIButton _btn;

	private ComItem _item;

	private RewardData _rewardData;

	private int _curCount;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoItemPackOptionalItem>();
		}
		if (_item == null)
		{
			_item = _monoData.transComItem.GetComponent<ComItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		_monoData.btnRemove.onClick.AddListener(ClickRemove);
		Signals.Get<CardExchangeMultipleRefreshSignal>().AddListener(Refresh);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnRemove.onClick.RemoveListener(ClickRemove);
		Signals.Get<CardExchangeMultipleRefreshSignal>().RemoveListener(Refresh);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_rewardData = (RewardData)dataList.get_Item(index);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)_rewardData.id);
		_monoData.txtItemName.SetTBText(itemsBase.Name);
		long num = ModelFacade4All.GetModel<ModelItem>().GetItemCount((int)_rewardData.id);
		if (itemsBase.Type == 106 || itemsBase.Type == 105)
		{
			num = (ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem((int)_rewardData.id) ? 1 : 0);
		}
		_monoData.txtItemNum.SetText($"{UIUtils.GetLanguageText(506)}:{num}");
		_monoData.transComItem.GetComponent<ComItem>().ShowItemView((int)_rewardData.id, 0L);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
	}

	public override void OnClick()
	{
		base.OnClick();
		ChangeValue(1);
	}

	private void ClickBtn()
	{
		ChangeValue(1);
	}

	public void SetSelectCount(int count)
	{
		_monoData.goSelect.gameObject.SetActive(count > 0);
		_monoData.btnRemove.gameObject.SetActive(count > 0);
		_monoData.txtSelectNum.SetText(count.ToString());
		_curCount = count;
	}

	private void ClickRemove()
	{
		ChangeValue(-1);
	}

	private void ChangeValue(int value)
	{
		Signals.Get<CardExchangeMultipleChoiceSignal>().Dispatch((int)_rewardData.id, value);
	}

	private void Refresh(int itemid, int addcount)
	{
		if (itemid == (int)_rewardData.id)
		{
			SetSelectCount(_curCount + addcount);
		}
	}
}
