using CSnap.UIFramework;

namespace CSnap.Client;

public class LimitedBPTopTabCellItem : AUIItemView
{
	private CommonTabData tabData;

	private MonoLimitedBPTopTabCellItem _monoData;

	private UIButton _button;

	private int _tabIndex;

	private bool isSelect;

	public void InitItem(CommonTabData data, int index, bool isLast = false)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLimitedBPTopTabCellItem>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		_button.onClick.AddListener(OnBtnClick);
		tabData = data;
		_tabIndex = index;
		RefreshUI();
		UIUtils.SetActive(_monoData.goLine, !isLast);
	}

	public void RefreshUI()
	{
		RefreshTitle();
		RefreshRedDot();
	}

	public void RefreshTitle()
	{
		_monoData.txtTabName.SetTBText((int)tabData.titleTxt);
	}

	public void SetSelect(int index)
	{
		isSelect = _tabIndex == index;
		GetComponent<UIButton>().interactable = !isSelect;
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		if (isSelect)
		{
			_monoData.reddotRedDot.SetActive(flag: false);
			return;
		}
		bool flag = false;
		if (tabData != null && tabData.refreshRedDotFunc != null)
		{
			flag = tabData.refreshRedDotFunc();
		}
		_monoData.reddotRedDot.SetActive(flag);
		_monoData.reddotRedDot.SetShowRedDot(flag);
	}

	private void OnBtnClick()
	{
		Signals.Get<UpdateActLimitedBPTopTabSignal>().Dispatch(_tabIndex);
	}
}
