namespace CSnap.Client;

public class ComLeftBtnItem : TabBtnSelectLoopCell
{
	public MonoComLeftBtnItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComLeftBtnItem>();
		}
	}

	public override void RefreshIcon(int iconId)
	{
		UIUtils.SetImageAsync(iconId, _monoData.imgIcon);
	}

	public override void RefreshIcon(string path)
	{
		if (!(path == string.Empty))
		{
			UIUtils.SetImageAsync(path, _monoData.imgIcon);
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
