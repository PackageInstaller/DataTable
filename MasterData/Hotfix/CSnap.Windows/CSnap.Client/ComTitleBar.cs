using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ComTitleBar : AUIItemView
{
	public enum UIStyle
	{
		Common = 1,
		BlackBg
	}

	public UIStyle Style = UIStyle.Common;

	private MonoComTitleBar _monoData;

	private ComResourceBtnItemView _resourcesCommonItemView;

	private UISelectScrollView _scrollTopTab;

	private const string ComResourceGroupItemPath = "ComResourceGroupItem";

	private const string ComTopTabBtnGroupItemPath = "ComTopTabBtnGroupItem";

	private bool _isInit;

	private bool _isUseTab;

	private int _titleId;

	private int _funcDesId;

	private MonoComTitleBar MonoData
	{
		get
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoComTitleBar>();
			}
			return _monoData;
		}
	}

	public UITextMeshPro TxtTitle
	{
		get
		{
			if (MonoData != null)
			{
				return MonoData.txtTitle;
			}
			return null;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		_isInit = true;
		RefreshUI();
		MonoData.btnHint.onClick.AddListener(OnBtnInfoClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_isInit = false;
		MonoData.btnHint.onClick.AddListener(OnBtnInfoClick);
	}

	private void RefreshUI()
	{
		if (_isUseTab)
		{
			SetTitleActive(isActive: false);
		}
		else if (_titleId > 0)
		{
			SetTitle(_titleId);
		}
		else
		{
			UILanguageText component = MonoData.txtTitle.GetComponent<UILanguageText>();
			if (component == null || component.textId == 0L)
			{
				SetTitleActive(isActive: false);
			}
		}
		UIUtils.SetActive(MonoData.goHint.gameObject, _funcDesId > 0);
		UIUtils.SetActive(MonoData.imgBg.gameObject, Style == UIStyle.BlackBg);
		if (_scrollTopTab != null)
		{
			UIUtils.SetActive(_scrollTopTab.GetComponent<MonoComTopTabBtnGroupItem>().goLine, Style == UIStyle.Common);
		}
	}

	public void SetTitleStyle(UIStyle style)
	{
		Style = style;
		if (_isInit)
		{
			UIUtils.SetActive(MonoData.imgBg.gameObject, Style == UIStyle.BlackBg);
			if (_scrollTopTab != null)
			{
				UIUtils.SetActive(_scrollTopTab.GetComponent<MonoComTopTabBtnGroupItem>().goLine, Style == UIStyle.Common);
			}
		}
	}

	public void SetReturnCallBack(Action onButtonClick)
	{
		MonoData.SimpleReturnBtnItem.GetComponent<SimpleReturnBtnItem>().Refresh(onButtonClick);
	}

	public void SetTitle(int titleId)
	{
		if (titleId <= 0)
		{
			return;
		}
		_titleId = titleId;
		if (_isInit)
		{
			SetTitleActive(isActive: true);
			MonoData.txtTitle.SetTBText(_titleId);
			UILanguageText component = MonoData.txtTitle.GetComponent<UILanguageText>();
			if (component != null)
			{
				component.textId = (ulong)_titleId;
			}
		}
	}

	public void SetTitleActive(bool isActive)
	{
		if (_isInit)
		{
			UIUtils.SetActive(MonoData.goTitle, isActive);
		}
	}

	public void SetFuncDesId(int funcDesId)
	{
		_funcDesId = funcDesId;
		if (_isInit)
		{
			UIUtils.SetActive(MonoData.goHint.gameObject, _funcDesId > 0);
		}
	}

	private void OnBtnInfoClick()
	{
		if (_funcDesId > 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowFunctionDescribe(_funcDesId);
		}
	}

	private void ResourceInit()
	{
		if (_resourcesCommonItemView == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("ComResourceGroupItem", MonoData.transResource.transform);
			_resourcesCommonItemView = gameObject.GetComponent<ComResourceBtnItemView>();
			UIUtils.SetActive(_resourcesCommonItemView.gameObject, flag: true);
		}
	}

	public void SetResourceBarId(int itemId)
	{
		ResourceInit();
		_resourcesCommonItemView.SetResourceBarId(itemId);
	}

	public void SetResBarItemId(int itemID, bool isShowAddBtn = true)
	{
		ResourceInit();
		_resourcesCommonItemView.SetItemId(itemID, isShowAddBtn);
	}

	public void ResBarApply()
	{
		ResourceInit();
		_resourcesCommonItemView.Apply();
	}

	public void ClearResourceBar()
	{
		ResourceInit();
		_resourcesCommonItemView.ClearItem();
	}

	private void ScrollInit()
	{
		if (_scrollTopTab == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("ComTopTabBtnGroupItem", MonoData.transTab.transform);
			_scrollTopTab = gameObject.GetComponent<UISelectScrollView>();
			UIUtils.SetActive(_scrollTopTab.gameObject, flag: true);
			UIUtils.SetActive(_scrollTopTab.GetComponent<MonoComTopTabBtnGroupItem>().goLine, Style == UIStyle.Common);
		}
	}

	public void UpdateScrollView(List<CommonTabData> dataList, int defIndex)
	{
		ScrollInit();
		_isUseTab = true;
		SetTitleActive(isActive: false);
		_scrollTopTab.UpdateScrollView(dataList, defIndex);
	}

	public virtual void SetSelectChangeCallback(Action<int, int> func)
	{
		ScrollInit();
		_scrollTopTab.SetSelectChangeCallback(func);
	}

	public virtual void ClearSelect()
	{
		ScrollInit();
		_scrollTopTab.ClearSelect();
	}

	public virtual void SetSelect(int page)
	{
		ScrollInit();
		_scrollTopTab.SetSelect(page);
	}

	public virtual void ScrollClear()
	{
		ScrollInit();
		_isUseTab = false;
		_scrollTopTab.Clear();
	}

	public void RefreshRedDotBinding(int index)
	{
		AUILoopCell item = _scrollTopTab.GetItem(index);
		if (!(item == null))
		{
			ComTopTabBtnItem component = item.GetComponent<ComTopTabBtnItem>();
			if (!(component == null))
			{
				component.RefreshRedDotBinding();
			}
		}
	}
}
