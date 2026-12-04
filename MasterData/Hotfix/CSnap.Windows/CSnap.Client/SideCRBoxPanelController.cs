using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using DG.Tweening;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SideCRBoxPanelController : APanelController
{
	private enum UIState
	{
		None,
		Start,
		Moving,
		MoveEnd
	}

	public float moveSpeed = 1f;

	public float boxShowTime = 0.5f;

	private MonoSideCRBoxPanelController monoData;

	private ModelTreasureChest _modelTreasureChest;

	private List<TreasureChestItemParam> _spSlots = new List<TreasureChestItemParam>();

	private Vector3 _worldPoint = Vector3.zero;

	private Vector3 _startPos;

	private Vector3 _EndPos = Vector3.zero;

	private uint _timerId;

	private float _defenseTime = 5f;

	private uint _defenseTimerId;

	private UIState _uiState;

	protected override void OnOpen()
	{
		_defenseTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			CloseUI();
		}, _defenseTime);
		_modelTreasureChest = ModelFacade4All.GetModel<ModelTreasureChest>();
		if (Data != null)
		{
			SideCRBoxData sideCRBoxData = (SideCRBoxData)Data;
			_worldPoint = sideCRBoxData.v3;
		}
		else
		{
			_worldPoint = monoData.transSFXStartPos.GetComponent<RectTransform>().position;
		}
		RefreshUI();
	}

	protected override void OnClose()
	{
		if (_defenseTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_defenseTimerId);
			_defenseTimerId = 0u;
		}
		ClearTime();
		_modelTreasureChest.ClearCacheBox();
		UIUtils.SetActive(monoData.goPatLightTail.gameObject, flag: false);
		UIUtils.SetActive(monoData.goPatLightBursts.gameObject, flag: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		_spSlots.Clear();
		List<TreasureChestSlots> dataList = PbConfigManager.GetTables().TbTreasureChestSlots.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			TreasureChestItemParam item = new TreasureChestItemParam
			{
				slotId = dataList.get_Item(i).Id
			};
			bool flag = _modelTreasureChest.IsNeedShowCacheBox(item.slotId);
			item.style = ((!flag) ? 1 : 2);
			_spSlots.Add(item);
		}
		monoData.scrollTreasureList.UpdateScrollView(_spSlots);
		MoveStart();
	}

	private void MoveStart()
	{
		_uiState = UIState.Start;
		monoData.transSFX.transform.SetParent(gameObject.transform);
		RectTransform component = monoData.transSFX.GetComponent<RectTransform>();
		Vector2 anchoredPosition = transform.GetComponent<RectTransform>().InverseTransformPoint(_worldPoint);
		component.anchoredPosition = anchoredPosition;
		monoData.transSFX.transform.SetParent(monoData.transSFXEndPos);
		_startPos = monoData.transSFX.transform.localPosition;
		UIUtils.SetActive(monoData.goPatLightTail.gameObject, flag: true);
		UIUtils.SetActive(monoData.goPatLightBursts.gameObject, flag: false);
		Moving();
	}

	private void Moving()
	{
		_uiState = UIState.Moving;
		float num = (float)CalculateDistance(_startPos.x, _startPos.y, _EndPos.x, _EndPos.y);
		float num2 = moveSpeed * num / 1000f;
		monoData.transSFX.transform.DOLocalMove(_EndPos, num2);
		ClearTime();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			ClearTime();
			MoveEnd();
		}, num2);
	}

	private void MoveEnd()
	{
		_uiState = UIState.MoveEnd;
		UIUtils.SetActive(monoData.goPatLightTail.gameObject, flag: false);
		UIUtils.SetActive(monoData.goPatLightBursts.gameObject, flag: true);
		ClearTime();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			Signals.Get<TreasureChestShowSFXEnd>().Dispatch();
			CloseUI();
		}, boxShowTime);
		_spSlots.Clear();
		List<TreasureChestSlots> dataList = PbConfigManager.GetTables().TbTreasureChestSlots.DataList;
		for (int num = 0; num < dataList.Count; num++)
		{
			TreasureChestItemParam item = new TreasureChestItemParam
			{
				slotId = dataList.get_Item(num).Id
			};
			bool flag = _modelTreasureChest.IsNeedShowCacheBox(num);
			item.style = ((!flag) ? 1 : 3);
			_spSlots.Add(item);
		}
		monoData.scrollTreasureList.UpdateScrollView(_spSlots);
	}

	private void ClearTime()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void OnBtnMaskClick()
	{
		if (_uiState == UIState.Moving)
		{
			ClearTime();
			MoveEnd();
		}
	}

	private static double CalculateDistance(double x1, double y1, double x2, double y2)
	{
		return System.Math.Sqrt(System.Math.Pow(x2 - x1, 2.0) + System.Math.Pow(y2 - y1, 2.0));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSideCRBoxPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
