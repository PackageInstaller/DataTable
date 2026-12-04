using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class UserDecorationWindowController : AWindowController
{
	private MonoUserDecorationWindowController monoData;

	public const int K_DECORATION_TYPE_HEAD = 1;

	public const int K_DECORATION_TYPE_FRAME = 2;

	public const int K_DECORATION_TYPE_CARD = 3;

	public const int K_DECORATION_TABINDEX_HEAD = 0;

	public const int K_DECORATION_TABINDEX_FRAME = 1;

	public const int K_DECORATION_TABINDEX_CARD = 2;

	public const int K_DECORATION_TABINDEX_BUBBLE = 3;

	private ComTitleBar _comTitleBar;

	private List<CommonTabData> _listTopTab;

	private int _tabIndex;

	protected override void OnOpen()
	{
		_comTitleBar = monoData.ComTitleBar.GetComponent<ComTitleBar>();
		_listTopTab = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		if (Data is UIUserDecorationParamData uIUserDecorationParamData)
		{
			_tabIndex = uIUserDecorationParamData.tabIndex;
		}
	}

	protected override void OnClose()
	{
		if (_listTopTab == null)
		{
			return;
		}
		foreach (CommonTabData item in _listTopTab)
		{
			GenericPool<CommonTabData>.Release(item);
		}
		CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listTopTab);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (_listTopTab.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 131uL);
			commonTabData.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 1);
			_listTopTab.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 132uL);
			commonTabData2.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 2);
			_listTopTab.Add(commonTabData2);
			CommonTabData commonTabData3 = GenericPool<CommonTabData>.Get();
			commonTabData3.SetBaseInfo(2, 882uL);
			commonTabData3.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 3);
			_listTopTab.Add(commonTabData3);
			CommonTabData commonTabData4 = GenericPool<CommonTabData>.Get();
			commonTabData4.SetBaseInfo(3, 883uL);
			commonTabData4.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 4);
			_listTopTab.Add(commonTabData4);
		}
		_comTitleBar.ClearSelect();
		_comTitleBar.ScrollClear();
		_comTitleBar.SetTitle(888);
		_comTitleBar.SetSelectChangeCallback(OnTopTabSelectChange);
		_comTitleBar.UpdateScrollView(_listTopTab, _tabIndex);
	}

	private void OnTopTabSelectChange(int oldIndex, int newIndex)
	{
		switch (oldIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserHeadPanelController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserHeadFramePanelController");
			break;
		case 2:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserPersonalCardPanelController");
			break;
		case 3:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserBubblePanelController");
			break;
		}
		switch (newIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserHeadPanelController", "UserDecorationWindowController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserHeadFramePanelController", "UserDecorationWindowController");
			break;
		case 2:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserPersonalCardPanelController", "UserDecorationWindowController");
			break;
		case 3:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserBubblePanelController", "UserDecorationWindowController");
			break;
		}
	}

	public static int SortDecoration(DecorationSort l, DecorationSort r)
	{
		if (l.owned && !r.owned)
		{
			return -1;
		}
		if (!l.owned && r.owned)
		{
			return 1;
		}
		return l.tbData.Id - r.tbData.Id;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserDecorationWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
