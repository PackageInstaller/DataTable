namespace CSnap.Client;

public class StoreTopTabBtnItem : TabBtnSelectLoopCell
{
	public MonoStoreTopTabBtnItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreTopTabBtnItem>();
		}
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
