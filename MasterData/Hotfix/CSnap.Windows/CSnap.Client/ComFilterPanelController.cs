using System;
using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ComFilterPanelController : APanelController
{
	private MonoComFilterPanelController monoData;

	private ComFilterController _filterData;

	private Action _filterEndCallBack;

	private Dictionary<KeyValuePair<int, int>, UIToggle> _uiToggleList = new Dictionary<KeyValuePair<int, int>, UIToggle>();

	protected override void OnOpen()
	{
		if (Data != null)
		{
			ComFilterParamData comFilterParamData = (ComFilterParamData)Data;
			_filterData = comFilterParamData.Data;
			_filterEndCallBack = comFilterParamData.FilterEndCallBack;
		}
		if (_filterData != null)
		{
			RefreshUI();
		}
	}

	protected override void OnClose()
	{
	}

	private void RefreshUI()
	{
		monoData.listFliterGroup.IdleAll();
		_uiToggleList.Clear();
		foreach (KeyValuePair<int, ComFilterL1Data> l1Data in _filterData._l1Datas)
		{
			ComFilterL1Data value = l1Data.Value;
			MonoComFilterCellItem component = monoData.listFliterGroup.AddListItem().GetComponent<MonoComFilterCellItem>();
			RefreshL1Data(component, value);
		}
		monoData.transFilterInfo.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
	}

	private void RefreshL1Data(MonoComFilterCellItem monoL1Data, ComFilterL1Data l1Data)
	{
		monoL1Data.txtFliterGroupTitle.SetText(l1Data.title);
		monoL1Data.listFliter.IdleAll();
		foreach (KeyValuePair<int, ComFilterL2Data> l2Data in l1Data.L2Datas)
		{
			ComFilterL2Data value = l2Data.Value;
			GameObject gameObject = monoL1Data.listFliter.AddListItem();
			UIToggle component = gameObject.GetComponent<UIToggle>();
			UIToggleEx component2 = gameObject.GetComponent<UIToggleEx>();
			component2.SetIsOn(isOn: true);
			LocalizationManager.Instance.TryGetLanguage(l2Data.Value.title, out var value2);
			component2.SetText(value2);
			KeyValuePair<int, int> key = new KeyValuePair<int, int>(l1Data.id, value.id);
			_uiToggleList.Add(key, component);
			component.isOn = value.isOn;
		}
	}

	private void ResetComFilterData()
	{
		foreach (UIToggle value in _uiToggleList.Values)
		{
			value.isOn = false;
		}
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnFilterClearClick()
	{
		ResetComFilterData();
	}

	private void OnBtnFilterConfirmClick()
	{
		foreach (KeyValuePair<int, ComFilterL1Data> l1Data in _filterData._l1Datas)
		{
			foreach (KeyValuePair<int, ComFilterL2Data> l2Data in l1Data.Value.L2Datas)
			{
				ComFilterL2Data value = l2Data.Value;
				KeyValuePair<int, int> key = new KeyValuePair<int, int>(l1Data.Value.id, l2Data.Value.id);
				if (_uiToggleList.TryGetValue(key, out var value2))
				{
					value.SetIsOn(value2.isOn);
				}
			}
		}
		CloseUI();
		_filterEndCallBack?.Invoke();
		_filterEndCallBack = null;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoComFilterPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnFilterClear.onClick.AddListener(OnBtnFilterClearClick);
		monoData.btnFilterConfirm.onClick.AddListener(OnBtnFilterConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnFilterClear.onClick.RemoveListener(OnBtnFilterClearClick);
		monoData.btnFilterConfirm.onClick.RemoveListener(OnBtnFilterConfirmClick);
	}
}
