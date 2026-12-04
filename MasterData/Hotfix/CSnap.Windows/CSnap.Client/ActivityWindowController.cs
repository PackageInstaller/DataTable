#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.common;

namespace CSnap.Client;

public class ActivityWindowController : AWindowController
{
	private MonoActivityWindowController monoData;

	private ModelActivity _modelActivity;

	private List<int> _actList = new List<int>();

	private int _actId;

	private string _curScreenId;

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.goGM, flag: false);
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		InitLeftListCanvas();
		Signals.Get<UpdateActivityClosedSignal>().AddListener(OnActivityClosedChange);
		Signals.Get<NavigateActivityIdSignal>().AddListener(OnNavigateActivityIdSignal);
	}

	protected override void OnReset()
	{
		if (!string.IsNullOrEmpty(_curScreenId) && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(_curScreenId))
		{
			_curScreenId = string.Empty;
		}
		RefreshTopList();
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateActivityClosedSignal>().RemoveListener(OnActivityClosedChange);
		Signals.Get<NavigateActivityIdSignal>().RemoveListener(OnNavigateActivityIdSignal);
	}

	private void InitLeftListCanvas()
	{
		Canvas component = monoData.transRoot.GetComponent<Canvas>();
		component.overrideSorting = true;
		component.sortingLayerName = "UI";
		component.sortingOrder = SortingOrder + 21;
		Component[] components = GetComponents<BaseRaycaster>();
		Component[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			Type type = array[i].GetType();
			if (monoData.transRoot.GetComponent(type) == null)
			{
				monoData.transRoot.gameObject.AddComponent(type);
			}
		}
	}

	private void RefreshTopList()
	{
		new List<CommonTabData>().Add(new CommonTabData(1, 664uL));
		SelectTopTabCallback(-1, 0);
	}

	private void SelectTopTabCallback(int oldIndex, int newIndex)
	{
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			RefreshLeftList(activityParamData.actId);
		}
		else
		{
			RefreshLeftList(_actId);
		}
	}

	private void RefreshLeftList(int showActId)
	{
		monoData.scrollTab.Clear();
		_actList.Clear();
		_modelActivity.GetActList(ref _actList);
		int num = 0;
		for (int i = 0; i < _actList.Count; i++)
		{
			if (showActId == _actList.get_Item(i))
			{
				num = i;
				break;
			}
		}
		monoData.scrollTab.UpdateScrollView(_actList, num);
		monoData.scrollTab.SetScrollTo(num);
		monoData.scrollTab.SetSelectChangeCallback(SelectTabCallback);
		if (_actList.Count > 0)
		{
			SelectTabCallback(-1, num);
		}
	}

	private void SelectTabCallback(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		_actId = _actList.get_Item(newIndex);
		RefreshResource();
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
		if (activityMould != null && !string.IsNullOrEmpty(activityMould.EntranceSound))
		{
			AudioManager.Instance.PostVFXEvent(activityMould.EntranceSound);
		}
		if (!string.IsNullOrEmpty(_curScreenId))
		{
			_modelActivity.TryGetActScreenId(_actId, out var ScreenId);
			if (_curScreenId == ScreenId)
			{
				Signals.Get<UpdateUIActivityIdSignal>().Dispatch(_actId, 0);
				return;
			}
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen(_curScreenId);
			_curScreenId = string.Empty;
		}
		ShowTypeUI(_actId, isShow: true);
	}

	private void RefreshResource()
	{
		List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop);
		if (fatherAndChildByPlay.Count > 0)
		{
			int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(fatherAndChildByPlay.get_Item(0), ShopUIStyle.Normal);
			if (activityShopId > 0)
			{
				ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(activityShopId);
				if (shopList != null)
				{
					monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
				}
			}
		}
		else
		{
			monoData.ComTitleBar.ClearResourceBar();
		}
	}

	public void ShowTypeUI(int actId, bool isShow)
	{
		if (!_modelActivity.TryGetActScreenId(actId, out var ScreenId))
		{
			CSnapLogInstance.Error("想要打开某个活动界面，但是未找到对应界面，actId:" + actId);
		}
		else if (isShow)
		{
			ChildLayerOffset = 0;
			MonoSingleton<UIViewManager>.Instance.OpenScreen(ScreenId, new ActivityParamData(actId), "ActivityWindowController");
			_curScreenId = ScreenId;
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen(ScreenId);
		}
	}

	private void OnActivityClosedChange(int id)
	{
		if (_actId == id)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(468uL, 711uL, 6, null, null, null, null, 0uL);
		}
		if (_actList.Contains(id))
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			_modelActivity.GetActList(ref list);
			if (list.Count > 0)
			{
				RefreshLeftList(_actId);
			}
			else
			{
				CloseUI();
			}
			CollectionPool<List<int>, int>.Release(list);
		}
	}

	private void OnNavigateActivityIdSignal(int id)
	{
		if (_actId != id)
		{
			RefreshLeftList(id);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
