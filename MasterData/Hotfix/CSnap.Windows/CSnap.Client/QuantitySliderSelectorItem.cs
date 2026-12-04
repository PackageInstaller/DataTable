#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class QuantitySliderSelectorItem : AUIItemView
{
	private MonoQuantitySliderSelectorItem _monoData;

	public const int ForceMaxLimit = 99;

	private int _interval = 1;

	private int _minLimit;

	private int _maxLimit = 99;

	private int _curValue;

	public Action<int> OnValueChanged;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoQuantitySliderSelectorItem>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.btnAdd.onClick.AddListener(OnAddBtnClick);
		_monoData.btnLose.onClick.AddListener(OnLoseBtnClick);
		_monoData.sliderQuantity.onValueChanged.AddListener(OnQuantityValueChanged);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnAdd.onClick.RemoveListener(OnAddBtnClick);
		_monoData.btnLose.onClick.RemoveListener(OnLoseBtnClick);
		_monoData.sliderQuantity.onValueChanged.RemoveListener(OnQuantityValueChanged);
	}

	public void SetData(int InitValue, int min = 0, int max = 99, int interval = 1)
	{
		BindUI();
		if (InitValue < 0 || min < 0 || max < 0)
		{
			CSnapLogInstance.Error("NumInputComponent error: 不支持负数!");
			return;
		}
		if (max > 99)
		{
			max = 99;
		}
		if (min > max)
		{
			CSnapLogInstance.Error($"NumInputComponent error: param error min={min},max={max} !");
			return;
		}
		if (interval < 1)
		{
			CSnapLogInstance.Error($"NumInputComponent error: param error interval={interval} !");
			return;
		}
		_minLimit = min;
		_maxLimit = max;
		_interval = interval;
		_monoData.txtMinNum.SetText(IntToStringCache.ToStringCached(_minLimit));
		_monoData.txtMaxNum.SetText(IntToStringCache.ToStringCached(_maxLimit));
		_monoData.sliderQuantity.maxValue = _maxLimit;
		_monoData.sliderQuantity.minValue = _minLimit;
		SetValue(InitValue, isDirty: true);
	}

	private void SetValue(int targetValue, bool isDirty = false)
	{
		if (isDirty || _curValue != targetValue)
		{
			targetValue = Mathf.Clamp(targetValue, _minLimit, _maxLimit);
			if (isDirty || _curValue != targetValue)
			{
				_curValue = targetValue;
				UIUtils.SetActive(_monoData.btnAdd.gameObject, _maxLimit > _curValue);
				UIUtils.SetActive(_monoData.goAddGary, _maxLimit <= _curValue);
				UIUtils.SetActive(_monoData.btnLose.gameObject, _minLimit < _curValue);
				UIUtils.SetActive(_monoData.goLoseGary, _minLimit >= _curValue);
				_monoData.sliderQuantity.value = _curValue;
				OnValueChanged?.Invoke(_curValue);
			}
		}
	}

	private void OnQuantityValueChanged(float value)
	{
		SetValue((int)math.round(value), isDirty: true);
	}

	private void OnAddBtnClick()
	{
		SetValue(_curValue + _interval);
	}

	private void OnLoseBtnClick()
	{
		SetValue(_curValue - _interval);
	}
}
