using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ActivityPopGiftPanelController : AWindowController
{
	private MonoActivityPopGiftPanelController monoData;

	private ModelPopupGift _modelPopup;

	private ActivityPopGiftItem01 _showView;

	private int _recomendIndex;

	private List<int> _giftList = new List<int>();

	protected override void OnInit()
	{
		if (_modelPopup == null)
		{
			_modelPopup = ModelFacade4Lobby.GetModel<ModelPopupGift>();
		}
	}

	protected override void OnOpen()
	{
		Signals.Get<BuyPopUpGiftResultSignal>().AddListener(RefreshUI);
	}

	protected override void OnReset()
	{
		RefreshUI();
	}

	protected override void OnClose()
	{
		foreach (int gift in _giftList)
		{
			if (_modelPopup.GetPopupIsNew(gift))
			{
				_modelPopup.Req_LookPopupRedPoint(gift);
			}
		}
		monoData.scrollList.Clear();
		ClearShowView();
		_giftList.Clear();
		Signals.Get<BuyPopUpGiftResultSignal>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		monoData.scrollList.Clear();
		_giftList.Clear();
		_modelPopup.GetGiftListById(ref _giftList);
		if (_giftList.Count == 0)
		{
			CloseUI();
			return;
		}
		if (_recomendIndex >= _giftList.Count)
		{
			_recomendIndex = 0;
		}
		monoData.scrollList.SetUpdateFunc(UpdateGiftCell);
		monoData.scrollList.UpdateScrollView(_giftList);
		monoData.scrollList.SetSelectChangeCallback(OnSelectChangeCallback);
		RefreshRecommend();
		monoData.scrollList.SetSelect(_recomendIndex);
		if (_giftList.Count == 1)
		{
			monoData.goGiftTab.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.goGiftTab.gameObject.SetActive(value: true);
		}
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && oldIndex != newIndex)
		{
			_recomendIndex = newIndex;
			RefreshRecommend();
		}
	}

	private void RefreshRecommend()
	{
		int num = _giftList.get_Item(_recomendIndex);
		PbConfigManager.GetTables().TbPopUpPackage.Get(num);
		RefreshShowView(num);
	}

	private void RefreshShowView(int id)
	{
		if (_showView == null)
		{
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("ActivityPopGiftItem01", monoData.transGiftCont.transform);
			_showView = gameObject.GetComponent<ActivityPopGiftItem01>();
			_showView.ViewInit();
		}
		_showView.SetViewData(id);
		monoData.btnClose.transform.parent.SetAsLastSibling();
	}

	private void ClearShowView()
	{
		if (_showView != null)
		{
			_showView.ViewDispose();
			AssetFacade4Lobby.DestroyGameObject(_showView.gameObject);
		}
	}

	private void UpdateGiftCell(int index, AUILoopCell cell)
	{
		int id = _giftList.get_Item(index);
		PbConfigManager.GetTables().TbPopUpPackage.Get(id);
		ActivityPopGiftTabItem giftcell = cell as ActivityPopGiftTabItem;
		giftcell.GetComponent<Button>().interactable = index != _recomendIndex;
		if (!(giftcell != null))
		{
			return;
		}
		MonoSingleton<TimerManager>.Instance.RemoveTimer(giftcell.leftTime);
		if (!_modelPopup.IsTimeout(id))
		{
			giftcell.leftTime = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				if (!_modelPopup.IsTimeout(id))
				{
					giftcell.SetTimeText(_modelPopup.GetLeftTimeShort(id));
				}
				else
				{
					MonoSingleton<TimerManager>.Instance.RemoveTimer(giftcell.leftTime);
					RefreshUI();
				}
			}, 0f, -1, 1f);
		}
		else
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(giftcell.leftTime);
			RefreshUI();
		}
	}

	private void OnBtnCloseClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityPopGiftPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
