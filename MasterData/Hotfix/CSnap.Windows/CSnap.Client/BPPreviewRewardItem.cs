using System.Collections;

namespace CSnap.Client;

public class BPPreviewRewardItem : AUILoopCell
{
	private MonoBPPreviewRewardItem _monoData;

	private ComItem _comItem;

	private BPPreviewRewardData _selCellData;

	private BPPreviewRewardData _data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBPPreviewRewardItem>();
		}
		if (_comItem == null)
		{
			_comItem = _monoData.transComItem.GetComponent<ComItem>();
		}
		_comItem.SetClickItemAction(OnComItemClick);
		Signals.Get<BPPreviewRewardCellSignal>().AddListener(OnBPPreviewRewardCellSignal);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		Signals.Get<BPPreviewRewardCellSignal>().RemoveListener(OnBPPreviewRewardCellSignal);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_data = (BPPreviewRewardData)dataList.get_Item(index);
		_comItem.ShowItemView(_data.itemId, _data.itemNum, hideName: true);
		_monoData.txtLevel.SetText("Lv." + _data.level);
		OnSelected();
	}

	private void OnSelected()
	{
		UIUtils.SetActive(_monoData.imgSlc.gameObject, _selCellData.bpId == _data.bpId && _selCellData.level == _data.level && _selCellData.itemId == _data.itemId);
	}

	private void OnComItemClick()
	{
		Signals.Get<BPPreviewRewardCellSignal>().Dispatch(_data.bpId, _data.level, _data.itemId);
	}

	private void OnBPPreviewRewardCellSignal(int bpId, int level, int itemId)
	{
		_selCellData.bpId = bpId;
		_selCellData.level = level;
		_selCellData.itemId = itemId;
		OnSelected();
	}
}
