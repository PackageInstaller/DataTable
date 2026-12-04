#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using ProtoObject;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class Store1ViewView : StoreViewBase
{
	private MonoStore1View _monoData;

	private List<int> _recommendList = new List<int>();

	private int _recomendIndex;

	private uint _timerId;

	protected ProductList _productTbData;

	protected Product _productData;

	private bool _isDarg;

	private int _timeCount;

	private const int AutoPageTime = 3;

	public float _swipeThreshold = 50f;

	private Vector2 _startPosition;

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStore1View>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		UIButton btnBg = _monoData.btnBg;
		btnBg.onPointerDown = (Action<PointerEventData>)Delegate.Combine(btnBg.onPointerDown, new Action<PointerEventData>(onBtnBgPointerDown));
		UIButton btnBg2 = _monoData.btnBg;
		btnBg2.onPointerUp = (Action<PointerEventData>)Delegate.Combine(btnBg2.onPointerUp, new Action<PointerEventData>(onBtnBgPointerUp));
		_monoData.btnBuy.onClick.AddListener(OnBtnGotoClick);
		_monoData.scrollList.SetDragCallback(OnScrollListDragStart, OnScrollListDragEnd);
	}

	protected override void OnViewDispose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		UIButton btnBg = _monoData.btnBg;
		btnBg.onPointerDown = (Action<PointerEventData>)Delegate.Remove(btnBg.onPointerDown, new Action<PointerEventData>(onBtnBgPointerDown));
		UIButton btnBg2 = _monoData.btnBg;
		btnBg2.onPointerUp = (Action<PointerEventData>)Delegate.Remove(btnBg2.onPointerUp, new Action<PointerEventData>(onBtnBgPointerUp));
		_monoData.btnBuy.onClick.RemoveListener(OnBtnGotoClick);
		_monoData.scrollList.SetDragCallback(null, null);
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		RefreshRecommendList();
	}

	private void RefreshRecommendList()
	{
		if (_recommendList.Count == 0)
		{
			List<ShopShow> dataList = PbConfigManager.GetTables().TbShopShow.DataList;
			for (int i = 0; i < dataList.Count; i++)
			{
				if (_modelShop.CheckShopIsOpen(dataList.get_Item(i).Id))
				{
					_recommendList.Add(dataList.get_Item(i).Id);
				}
			}
			if (_recommendList.Count == 0)
			{
				CSnapLogInstance.Error("商店欢迎页为空");
				return;
			}
			_recommendList.Sort(ListSort);
		}
		if (_recommendList.Count <= _recomendIndex)
		{
			_recomendIndex = 0;
		}
		_monoData.scrollList.UpdateScrollView(_recommendList);
		_monoData.scrollList.SetSelectChangeCallback(OnSelectChangeCallback);
		_monoData.scrollList.SetSelect(_recomendIndex);
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_timeCount = 0;
			_recomendIndex = newIndex;
			RefreshRecommend();
		}
	}

	private void RefreshRecommend()
	{
		if (_recommendList.Count > 0)
		{
			int num = _recommendList.get_Item(_recomendIndex);
			if (!_modelShop.CheckShopIsOpen(num))
			{
				RefreshRecommendList();
				return;
			}
			ShopShow shopShow = PbConfigManager.GetTables().TbShopShow.Get(num);
			UIUtils.SetImageAsync(shopShow.Icon, _monoData.rawimgBg);
			_monoData.txtTitle.SetTBText(shopShow.Title);
			OnRefreshTime();
		}
	}

	private void OnRefreshTime()
	{
		if (!_isDarg)
		{
			_timeCount++;
			if (_timeCount > 3)
			{
				_timeCount = 0;
				RefreshAddIndex(1);
			}
		}
	}

	private void OnBtnGotoClick()
	{
		ShopShow shopShow = PbConfigManager.GetTables().TbShopShow.Get(_recommendList.get_Item(_recomendIndex));
		if (shopShow.NavigateID > 0)
		{
			NavigateController.Instance.DoActivityNavigateByNavId(shopShow.NavigateID);
		}
	}

	private int ListSort(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		ShopShow shopShow = PbConfigManager.GetTables().TbShopShow.Get(a);
		ShopShow shopShow2 = PbConfigManager.GetTables().TbShopShow.Get(b);
		if (shopShow == null || shopShow2 == null)
		{
			CSnapLogInstance.Error($"当前id查询不到配表，a:{a}  b:{b}");
			return a - b;
		}
		if (shopShow.Order != shopShow2.Order)
		{
			return shopShow.Order - shopShow2.Order;
		}
		return a - b;
	}

	private void OnScrollListDragEnd()
	{
		_isDarg = false;
		_timeCount = 0;
	}

	private void OnScrollListDragStart()
	{
		_isDarg = true;
		_timeCount = 0;
	}

	private void onBtnBgPointerDown(PointerEventData eventData)
	{
		_startPosition = eventData.position;
		_isDarg = true;
		_timeCount = 0;
	}

	private void onBtnBgPointerUp(PointerEventData eventData)
	{
		_isDarg = false;
		_timeCount = 0;
		if (_recommendList.Count <= 0)
		{
			return;
		}
		float num = eventData.position.x - _startPosition.x;
		if (Mathf.Abs(num) < _swipeThreshold)
		{
			num = eventData.position.y - _startPosition.y;
			if (Mathf.Abs(num) < _swipeThreshold)
			{
				MonoSingleton<TimerManager>.Instance.AddTimer(OnBtnGotoClick, 0f);
			}
		}
		else if (_recommendList.Count > 1 && !(Mathf.Abs(num) < _swipeThreshold))
		{
			if (num > 0f)
			{
				RefreshAddIndex(-1);
			}
			else
			{
				RefreshAddIndex(1);
			}
		}
	}

	private void RefreshAddIndex(int diff)
	{
		int num = _recomendIndex + diff;
		if (num > _recommendList.Count - 1)
		{
			num -= _recommendList.Count;
		}
		if (num < 0)
		{
			num += _recommendList.Count;
		}
		num = Mathf.Clamp(num, 0, _recommendList.Count - 1);
		_monoData.scrollList.ScrollToCenter(num, playAni: true);
		_monoData.scrollList.SetSelect(num);
	}
}
