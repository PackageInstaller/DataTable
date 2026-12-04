namespace CSnap.Client;

public class BPTopTabBtnItem : TabBtnSelectLoopCell
{
	private MonoBPTopTabBtnItem _monoData;

	private CommonTabData _tabData;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBPTopTabBtnItem>();
		}
	}

	public override void SetLineShow(bool isShow)
	{
		UIUtils.SetActive(_monoData.goLine, isShow);
	}

	public override void RefreshTitle(string titleTxt)
	{
		_monoData.txtTabName.SetText(titleTxt);
		_monoData.txtTabNameNoSel.SetText(titleTxt);
	}

	public override void SetShowRedDot(bool isShow)
	{
		_monoData.reddotItem.SetShowRedDot(isShow);
	}

	public override void UnbindRedDotitem()
	{
		_monoData.reddotItem.UnbindRedDot();
	}

	public override void BindRedDotItem()
	{
		_monoData.reddotItem.SetCustomRefreshFunc(tabData.redCustomRefreshFunc);
		_monoData.reddotItem.BindRedDot(tabData.redDot, tabData.redParam);
	}
}
