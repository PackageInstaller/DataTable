using System.Collections;
using Model;

namespace CSnap.Client;

public class BattleResultTopTabItem : TabBtnSelectLoopCell
{
	public MonoBattleResultTopTabItem _monoData;

	private RedDotItem _redDot;

	public CommonTabData _tabData;

	private UIButton _btn;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBattleResultTopTabItem>();
		}
		if (_redDot == null)
		{
			_redDot = _monoData.transRedDot.GetComponent<RedDotItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_tabData = (CommonTabData)dataList.get_Item(index);
		RefreshTitle(LocalizationManager.Instance.GetLanguage(_tabData.titleTxt));
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
		else
		{
			_redDot.BindRedDot(_tabData.redDot, _tabData.redParam);
		}
		OnSelected(IsSelect);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		_redDot?.UnbindRedDot();
		_btn.animator.Update(0f);
	}

	public override bool ClickCheck()
	{
		if (_tabData.checkClickFunc != null)
		{
			return _tabData.checkClickFunc();
		}
		return true;
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		RefreshTabSelectStatus(isSelect);
		if (_tabData.clickCbFunc != null)
		{
			_tabData.clickCbFunc(_tabData.index, IsSelect);
		}
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
	}

	public new void RefreshTitle(string titleTxt)
	{
		_monoData.txtTabName.SetText(titleTxt);
		_monoData.txtTabNameNoSel.SetText(titleTxt);
	}

	public void RefreshRedDot()
	{
		bool active = false;
		if (_tabData.refreshRedDotFunc != null)
		{
			active = _tabData.refreshRedDotFunc();
		}
		_monoData.transRedDot.gameObject.SetActive(active);
	}

	public new void SetLineShow(bool isShow)
	{
		UIUtils.SetActive(_monoData.goLine, isShow);
	}

	public new void RefreshTabSelectStatus(bool isSelect)
	{
		_btn.interactable = !isSelect;
		_btn.animator.Update(0f);
	}
}
