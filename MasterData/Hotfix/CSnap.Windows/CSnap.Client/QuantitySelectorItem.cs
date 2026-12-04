#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class QuantitySelectorItem : AUIItemView
{
	private MonoQuantitySelectorItem _monoData;

	public const int InitForceMaxLimit = 99;

	public int ForceMaxLimit = 99;

	public HashSet<int> _dots = new HashSet<int>();

	private int _interval = 1;

	private int _curValue;

	private int _minLimit;

	private int _maxLimit;

	public Action<int> OnValueChanged;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoQuantitySelectorItem>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.btnAdd.onClick.AddListener(OnAddBtnClick);
		_monoData.btnLose.onClick.AddListener(OnLoseBtnClick);
		_monoData.btnMax.onClick.AddListener(OnMaxBtnClick);
		_monoData.btnMin.onClick.AddListener(OnMinBtnClick);
		_monoData.inputQuantity.onValueChanged.AddListener(OnQuantityValueChanged);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnAdd.onClick.RemoveListener(OnAddBtnClick);
		_monoData.btnLose.onClick.RemoveListener(OnLoseBtnClick);
		_monoData.btnMax.onClick.RemoveListener(OnMaxBtnClick);
		_monoData.btnMin.onClick.RemoveListener(OnMinBtnClick);
		_monoData.inputQuantity.onValueChanged.RemoveListener(OnQuantityValueChanged);
	}

	public void SetData(int InitValue, int min, int max, int interval = 1)
	{
		List<int> list = new List<int>();
		list.Add(min);
		list.Add(max);
		SetData(InitValue, list, interval);
	}

	public void SetData(int InitValue, List<int> dots, int interval = 1)
	{
		BindUI();
		_dots.Clear();
		if (InitValue < 0)
		{
			CSnapLogInstance.Error("NumInputComponent error: 不支持负数!");
			return;
		}
		if (interval < 1)
		{
			CSnapLogInstance.Error($"NumInputComponent error: param error interval={interval} !");
			return;
		}
		if (dots.Count <= 0)
		{
			CSnapLogInstance.Error("NumInputComponent Dots不允许为零!");
			return;
		}
		for (int i = 0; i < dots.Count; i++)
		{
			if (dots.get_Item(i) < 0)
			{
				CSnapLogInstance.Error("NumInputComponent error: 不支持负数!");
				return;
			}
			if (dots.get_Item(i) <= ForceMaxLimit)
			{
				_dots.Add(dots.get_Item(i));
			}
		}
		_dots.Add(ForceMaxLimit);
		_minLimit = FindMinValueSimple(_dots);
		_maxLimit = FindMaxValueSimple(_dots);
		_interval = interval;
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
				_monoData.btnAdd.interactable = _curValue != _maxLimit;
				_monoData.btnLose.interactable = _curValue != _minLimit;
				_monoData.btnMax.interactable = _curValue != _maxLimit;
				_monoData.btnMin.interactable = _curValue != _minLimit;
				_monoData.inputQuantity.SetTextWithoutNotify(IntToStringCache.ToStringCached(_curValue));
				OnValueChanged?.Invoke(_curValue);
			}
		}
	}

	private void OnQuantityValueChanged(string str)
	{
		int.TryParse(str, out var result);
		SetValue(result, isDirty: true);
	}

	private void OnAddBtnClick()
	{
		SetValue(_curValue + _interval);
	}

	private void OnLoseBtnClick()
	{
		SetValue(_curValue - _interval);
	}

	private void OnMaxBtnClick()
	{
		SetValue(FindUpperBound(_dots, _curValue));
	}

	private void OnMinBtnClick()
	{
		SetValue(FindLowerBound(_dots, _curValue));
	}

	public static int FindLowerBound(HashSet<int> numbers, int m)
	{
		int num = m;
		bool flag = false;
		foreach (int number in numbers)
		{
			if (number < m && (!flag || number > num))
			{
				num = number;
				flag = true;
			}
		}
		return num;
	}

	public static int FindUpperBound(HashSet<int> numbers, int m)
	{
		int num = m;
		bool flag = false;
		foreach (int number in numbers)
		{
			if (number > m && (!flag || number < num))
			{
				num = number;
				flag = true;
			}
		}
		return num;
	}

	public static int FindMinValueSimple(IEnumerable<int> numbers)
	{
		int num = int.MaxValue;
		foreach (int number in numbers)
		{
			if (number < num)
			{
				num = number;
			}
		}
		return num;
	}

	public static int FindMaxValueSimple(IEnumerable<int> numbers)
	{
		int num = int.MinValue;
		foreach (int number in numbers)
		{
			if (number > num)
			{
				num = number;
			}
		}
		return num;
	}
}
