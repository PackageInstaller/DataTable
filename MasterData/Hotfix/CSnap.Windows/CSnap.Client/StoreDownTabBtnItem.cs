using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class StoreDownTabBtnItem : AUIItemView
{
	private MonoStoreDownTabBtnItem _monoData;

	private RedDotItem _redDot;

	private UIButton _btn;

	private List<CommonTabData> _InfoList = new List<CommonTabData>();

	private CommonTabData _tabData;

	private bool _isSelect;

	private int _index;

	private int _selIndex;

	public StoreDownTabBtnItem InitCell(List<CommonTabData> taskGroup, int index)
	{
		_isSelect = false;
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreDownTabBtnItem>();
		}
		if (_redDot == null)
		{
			_redDot = _monoData.transRedDot.GetComponent<RedDotItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		_index = index;
		_tabData = taskGroup.get_Item(_index);
		RefreshTitle(LocalizationManager.Instance.GetLanguage(_tabData.titleTxt));
		RefreshLineShow();
		RefreshSelect();
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
		else
		{
			_redDot.BindRedDot(_tabData.redDot, _tabData.redParam);
		}
		_btn.onClick.AddListener(OnBtnClick);
		Signals.Get<UpdateSelectStoreDownGroupSignal>().AddListener(OnUpdateSelectStoreDownGroupSignal);
		return this;
	}

	public void DisposeCell()
	{
		Signals.Get<UpdateSelectStoreDownGroupSignal>().RemoveListener(OnUpdateSelectStoreDownGroupSignal);
		_btn.onClick.RemoveListener(OnBtnClick);
	}

	public void RefreshTitle(string titleTxt)
	{
		_monoData.txtTabName.SetText(titleTxt);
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

	public void RefreshLineShow()
	{
		bool flag = _index != 0 && !_isSelect && _index - _selIndex != 1;
		UIUtils.SetActive(_monoData.goLine, flag);
	}

	public void OnUpdateSelectStoreDownGroupSignal(int index)
	{
		_selIndex = index;
		bool flag = _index == _selIndex;
		if (flag != _isSelect)
		{
			_isSelect = flag;
			RefreshSelect();
		}
		RefreshLineShow();
	}

	public void RefreshSelect()
	{
		_btn.interactable = !_isSelect;
		if (_tabData.clickCbFunc != null)
		{
			_tabData.clickCbFunc(_tabData.index, _isSelect);
		}
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
	}

	public void OnBtnClick()
	{
		Signals.Get<UpdateSelectStoreDownGroupSignal>().Dispatch(_index);
	}
}
