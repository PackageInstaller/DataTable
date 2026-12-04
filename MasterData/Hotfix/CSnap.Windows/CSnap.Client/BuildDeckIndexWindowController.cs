using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class BuildDeckIndexWindowController : AWindowController
{
	private MonoBuildDeckIndexWindowController monoData;

	private List<CommonTabData> _topTabData = new List<CommonTabData>();

	private int _topTabIndex;

	private EBDCompTabType _uiStyle = EBDCompTabType.None;

	private OpenBDCompData _data;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Data != null)
		{
			_data = (OpenBDCompData)Data;
			if (_data.eBDCompTabType != -1)
			{
				_topTabIndex = _data.eBDCompTabType;
			}
			else
			{
				_topTabIndex = 0;
			}
			_uiStyle = EBDCompTabType.None;
		}
		Signals.Get<BuildDeckIndexRefreshSignal>().AddListener(OnBuildDeckIndexRefreshSignal);
	}

	protected override void OnReset()
	{
		base.OnReset();
		RefreshTopTab();
	}

	protected override void OnClose()
	{
		Signals.Get<BuildDeckIndexRefreshSignal>().RemoveListener(OnBuildDeckIndexRefreshSignal);
	}

	private void RefreshTopTab()
	{
		_topTabData.Clear();
		_topTabData.Add(new CommonTabData(0, Util.EnumValue(ModelBDComp.LanguageID.NormalBD)));
		_topTabData.Add(new CommonTabData(1, Util.EnumValue(ModelBDComp.LanguageID.RoleBD)));
		monoData.ComTitleBar.UpdateScrollView(_topTabData, _topTabIndex);
		monoData.ComTitleBar.SetSelectChangeCallback(OnClickTopTab);
		OnClickTopTab(-1, _topTabIndex);
	}

	private void OnClickTopTab(int oldIndex, int newIndex)
	{
		_topTabIndex = newIndex;
		if (_uiStyle == (EBDCompTabType)_topTabData.get_Item(newIndex).index)
		{
			return;
		}
		if (oldIndex > -1)
		{
			switch ((EBDCompTabType)_topTabData.get_Item(oldIndex).index)
			{
			case EBDCompTabType.Role:
				MonoSingleton<UIViewManager>.Instance.CloseScreen("BDCompRolePanelController");
				break;
			case EBDCompTabType.Mode:
				MonoSingleton<UIViewManager>.Instance.CloseScreen("BDCompModePanelController");
				break;
			}
		}
		if (newIndex > -1)
		{
			_uiStyle = (EBDCompTabType)_topTabData.get_Item(newIndex).index;
			switch (_uiStyle)
			{
			case EBDCompTabType.Role:
				if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BDCompRolePanelController"))
				{
					Signals.Get<BuildDeckIndexPanelRefreshSignal>().Dispatch(_data.eBDCompTabType, _data.param);
				}
				else
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("BDCompRolePanelController", _data, ScreenId);
				}
				break;
			case EBDCompTabType.Mode:
				if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BDCompModePanelController"))
				{
					Signals.Get<BuildDeckIndexPanelRefreshSignal>().Dispatch(_data.eBDCompTabType, _data.param);
				}
				else
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("BDCompModePanelController", _data, ScreenId);
				}
				break;
			}
		}
		_data = null;
	}

	private void OnBuildDeckIndexRefreshSignal(int arg1, int arg2)
	{
		_data = new OpenBDCompData(arg1, arg2);
		if (arg1 != -1)
		{
			_topTabIndex = arg1;
		}
		else
		{
			_topTabIndex = 0;
		}
		_uiStyle = EBDCompTabType.None;
		RefreshTopTab();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBuildDeckIndexWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
