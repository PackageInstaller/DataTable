namespace CSnap.Client;

public class ComTopTabBtnItem : TabBtnSelectLoopCell
{
	public MonoComTopTabBtnItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComTopTabBtnItem>();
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
		_monoData.reddotRedDot.SetShowRedDot(isShow);
	}

	public override void UnbindRedDotitem()
	{
		_monoData.reddotRedDot.UnbindRedDot();
	}

	public override void BindRedDotItem()
	{
		_monoData.reddotRedDot.SetCustomRefreshFunc(tabData.redCustomRefreshFunc);
		_monoData.reddotRedDot.BindRedDot(tabData.redDot, tabData.redParam);
	}
}
