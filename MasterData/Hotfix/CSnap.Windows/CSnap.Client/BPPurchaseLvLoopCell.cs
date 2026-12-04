using System.Collections;
using CSnap.Gameplay;

namespace CSnap.Client;

public class BPPurchaseLvLoopCell : UILoopCell
{
	private MonoBPPurchaseLvLoopCell _monoData;

	private int _showNum;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBPPurchaseLvLoopCell>();
		}
		UIUtils.SetActive(_monoData.txtLvSel.gameObject, flag: false);
		Signals.Get<BPRefreshLevelTextSfx>().AddListener(BPRefreshLevelTextSfx);
	}

	public override void OnReleaseCell()
	{
		Signals.Get<BPRefreshLevelTextSfx>().RemoveListener(BPRefreshLevelTextSfx);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_showNum = (int)dataList.get_Item(index);
		if (_showNum > 0)
		{
			_monoData.txtLvSel.SetText(IntToStringCache.ToStringCached(_showNum));
			_monoData.txtLvNum.SetText(IntToStringCache.ToStringCached(_showNum));
		}
		else
		{
			_monoData.txtLvSel.SetText(string.Empty);
			_monoData.txtLvNum.SetText(string.Empty);
		}
	}

	public void BPRefreshLevelTextSfx(int oldNum, int newNum)
	{
		if (_showNum == newNum)
		{
			UIUtils.SetActive(_monoData.txtLvNum.gameObject, flag: false);
			UIUtils.SetActive(_monoData.txtLvSel.gameObject, flag: true);
		}
		else
		{
			UIUtils.SetActive(_monoData.txtLvNum.gameObject, flag: true);
			UIUtils.SetActive(_monoData.txtLvSel.gameObject, flag: false);
		}
	}
}
