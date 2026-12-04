namespace CSnap.Client;

public class ComSubTopTabBtnItem : TabBtnSelectLoopCell
{
	public MonoComSubTopTabBtnItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComSubTopTabBtnItem>();
		}
	}

	public override void RefreshIcon(int id)
	{
		UIUtils.SetActive(_monoData.imgIcon.gameObject, id != 0);
		if (id != 0)
		{
			UIUtils.SetImageAsync(id, _monoData.imgIcon, small: true);
		}
	}

	public override void RefreshTitle(string titleTxt)
	{
		_monoData.txtTabName.SetText(titleTxt);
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
