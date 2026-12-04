using System;
using CSnap.Math;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class NumInputComponent : MonoBehaviour
{
	public Action<int> OnValueChanged;

	private TMP_InputField input_label;

	private int MinLimit;

	private int MaxLimit = int.MaxValue;

	private int Interval = 1;

	private int cur_value;

	public void BindingComp(Button btn_decrease, Button btn_increase, Button btn_max, Button btn_min, TMP_InputField input_label)
	{
		btn_decrease.onClick.AddListener(OnClickDecrease);
		btn_increase.onClick.AddListener(OnClickIncrease);
		btn_max?.onClick.AddListener(OnClickMax);
		btn_min?.onClick.AddListener(OnClickMin);
		this.input_label = input_label;
		input_label.onValueChanged.AddListener(OnInputValueChanged);
	}

	public void Init(int value, int min = 0, int max = int.MaxValue, int interval = 1)
	{
		if (value < 0 || min < 0 || max < 0)
		{
			Debug.LogError("NumInputComponent error: 不支持负数!");
			return;
		}
		if (min > max)
		{
			Debug.LogError($"NumInputComponent error: param error min={min},max={max} !");
			return;
		}
		if (interval < 1)
		{
			Debug.LogError($"NumInputComponent error: param error interval={interval} !");
			return;
		}
		MinLimit = min;
		MaxLimit = max;
		Interval = interval;
		value = math.max(value, MinLimit);
		value = math.min(value, MaxLimit);
		cur_value = value;
		input_label.text = cur_value.ToString();
		OnValueChanged?.Invoke(cur_value);
	}

	private void OnInputValueChanged(string str)
	{
		Debug.LogFormat("##### OnInputValueChanged:" + str);
		int.TryParse(str, out var result);
		SetValue(result, isDirty: true);
	}

	private void OnClickDecrease()
	{
		SetValue(cur_value - Interval);
	}

	private void OnClickIncrease()
	{
		SetValue(cur_value + Interval);
	}

	private void OnClickMax()
	{
		SetValue(MaxLimit);
	}

	private void OnClickMin()
	{
		SetValue(MinLimit);
	}

	private void SetValue(int targetValue, bool isDirty = false)
	{
		if (cur_value != targetValue)
		{
			if (targetValue < MinLimit)
			{
				targetValue = MinLimit;
			}
			else if (targetValue > MaxLimit)
			{
				targetValue = MaxLimit;
			}
			if (!isDirty && cur_value == targetValue)
			{
				Debug.Log($"Target value out of the bounds, targetValue={targetValue}");
				return;
			}
			cur_value = targetValue;
			input_label.text = cur_value.ToString();
			Debug.LogFormat($"##### SetValue:{cur_value}");
			OnValueChanged?.Invoke(cur_value);
		}
	}
}
