namespace CSnap.Client;

public class PanelTopTabBtnItem : TabBtnSelectLoopCell
{
	public MonoPanelTopTabBtnItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoPanelTopTabBtnItem>();
		}
	}

	public override void RefreshByCustom(CommonTabData data, int index)
	{
		UIUtils.SetActive(_monoData.goLineLeft, index == 0);
	}

	public override void RefreshTitle(string titleTxt)
	{
		_monoData.txtTabName.SetText(titleTxt);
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
